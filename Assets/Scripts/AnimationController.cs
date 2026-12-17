using UnityEngine;
using System.Collections;



public enum AnimationStates{
	
	IDLE,
	RUN ,
	JUMP,
    ATACK1,
    ATACK2,
    DAMAGE

	
}

public class AnimationController : MonoBehaviour {

	public Animator animator;

	public void PlayAnimations (AnimationStates stateAnimation){

		switch (stateAnimation) {
		case AnimationStates.IDLE:
		{
			StopAnimation ();
			animator.SetBool ("inIdle", true);
		}
		break;
		case AnimationStates.RUN:
		{
			StopAnimation ();
			animator.SetBool ("inRun", true);
		}
		break;
		case AnimationStates.JUMP:
		{
			StopAnimation ();
			animator.SetBool ("inJump", true);
		}
		break;
        case AnimationStates.DAMAGE:
        {
            StopAnimation();
            animator.SetBool("inDamage", true);
        }
        break;
        case AnimationStates.ATACK1:
        {
            StopAnimation();
            animator.SetBool("inAtack1", true);
        }
        break;
        case AnimationStates.ATACK2:
        {
            StopAnimation();
            animator.SetBool("inAtack2", true);
        }
        break;
			}
	}
		
	void StopAnimation () {
		animator.SetBool ("inIdle", false);
		animator.SetBool ("inRun", false);
		animator.SetBool ("inJump", false);
        animator.SetBool("inDamage", false);
        animator.SetBool("inAtack1", false);
        animator.SetBool("inAtack2", false);


		}
	
	
	
	
	
	
	
	}




