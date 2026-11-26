using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class ImmuneElement : BaseElement
{
	public int triggerFloatingTextType;

	private List<BaseElement> m_immuneElements = new List<BaseElement>();

	private int m_destoryCount;

	private ConfigArray<int> m_immuneTags;

	private List<int> m_immuneElementIDs = new List<int>();

	private ConfigArray<int> m_damageImmType;

	private ConfigArray<int> m_immuneElementTypes;

	public ConfigTImmuneElementParams realConfig { get; protected set; }

	private TImmuneElementParams.EElementImmuneType elementImmuneType { get; set; }

	private TImmuneElementParams.EImmuneLayerType immuneLayerType { get; set; }

	private TImmuneElementParams.EImmuneCampType immuneCampType { get; set; }

	public bool triggerTips { get; private set; }

	public int destroySelf { get; private set; }

	public ConfigArray<int> immuneTags => m_immuneTags;

	public ConfigArray<int> immuneElementTypes => m_immuneElementTypes;

	public TImmuneElementParams.EElementImmuneType immuneType => elementImmuneType;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	protected override void OnInitTotalTime()
	{
		TElement_formula id = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]);
		if (id == null)
		{
			MJLog.LogError("元素{0} 找不到公式{1}", elementConfigId, baseIntParams[1]);
		}
		float num = id.Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		totalTime = CheckIsForever(num) / 1000.ToFloat();
	}

	public override void Execute()
	{
		AddFilterElement();
		base.Execute();
	}

	public bool Filter(IElement element)
	{
		if (SelectElement(element))
		{
			if (immuneLayerType == TImmuneElementParams.EImmuneLayerType.AllLayer)
			{
				TriggerFloatingText(element);
				element.DecreaseLayer(114514);
				m_destoryCount--;
				if (m_destoryCount == 0)
				{
					free = true;
				}
			}
			else if (immuneLayerType == TImmuneElementParams.EImmuneLayerType.SingleLayer)
			{
				int num = ((m_destoryCount > 0) ? Mathf.Min(m_destoryCount, element.numberLayers) : element.numberLayers);
				TriggerFloatingText(element);
				element.DecreaseLayer(num);
				m_destoryCount -= num;
				if (m_destoryCount == 0)
				{
					free = true;
				}
			}
			return true;
		}
		return false;
	}

	public bool CanFilter(IElement element)
	{
		return SelectElement(element);
	}

	public bool FilterOnce(IElement element)
	{
		if (!SelectElement(element))
		{
			return false;
		}
		TriggerFloatingText(element);
		if (m_destoryCount > 0)
		{
			m_destoryCount--;
			if (m_destoryCount == 0)
			{
				free = true;
			}
		}
		return true;
	}

	public void DispelExistElements(List<IElement> elements)
	{
		List<IElement> list;
		using (new ProfilerScopeName("IE.DispelExistElements.collect"))
		{
			list = AzurCollectionPool<List<IElement>, IElement>.Get();
			if (elementImmuneType == TImmuneElementParams.EElementImmuneType.SpecificElement)
			{
				foreach (int immuneElementID in m_immuneElementIDs)
				{
					IElement element = elements.Find((IElement i) => i.elementId == immuneElementID);
					if (element != null)
					{
						list.Add(element);
					}
				}
			}
			else
			{
				list.AddRange(elements);
			}
		}
		using (new ProfilerScopeName("IE.DispelExistElements.dispel"))
		{
			if (immuneLayerType == TImmuneElementParams.EImmuneLayerType.AllLayer)
			{
				foreach (IElement item in list)
				{
					if (SelectElement(item))
					{
						TriggerFloatingText(item);
						item.DecreaseLayer(114514);
					}
				}
				m_destoryCount--;
				if (m_destoryCount == 0)
				{
					free = true;
				}
			}
			else if (immuneLayerType == TImmuneElementParams.EImmuneLayerType.SingleLayer)
			{
				int num = 0;
				foreach (IElement item2 in list)
				{
					if (SelectElement(item2) && item2.numberLayers > num)
					{
						num = item2.numberLayers;
					}
				}
				int num2 = ((m_destoryCount > 0) ? Mathf.Min(m_destoryCount, num) : num);
				foreach (IElement item3 in list)
				{
					if (SelectElement(item3))
					{
						TriggerFloatingText(item3);
						item3.DecreaseLayer(num2);
					}
				}
				m_destoryCount -= num2;
				if (m_destoryCount == 0)
				{
					free = true;
				}
			}
			else if (immuneLayerType == TImmuneElementParams.EImmuneLayerType.PrioritySingleLayer)
			{
				foreach (IElement item4 in list)
				{
					if (SelectElement(item4))
					{
						int num3 = ((m_destoryCount > 0) ? Mathf.Min(m_destoryCount, item4.numberLayers) : item4.numberLayers);
						TriggerFloatingText(item4);
						item4.DecreaseLayer(num3);
						m_destoryCount -= num3;
						if (m_destoryCount == 0)
						{
							free = true;
							break;
						}
					}
				}
			}
		}
		using (new ProfilerScopeName("IE.DispelExistElements.release"))
		{
			AzurCollectionPool<List<IElement>, IElement>.Release(list);
		}
	}

	private bool SelectElement(IElement element)
	{
		if (element == this)
		{
			return false;
		}
		if (element.tags.Contains(10000) || element.tags.Contains(501))
		{
			return false;
		}
		if (immuneCampType != TImmuneElementParams.EImmuneCampType.None)
		{
			if (element.attacker.entity == null || element.executor.entity == null)
			{
				return false;
			}
			ECampType campType = element.attacker.entity.data.campType;
			ECampType campType2 = element.executor.entity.data.campType;
			TImmuneElementParams.EImmuneCampType eImmuneCampType = immuneCampType;
			if (eImmuneCampType != TImmuneElementParams.EImmuneCampType.Ally)
			{
				if (eImmuneCampType == TImmuneElementParams.EImmuneCampType.Enemy && campType == campType2)
				{
					goto IL_0097;
				}
			}
			else if (campType != campType2)
			{
				goto IL_0097;
			}
		}
		if (elementImmuneType == TImmuneElementParams.EElementImmuneType.SpecificElement)
		{
			if (m_immuneElementIDs.Contains(element.elementId))
			{
				return true;
			}
		}
		else if (elementImmuneType == TImmuneElementParams.EElementImmuneType.ElementType)
		{
			if (element.config != null && m_immuneElementTypes.Contains((int)element.elementType))
			{
				return true;
			}
		}
		else if (elementImmuneType == TImmuneElementParams.EElementImmuneType.Tag)
		{
			if (m_immuneTags.Contains(-1))
			{
				return true;
			}
			List<int> list = element.tags;
			int num = 22;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) == 0)
				{
					continue;
				}
				for (int j = 0; j < m_immuneTags.Count; j++)
				{
					int num2 = m_immuneTags[j];
					if (num2 != list.get_Item(i))
					{
						continue;
					}
					if (num2 == num)
					{
						if (!(element is BaseElement baseElement))
						{
							return false;
						}
						if (!(baseElement is DamageElementBase))
						{
							MJLog.LogError("非伤害元素不可添加伤害Tag 元素Id{0}", baseElement.elementId, ELogModule.BattleLogic);
							return false;
						}
						DamageElementBase obj = baseElement as DamageElementBase;
						int damageType = obj.damageType;
						int damageElementalType = obj.damageElementalType;
						if (m_damageImmType.Count == 0)
						{
							return true;
						}
						for (int k = 0; k < m_damageImmType.Count; k += 2)
						{
							if ((m_damageImmType[k] == damageType || m_damageImmType[k] == 9) && (m_damageImmType[k + 1] == damageElementalType || m_damageImmType[k + 1] == 10))
							{
								return true;
							}
						}
						continue;
					}
					return true;
				}
			}
		}
		return false;
		IL_0097:
		return false;
	}

	private void TriggerFloatingText(IElement element)
	{
		foreach (int tag in tags)
		{
			if (tag == 44)
			{
				using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
				elementTriggerParams.entity = p_executor;
				elementTriggerParams.element = element;
				SmartTriggerManager.Trigger(ETriggerType.OnStackElemenetOverLimit, elementTriggerParams);
			}
		}
		_ = triggerFloatingTextType;
	}

	private void AddFilterElement()
	{
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.status = FilterElementTransmitArgs.EFilterStatus.Add;
		filterElementTransmitArgs.element = this;
		filterElementTransmitArgs.uniqueId = uniqueId;
		p_executor.entity.Transmit(ETransmitType.FilterElement, filterElementTransmitArgs);
	}

	private void RemoveFilterElement()
	{
		for (int i = 0; i < tags.Count; i++)
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.status = FilterElementTransmitArgs.EFilterStatus.Remove;
			filterElementTransmitArgs.uniqueId = uniqueId;
			p_executor.entity.Transmit(ETransmitType.FilterElement, filterElementTransmitArgs);
		}
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		if (element.endTime > endTime)
		{
			RemoveFilterElement();
			AddFilterElement();
			totalTime = duration + element.totalTime;
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTImmuneElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTImmuneElementParams configTImmuneElementParams = realConfig;
		isLasting = true;
		triggerFloatingTextType = 0;
		elementImmuneType = configTImmuneElementParams.elementImmuneType;
		immuneLayerType = configTImmuneElementParams.immuneLayerType;
		immuneCampType = configTImmuneElementParams.immuneCampType;
		destroySelf = configTImmuneElementParams.destroySelf;
		m_destoryCount = destroySelf;
		triggerTips = configTImmuneElementParams.triggerTips;
		m_immuneElementIDs.Clear();
		foreach (IConfigTElementParams item in configTImmuneElementParams.elementDataList.AsInterfaceArray<IConfigTElementParams>())
		{
			m_immuneElementIDs.Add(item.elementConfigId);
		}
		m_damageImmType = configTImmuneElementParams.immuneCustomInt;
		m_immuneTags = configTImmuneElementParams.tags;
		m_immuneElementTypes = configTImmuneElementParams.immuneElementTypes;
	}

	public void OverrideSet(bool dispelExist, int destroyCount, TImmuneElementParams.EElementImmuneType elementImmuneType, TImmuneElementParams.EImmuneLayerType immuneLayerType, List<int> immuneCustomInt)
	{
		m_destoryCount = destroyCount;
		this.elementImmuneType = elementImmuneType;
		this.immuneLayerType = immuneLayerType;
		m_immuneElementIDs.Clear();
		m_immuneElementIDs.AddRange(immuneCustomInt);
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ImmuneElement immuneElement = element as ImmuneElement;
		totalTime = 0f;
		immuneElement.m_immuneElementIDs.Clear();
		for (int i = 0; i < m_immuneElementIDs.Count; i++)
		{
			immuneElement.m_immuneElementIDs.Add(m_immuneElementIDs.get_Item(i));
		}
		immuneElement.m_damageImmType = m_damageImmType;
		immuneElement.m_immuneTags = m_immuneTags;
		immuneElement.m_immuneElementTypes = m_immuneElementTypes;
		immuneElement.destroySelf = destroySelf;
		immuneElement.m_destoryCount = m_destoryCount;
		immuneElement.elementImmuneType = elementImmuneType;
		immuneElement.immuneLayerType = immuneLayerType;
		immuneElement.immuneCampType = immuneCampType;
		immuneElement.realConfig = realConfig;
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		if (p_executed)
		{
			using (FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>())
			{
				filterElementTransmitArgs.status = FilterElementTransmitArgs.EFilterStatus.Remove;
				filterElementTransmitArgs.uniqueId = uniqueId;
				p_executor.entity.Transmit(ETransmitType.FilterElement, filterElementTransmitArgs);
			}
		}
	}

	protected override void OnReset_Internal()
	{
		if (p_executed)
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.status = FilterElementTransmitArgs.EFilterStatus.Remove;
			filterElementTransmitArgs.uniqueId = uniqueId;
			p_executor.entity.Transmit(ETransmitType.FilterElement, filterElementTransmitArgs);
		}
		triggerFloatingTextType = 0;
		totalTime = 0f;
		triggerTips = false;
		m_immuneElementIDs.Clear();
		realConfig = default;
	}
}
