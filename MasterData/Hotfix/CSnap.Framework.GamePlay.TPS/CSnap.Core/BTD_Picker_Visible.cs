using System.Collections.Generic;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Picker_Visible", 0)]
[Category("行为树/Bot")]
public class BTD_Picker_Visible : BT_Decorator
{
	public BBParameter<int> targetEntity;

	public BBParameter<bool> HaveSeenEnemy;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)targetEntity.value);
		if (entity == null || PawnUtil.IsDead(entity))
		{
			return Status.Failure;
		}
		List<ImpactInfo> list = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		HaveSeenEnemy.value = CalcPlayerScoutUtil.CalcBlipView(Context.AttachedEntityWorld, Context.OwnerEntity, entity, list);
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(list);
		if (HaveSeenEnemy.value)
		{
			return decoratedConnection.Execute(agent, blackboard);
		}
		return Status.Failure;
	}
}
