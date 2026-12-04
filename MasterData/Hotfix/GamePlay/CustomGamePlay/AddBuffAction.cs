using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AddBuff)]
public class AddBuffAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		int showPassiveSkillID = ((executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill && executeParam.PassiveSkillBase != null) ? executeParam.PassiveSkillBase.SkillID : 0);
		BuffSpawnParam param = new BuffSpawnParam(byIndex, num, entityId, 1, showPassiveSkillID, executeParam.BDSource, executeParam.RankFactor.RankFactorThousand);
		BuffUtils.AddBuffToEntity(ownerWorld, param);
		if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill && executeParam.PassiveSkillBase != null && entityId == num)
		{
			executeParam.PassiveSkillBase.AddBindingBuffId(byIndex);
		}
	}
}
