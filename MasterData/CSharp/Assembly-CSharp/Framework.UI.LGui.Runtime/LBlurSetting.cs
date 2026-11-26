using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Framework.UI.LGui.Runtime;

public class LBlurSetting : SingletonMono<LBlurSetting>
{
	public FeatureSettings settings;

	public BlurBackgroundFeatureSetting blurSetting;

	public float radius;

	protected override void Awake()
	{
		base.Awake();
		RemoveBlur();
	}

	private void Update()
	{
		blurSetting.radius = radius;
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

	public static BlurBackgroundFeatureSetting GetBlurSetting()
	{
		return SingletonMono<LBlurSetting>.p_instance.blurSetting;
	}

	public static FeatureSettings GetFeatureSetting()
	{
		return SingletonMono<LBlurSetting>.p_instance.settings;
	}

	public static void RefreshBlurSource(RenderTexture rt)
	{
		SingletonMono<LBlurSetting>.p_instance.blurSetting.blurSource = rt;
		SingletonMono<LBlurSetting>.p_instance.blurSetting.blurBackgroundOnly = false;
		SingletonMono<LBlurSetting>.p_instance.settings.enabled = true;
	}

	public static void RemoveBlur()
	{
		SingletonMono<LBlurSetting>.p_instance.blurSetting.blurSource = null;
		SingletonMono<LBlurSetting>.p_instance.settings.enabled = false;
	}

	public static RenderTexture GetBlurSource()
	{
		return SingletonMono<LBlurSetting>.p_instance.blurSetting.blurSource;
	}

	public static float GetBlurRadius()
	{
		return SingletonMono<LBlurSetting>.p_instance.radius;
	}

	public static void SetBlurRadius(float radius)
	{
		SingletonMono<LBlurSetting>.p_instance.radius = radius;
	}
}
