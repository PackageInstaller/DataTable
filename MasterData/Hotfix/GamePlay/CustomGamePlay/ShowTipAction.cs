using CSnap.Core;
using CustomGamePlay.MessageService;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ShowTip)]
public class ShowTipAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		World ownerWorld = OwnerWorld;
		if (ownerWorld.IsRunningClient())
		{
			uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
			uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(ownerWorld);
			if (num == localRoleEntityId)
			{
				int byIndex = Config.ActionParamA.GetByIndex(0);
				OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(12001u, byIndex);
			}
		}
	}
}
