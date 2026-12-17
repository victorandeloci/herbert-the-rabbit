using UnityEngine;
using System.Collections;

public class ButtonMessageBehaviour : MonoBehaviour {

	public string nameMessageMeth;
	public GameObject target;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	void onClick(){
		target.SendMessage (nameMessageMeth, SendMessageOptions.DontRequireReceiver);
		
	}
	
	void onMouseOver(){

	}
}
