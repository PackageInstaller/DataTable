using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageCamera : MonoBehaviour
{
	private Camera mCamera;

	private Vector3 mOriginPos;

	private void Awake()
	{
		mCamera = gameObject.GetComponent<Camera>();
		mOriginPos = mCamera.transform.localPosition;
	}

	private void OnEnable()
	{
		AdjustCameraPosition();
	}

	private void AdjustCameraPosition()
	{
		if (mCamera == null)
		{
			mCamera = gameObject.GetComponent<Camera>();
		}
		if (mCamera != null && mCamera.orthographic)
		{
			float num = (float)Screen.width / (float)Screen.height;
			float num2 = 2f * mCamera.orthographicSize * (num - 1.7777778f) * 0.5f;
			mCamera.transform.localPosition = new Vector3(mOriginPos.x + num2, mOriginPos.y, mOriginPos.z);
		}
	}
}
