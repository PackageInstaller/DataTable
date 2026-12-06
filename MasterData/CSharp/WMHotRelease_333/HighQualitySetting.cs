using System.Runtime.CompilerServices;
using UnityEngine;

public class HighQualitySetting : QualitySettingBase
{
	public override QualityLevel QualityLevel
	{
		[CompilerGenerated]
		get
		{
			return QualityLevel.High;
		}
	}

	public override void SetTargetFPS()
	{
		Application.targetFrameRate = 45;
	}

	public override void SetQualitySettings()
	{
		QualitySettings.pixelLightCount = 3;
		QualitySettings.antiAliasing = 0;
		QualitySettings.softParticles = false;
		QualitySettings.realtimeReflectionProbes = false;
		QualitySettings.billboardsFaceCameraPosition = true;
		QualitySettings.vSyncCount = 0;
		bool flag = false;
		try
		{
			flag = MapGridLayout.inst.gridData.openShadow;
		}
		catch
		{
		}
		QualitySettings.shadows = (flag ? ShadowQuality.All : ShadowQuality.Disable);
	}

	public override void SetScreenSize(bool needHighResolution)
	{
		HotQualitySetting.ProcessScreenSize(1080);
	}

	public override void SetShadowSetting()
	{
		QualitySettings.shadows = ShadowQuality.All;
	}

	public override void SetOceanMaterialKeyword(Material mat)
	{
		OceanQualitySetting.SetKeyword(mat, "_DEEPLERP", enable: true);
		OceanQualitySetting.SetKeyword(mat, "_CAUSTIC_FAST", enable: false);
	}
}
