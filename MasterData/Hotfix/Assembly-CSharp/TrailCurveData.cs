using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TrailCurveData
{
	[Header("动画名称")]
	public string actionName;

	[Header("延迟时间")]
	public float delayTime;

	[Header("拖尾长度")]
	public float trailLength;

	[Header("拖尾持续时间")]
	public float lifeTime;

	[Header("拖尾控件中参数 time 曲线")]
	public AnimationCurve trailCurve;

	[Header("拖尾材质属性变化")]
	public List<TrailMatProperty> matPropertyList;
}
