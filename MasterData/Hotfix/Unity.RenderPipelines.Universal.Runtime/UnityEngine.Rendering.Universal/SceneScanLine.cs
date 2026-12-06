using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/SceneScanLine")]
public sealed class SceneScanLine : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Enable Scan Scene")]
	public ClampedFloatParameter m_Speed = new ClampedFloatParameter(0f, 0f, 10f);

	[Tooltip("LineWidth")]
	public FloatParameter m_LineWight = new FloatParameter(0.2f);

	[Tooltip("LineScanK")]
	public FloatParameter m_ScanK = new FloatParameter(0.5f);

	[Tooltip("LineScanD")]
	public FloatParameter m_ScanD = new FloatParameter(0.5f);

	[Tooltip("LineScanDistance")]
	public FloatParameter m_LineScanDistance = new FloatParameter(0.5f);

	[Tooltip("SceneCanBreakCoverColor")]
	public ColorParameter m_SceneCanBreakCoverColor = new ColorParameter(Color.white);

	[Tooltip("SceneSolidCoverColor")]
	public ColorParameter m_SceneSolidCoverColor = new ColorParameter(Color.white);

	[Tooltip("SceneEnvColor")]
	public ColorParameter m_SceneEnvColor = new ColorParameter(Color.blue);

	[Tooltip("SceneScanLineColor")]
	public ColorParameter m_SceneScanLineColor = new ColorParameter(Color.red);

	public bool IsActive()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ != checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
