using UnityEngine;

public class ESTeamCameraSetting : MonoBehaviour
{
	public float LookAtTransitionTime = 0.6f;

	public float LookAtCloseUpTransitionTime = 0.6f;

	public float CameraMoveDistance = 0.5f;

	[Range(0f, 1f)]
	public float CloseUpTransitionPositionRatio = 0.5f;

	public KKGMODEGBLA CloseUpTransitionEase;
}
