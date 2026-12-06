using System;
using UnityEngine;

namespace GF2.Timeline;

[Serializable]
public class GradeRangeEffectInfo
{
	[PMDFLGNELHJ(0f, 6f)]
	public Vector2Int GradeRange;

	[JDIMOFDFJIA]
	public string Path;

	[SerializeField]
	public PIMILFHPNJI Modeltype;

	[SerializeField]
	public Vector3 positionOffset;

	[SerializeField]
	public Vector3 rotationOffset;

	[SerializeField]
	public Vector3 scaleOffset = Vector3.one;
}
