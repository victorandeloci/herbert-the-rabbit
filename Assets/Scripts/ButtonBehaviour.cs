using UnityEngine;
using System.Collections;

public class ButtonBehaviour : MonoBehaviour {

	public Material normalButton;
	public Material pressButton;
	public Material overButton;
	private float currentTTimeAfterClick;
	private bool isClicked = false;
	private bool isMouseOver = false;
	public Renderer renderButton;

	// Use this for initialization
	void Start () {
	
		renderButton.material = normalButton;

	}
	
	// Update is called once per frame
	void Update () {
	
		if (isClicked == true) {
				currentTTimeAfterClick += Time.deltaTime;
				if (currentTTimeAfterClick >= 0.3f) {
						currentTTimeAfterClick = 0;
						isClicked = false;
						renderButton.material = normalButton;

			
	}
		}

		if (isMouseOver == true) {
			currentTTimeAfterClick += Time.deltaTime;
			if (currentTTimeAfterClick >= 0.3f) {
				currentTTimeAfterClick = 0;
				isMouseOver = false;
				renderButton.material = normalButton;
				
				
			}
		}

		}
	void onClick(){
			isClicked = true;
			renderButton.material = pressButton;

	}

	void onMouseOver(){
		isMouseOver = true;
		if (isClicked == false)
		renderButton.material = overButton;
	}
}
