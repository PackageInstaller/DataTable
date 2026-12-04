using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AccumulateEnergy)]
public class AccumulateEnergyAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
		{
			World ownerWorld = OwnerWorld;
			int byIndex = Config.ActionParamA.GetByIndex(0);
			float accumulateNum = Config.ActionParamA.GetByIndex(1);
			uint targetEntityId = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
			Config.ActionParamC.GetByIndex(0);
			EnergyProgressUtil.AccumulateEnergy(ownerWorld, targetEntityId, senderId, byIndex, accumulateNum, refreshDecreasePreTime: false, forceNetSync: false, syncChangeValue: true);
		}
	}
}
