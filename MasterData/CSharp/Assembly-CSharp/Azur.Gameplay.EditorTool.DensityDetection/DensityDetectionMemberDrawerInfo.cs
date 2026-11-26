using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.DensityDetection;

[Serializable]
public class DensityDetectionMemberDrawerInfo
{
	public EDensityDetectionObjType densityDetectionObjType;

	public bool isDrawObj;

	public Color drawObjColor;

	public bool isDrawDelObj;

	public Color drawDelObjColor;

	public bool isDrawRangeCircle;

	public float rangeCircleRadius;

	public Color drawRangeCircleColor;

	public bool isDrawWarning;

	public Color drawWarningObjColor;

	public Color drawWarningCircleColor;

	public ETimePeriod timePeriodFilter;
}
