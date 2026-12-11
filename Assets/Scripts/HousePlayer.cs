using UnityEngine;
public class HousePlayer : MonoBehaviour {
 public Camera view; public Transform body; CharacterController cc; float pitch, fall; string hint="";
 void Start(){cc=GetComponent<CharacterController>(); Cursor.lockState=CursorLockMode.Locked;}
 void Update(){if(Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState=CursorLockMode.None; if(Input.GetMouseButtonDown(0)) Cursor.lockState=CursorLockMode.Locked;
 if(Cursor.lockState!=CursorLockMode.Locked)return;
 transform.Rotate(0,Input.GetAxis("Mouse X")*2,0); pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-80,80); view.transform.localRotation=Quaternion.Euler(pitch,0,0);
 Vector3 d=Vector3.ClampMagnitude(transform.right*Input.GetAxisRaw("Horizontal")+transform.forward*Input.GetAxisRaw("Vertical"),1); fall=cc.isGrounded?-2:fall-9.81f*Time.deltaTime; cc.Move((d*(Input.GetKey(KeyCode.LeftShift)?5:3)+Vector3.up*fall)*Time.deltaTime);
 hint=""; if(Physics.Raycast(view.transform.position,view.transform.forward,out RaycastHit hit,3,~(1<<8))){var s=hit.collider.GetComponent<HouseSwitch>(); if(s){hint="E - Encender / apagar";if(Input.GetKeyDown(KeyCode.E))s.Toggle();}}
 }
 void OnGUI(){GUI.Label(new Rect(Screen.width/2-5,Screen.height/2-10,20,20),"+");GUI.Label(new Rect(Screen.width/2-100,Screen.height/2+25,220,30),hint);GUI.Label(new Rect(15,15,500,30),"WASD: caminar | Shift: correr | E: luz | Esc: cursor");}
}
