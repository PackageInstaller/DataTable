using System.Runtime.CompilerServices;
using UnityEngine;

public class MidQualitySetting : QualitySettingBase
{
	public override QualityLevel QualityLevel
	{
		[CompilerGenerated]
		get
		{
			return QualityLevel.Mid;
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
		QualitySettings.shadows = (flag ? ShadowQuality.HardOnly : ShadowQuality.Disable);
	}

	public override void SetScreenSize(bool needHighResolution)
	{
		int height = ((!needHighResolution) ? 720 : 972);
		HotQualitySetting.ProcessScreenSize(height);
	}

	public override void SetShadowSetting()
	{
		QualitySettings.shadows = ShadowQuality.HardOnly;
	}

	public override void SetOceanMaterialKeyword(Material mat)
	{
		OceanQualitySetting.SetKeyword(mat, "_DEEPLERP", enable: true);
		OceanQualitySetting.SetKeyword(mat, "_CAUSTIC_FAST", enable: true);
	}
}
