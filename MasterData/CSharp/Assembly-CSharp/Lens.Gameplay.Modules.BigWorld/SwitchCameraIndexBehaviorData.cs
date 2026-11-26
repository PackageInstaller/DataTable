using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SwitchCameraIndexBehaviorData : SkillBehaviorData
{
	public int cameraIndex;

	public int time;

	public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public override Type runtimeType => typeof(SwitchCameraIndexBehavior);

	public override bool runOnRemote => true;
}
