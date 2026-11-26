using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ChangeMonsterThreatElement : BaseElement
{
	private ConfigTChangeMonsterThreatParam realConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		realConfig = param.TryReadAs<ConfigTChangeMonsterThreatParam>();
		ParseBase(realConfig, source, verifyInf);
	}

	public override void Execute()
	{
		if (p_executor.entity is MonsterEntity monsterEntity)
		{
			AliveData aliveData = p_attackerData;
			float threatValue = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, aliveData, p_executeData, p_sourceData);
			ulong uuid = aliveData?.UUID ?? 0;
			monsterEntity.GetSystem<MonsterTargetListSystem>().ChangeTargetThreat(uuid, threatValue);
			free = true;
		}
	}
}
