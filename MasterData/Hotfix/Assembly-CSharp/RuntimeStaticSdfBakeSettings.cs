using System;
using UnityEngine;

[Serializable]
public sealed class RuntimeStaticSdfBakeSettings
{
	[Header("Input Paths")]
	public string sceneBakeDataPath;

	[Header("Bake")]
	public MCHMLMJEMNL.KDODFCOEGDP bakeResolution = MCHMLMJEMNL.KDODFCOEGDP._256;

	[Header("Frame Schedule")]
	public MCHMLMJEMNL.IIDOEIJHPBK scheduleMode = MCHMLMJEMNL.IIDOEIJHPBK.GroupedStep;

	public bool combineCollectAndBuild = true;

	public bool combineMaskPasses = true;

	public bool combineFinalizeAndSwap = true;

	[Range(1f, 8f)]
	public int jfaStepsPerFrame = 1;

	[Header("Debug")]
	public bool drawBakeAreaGizmo = true;
}
