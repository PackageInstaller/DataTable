using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class AimShapeInfo
{
	[Header("变形对象")]
	public RectTransform TargetRectTransform;

	[Header("瞄准敌人时的拉伸比例(暂时需要重启才有效)")]
	public Vector2 SizeChangeScale = Vector2.one;

	[Header("拉伸时所需时间")]
	public float SizeChangeTime = 0.5f;

	[HideInInspector]
	public Vector2 OriginSize;

	[HideInInspector]
	public Vector2 AimSize;

	[HideInInspector]
	public float cacheCurrentLerp;

	[HideInInspector]
	public bool cachetargetAimShape;

	[HideInInspector]
	public float cachediffSpeed;
}
