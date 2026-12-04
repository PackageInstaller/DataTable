using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using cfg.AI;
using cfg.common;

namespace CSnap.Server;

[Name("初始化", 0)]
[Description("初始化一些行为树变量，拉取基本属性等")]
[Category("行为树")]
public class BTAT_Initialize : BT_ActionTask
{
	protected override void OnExecute()
	{
		base.OnExecute();
		Context.Brain.SetBlackboardVariableValue("Self", Context.EntityActor.gameObject);
		Context.Brain.SetBlackboardVariableValue("InvalidLocation", AIUtility.InvalidLocation.ToVector3());
		Context.Brain.SetBlackboardVariableValue("SelfId", (int)Context.OwnerEntity.ID);
		MonsterInfoComponent component = Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null && component.HasInitialized)
		{
			MonsterProperty baseProperty = component.BaseProperty;
			if (baseProperty != null)
			{
				Context.Brain.SetBlackboardVariableValue("主要技能冷却时间", baseProperty.MainSkillCooldown);
				Context.Brain.SetBlackboardVariableValue("战斗距离1", baseProperty.CombatDistanceA);
				Context.Brain.SetBlackboardVariableValue("战斗距离2", baseProperty.CombatDistanceB);
				Context.Brain.SetBlackboardVariableValue("追逐距离", baseProperty.ChaseDistance);
				Context.Brain.SetBlackboardVariableValue("保底脱战距离", baseProperty.DisengagementDistance);
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.AISkillCoolDownReductRate);
				Context.Brain.SetBlackboardVariableValue("aiCoolDownReduceRate", finalPropertyValue);
			}
		}
		EndAction(success: true);
	}
}
