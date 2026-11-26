using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BuffElement : BaseElement
{
	private struct BuffEffectInfo
	{
		public int BuffEffectId;

		public bool BuffEffectDieWithElement;

		public bool HasBuffEffect;

		public float StartDuration;

		public float EffectDuration;

		public EffectPool.EffectHandleRef EffectHandleRef;
	}

	private EElementCountChangedEvent m_frequencyType;

	private int m_frequency;

	private int m_currentFrequency;

	private ConfigArray<ConfigBuffElementEffect> m_buffEffectDatas;

	private ConfigArray<int> elements;

	private ConfigArray<int> notDelElements;

	private ConfigArray<UObjectId> elementData;

	private ConfigArray<UObjectId> notDelElementData;

	private List<ulong> childElements = new List<ulong>(4);

	private List<BuffEffectInfo> _buffEffectInfos = new List<BuffEffectInfo>(2);

	private int m_currentBuffLayer;

	private ConfigArray<ConfigConditionElement> conditionElements;

	private bool m_pauseWhenExecutorLeave;

	private ConfigTBuffElementParams m_buffConfig;

	public override int numberLayers
	{
		get
		{
			return m_numberLayers;
		}
		set
		{
			m_numberLayers = value;
			if (!free && executor != null)
			{
				BuffService.MultipleSyncElement(3, this);
			}
			if (isRemote)
			{
				OnLayerChange();
			}
		}
	}

	public bool pauseWhenExecutorLeave => m_pauseWhenExecutorLeave;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		if (baseIntParams.Length == 0)
		{
			MJLog.LogError("baseIntParams size is 0!");
			free = true;
			return false;
		}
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
		using (new ProfilerScopeName("BuffElement.Execute"))
		{
			childElements.Clear();
			using (new ProfilerScopeName("Buff.Execute.baseExecute"))
			{
				base.Execute();
			}
			using (new ProfilerScopeName("Buff.Execute.buffEffect"))
			{
				m_currentBuffLayer = numberLayers;
				ExcuteBuffEffect(numberLayers);
			}
			AliveData aliveData = p_executeData;
			using (new ProfilerScopeName("Buff.Execute.injectElements"))
			{
				ExecuteInjectElements();
			}
			using (new ProfilerScopeName("Buff.Execute.conditionElement"))
			{
				ExecuteConditionElement();
			}
			using (new ProfilerScopeName("Buff.Execute.addCountChangedHandle"))
			{
				aliveData.AddElementCountChangedHandle(OnValidatorEvent);
			}
			if (tags.Contains(203))
			{
				aliveData.controlProperty.rageCounter++;
			}
		}
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		AliveData aliveData = p_executeData;
		if (tags.Contains(203))
		{
			aliveData.controlProperty.rageCounter++;
		}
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
		attributeEntry.key = 7;
		attributeEntry.i32Value = m_currentFrequency;
		attributeEntries.Add(attributeEntry);
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 7)
			{
				m_currentFrequency = attributeEntry.i32Value;
			}
		}
	}

	private void ExecuteInjectElements()
	{
		for (int i = 0; i < elementData.Count; i++)
		{
			UObjectId uid = elementData[i];
			using (new ProfilerScopeName("BE.InjectElements.loop"))
			{
				IElement element;
				using (new ProfilerScopeName("BE.InjectElements.parseChild"))
				{
					element = ParseChild(uid);
					element.SetExecutor(p_attacker, p_executor, p_source);
				}
				using (new ProfilerScopeName("BE.InjectElements.getConfig"))
				{
					element.Parse(ConfigUObjectTable.GetConfigObject(uid), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				}
				using (new ProfilerScopeName("BE.InjectElements.postSetup"))
				{
					childElements.Add(element.uniqueId);
					element.snapshot = snapshot;
					element.snapshotKey = snapshotKey;
					element.inheritSnapshot = true;
					element.parentUniqueId = uniqueId;
				}
				p_executor.entity.Execute(element);
			}
		}
		for (int j = 0; j < notDelElementData.Count; j++)
		{
			UObjectId uid2 = notDelElementData[j];
			using (new ProfilerScopeName("BE.InjectElements.loopNoDel"))
			{
				IElement element2;
				using (new ProfilerScopeName("BE.InjectElements.parseChild"))
				{
					element2 = ParseChild(uid2);
					element2.SetExecutor(p_attacker, p_executor, p_attacker);
				}
				using (new ProfilerScopeName("BE.InjectElements.getConfig"))
				{
					element2.Parse(ConfigUObjectTable.GetConfigObject(uid2), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				}
				using (new ProfilerScopeName("BE.InjectElements.postSetup"))
				{
					element2.snapshot = snapshot;
					element2.snapshotKey = snapshotKey;
					element2.inheritSnapshot = true;
				}
				p_executor.entity.Execute(element2);
			}
		}
	}

	private void ExecuteConditionElement()
	{
		foreach (ConfigConditionElement conditionElement in conditionElements)
		{
			if (CheckCondition(conditionElement.ConditionType, conditionElement.ConditionList))
			{
				for (int i = 0; i < conditionElement.Elements.Count; i++)
				{
					UObjectId uid = conditionElement.Elements[i];
					IElement element = ParseChild(uid);
					element.SetExecutor(p_attacker, p_executor, p_source);
					element.Parse(ConfigUObjectTable.GetConfigObject(uid), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
					childElements.Add(element.uniqueId);
					element.snapshot = snapshot;
					element.snapshotKey = snapshotKey;
					element.inheritSnapshot = true;
					element.parentUniqueId = uniqueId;
					p_executor.entity.Execute(element);
				}
				for (int j = 0; j < conditionElement.NoDelElements.Count; j++)
				{
					UObjectId uid2 = conditionElement.NoDelElements[j];
					IElement element2 = ParseChild(uid2);
					element2.SetExecutor(p_attacker, p_executor, p_attacker);
					element2.Parse(ConfigUObjectTable.GetConfigObject(uid2), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
					element2.snapshot = snapshot;
					element2.snapshotKey = snapshotKey;
					element2.inheritSnapshot = true;
					p_executor.entity.Execute(element2);
				}
			}
		}
	}

	private bool CheckCondition(EElementTriggerConditionType type, ConfigArray<Vector3Int> list)
	{
		AliveData self = p_attackerData;
		AliveData target = p_executeData;
		AliveData aliveData = p_sourceData;
		for (int i = 0; i < list.Count; i++)
		{
			Vector3Int vector3Int = list[i];
			bool flag = BattleConfigManager.elementFormulaConfig.GetId(vector3Int.y).Calculate(this, functionParams, self, target, aliveData) > 0f;
			if (type == EElementTriggerConditionType.AND && !flag)
			{
				return false;
			}
			if ((type == EElementTriggerConditionType.OR) & flag)
			{
				return true;
			}
			if (type == EElementTriggerConditionType.ORNOT && !flag)
			{
				return true;
			}
			if ((type == EElementTriggerConditionType.ANDNOT) & flag)
			{
				return false;
			}
		}
		if (type != EElementTriggerConditionType.AND && type != EElementTriggerConditionType.ANDNOT)
		{
			return list.Count == 0;
		}
		return true;
	}

	public void ExcuteBuffEffect(int layer)
	{
		if (Macro.OPEN_BLOCKBUFFEFFECT || m_buffEffectDatas.Count <= 0)
		{
			return;
		}
		m_currentBuffLayer = layer;
		int num = -1;
		for (int num2 = m_buffEffectDatas.Count - 1; num2 >= 0; num2--)
		{
			if ((m_buffEffectDatas[num2].effectBindTarget != EEffectBindTarget.Camera || !isRemote) && layer >= m_buffEffectDatas[num2].layer && (num <= -1 || num == m_buffEffectDatas[num2].layer))
			{
				num = m_buffEffectDatas[num2].layer;
				RemoveBuffEffect(num2);
				IsOwnDeadRemove = m_buffEffectDatas[num2].ownDeadRemove;
				CreateBuffEffect(num2);
			}
		}
	}

	private void CreateBuffEffect(int index)
	{
		ConfigBuffElementEffect configBuffElementEffect = m_buffEffectDatas[index];
		if (!configBuffElementEffect.IsCurrentUnitEffect(p_attackerData))
		{
			return;
		}
		if (configBuffElementEffect.effectExecutionEnvironment == TrackTargetExecutionEnvironment.AIBanned)
		{
			HeroData obj = p_executeData as HeroData;
			if (obj != null && obj.IsAIControl)
			{
				return;
			}
			AliveData aliveData = p_executeData;
			if (aliveData == null || !aliveData.isMainControl)
			{
				return;
			}
		}
		if (((uint)configBuffElementEffect.effectExecutionEnvironment & (uint)(1 << (int)p_executeData.playerNetworkState)) == 0)
		{
			return;
		}
		BuffEffectInfo value = _buffEffectInfos.get_Item(index);
		string text = (configBuffElementEffect.overridePath = configBuffElementEffect.GetPath());
		string text2 = text;
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		value.BuffEffectId = EffectManager.GetEffectId();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = value.BuffEffectId;
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Element, 0, elementId);
		effectTransmitArgs.bindType = (EEffectBindType)configBuffElementEffect.effectBindType;
		effectTransmitArgs.bindTarget = configBuffElementEffect.effectBindTarget;
		effectTransmitArgs.path = text2;
		effectTransmitArgs.resourceId = text2.GetHashCode();
		effectTransmitArgs.bindPoint = configBuffElementEffect.bindPoint;
		effectTransmitArgs.offset = configBuffElementEffect.offset;
		effectTransmitArgs.euler = configBuffElementEffect.euler;
		effectTransmitArgs.duration = -1;
		effectTransmitArgs.delayFrame = p_executeData?.currentFreezeFrameCount ?? 0;
		effectTransmitArgs.freezeRotX = configBuffElementEffect.freezeRotX;
		effectTransmitArgs.freezeRotY = configBuffElementEffect.freezeRotY;
		effectTransmitArgs.freezeRotZ = configBuffElementEffect.freezeRotZ;
		effectTransmitArgs.mediaPackName = configBuffElementEffect.mediaPackName;
		if (!string.IsNullOrEmpty(configBuffElementEffect.audioPackName))
		{
			effectTransmitArgs.overrideAudio = true;
			effectTransmitArgs.audioPackName = configBuffElementEffect.audioPackName;
		}
		effectTransmitArgs.rotateType = configBuffElementEffect.rotateType;
		effectTransmitArgs.isHitEffect = false;
		effectTransmitArgs.scale = configBuffElementEffect.scale;
		effectTransmitArgs.playSpeedRatio = configBuffElementEffect.playSpeedRatio;
		value.BuffEffectDieWithElement = configBuffElementEffect.overrideDuration == -1 || configBuffElementEffect.overrideDuration == 0;
		value.StartDuration = duration;
		value.EffectDuration = (value.BuffEffectDieWithElement ? 0f : ((float)configBuffElementEffect.overrideDuration / 1000f));
		p_executor.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		value.HasBuffEffect = true;
		value.EffectHandleRef = effectTransmitArgs.effectHandleRef;
		_buffEffectInfos.set_Item(index, value);
	}

	private void RemoveBuffEffect(int index)
	{
		BuffEffectInfo value = _buffEffectInfos.get_Item(index);
		if (!value.HasBuffEffect)
		{
			return;
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = value.BuffEffectId;
		p_executor.entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		value.HasBuffEffect = false;
		value.EffectHandleRef = default;
		_buffEffectInfos.set_Item(index, value);
	}

	private void ReleaseBuffEffectOnReset(in BuffEffectInfo buffInfo)
	{
		if (!buffInfo.HasBuffEffect)
		{
			return;
		}
		if (buffInfo.BuffEffectDieWithElement)
		{
			using (EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>())
			{
				effectTransmitArgs.id = buffInfo.BuffEffectId;
				p_executor.entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
				return;
			}
		}
		int freeTime = (int)((buffInfo.EffectDuration - (duration - buffInfo.StartDuration)) * 1000f);
		EffectManager.FreeEffectHandleRef(buffInfo.EffectHandleRef, freeTime);
	}

	public override void Update(float deltaTime, float timeScale)
	{
		base.Update(deltaTime, timeScale);
		if (free)
		{
			return;
		}
		for (int i = 0; i < _buffEffectInfos.Count; i++)
		{
			BuffEffectInfo buffEffectInfo = _buffEffectInfos.get_Item(i);
			if (buffEffectInfo.HasBuffEffect && buffEffectInfo.EffectDuration > 0f && duration - buffEffectInfo.StartDuration >= buffEffectInfo.EffectDuration)
			{
				RemoveBuffEffect(i);
			}
		}
	}

	public void OnValidatorEvent(EElementCountChangedEvent type, int cnt)
	{
		if (!free && type == m_frequencyType)
		{
			m_currentFrequency++;
			if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				BuffService.MultipleSyncElement(3, this);
			}
			if (m_currentFrequency >= m_frequency && m_frequency > 0)
			{
				free = true;
			}
		}
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_buffConfig.time) / 1000.ToFloat();
	}

	[BlackList]
	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_buffConfig = param.ReadAs<ConfigTBuffElementParams>();
		ParseBase(m_buffConfig, source, verifyInfo);
		ConfigTBuffElementParams buffConfig = m_buffConfig;
		isLasting = true;
		m_frequencyType = buffConfig.frequencyType;
		m_frequency = buffConfig.frequency;
		inheritType = buffConfig.inheritType;
		elements = buffConfig.injectElementList;
		elementData = buffConfig.injectElementDataList;
		notDelElements = buffConfig.notDelElementList;
		notDelElementData = buffConfig.notDelElementDataList;
		conditionElements = buffConfig.conditionElements;
		m_pauseWhenExecutorLeave = buffConfig.pauseWhenExecutorLeave;
		m_buffEffectDatas = buffConfig.elementEffectsList;
		for (int i = 0; i < m_buffEffectDatas.Count; i++)
		{
			_buffEffectInfos.Add(default);
		}
	}

	private void OnLayerChange()
	{
		if (!free && numberLayers != m_currentBuffLayer && p_executor != null)
		{
			ExcuteBuffEffect(numberLayers);
		}
	}

	public override void DecreaseLayer(int count)
	{
		int num = numberLayers;
		base.DecreaseLayer(count);
		if (numberLayers <= 0 || numberLayers == num)
		{
			return;
		}
		int num2 = 0;
		for (int num3 = m_buffEffectDatas.Count - 1; num3 >= 0; num3--)
		{
			if (numberLayers >= m_buffEffectDatas[num3].layer)
			{
				num2 = m_buffEffectDatas[num3].layer;
				break;
			}
		}
		if (num2 != m_currentBuffLayer)
		{
			ExcuteBuffEffect(num2);
		}
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		free = false;
		BuffElement buffElement = element as BuffElement;
		if (element.endTime > endTime)
		{
			totalTime = duration + buffElement.totalTime;
		}
		int num = numberLayers;
		HandleSetLayer(numberLayers + buffElement.numberLayers);
		if (numberLayers != num)
		{
			int num2 = 0;
			for (int num3 = m_buffEffectDatas.Count - 1; num3 >= 0; num3--)
			{
				if (numberLayers >= m_buffEffectDatas[num3].layer)
				{
					num2 = m_buffEffectDatas[num3].layer;
					break;
				}
			}
			if (num2 != m_currentBuffLayer)
			{
				ExcuteBuffEffect(num2);
			}
		}
		ExecuteInjectElements();
		ExecuteConditionElement();
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		BuffElement buffElement = element as BuffElement;
		buffElement.totalTime = totalTime;
		buffElement.m_frequencyType = m_frequencyType;
		buffElement.m_frequency = m_frequency;
		buffElement.inheritType = inheritType;
		buffElement.elements = elements;
		buffElement.elementData = elementData;
		buffElement.notDelElements = notDelElements;
		buffElement.notDelElementData = notDelElementData;
		buffElement.conditionElements = conditionElements;
		buffElement.m_pauseWhenExecutorLeave = m_pauseWhenExecutorLeave;
		buffElement.m_buffEffectDatas = m_buffEffectDatas;
		buffElement._buffEffectInfos.Clear();
		for (int i = 0; i < m_buffEffectDatas.Count; i++)
		{
			buffElement._buffEffectInfos.Add(_buffEffectInfos.get_Item(i));
		}
	}

	public override void SetChildElement(IElement element)
	{
		if (!element.free && !childElements.Contains(element.uniqueId))
		{
			childElements.Add(element.uniqueId);
		}
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		if (p_executed)
		{
			foreach (BuffEffectInfo buffEffectInfo in _buffEffectInfos)
			{
				ReleaseBuffEffectOnReset(buffEffectInfo);
			}
			p_executeData.RemoveElementCountChangedHandle(OnValidatorEvent);
			foreach (ulong childElement in childElements)
			{
				AliveElementSystem.FreeElementByUniqueID(childElement, p_executor.entity.data.entityId);
			}
		}
		_buffEffectInfos.Clear();
		m_buffEffectDatas = default;
		m_currentBuffLayer = 0;
		childElements.Clear();
		totalTime = 0f;
		m_currentFrequency = 0;
		m_pauseWhenExecutorLeave = false;
		if (tags.Contains(203))
		{
			p_executeData.controlProperty.rageCounter--;
		}
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		if (p_executed)
		{
			foreach (BuffEffectInfo buffEffectInfo in _buffEffectInfos)
			{
				ReleaseBuffEffectOnReset(buffEffectInfo);
			}
		}
		_buffEffectInfos.Clear();
		m_buffEffectDatas = default;
		childElements.Clear();
		m_currentBuffLayer = 0;
		totalTime = 0f;
		m_currentFrequency = 0;
		m_pauseWhenExecutorLeave = false;
		if (tags.Contains(203))
		{
			p_executeData.controlProperty.rageCounter--;
		}
	}
}
