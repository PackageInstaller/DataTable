using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class FollowShakeSetting
{
	[Tooltip("The curve that the shake forward will follow")]
	public AnimationCurve followShakeForward = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Tooltip("The curve that the shake right will follow")]
	public AnimationCurve followShakeRight = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Tooltip("The curve that the shake up will follow")]
	public AnimationCurve followShakeUp = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
}
