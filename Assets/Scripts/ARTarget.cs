using UnityEngine;
[RequireComponent(typeof(Collider))]
public class ARTarget : MonoBehaviour {
 public float lifetime=18f; private Vector3 origin; private float born;
 void Start(){origin=transform.position;born=Time.time;}
 void Update(){transform.position=origin+Vector3.up*(Mathf.Sin((Time.time-born)*2f)*.06f);transform.Rotate(Vector3.up,35f*Time.deltaTime,Space.World);if(Time.time-born>lifetime)Destroy(gameObject);}
 public void Pop(){var m=FindFirstObjectByType<ARGameManager>();if(m)m.RegisterHit();Destroy(gameObject);}
}