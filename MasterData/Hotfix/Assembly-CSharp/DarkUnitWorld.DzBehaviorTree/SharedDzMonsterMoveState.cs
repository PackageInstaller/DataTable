using System;
using BehaviorDesigner.Runtime;
using DarkSpace;

namespace DarkUnitWorld.DzBehaviorTree;

[Serializable]
[NonSerializedVariable]
public class SharedDzMonsterMoveState : SharedVariable<DZMonsterMoveAniState>
{
	public static implicit operator SharedDzMonsterMoveState(DZMonsterMoveAniState value)
	{
		return new SharedDzMonsterMoveState
		{
			mValue = value
		};
	}
}
