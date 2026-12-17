using UnityEngine;
using System.Collections;

public class InputController : MonoBehaviour {

	private Ray inputRay;
	private RaycastHit inputHit;
	private bool inClick = false;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {

		if (Input.GetMouseButtonDown(0)){
			inClick = true;
		}

		inputRay = Camera.main.ScreenPointToRay (Input.mousePosition);
		if (Physics.Raycast(inputRay, out inputHit, Mathf.Infinity)){

			if (inputHit.transform.tag == "button")
				inputHit.transform.SendMessage("onMouseOver", SendMessageOptions.RequireReceiver);


			if (inputHit.transform.tag == "button" && inClick == true) {
				inputHit.transform.SendMessage("onClick", SendMessageOptions.RequireReceiver);

			inClick = false;
			}
		}
	
	}
}



































