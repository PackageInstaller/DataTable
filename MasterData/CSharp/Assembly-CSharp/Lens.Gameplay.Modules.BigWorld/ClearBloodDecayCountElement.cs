using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public class ClearBloodDecayCountElement : BaseElement
{
	private int m_targetElementId;

	private int m_clearCountFormulaId;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTClearBloodDecayCountElementParams configTClearBloodDecayCountElementParams = param.ReadAs<ConfigTClearBloodDecayCountElementParams>();
		ParseBase(configTClearBloodDecayCountElementParams, source, verifyInfo);
		ConfigTClearBloodDecayCountElementParams configTClearBloodDecayCountElementParams2 = configTClearBloodDecayCountElementParams;
		m_targetElementId = configTClearBloodDecayCountElementParams2.targetElementId;
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		if (m_targetElementId <= 0)
		{
			return false;
		}
		m_clearCountFormulaId = baseIntParams[0];
		AliveData aliveData = p_executeData;
		if (aliveData == null || aliveData.bloodDecayRecordProperty == null)
		{
			return false;
		}
		float num = 0f;
		num = ((m_clearCountFormulaId <= 0) ? aliveData.bloodDecayRecordProperty.GetBloodDecayCount(m_targetElementId) : BattleConfigManager.elementFormulaConfig.GetId(m_clearCountFormulaId).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData));
		if (num > 0f)
		{
			aliveData.bloodDecayRecordProperty.ReduceBloodDecay(m_targetElementId, num);
			if (DPSRecordManager.outputConsole)
			{
				string text = ((p_executeData != null && p_executeData.transform != null) ? p_executeData.transform.name : "Unknown");
				int num2 = ((p_executeData != null) ? p_executeData.entityId : 0);
				_ = "[ClearBloodDecay] Entity: " + text + "(ID:" + num2 + "), TargetElementId: " + m_targetElementId + ", ClearCount: " + num + ", FormulaId: " + m_clearCountFormulaId;
			}
		}
		return true;
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		m_targetElementId = 0;
		m_clearCountFormulaId = 0;
	}
}
