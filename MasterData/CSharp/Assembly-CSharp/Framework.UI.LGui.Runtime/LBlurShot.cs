using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Framework.UI.LGui.Runtime;

public class LBlurShot : MonoBehaviour
{
	public RenderTexture renderTexture;

	public FeatureSettings settings;

	public BlurBackgroundFeatureSetting blurSetting;

	public Action onCaptureOver;

	public float gaussianRadius = 1f;

	public bool blur3D;

	private void OnEnable()
	{
		renderTexture = RTManager.Get(ERTTier.Tier2, "LBlurShot-" + gameObject.name);
		UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, renderTexture, blur3D, _linear: true, () =>
		{
			if (!blurSetting || !settings)
			{
				Refresh();
			}
			onCaptureOver?.Invoke();
			onCaptureOver = null;
			if ((bool)blurSetting)
			{
				blurSetting.blurSource = renderTexture;
				blurSetting.blurBackgroundOnly = false;
			}
			if ((bool)settings)
			{
				settings.enabled = true;
			}
		});
		if (!blur3D)
		{
			CameraManager.mainCamera.Render();
		}
	}

	private void OnDisable()
	{
		RTManager.Release(ref renderTexture);
		if ((bool)blurSetting)
		{
			blurSetting.blurSource = null;
		}
		if ((bool)settings)
		{
			settings.enabled = false;
		}
	}

	private void Refresh()
	{
		settings = GetComponent<FeatureSettings>();
		foreach (FeatureSetting setting in settings.runtimeProfile.settings)
		{
			BlurBackgroundFeatureSetting blurBackgroundFeatureSetting = setting as BlurBackgroundFeatureSetting;
			if ((bool)blurBackgroundFeatureSetting)
			{
				blurSetting = blurBackgroundFeatureSetting;
				break;
			}
		}
	}
}
