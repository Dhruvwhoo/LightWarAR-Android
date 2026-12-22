using UnityEngine;
using UnityEngine.UI;
public class ARGameManager : MonoBehaviour {
 public Text scoreText,waveText,statusText; public int hitsPerWave=5; public int Score{get;private set;} public int Wave{get;private set;}=1; private int hits;
 void Start(){Refresh();SetStatus("Slowly scan a flat surface.");}
 public void RegisterHit(){Score+=10;if(++hits>=hitsPerWave){hits=0;Wave++;SetStatus("Wave cleared!");}else SetStatus("+10 points!");Refresh();}
 public void SetStatus(string s){if(statusText)statusText.text=s;}
 void Refresh(){if(scoreText)scoreText.text="SCORE  "+Score;if(waveText)waveText.text="WAVE  "+Wave;}
}