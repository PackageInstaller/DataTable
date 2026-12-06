using Cinemachine;
using UnityEngine;

public class CameraShakeTimelineHelper : MonoBehaviour
{
	public CinemachineVirtualCamera VirtualCamera;

	public AnimationCurve animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public float singleDuration;

	public Vector3 singleOffset;

	public Vector3 singleOffsetRange;

	public Vector3 singleRotation;

	public Vector3 singleRotationRange;

	private void CLEMEFJDEDL()
	{
		OnEnable();
	}

	private void OnEnable()
	{
		if (VirtualCamera != null)
		{
			CameraEffectExecutor componentInChildren = VirtualCamera.transform.GetComponentInChildren<CameraEffectExecutor>();
			if (componentInChildren != null)
			{
				componentInChildren.CLEMEFJDEDL(singleDuration, animationCurve, singleOffset, singleOffsetRange, singleRotation, singleRotationRange);
			}
		}
	}
}
