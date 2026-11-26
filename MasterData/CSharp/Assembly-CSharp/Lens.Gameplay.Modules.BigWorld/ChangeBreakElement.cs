using Azur.Core.MMap;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ChangeBreakElement : BaseElement
{
	private ConfigTChangeBreakParams realConfig;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		realConfig = param.TryReadAs<ConfigTChangeBreakParams>();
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
		ConfigTChangeBreakParams configTChangeBreakParams = realConfig;
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		AliveData aliveData = p_executeData;
		float num = elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, aliveData, p_sourceData);
		EntityHandle entityHandle = executor;
		EntityHandle entityHandle2 = attacker;
		float v = aliveData.aliveProperty.weaknessPoint + num;
		if (!WeakBreakSystem.UseLocalBreakLogic && ShouldOutputBreakLog(aliveData))
		{
			_ = entityHandle2.GetEntity<AliveEntity>()?.data.entityId;
		}
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			free = true;
			return;
		}
		if (aliveData.aliveProperty.SetWeaknessPoint(v, configTChangeBreakParams.forceChange))
		{
			entityHandle.GetEntity<AliveEntity>()?.handler.onWeakLastDamageChangeTimeHandler?.Invoke();
			entityHandle.GetEntity<AliveEntity>()?.handler.onWeakPointChangeHandler?.Invoke(entityHandle2);
			DamageService.SyncBreakData(entityHandle);
		}
		free = true;
	}

	private static bool ShouldOutputBreakLog(AliveData target)
	{
		if (!Singleton<DPSRecordManager>.isInstanced || (!DPSRecordManager.GetIsRecording() && !DPSRecordManager.outputConsole))
		{
			return false;
		}
		return (0xD044806 & (1L << (int)target.entityType)) > 0;
	}
}
