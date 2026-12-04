using System;
using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct TimelineAnimationClipMonsterEventParam
{
	public EAIMontageType PlayType;

	public string AnimationClipPath;

	public bool StopWhenFinish;

	[Header("动画淡入时间")]
	public float FadeDuration;

	[Header("速度记得填1")]
	public float Speed;
}
