using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Scan Line Ex")]
public sealed class ScanLineEx : VolumeComponent, IPostProcessComponent
{
	public ScanLineExModeParameter mode = new ScanLineExModeParameter(ScanLineExMode.Box);

	public MinFloatParameter scanRange = new MinFloatParameter(0f, 0f);

	public ColorParameter scanLineColor = new ColorParameter(Color.white);

	public MinFloatParameter maxScanRange = new MinFloatParameter(10f, 0f);

	public MinFloatParameter scanFadeExponent = new MinFloatParameter(0.001f, 5f);

	public ClampedFloatParameter groundLineTiling = new ClampedFloatParameter(2f, 0f, 50f);

	public ClampedFloatParameter groundLineFineness = new ClampedFloatParameter(0.99f, 0f, 1f);

	public ClampedFloatParameter groundLineSoftness = new ClampedFloatParameter(0.01f, 0f, 1f);

	public ColorParameter groundLineColor = new ColorParameter(Color.white);

	public Vector3Parameter groundLineOffset = new Vector3Parameter(Vector3.zero);

	public ClampedFloatParameter chromaticIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	public MinFloatParameter radialScanLineWidth = new MinFloatParameter(5f, 0f);

	[HideInInspector]
	public Matrix4x4Parameter worldToScanLineExObjectMatrix = new Matrix4x4Parameter(Matrix4x4.identity);

	private int _tempScanLineExRTIdentifier = -1;

	public int TempScanLineExRTIdentifier
	{
		get
		{
			return _tempScanLineExRTIdentifier;
		}
		set
		{
			_tempScanLineExRTIdentifier = value;
		}
	}

	public bool IsActive()
	{
		if (scanRange.value > 0f)
		{
			return active;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
