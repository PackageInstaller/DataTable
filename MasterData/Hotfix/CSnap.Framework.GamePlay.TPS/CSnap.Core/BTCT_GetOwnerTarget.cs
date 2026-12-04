using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("获取主人攻击目标", 0)]
public class BTCT_GetOwnerTarget : BT_ConditionTask
{
	public BBParameter<int> Target;

	protected override bool OnCheck()
	{
		MinionContextComponent component = Context.OwnerEntity.GetComponent<MinionContextComponent, Game>();
		if (component != null && component.MasterId != 0)
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity(component.MasterId);
			if (entity != null)
			{
				uint num = entity.GetComponent<RoleDamageTargetComponent>()?.LastDamageTargetId ?? 0;
				Entity entity2 = Context.AttachedEntityWorld.GetEntity(num);
				if (entity2 == null || !PawnUtil.IsAlive(entity2))
				{
					return false;
				}
				Target.value = (int)num;
				return true;
			}
		}
		return false;
	}
}
