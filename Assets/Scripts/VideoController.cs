using UnityEngine;
using System.Collections;

public class VideoController : MonoBehaviour {
	public Texture2D [] texture;

	private int contador = 0;


	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		contador++;

		gameObject.GetComponent<Renderer>().material.mainTexture = texture [contador];
	

		if (contador >= 97) {
			
			Application.LoadLevel("StartGame");
		}
	
	}
}
