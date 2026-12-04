using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class TimeNode
{
	[Header("时间阈值")]
	public int threshold;

	[Header("文字Id")]
	public ulong txtId;

	public bool useFFF;

	public Color textColor;

	[Header("动画名字")]
	public string animationName;

	[Header("Once:播一次常驻 Periodic：常驻且循环 OnceAndEnd一次性")]
	public AnimationTriggerType animationTriggerType;

	[Header("周期性触发时间间隔（秒）")]
	public int animationInterval;

	[HideInInspector]
	public bool hasAnimation;

	[HideInInspector]
	public bool animationCompleted;

	[HideInInspector]
	public float animationStartTime;

	[HideInInspector]
	public float animationLength;
}
