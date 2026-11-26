using Azur.Core.Collection;
using Azur.Core.MMap;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class LayerControlElement : BaseElement
{
	private enum LayerControlType
	{
		Inject
	}

	private enum InjectType
	{
		Layers,
		Count
	}

	private ConfigArray<int> m_intParams;

	private ConfigArray<UObjectId> m_elementParams;

	private LayerControlType m_layerControlType;

	private int m_injectType = 1;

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
		base.Execute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if (m_layerControlType != LayerControlType.Inject)
		{
			return;
		}
		for (int i = 0; i < m_intParams.Count; i++)
		{
			ConfigObject element = SkillConfigManager.GetElement(m_intParams[i]);
			if (m_injectType == 0)
			{
				IElement element2 = ParseChild(element);
				element2.SetExecutor(p_attacker, p_executor, p_source);
				element2.Parse(element, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				element2.SetLayer(Mathf.FloorToInt(num));
				element2.isFromStackElement = isFromStackElement;
				p_executor.entity.Execute(element2);
				continue;
			}
			for (int j = 0; (float)j < num; j++)
			{
				IElement element3 = ParseChild(element);
				element3.SetExecutor(p_attacker, p_executor, p_source);
				element3.Parse(element, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				element3.isFromStackElement = isFromStackElement;
				p_executor.entity.Execute(element3);
			}
		}
		for (int k = 0; k < m_elementParams.Count; k++)
		{
			UObjectId uid = m_elementParams[k];
			if (m_injectType == 0)
			{
				IElement element4 = ParseChild(uid);
				element4.SetExecutor(p_attacker, p_executor, p_source);
				element4.Parse(ConfigUObjectTable.GetConfigObject(uid), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				element4.SetLayer(Mathf.FloorToInt(num));
				element4.isFromStackElement = isFromStackElement;
				p_executor.entity.Execute(element4);
				continue;
			}
			for (int l = 0; (float)l < num; l++)
			{
				IElement element5 = ParseChild(uid);
				element5.SetExecutor(p_attacker, p_executor, p_source);
				element5.Parse(ConfigUObjectTable.GetConfigObject(uid), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				element5.isFromStackElement = isFromStackElement;
				p_executor.entity.Execute(element5);
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTLayerControlElementParams configTLayerControlElementParams = param.ReadAs<ConfigTLayerControlElementParams>();
		ParseBase(configTLayerControlElementParams, source, verifyInfo);
		ConfigTLayerControlElementParams configTLayerControlElementParams2 = configTLayerControlElementParams;
		m_layerControlType = LayerControlType.Inject;
		m_injectType = configTLayerControlElementParams2.injectType;
		m_intParams = configTLayerControlElementParams2.injectElementList;
		m_elementParams = configTLayerControlElementParams2.injectElementDataList;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		LayerControlElement obj = element as LayerControlElement;
		obj.m_layerControlType = m_layerControlType;
		obj.m_injectType = m_injectType;
		obj.m_intParams = m_intParams;
		obj.m_elementParams = m_elementParams;
	}
}
