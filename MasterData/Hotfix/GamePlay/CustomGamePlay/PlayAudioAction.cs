using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.PlayAudio)]
public class PlayAudioAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		World ownerWorld = OwnerWorld;
		Entity entity = ownerWorld.GetEntity(entityId);
		bool flag = Config.ActionParamA.GetByIndex(1) > 0;
		int byIndex = Config.ActionParamB.GetByIndex(1);
		if (!flag && !entity.IsLocalRoleEntity())
		{
			return;
		}
		string byIndex2 = Config.ActionParamE.GetByIndex(0);
		if (string.IsNullOrEmpty(byIndex2))
		{
			return;
		}
		switch (byIndex)
		{
		case 0:
		{
			BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent>();
			if (component != null && component.BaseCombatActor != null)
			{
				float3 logicPos = component.BaseCombatActor.GetLogicPos();
				AudioUtil.PostEvent(ownerWorld, byIndex2, logicPos);
			}
			break;
		}
		case 1:
			AudioUtil.PostEvent(ownerWorld, entity.ID, byIndex2);
			break;
		default:
			AudioUtil.PostEvent(ownerWorld, entity.ID, byIndex2);
			break;
		}
	}
}
