using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class FOVAdjuster : MonoBehaviour
{
	public Camera mainCamera;

	public float initialFOV = 30f;

	public Renderer objectRenderer;

	private MaterialPropertyBlock props;

	private void OnEnable()
	{
		if (!mainCamera)
		{
			mainCamera = Camera.main;
		}
		RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
		props = new MaterialPropertyBlock();
	}

	private void OnDisable()
	{
		RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
	}

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		float fieldOfView = mainCamera.fieldOfView;
		float num = 1f / Mathf.Tan(initialFOV * 0.5f * (MathF.PI / 180f));
		float num2 = 1f / Mathf.Tan(fieldOfView * 0.5f * (MathF.PI / 180f));
		float value = num / num2;
		objectRenderer.AZGetPropertyBlock("FOVAdjuster", props);
		props.SetFloat("_FOVScaleFactor", value);
		objectRenderer.AZSetPropertyBlock("FOVAdjuster", props);
	}
}
