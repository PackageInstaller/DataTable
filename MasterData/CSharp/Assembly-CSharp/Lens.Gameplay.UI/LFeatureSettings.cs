using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

public class LFeatureSettings : MonoBehaviour
{
	private FeatureSettings _fs;

	public bool enableLocalBlur;

	public bool enableBokehBlur;

	public bool enableRadiusBlur;

	public float blurRadius;

	private void Update()
	{
		if ((bool)_GetSetting())
		{
			_GetSetting().localBlur = enableLocalBlur;
			_GetSetting().isBokehBlurEnable = enableBokehBlur;
			_GetSetting().isRadiusBurEnable = enableRadiusBlur;
			_GetSetting().blurRadius = blurRadius;
		}
	}

	private void Awake()
	{
		_fs = GetComponent<FeatureSettings>();
	}

	private BlurBackgroundFeatureSetting _GetSetting()
	{
		return FeatureSettingManager.GetSetting<BlurBackgroundFeatureSetting>();
	}
}
