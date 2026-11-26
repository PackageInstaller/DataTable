using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class LoopBehaviorData : SkillBehaviorData
{
	public enum LoopType
	{
		Count,
		Time,
		AfterWitchTime
	}

	public int goToFrame;

	public int loopParam;

	public LoopType loopType;

	public override Type runtimeType => typeof(LoopBehavior);

	public override bool runOnRemote => true;
}
