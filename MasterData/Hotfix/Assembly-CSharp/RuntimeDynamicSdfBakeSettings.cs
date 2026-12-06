using System;
using UnityEngine;

[Serializable]
public sealed class RuntimeDynamicSdfBakeSettings
{
	[Header("Bake")]
	public HPINGKIBKNF.GENGHEAMMFP bakeResolution = HPINGKIBKNF.GENGHEAMMFP._256;

	[Header("Update Profile")]
	public HPINGKIBKNF.MHAHMIGEAEB updateProfile = HPINGKIBKNF.MHAHMIGEAEB.Fast;

	[Header("Frame Schedule")]
	public HPINGKIBKNF.AJOPBKKEBOB scheduleMode = HPINGKIBKNF.AJOPBKKEBOB.GroupedStep;

	public bool combineCollectAndMaskPass = true;

	public bool combineMaskPasses = true;

	public bool combineFinalizeAndSwap = true;

	[Range(1f, 8f)]
	public int jfaStepsPerFrame = 1;

	[Header("Profile Tuning")]
	[Range(1f, 8f)]
	public int fastJfaStepsPerFrame = 4;

	[Range(1f, 8f)]
	public int immediateJfaStepsPerFrame = 8;

	public HPINGKIBKNF.GENGHEAMMFP immediateMaxResolution = HPINGKIBKNF.GENGHEAMMFP._256;

	[Range(0f, 512f)]
	public int immediateMaxOccluderCount = 32;

	[Range(0f, 512f)]
	public int immediateMaxRenderableProxyCount = 32;

	[Range(3f, 64f)]
	[Header("Shape Tuning")]
	public int cylinderSegments = 16;

	[Header("Debug")]
	public bool drawBakeAreaGizmo = true;
}
