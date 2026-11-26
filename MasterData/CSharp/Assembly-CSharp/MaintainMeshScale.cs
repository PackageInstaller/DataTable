using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class MaintainMeshScale : MonoBehaviour
{
	public Camera mainCamera;

	public List<Transform> childTransforms = new List<Transform>();

	public float targetFOV = 60f;

	private Vector3 initialScale;

	private void Start()
	{
		foreach (Transform item in base.transform)
		{
			if (item != transform)
			{
				childTransforms.Add(item);
			}
		}
	}

	private void OnEnable()
	{
		if (!mainCamera)
		{
			mainCamera = Camera.main;
		}
		childTransforms.Clear();
		childTransforms.Add(base.transform);
		foreach (Transform item in base.transform)
		{
			if (item != transform)
			{
				childTransforms.Add(item);
			}
		}
		RenderPipelineManager.beginCameraRendering += OnBeginCameraFOV;
	}

	private void OnDisable()
	{
		childTransforms.Clear();
		RenderPipelineManager.beginCameraRendering -= OnBeginCameraFOV;
	}

	private void OnBeginCameraFOV(ScriptableRenderContext context, Camera camera)
	{
		if (!(mainCamera != null) || childTransforms == null)
		{
			return;
		}
		foreach (Transform childTransform in childTransforms)
		{
			float fieldOfView = mainCamera.fieldOfView;
			float num = CalculateScale(fieldOfView, targetFOV);
			childTransform.transform.localScale = initialScale * num;
		}
	}

	private float CalculateScale(float targetFOV, float currentFOV)
	{
		return Mathf.Tan(targetFOV * 0.5f * (MathF.PI / 180f)) / Mathf.Tan(currentFOV * 0.5f * (MathF.PI / 180f));
	}
}
