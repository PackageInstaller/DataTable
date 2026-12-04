using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.RemoveLockOn)]
public class RemoveLockOnAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint entityId2 = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		LockOnUtils.RemoveLockOn(OwnerWorld, entityId2, byIndex);
	}
}
