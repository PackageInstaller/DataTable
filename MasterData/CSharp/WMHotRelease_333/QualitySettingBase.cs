using UnityEngine;

public abstract class QualitySettingBase
{
	public abstract QualityLevel QualityLevel { get; }

	public abstract void SetTargetFPS();

	public abstract void SetQualitySettings();

	public abstract void SetScreenSize(bool needHighResolution);

	public abstract void SetShadowSetting();

	public abstract void SetOceanMaterialKeyword(Material mat);
}
