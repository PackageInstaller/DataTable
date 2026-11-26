using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class SpecialElement : BaseElement
{
	private EElementCountChangedEvent frequencyType;

	private ESpecialElementType m_specialElementType = ESpecialElementType.Endure;

	private List<int> elements = new List<int>(4);

	private int m_time;

	private int m_frequencyCount;

	private int m_intParam1;

	private int m_intParam2;

	private int m_intParam3;

	private int m_intParam4;

	private int m_intParam5;

	private int m_intParam6;

	private int m_intParam7;

	private int m_intParam8;

	private int m_intParam9;

	private bool m_boolParam1;

	private int m_lockHpPercent;

	private int m_lockHpFullPercent = 10000;

	private int m_lockBreakPercent;

	private int m_lockSpPercent;

	private int m_currentFrequency;

	private int m_lockHpId;

	private bool m_triggerVitals;

	private bool m_canBreak;

	private string m_str1 = string.Empty;

	private string m_str2 = string.Empty;

	private string m_str3 = string.Empty;

	private int m_vitalsElementId;

	private EResonanceRecordType m_resonanceRecordType;

	private int m_selectResonance;

	private int m_otherResonance;

	private EResonanceCompareType m_resonanceCompareType;

	private int m_compareNum;

	private List<int> m_triggerElements = new List<int>(4);

	private List<int> _resonanceIdList = new List<int>();

	private ConfigTSpecialElementParams m_specialConfig;

	private static int[] allStackElementList;

	private List<int> randomStackElementList = new List<int>();

	public bool TryGetInterruptPriorityDelta(out int delta)
	{
		if (free || m_specialElementType != ESpecialElementType.ModifyInterruptPriority)
		{
			delta = 0;
			return false;
		}
		delta = m_intParam1;
		return true;
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void RemoteExecute()
	{
		AliveData aliveData = p_executeData;
		switch (m_specialElementType)
		{
		case ESpecialElementType.LockBreak:
			if (!m_canBreak)
			{
				aliveData.controlProperty.SetCannotBreak(b: true);
			}
			aliveData.aliveProperty.lockBreakPercent = m_lockBreakPercent;
			break;
		case ESpecialElementType.Banish:
			SetBanishProperty(b: false);
			break;
		}
		base.RemoteExecute();
	}

	public override void Execute()
	{
		m_currentFrequency = 0;
		m_triggerVitals = false;
		AliveData aliveData = p_executeData;
		aliveData.AddElementCountChangedHandle(OnValidatorEvent);
		switch (m_specialElementType)
		{
		case ESpecialElementType.Endure:
			(p_executor.entity as AliveEntity)?.data.controlProperty.SetCanBeInterrupted(canBeInterrupted: false);
			break;
		case ESpecialElementType.Banish:
			SetBanishProperty(b: false);
			break;
		case ESpecialElementType.Hensin:
		{
			EntityAvatarChangeArgs entityAvatarChangeArgs = ClassManager.Get<EntityAvatarChangeArgs>();
			entityAvatarChangeArgs.entityId = aliveData.entityId;
			entityAvatarChangeArgs.targetConfigId = m_intParam1;
			entityAvatarChangeArgs.resume = false;
			if (p_executor.entity is HeroEntity heroEntity)
			{
				heroEntity.DispatchUIEvent(EUIEventType.EntityAvatarChange, entityAvatarChangeArgs);
			}
			else
			{
				ClassManager.Free(entityAvatarChangeArgs);
			}
			break;
		}
		case ESpecialElementType.LockHp:
			if (m_lockHpId > 0)
			{
				aliveData.aliveProperty.RemoveLockHpData(m_lockHpId);
			}
			m_lockHpId = aliveData.aliveProperty.AddLockHpData(m_lockHpPercent, m_lockHpFullPercent);
			break;
		case ESpecialElementType.LockBreak:
			if (!m_canBreak)
			{
				aliveData.controlProperty.SetCannotBreak(b: true);
			}
			aliveData.aliveProperty.lockBreakPercent = m_lockBreakPercent;
			break;
		case ESpecialElementType.LockSp:
			aliveData.aliveProperty.lockSpPercent = m_lockSpPercent;
			break;
		case ESpecialElementType.Resonance:
			OnResonanceLayerChange();
			break;
		case ESpecialElementType.RandomStackElement:
			RandomStackElement();
			break;
		case ESpecialElementType.ChangeStateParameter:
		{
			EStateParameter intParam = (EStateParameter)m_intParam1;
			if (intParam != EStateParameter.None && intParam == EStateParameter.FastRun)
			{
				aliveData.moveProperty.isFastRun = m_boolParam1;
			}
			break;
		}
		}
		base.Execute();
	}

	protected override void OnSwitchToLocal()
	{
		base.OnSwitchToLocal();
		p_executeData.AddElementCountChangedHandle(OnValidatorEvent);
	}

	protected override void OnSwitchToRemote()
	{
		base.OnSwitchToRemote();
		p_executeData.RemoveElementCountChangedHandle(OnValidatorEvent);
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = 8;
		attributeEntry.i32Value = m_currentFrequency;
		attributeEntries.Add(attributeEntry);
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 8)
			{
				m_currentFrequency = attributeEntry.i32Value;
			}
		}
	}

	public void OnReceiveDamage(DamageRecord record)
	{
		if (free)
		{
			return;
		}
		int dmgSkillId = record.dmgSkillId;
		if (dmgSkillId <= 0)
		{
			return;
		}
		TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(dmgSkillId);
		if (data == null)
		{
			return;
		}
		bool flag = false;
		ESkillTagType intParam = (ESkillTagType)m_intParam4;
		for (int i = 0; i < data.GetSkillTag().Count; i++)
		{
			if (intParam.HasFlag((ESkillTagType)(1 << data.GetSkillTag().get_Item(i))))
			{
				flag = true;
			}
		}
		if (flag)
		{
			free = true;
			SkillUtility.InvokeTriggerElementHandle(record.attacker, record.attacker, p_executor, EElementTriggerEventType.BeforeBreakVitals);
			m_triggerVitals = true;
			CreateVitalsEffect(m_str2, m_intParam5);
			for (int j = 0; j < elements.Count; j++)
			{
				ConfigObject element = SkillConfigManager.GetElement(elements.get_Item(j));
				IElement element2 = ParseChild(element);
				element2.SetExecutor(record.attacker, p_executor, record.attacker);
				element2.Parse(element, new SkillSourceStruct(dmgSkillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				p_executor.entity.Execute(element2);
			}
			_ = m_intParam2;
			_ = 0;
			SkillUtility.InvokeTriggerElementHandle(record.attacker, record.attacker, p_executor, EElementTriggerEventType.AfterBreakVitals);
		}
	}

	private void CreateVitalsEffect(string path, int duration = -1)
	{
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = m_vitalsElementId;
		p_executor.entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		m_vitalsElementId = EffectManager.GetEffectId();
		using EffectTransmitArgs effectTransmitArgs2 = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs2.id = m_vitalsElementId;
		effectTransmitArgs2.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Element, 0, elementId);
		effectTransmitArgs2.bindType = EEffectBindType.Local;
		effectTransmitArgs2.path = path;
		effectTransmitArgs2.resourceId = path.GetHashCode();
		effectTransmitArgs2.bindPoint = m_str3;
		effectTransmitArgs2.offset = MyVector3.zero;
		effectTransmitArgs2.euler = Vector3.zero;
		effectTransmitArgs2.duration = duration;
		effectTransmitArgs2.delayFrame = p_executeData.currentFreezeFrameCount;
		effectTransmitArgs2.freezeRotX = false;
		effectTransmitArgs2.freezeRotY = false;
		effectTransmitArgs2.freezeRotZ = false;
		effectTransmitArgs2.rotateType = EEffectRotateType.BindPoint;
		effectTransmitArgs2.isHitEffect = elementType == EElementType.DamageElement;
		p_executor.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs2);
	}

	public void SetBanishProperty(bool b)
	{
		if (m_intParam1 == 1)
		{
			AliveData aliveData = p_executeData;
			if (aliveData != null)
			{
				aliveData.banishProperty.SetCanBeSelected(b);
				if (!aliveData.banishProperty.canBeSelected)
				{
					foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
					{
						if (allEntity?.entity is AliveEntity aliveEntity && aliveEntity is HeroEntity heroEntity && heroEntity.data.lockTarget != null && heroEntity.data.lockTarget == p_executor)
						{
							heroEntity.data.SetLockTarget(null);
						}
					}
				}
			}
		}
		if (m_intParam2 == 1)
		{
			p_executeData?.banishProperty.SetCanBeCollided("PartyStateElement", (!b) ? MixBool.ETriState.False : MixBool.ETriState.None);
		}
		if (m_intParam3 == 1)
		{
			p_executeData?.banishProperty.SetCanShowHPBar(b);
		}
		if (m_intParam4 == 1)
		{
			p_executeData?.banishProperty.SetCanShowInMiniMap(b);
		}
	}

	private void OnResonanceLayerChange()
	{
		ElementProperty elementProperty = EntityManager.GetPlayer(executor.GetEntity<AliveEntity>().data.playerId).GetEntity<PlayerEntity>().data.elementProperty;
		if (elementProperty != null)
		{
			int num = 0;
			switch (m_resonanceRecordType)
			{
			case EResonanceRecordType.Add:
				num = elementProperty.addResonanceId;
				break;
			case EResonanceRecordType.Remove:
				num = elementProperty.minusResonanceId;
				break;
			}
			if (num != 0)
			{
				CompareResonance(num);
				ResonanceRecordAction(num);
			}
		}
	}

	private void CompareResonance(int targetElement)
	{
		if (m_resonanceCompareType == EResonanceCompareType.None)
		{
			return;
		}
		int num = executor.GetEntity<AliveEntity>().data.elementProperty.GetExistElement(targetElement)?.numberLayers ?? 0;
		bool flag = false;
		switch (m_resonanceCompareType)
		{
		case EResonanceCompareType.Bigger:
			flag = num > m_compareNum;
			break;
		case EResonanceCompareType.Smaller:
			flag = num < m_compareNum;
			break;
		case EResonanceCompareType.Equal:
			flag = num == m_compareNum;
			break;
		}
		if (flag)
		{
			for (int i = 0; i < m_triggerElements.Count; i++)
			{
				ConfigObject element = SkillConfigManager.GetElement(m_triggerElements.get_Item(i));
				IElement element2 = ParseChild(element);
				element2.SetExecutor(p_executor, p_executor, p_executor);
				element2.Parse(element, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				p_executor.entity.Execute(element2);
			}
		}
	}

	private void ResonanceRecordAction(int targetElement)
	{
		int selectResonance = m_selectResonance;
		if (selectResonance <= 0)
		{
			if (selectResonance < 0)
			{
				RemoveResonance(targetElement, Math.Abs(m_selectResonance));
			}
		}
		else
		{
			AddResonance(targetElement, m_selectResonance);
		}
		selectResonance = m_otherResonance;
		if (selectResonance <= 0)
		{
			if (selectResonance >= 0)
			{
				return;
			}
			{
				foreach (int resonanceId in _resonanceIdList)
				{
					if (resonanceId != targetElement)
					{
						RemoveResonance(resonanceId, Math.Abs(m_otherResonance));
					}
				}
				return;
			}
		}
		foreach (int resonanceId2 in _resonanceIdList)
		{
			if (resonanceId2 != targetElement)
			{
				AddResonance(resonanceId2, m_otherResonance);
			}
		}
	}

	private void AddResonance(int targetElement, int count)
	{
		EntityHandle player = EntityManager.GetPlayer(executor.GetEntity<AliveEntity>().data.playerId);
		CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
		commonValueTransmitArgs.SetBool(val: true);
		player.entity.Transmit(ETransmitType.SetPlayerElementRecordState, commonValueTransmitArgs);
		ConfigObject element = SkillConfigManager.GetElement(targetElement);
		for (int i = 0; i < count; i++)
		{
			IElement element2 = ParseChild(element);
			element2.SetExecutor(p_executor, p_executor, p_executor);
			element2.Parse(element, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
			p_executor.entity.Execute(element2);
		}
		commonValueTransmitArgs.SetBool(val: false);
		player.entity.Transmit(ETransmitType.SetPlayerElementRecordState, commonValueTransmitArgs);
		commonValueTransmitArgs.Free();
	}

	private void RemoveResonance(int targetElement, int count)
	{
		if (executor.GetEntity<AliveEntity>()?.data.elementProperty.GetExistElement(targetElement) is StackElement stackElement)
		{
			EntityHandle player = EntityManager.GetPlayer(executor.GetEntity<AliveEntity>().data.playerId);
			CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
			commonValueTransmitArgs.SetBool(val: true);
			player.entity.Transmit(ETransmitType.SetPlayerElementRecordState, commonValueTransmitArgs);
			stackElement.DecreaseLayer(count, checkTeam: true);
			commonValueTransmitArgs.SetBool(val: false);
			player.entity.Transmit(ETransmitType.SetPlayerElementRecordState, commonValueTransmitArgs);
			commonValueTransmitArgs.Free();
		}
	}

	public void OnValidatorEvent(EElementCountChangedEvent type, int cnt)
	{
		if (!free && type == frequencyType)
		{
			m_currentFrequency++;
			if (m_currentFrequency >= m_frequencyCount && m_frequencyCount > 0)
			{
				free = true;
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_specialConfig = param.ReadAs<ConfigTSpecialElementParams>();
		ParseBase(m_specialConfig, source, verifyInfo);
		ConfigTSpecialElementParams specialConfig = m_specialConfig;
		isLasting = true;
		_resonanceIdList = TDGameTable.GetData("RESONANCE_ELEMENT_ID").listVal.ToList();
		m_specialElementType = specialConfig.specialElementType;
		frequencyType = specialConfig.frequencyType;
		m_frequencyCount = specialConfig.frequencyCount;
		m_time = specialConfig.time;
		m_intParam1 = specialConfig.intParam1;
		m_intParam2 = specialConfig.intParam2;
		m_intParam3 = specialConfig.intParam3;
		m_intParam4 = specialConfig.intParam4;
		m_intParam5 = specialConfig.intParam5;
		m_intParam6 = specialConfig.intParam6;
		m_intParam7 = specialConfig.intParam7;
		m_intParam8 = specialConfig.intParam8;
		m_intParam9 = specialConfig.intParam9;
		m_boolParam1 = specialConfig.boolParam1;
		m_lockHpPercent = specialConfig.lockHpPercent;
		m_lockHpFullPercent = specialConfig.lockHpFullPercent;
		m_lockBreakPercent = specialConfig.lockBreakPercent;
		m_canBreak = specialConfig.canBreak;
		m_lockSpPercent = specialConfig.spPercent;
		m_str1 = specialConfig.strParam1;
		m_str2 = specialConfig.strParam2;
		m_str3 = specialConfig.strParam3;
		if (m_time == 114514 || m_time == -1)
		{
			forever = true;
		}
		elements.Clear();
		for (int i = 9; i < specialConfig.baseIntParams.Count; i++)
		{
			if (specialConfig.baseIntParams[i] > 0)
			{
				elements.Add(specialConfig.baseIntParams[i]);
			}
		}
		m_resonanceRecordType = specialConfig.resonanceRecordType;
		m_resonanceCompareType = specialConfig.resonanceCompareType;
		m_selectResonance = specialConfig.selectResonance;
		m_otherResonance = specialConfig.otherResonance;
		m_compareNum = specialConfig.compareNum;
		m_triggerElements.Clear();
		foreach (IConfigTElementParams item in specialConfig.triggerElementDataList.AsInterfaceArray<IConfigTElementParams>())
		{
			if (item.elementConfigId != 0)
			{
				m_triggerElements.Add(item.elementConfigId);
			}
		}
	}

	protected override void OnInitTotalTime()
	{
		totalTime = m_specialConfig.time.ToFloat() / 1000.ToFloat();
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
	}

	private void RandomStackElement()
	{
		if (m_intParam1 == 0)
		{
			return;
		}
		randomStackElementList.Clear();
		if ((p_executor?.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>())?.data?.elementProperty == null)
		{
			return;
		}
		if (allStackElementList == null)
		{
			Array values = Enum.GetValues(typeof(Macro.EStackElementType));
			allStackElementList = new int[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				allStackElementList[i] = (int)values.GetValue(i);
			}
		}
		int intParam = m_intParam1;
		int num = Math.Abs(intParam);
		for (int j = 0; j < num; j++)
		{
			RandomOneReslut(intParam < 0);
		}
	}

	private void RandomOneReslut(bool isDecay)
	{
		bool boolParam = m_boolParam1;
		PlayerEntity playerEntity = p_executor?.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
		if (isDecay)
		{
			for (int i = 0; i < playerEntity.data.elementProperty.existElements.Count; i++)
			{
				BaseElement baseElement = playerEntity.data.elementProperty.existElements.get_Item(i);
				if (baseElement is StackElement)
				{
					randomStackElementList.Add(baseElement.elementId);
				}
			}
		}
		else
		{
			for (int j = 0; j < allStackElementList.Length; j++)
			{
				randomStackElementList.Add(allStackElementList[j]);
			}
		}
		if (!boolParam && !isDecay)
		{
			for (int k = 0; k < randomStackElementList.Count; k++)
			{
				int num = randomStackElementList.get_Item(k);
				BaseElement existElement = playerEntity.data.elementProperty.GetExistElement(num);
				if (existElement != null && existElement.numberLayers >= existElement.combineNumber)
				{
					randomStackElementList.RemoveAt(k);
					k--;
				}
			}
		}
		if (randomStackElementList.Count == 0)
		{
			return;
		}
		int index = UnityEngine.Random.Range(0, randomStackElementList.Count);
		int num2 = randomStackElementList.get_Item(index);
		ConfigObject element = SkillConfigManager.GetElement(407);
		if (element.TryReadAs<ConfigTImmuneElementParams>() == null)
		{
			return;
		}
		if (isDecay)
		{
			randomStackElementList.Clear();
			randomStackElementList.Add(num2);
			playerEntity.data.elementProperty.GetExistElement(num2);
			ImmuneElement immuneElement = (ImmuneElement)ParseChild(element);
			immuneElement.OverrideSet(dispelExist: true, 1, TImmuneElementParams.EElementImmuneType.SpecificElement, TImmuneElementParams.EImmuneLayerType.PrioritySingleLayer, randomStackElementList);
			immuneElement.isLasting = false;
			if (p_attacker.entity is PetEntity petEntity)
			{
				EntityHandle heroEntity = petEntity.data.heroEntity;
				if (heroEntity != null)
				{
					immuneElement.SetExecutor(heroEntity, heroEntity, heroEntity, heroEntity);
				}
			}
			if (p_attacker.entity is MountEntity mountEntity)
			{
				EntityHandle heroEntity2 = mountEntity.data.heroEntity;
				if (heroEntity2 != null)
				{
					immuneElement.SetExecutor(heroEntity2, heroEntity2, heroEntity2, heroEntity2);
				}
			}
			else
			{
				immuneElement.SetExecutor(p_attacker, p_source, p_attacker, p_creator);
			}
			immuneElement.Parse(element, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
			executor.entity.Execute(immuneElement);
		}
		else
		{
			ConfigObject element2 = SkillConfigManager.GetElement(num2);
			IElement element3 = ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(element2.type)) as IElement;
			element3.SetExecutor(attacker, executor, source, p_creator);
			element3.Parse(element2, SkillSourceStruct.s_default, new CustomBattleVerifyInfo
			{
				skillVerifyType = elementVerifyInfo.skillVerifyType,
				source_id = elementVerifyInfo.source_id,
				opTime = (ulong)TimeUtility.NowMillisecond
			});
			executor.entity.Execute(element3);
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		SpecialElement specialElement = element as SpecialElement;
		specialElement.frequencyType = frequencyType;
		specialElement.m_triggerVitals = m_triggerVitals;
		specialElement.m_time = m_time;
		specialElement.m_frequencyCount = m_frequencyCount;
		specialElement.m_specialElementType = m_specialElementType;
		specialElement.m_intParam1 = m_intParam1;
		specialElement.m_intParam2 = m_intParam2;
		specialElement.m_intParam3 = m_intParam3;
		specialElement.m_intParam4 = m_intParam4;
		specialElement.m_intParam5 = m_intParam5;
		specialElement.m_intParam6 = m_intParam6;
		specialElement.m_intParam7 = m_intParam7;
		specialElement.m_intParam8 = m_intParam8;
		specialElement.m_intParam9 = m_intParam9;
		specialElement.m_lockHpPercent = m_lockHpPercent;
		specialElement.m_lockHpFullPercent = m_lockHpFullPercent;
		specialElement.m_lockBreakPercent = m_lockBreakPercent;
		specialElement.m_canBreak = m_canBreak;
		specialElement.m_lockSpPercent = m_lockSpPercent;
		specialElement.m_str1 = m_str1;
		specialElement.m_str2 = m_str2;
		specialElement.m_str3 = m_str3;
		specialElement.elements.Clear();
		for (int i = 0; i < elements.Count; i++)
		{
			specialElement.elements.Add(elements.get_Item(i));
		}
	}

	protected override void OnRemoteReset_Internal()
	{
		if (!p_executed)
		{
			return;
		}
		AliveData aliveData = p_executeData;
		if (aliveData == null)
		{
			return;
		}
		switch (m_specialElementType)
		{
		case ESpecialElementType.LockBreak:
			if (!m_canBreak)
			{
				aliveData.controlProperty.SetCannotBreak(b: false);
			}
			aliveData.aliveProperty.lockBreakPercent = 0;
			break;
		case ESpecialElementType.Banish:
			SetBanishProperty(b: true);
			break;
		}
	}

	protected override void OnReset_Internal()
	{
		if (!p_executed)
		{
			return;
		}
		AliveData aliveData = p_executeData;
		if (aliveData == null)
		{
			return;
		}
		aliveData.RemoveElementCountChangedHandle(OnValidatorEvent);
		switch (m_specialElementType)
		{
		case ESpecialElementType.Endure:
			(p_executor.entity as AliveEntity)?.data.controlProperty.SetCanBeInterrupted(canBeInterrupted: true);
			break;
		case ESpecialElementType.Banish:
			SetBanishProperty(b: true);
			break;
		case ESpecialElementType.Hensin:
		{
			EntityAvatarChangeArgs entityAvatarChangeArgs = ClassManager.Get<EntityAvatarChangeArgs>();
			entityAvatarChangeArgs.entityId = aliveData.entityId;
			entityAvatarChangeArgs.resume = true;
			if (p_executor.entity is HeroEntity heroEntity)
			{
				heroEntity.DispatchUIEvent(EUIEventType.EntityAvatarChange, entityAvatarChangeArgs);
			}
			else
			{
				ClassManager.Free(entityAvatarChangeArgs);
			}
			break;
		}
		case ESpecialElementType.LockHp:
			if (m_lockHpId > 0)
			{
				p_executeData?.aliveProperty.RemoveLockHpData(m_lockHpId);
			}
			m_lockHpId = 0;
			break;
		case ESpecialElementType.LockBreak:
			if (!m_canBreak)
			{
				aliveData.controlProperty.SetCannotBreak(b: false);
			}
			aliveData.aliveProperty.lockBreakPercent = 0;
			break;
		case ESpecialElementType.LockSp:
			aliveData.aliveProperty.lockSpPercent = 0;
			break;
		case ESpecialElementType.ChangeStateParameter:
		{
			EStateParameter intParam = (EStateParameter)m_intParam1;
			if (intParam != EStateParameter.None && intParam == EStateParameter.FastRun)
			{
				aliveData.moveProperty.isFastRun = !m_boolParam1;
			}
			break;
		}
		case ESpecialElementType.Vitals:
		case ESpecialElementType.Resonance:
		case ESpecialElementType.RandomStackElement:
			break;
		}
	}
}
