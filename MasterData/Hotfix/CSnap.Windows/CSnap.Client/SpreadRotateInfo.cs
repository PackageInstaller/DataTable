using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class SpreadRotateInfo
{
	[Header("旋转对象")]
	public RectTransform rotateCenter;

	[Header("散发最小时的旋转角度")]
	public float RotateMin;

	[Header("散发最大时的旋转角度")]
	public float RotateMax;
}
