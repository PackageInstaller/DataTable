using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ChangeKiBoVersusCostElement : BaseElement
{
	private ConfigTChangeKiBoVersusCostParams realConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		realConfig = param.TryReadAs<ConfigTChangeKiBoVersusCostParams>();
		ParseBase(realConfig, source, verifyInf);
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		if (p_executor.entity is PlayerEntity playerEntity)
		{
			float changeCost = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
			playerEntity.data.aliveProperty.ChangeCost(changeCost);
		}
		free = true;
	}
}
