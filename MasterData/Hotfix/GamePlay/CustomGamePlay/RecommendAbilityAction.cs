#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.RecommendAbilityAction)]
public class RecommendAbilityAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient())
		{
			OnExecute_Client(entityId, Config);
		}
	}

	protected void OnExecute_Client(uint entityId, SkillActionConfig Config)
	{
		Entity entity = OwnerWorld.GetEntity(entityId);
		if (entity != null && entity.IsAutonomousEntity(OwnerWorld) && entity.HasTag(46))
		{
			EAbilitySlotType byIndex = (EAbilitySlotType)Config.ActionParamA.GetByIndex(0);
			if (byIndex == EAbilitySlotType.None || byIndex >= EAbilitySlotType.MAX)
			{
				Log.Error($"[RecommendAbilityAction] id:{Config?.Id} invalid skill slot {byIndex}");
			}
			else
			{
				OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(14000u, entityId, byIndex);
			}
		}
	}

	protected void OnExecute_Server(uint entityId, uint senderId, FSkillActionExecuteParam executeParam)
	{
	}
}
