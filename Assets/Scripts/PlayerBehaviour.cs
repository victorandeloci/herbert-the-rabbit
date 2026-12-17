using UnityEngine;
using System.Collections;

public class PlayerBehaviour : MonoBehaviour {

    public float speed = 6.0F;
    public float jumpSpeed = 8.0F;
    public float gravity = 20.0F;
    private Vector3 moveDirection = Vector3.zero;
	private CharacterController controller; 
	private AnimationController animationController;

	private Vector3 rightDirection;
	private Vector3 leftDirection;
	public Transform mesh;

	public Transform attack;
	public float attackRate = 0.5f;
	public float currentRateToAttack;


	public int totalCarrots = 0;

	private bool directionPlayerRight = true;

	public int lifes = 3;

	public TextMesh currentCarrots;



    




	void Start () {


		controller = GetComponent<CharacterController>();
		animationController = GetComponent<AnimationController> ();

		rightDirection = mesh.localScale;
		leftDirection = mesh.localScale;
		leftDirection.x *= -1; 

		currentRateToAttack = attackRate;



	
	}
	

	void Update() {
		if (totalCarrots >= 100)
			Application.LoadLevel("GameWin");

		currentCarrots.text = totalCarrots.ToString();

		animationController.PlayAnimations(AnimationStates.IDLE);

		if (Input.GetButton("Horizontal"))
			animationController.PlayAnimations(AnimationStates.RUN);


		moveDirection.x = Input.GetAxis("Horizontal") * speed;
        if (controller.isGrounded) {
			moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, 0);
            moveDirection = transform.TransformDirection(moveDirection);
            moveDirection *= speed;

			if (Input.GetButton("Jump"))
                moveDirection.y = jumpSpeed;

			if (Input.GetButton("Jump"))
				animationController.PlayAnimations(AnimationStates.JUMP);
			}

		if (moveDirection.x > 0) {
		
			mesh.localScale = rightDirection;
			directionPlayerRight = true;
		}

		else if (moveDirection.x < 0) {
			
			mesh.localScale = leftDirection;
			directionPlayerRight = false;
		}

		currentRateToAttack += Time.deltaTime;
		if (currentRateToAttack >= attackRate) {

			if (Input.GetKeyDown (KeyCode.Z)) {
					animationController.PlayAnimations (AnimationStates.ATACK1);
					Instantiate (attack, transform.position, transform.rotation);
					currentRateToAttack = 0;
				GameObject projectil = Instantiate(attack.gameObject, transform.position, transform.rotation) as GameObject;
				projectil.GetComponent<AttackBehaviour>().right = directionPlayerRight;
			}

		}
		if (Input.GetKeyDown(KeyCode.X))
		{
			Instantiate (attack, transform.position, transform.rotation);
			currentRateToAttack = 0;
			GameObject projectil = Instantiate(attack.gameObject, transform.position, transform.rotation) as GameObject;
			projectil.GetComponent<AttackBehaviour>().right = directionPlayerRight;
			animationController.PlayAnimations(AnimationStates.ATACK2);
			GetComponent<AudioSource>().Play();

		}





        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);
    }


	void OnTriggerEnter(Collider hit) {
		if (hit.transform.tag == "carrot") {

			totalCarrots++;
			Destroy(hit.gameObject);
		

		}
	}

	void GameWin(ControllerColliderHit hit) {
		if (hit.transform.tag == "carrot2") {
			
			Application.LoadLevel("GameWin");
			

		}
	}



	void OnControllerColliderHit(ControllerColliderHit hit) {
		if (hit.transform.tag == "spine") {
			Application.LoadLevel("GameOver");
					
			}
		}

	void OnControllerColliderHit2(ControllerColliderHit hit) {
		if (hit.transform.tag == "spine") {
			Application.LoadLevel("GameOver");
			
		}
	}


}

