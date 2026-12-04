using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("[单机][NotEQS]:寻找单机版本的玩家作为CurTarget", 0)]
[Description("用来给npc单位寻找己方玩家")]
[Category("行为树/目标")]
public class BTAT_StandaloneCurTarget : BT_ActionTask
{
	protected IMatcher TargetMatcher = CommonMatcher.LocalRoleMatcher;

	protected override void OnUpdate()
	{
		if (Context.OwnerEntity.GetComponent<AICombatComponent, Game>() == null)
		{
			return;
		}
		Entity[] array = Context.AttachedEntityWorld?.GetContexts().GetContext<Game>().GetEntities(TargetMatcher);
		if (array != null && array.Length != 0)
		{
			Entity entity = array[0];
			EntityActor entityActor = entity.GetEntityActor<IEntityActor>() as EntityActor;
			if (entityActor != null)
			{
				GameObject gameObject = null;
				gameObject = ((!Context.AttachedEntityWorld.IsStandalone && !Context.AttachedEntityWorld.IsRunningClient()) ? entityActor.gameObject : entityActor.gameObject.transform.Find("LogicRoot")?.gameObject);
				Context.Brain.SetBlackboardVariableValue("CurrentTarget", gameObject);
				Context.Brain.SetBlackboardVariableValue("CurrentTargetId", (int)entity.ID);
				EndAction(success: true);
			}
			else
			{
				EndAction(success: false);
			}
		}
	}
}
