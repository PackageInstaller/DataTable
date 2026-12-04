using CSnap.Core;
using CSnap.Gameplay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("判断目标死亡", 0)]
[Description("判断目标是否死亡, 如果没有目标则返回false")]
[Category("行为树/状态检测")]
public class BTCT_TargetDeadCondition : BT_ConditionTask
{
	public BBParameter<GameObject> Target;

	protected override bool OnCheck()
	{
		if (Target.value == null)
		{
			return false;
		}
		EntityActor component = Target.value.GetComponent<EntityActor>();
		if (component == null)
		{
			return false;
		}
		return component.OwnerEntity.HasTag(17);
	}
}
