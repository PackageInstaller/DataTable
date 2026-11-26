using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ChangeTargetAnimationStateBehaviorData : SkillBehaviorData
{
	public enum EChangeTarget
	{
		None,
		[Description("施法者的骑乘者")]
		Rider,
		[Description("发送给施法者的宠物")]
		Pet
	}

	public EChangeTarget changeTargetType;

	public string stateName;

	public override Type runtimeType => typeof(ChangeTargetAnimationStateBehavior);

	public override bool runOnRemote => true;
}
