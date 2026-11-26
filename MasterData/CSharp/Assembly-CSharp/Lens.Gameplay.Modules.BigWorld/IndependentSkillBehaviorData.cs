using System;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class IndependentSkillBehaviorData : SkillBehaviorData
{
	[FormerlySerializedAs("independentSkillGroup")]
	public int setIndependentSkillGroup;

	public override Type runtimeType => typeof(IndependentSkillBehavior);

	public override bool runOnRemote => false;
}
