using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
[RequireComponent(typeof(ARRaycastManager))]
public class ARTapController : MonoBehaviour {
 public ARPlaneManager planeManager; public GameObject targetPrefab; public Camera arCamera; public ARGameManager gameManager;
 private ARRaycastManager raycaster; private static readonly List<ARRaycastHit> Hits=new();
 void Awake(){raycaster=GetComponent<ARRaycastManager>();if(!arCamera)arCamera=Camera.main;}
 void Update(){if(Input.touchCount==0||!targetPrefab)return;Touch t=Input.GetTouch(0);if(t.phase!=TouchPhase.Began)return;Ray ray=arCamera.ScreenPointToRay(t.position);
 if(Physics.Raycast(ray,out RaycastHit hit,30f)){var target=hit.collider.GetComponentInParent<ARTarget>();if(target){target.Pop();return;}}
 if(raycaster.Raycast(t.position,Hits,TrackableType.PlaneWithinPolygon)){Pose p=Hits[0].pose;var obj=Instantiate(targetPrefab,p.position+p.up*.12f,p.rotation);obj.transform.localScale=Vector3.one*.16f;if(gameManager)gameManager.SetStatus("Tap the floating target to score!");}
 else if(gameManager)gameManager.SetStatus("No surface yet. Slowly scan a floor or table.");}
}