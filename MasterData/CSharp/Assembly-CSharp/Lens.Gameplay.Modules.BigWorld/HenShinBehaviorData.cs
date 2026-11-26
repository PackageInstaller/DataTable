using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class HenShinBehaviorData : SkillBehaviorData
{
	public int enemyId = -1;

	public Vector3 offsetPos;

	public List<HenShinBehaviorAnimationFrameData> animationFrameDatas = new List<HenShinBehaviorAnimationFrameData>();

	public override Type runtimeType => typeof(HenShinBehavior);

	public override bool runOnRemote => true;
}
