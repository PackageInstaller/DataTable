using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SwitchFake2DCameraBehaviorData : SkillBehaviorData
{
	public string camera = "";

	public int blendTime;

	public AnimationCurve blendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public float fov;

	public float distance;

	public MyVector3 offset = Vector3.zero;

	public override Type runtimeType => typeof(SwitchFake2DCameraBehavior);

	public override bool runOnRemote => false;
}
