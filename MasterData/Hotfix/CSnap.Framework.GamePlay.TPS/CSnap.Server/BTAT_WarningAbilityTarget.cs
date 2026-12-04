#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("警示技能目标[发送AI事件给目标对象]", 0)]
[Category("行为树/技能(Ability)")]
public class BTAT_WarningAbilityTarget : BT_ActionTask
{
	protected override void OnExecute()
	{
		Log.Publish("[rose][SendAIEvent] BTAT_WarningAbilityTarget OnExecute");
		base.OnExecute();
		AIReplicationStateComponent aIReplicationStateComponent = Context.OwnerEntity.Get<AIReplicationStateComponent, Game>();
		Entity entity = Context.AttachedEntityWorld.GetEntity(aIReplicationStateComponent.CurrentTargetEntityId);
		if (entity != null && entity.HasTag(35))
		{
			BotUtility.SendAIEvent(entity, EAIEvent.BeBossSkillLocked, Context.OwnerEntity);
			EndAction(success: true);
		}
		EndAction(success: true);
	}
}
