using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AddLockOn)]
public class AddLockOnAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint entityId2 = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		LockOnUtils.AddLockOn(OwnerWorld, entityId2, byIndex, executeParam.BDSource, executeParam.RankFactor.RankFactorThousand);
	}
}
