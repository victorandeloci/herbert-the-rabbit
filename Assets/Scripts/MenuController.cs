using UnityEngine;
using System.Collections;

public class MenuController : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void StartPlay() {
		Application.LoadLevel ("GamePlay1");
		}
	public void Rules() {
		Application.LoadLevel ("Rules");
		}
	public void Exit() {
		this.Exit ();
		}
	public void Menu() {
		Application.LoadLevel ("StartGame");
		}
	public void History() {
		Application.LoadLevel ("History");
	}
}
