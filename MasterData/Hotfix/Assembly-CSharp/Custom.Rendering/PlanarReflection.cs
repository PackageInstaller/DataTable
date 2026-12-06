using UnityEngine;

namespace Custom.Rendering;

[ExecuteAlways]
public class PlanarReflection : MonoBehaviour
{
	public Camera mainCamera;

	public Camera reflectionCamera;

	public Transform reflectionPlane;

	public RenderTexture outputTexture;

	public bool copyCameraParamerers;

	public float verticalOffset;

	private bool isReady;

	private Transform mainCamTransform;

	private Transform reflectionCamTransform;

	private void Update()
	{
		if (isReady)
		{
			RenderReflection();
		}
	}

	private void RenderReflection()
	{
		Vector3 forward = mainCamTransform.forward;
		Vector3 up = mainCamTransform.up;
		Vector3 position = mainCamTransform.position;
		position.y += verticalOffset;
		Vector3 direction = reflectionPlane.InverseTransformDirection(forward);
		Vector3 direction2 = reflectionPlane.InverseTransformDirection(up);
		Vector3 position2 = reflectionPlane.InverseTransformPoint(position);
		direction.y *= -1f;
		direction2.y *= -1f;
		position2.y *= -1f;
		forward = reflectionPlane.TransformDirection(direction);
		up = reflectionPlane.TransformDirection(direction2);
		position = reflectionPlane.TransformPoint(position2);
		reflectionCamTransform.position = position;
		reflectionCamTransform.LookAt(position + forward, up);
	}

	private void OnValidate()
	{
		if (mainCamera != null)
		{
			mainCamTransform = mainCamera.transform;
			isReady = true;
		}
		else
		{
			isReady = false;
		}
		if (reflectionCamera != null)
		{
			reflectionCamTransform = reflectionCamera.transform;
			isReady = true;
		}
		else
		{
			isReady = false;
		}
		if (isReady && copyCameraParamerers)
		{
			copyCameraParamerers = !copyCameraParamerers;
			reflectionCamera.CopyFrom(mainCamera);
			reflectionCamera.targetTexture = outputTexture;
		}
	}
}
