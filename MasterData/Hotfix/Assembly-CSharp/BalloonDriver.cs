using UnityEngine;

public class BalloonDriver : MonoBehaviour
{
	public CameraPath uCam_path;

	public GameObject uObj_balloon;

	public float Speed = 1f;

	private float _percent;

	private void Start()
	{
		if (!(uCam_path == null) && !(uObj_balloon == null))
		{
			_percent = uCam_path.GetNearestPoint(uObj_balloon.transform.position, ignoreNormalisation: false, 3);
			_percent = Mathf.Clamp01(_percent);
			uObj_balloon.transform.position = uCam_path.GetPathPosition(_percent, ignoreNormalisation: false);
		}
	}

	private void Update()
	{
		if (!(uCam_path == null) && !(uObj_balloon == null))
		{
			_percent = (_percent + Speed / 40000f) % 1f;
			Vector3 pathPosition = uCam_path.GetPathPosition(_percent, ignoreNormalisation: false);
			uObj_balloon.transform.position = pathPosition;
		}
	}
}
