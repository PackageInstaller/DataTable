using IQIGame.Rendering;
using UnityEngine;

public class DrawTrepezoid : MonoBehaviour
{
	public Camera c;

	public float len;

	public float width;

	private void OnDrawGizmos()
	{
		if (!(c == null))
		{
			GameRenderUtility.CameraCorners cameraCorners = GameRenderUtility.GetCameraCorners(c, len, width);
			Vector3 farMaxL = cameraCorners.FarMaxL;
			Vector3 farMaxR = cameraCorners.FarMaxR;
			Vector3 nearMaxR = cameraCorners.NearMaxR;
			Vector3 nearMaxL = cameraCorners.NearMaxL;
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(farMaxL, farMaxR);
			Gizmos.DrawLine(farMaxR, nearMaxR);
			Gizmos.DrawLine(nearMaxR, nearMaxL);
			Gizmos.DrawLine(nearMaxL, farMaxL);
		}
	}
}
