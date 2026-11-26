using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FullscreenFacingPlane : MonoBehaviour
{
	private Camera mainCamera;

	[Header("缩放适配模式")]
	public FullScreenFitType fitType = FullScreenFitType.InDependentFit;

	[Header("位置偏移(屏幕比例, 0=居中)")]
	public Vector3 offset = Vector3.zero;

	private float initialXRotation;

	private Vector3 initialScale;

	private Vector3 initPosition;

	private void Start()
	{
		initialXRotation = transform.eulerAngles.x;
		initialScale = transform.localScale;
		initPosition = transform.position;
		if (mainCamera == null)
		{
			mainCamera = Camera.main;
		}
		AdjustPlane();
	}

	private void LateUpdate()
	{
		AdjustPlane();
	}

	private void AdjustPlane()
	{
		Quaternion quaternion = Quaternion.LookRotation(mainCamera.transform.forward, Vector3.up);
		Vector3 eulerAngles = (quaternion * Quaternion.Euler(0f, 180f, 0f)).eulerAngles;
		eulerAngles.x += 90f;
		transform.rotation = Quaternion.Euler(eulerAngles);
		float num = Vector3.Distance(mainCamera.transform.position, initPosition);
		float num2 = CameraFitForNarrowScreen.GetEffectiveVerticalFov(Camera.main) * (MathF.PI / 180f);
		float num3 = 2f * num * Mathf.Tan(num2 / 2f);
		float num4 = num3 * mainCamera.aspect;
		float horizontalShift = CameraFitForNarrowScreen.GetHorizontalShift(mainCamera);
		transform.position = mainCamera.transform.position + mainCamera.transform.forward * num + mainCamera.transform.right * (num4 * horizontalShift) + mainCamera.transform.right * (num4 * offset.x) + mainCamera.transform.up * (num3 * offset.y);
		Vector3 localScale = new Vector3(num4 / 10f, 1f, num3 / 10f);
		if (fitType != FullScreenFitType.InDependentFitAccuracy)
		{
			if (localScale.x <= initialScale.x && localScale.z <= initialScale.z)
			{
				localScale = initialScale;
			}
			else
			{
				float num5 = initialScale.x / initialScale.z;
				if (localScale.x / localScale.z > num5)
				{
					localScale.z = localScale.x / num5;
				}
				else
				{
					localScale.x = localScale.z * num5;
				}
			}
		}
		transform.localScale = localScale;
	}
}
