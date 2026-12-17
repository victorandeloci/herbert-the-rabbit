using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour {

	public int totalLifes = 50;
	
	
	// Use this for initialization
	void Start () {
		
		
		
	}
	
	// Update is called once per frame
	void Update () {
		
		
		
		
	}
	
	void OnTriggerEnter(Collider hit) {
		if (hit.transform.tag == "attack") {
			
			totalLifes--;
			
			if (totalLifes == 0)
				Destroy(gameObject);
			
			
		}
	}
}