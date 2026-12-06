using System.Runtime.CompilerServices;
using UnityEngine;

public class LowQualitySetting : QualitySettingBase
{
	public override QualityLevel QualityLevel
	{
		[CompilerGenerated]
		get
		{
			return QualityLevel.Low;
		}
	}

	public override void SetTargetFPS()
	{
		Application.targetFrameRate = 45;
	}

	public override void SetQualitySettings()
	{
		QualitySettings.pixelLightCount = 2;
		QualitySettings.antiAliasing = 0;
		QualitySettings.softParticles = false;
		QualitySettings.realtimeReflectionProbes = false;
		QualitySettings.billboardsFaceCameraPosition = false;
		QualitySettings.vSyncCount = 0;
		QualitySettings.shadows = ShadowQuality.Disable;
	}

	public override void SetScreenSize(bool needHighResolution)
	{
		int height = ((!needHighResolution) ? 720 : 864);
		HotQualitySetting.ProcessScreenSize(height);
	}

	public override void SetShadowSetting()
	{
		QualitySettings.shadows = ShadowQuality.Disable;
	}

	public override void SetOceanMaterialKeyword(Material mat)
	{
		OceanQualitySetting.SetKeyword(mat, "_DEEPLERP", enable: false);
		OceanQualitySetting.SetKeyword(mat, "_CAUSTIC", enable: false);
	}
}
