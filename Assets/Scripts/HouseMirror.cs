using UnityEngine;
public class HouseMirror : MonoBehaviour {
 public Camera viewer; public Renderer surface;
 Camera reflectionCamera; RenderTexture rt; Material material; bool busy;
 void LateUpdate(){
  if(busy || !viewer || !surface) return;
  Vector3 p=surface.bounds.center, n=-surface.transform.forward;
  if(Vector3.Dot(n,viewer.transform.position-p)<=0.01f) return;
  if(!reflectionCamera){var g=new GameObject("Mirror camera");g.hideFlags=HideFlags.HideAndDontSave;reflectionCamera=g.AddComponent<Camera>();reflectionCamera.enabled=false;}
  var shader=Shader.Find("Casa/EspejoProyectado");if(!shader)return;
  if(!material){material=new Material(shader);surface.material=material;}
  int w=Mathf.Max(64,viewer.pixelWidth),h=Mathf.Max(64,viewer.pixelHeight);
  if(!rt||rt.width!=w||rt.height!=h){if(rt){rt.Release();Destroy(rt);}rt=new RenderTexture(w,h,24);rt.Create();material.mainTexture=rt;}
  var c=reflectionCamera;c.CopyFrom(viewer);c.enabled=false;c.targetTexture=rt;c.rect=new Rect(0,0,1,1);c.aspect=viewer.aspect;c.cullingMask=(viewer.cullingMask|(1<<8))&~(1<<9);
  Matrix4x4 r=Matrix4x4.identity;float d=-Vector3.Dot(n,p);
  for(int i=0;i<3;i++){for(int j=0;j<3;j++)r[i,j]-=2*n[i]*n[j];r[i,3]=-2*d*n[i];}
  c.transform.position=r.MultiplyPoint(viewer.transform.position);c.worldToCameraMatrix=viewer.worldToCameraMatrix*r;
  Vector3 cp=c.worldToCameraMatrix.MultiplyPoint(p+n*.015f),cn=c.worldToCameraMatrix.MultiplyVector(n).normalized;
  c.projectionMatrix=viewer.CalculateObliqueMatrix(new Vector4(cn.x,cn.y,cn.z,-Vector3.Dot(cp,cn)));
  material.SetMatrix("_ReflectionVP",GL.GetGPUProjectionMatrix(c.projectionMatrix,true)*c.worldToCameraMatrix);
  bool old=GL.invertCulling;bool visible=surface.enabled;busy=true;surface.enabled=false;GL.invertCulling=!old;
  try{c.Render();}finally{GL.invertCulling=old;surface.enabled=visible;busy=false;}
 }
 void OnDestroy(){if(rt){rt.Release();Destroy(rt);}if(reflectionCamera)Destroy(reflectionCamera.gameObject);if(material)Destroy(material);}
}
