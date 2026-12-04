using System;
using UnityEngine;

namespace IQIGame.Extension;

[Serializable]
public struct OperableCutoutData
{
	public Vector3 CenterWS;

	public Vector3 AxisXWS;

	public Vector3 AxisYWS;

	public Vector3 NormalWS;

	public Vector2 Size;

	public float HalfDepth;

	public OperableCutoutShape Shape;

	public int MaskIndex;

	[Range(0f, 1f)]
	public float MaskThreshold;
}
