using UnityEngine;
using System.Collections;

public class TriggerController : MonoBehaviour {

	public Transform pump;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnTriggerEnter(Collider hit) {
		if (hit.transform.tag == "Player") {
			Instantiate (pump, transform.position, transform.rotation);
		}
	}
		
}
