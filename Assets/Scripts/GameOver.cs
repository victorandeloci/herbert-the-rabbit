using UnityEngine;
using System.Collections;

public class GameOver : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnControllerColliderHit2(ControllerColliderHit hit) {
		if (hit.transform.tag == "Player") {
			Application.LoadLevel("GameOver");
			
		}
	}
}
