using System;
using BehaviorDesigner.Runtime;
using DarkSpace;

namespace DarkUnitWorld.DzBehaviorTree;

[Serializable]
[NonSerializedVariable]
public class SharedDzMonsterIdleState : SharedVariable<DZMonsterIdleAniState>
{
	public static implicit operator SharedDzMonsterIdleState(DZMonsterIdleAniState value)
	{
		return new SharedDzMonsterIdleState
		{
			mValue = value
		};
	}
}
