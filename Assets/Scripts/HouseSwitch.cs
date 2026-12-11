using UnityEngine;
public class HouseSwitch:MonoBehaviour { public Light lamp; public Renderer bulb; public void Toggle(){lamp.enabled=!lamp.enabled;if(bulb)bulb.material.color=lamp.enabled?Color.yellow:Color.gray;} }
