using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(100)]
public class ChangePropertyElement : BaseElement
{
	public delegate void OnExecuteElementDelegate(ChangePropertyInfo changePropertyInfo, ref float value, ref float lastValue, int count);

	public delegate void OnElementUpdateDelegate(ChangePropertyInfo changePropertyInfo, ref float lastOutPut, ref float changeValue, int count);

	public delegate void OnElementResetDelegate(ChangePropertyInfo changePropertyInfo, ref float changeValue);

	private static readonly Dictionary<ESpecialPropertyType, List<EBattlePropertyType>> s_specialPropertyDict = new Dictionary<ESpecialPropertyType, List<EBattlePropertyType>>
	{
		{
			ESpecialPropertyType.ALL_PROPERTY_SHOOTDMGUP,
			new List<EBattlePropertyType>
			{
				EBattlePropertyType.NORMAL_SHOOTDMGUP,
				EBattlePropertyType.FIRE_SHOOTDMGUP,
				EBattlePropertyType.WIND_SHOOTDMGUP,
				EBattlePropertyType.EARTH_SHOOTDMGUP,
				EBattlePropertyType.WOOD_SHOOTDMGUP,
				EBattlePropertyType.ICE_SHOOTDMGUP,
				EBattlePropertyType.WATER_SHOOTDMGUP,
				EBattlePropertyType.ELEC_SHOOTDMGUP,
				EBattlePropertyType.LIGHT_SHOOTDMGUP,
				EBattlePropertyType.DARK_SHOOTDMGUP
			}
		},
		{
			ESpecialPropertyType.ALL_PROPERTY_DEFENSE,
			new List<EBattlePropertyType>
			{
				EBattlePropertyType.NORMAL_DEFENSE,
				EBattlePropertyType.FIRE_DEFENSE,
				EBattlePropertyType.WIND_DEFENSE,
				EBattlePropertyType.EARTH_DEFENSE,
				EBattlePropertyType.WOOD_DEFENSE,
				EBattlePropertyType.ICE_DEFENSE,
				EBattlePropertyType.WATER_DEFENSE,
				EBattlePropertyType.ELEC_DEFENSE,
				EBattlePropertyType.LIGHT_DEFENSE,
				EBattlePropertyType.DARK_DEFENSE
			}
		}
	};

	private bool m_activeInBigWorld;

	private List<ChangePropertyConditionArrayObject> m_changePropertyConditionArrayObjects = new List<ChangePropertyConditionArrayObject>();

	private List<ChangePropertyConditionArrayObjectRuntimeData> m_runtimeDataList = new List<ChangePropertyConditionArrayObjectRuntimeData>();

	private ConfigTChangePropertyElementParams changePropertyElementParams;

	private readonly Action<EntityHandle> _startCalculateDamageCallback;

	private readonly Action<EntityHandle> _endCalculateDamageCallback;

	public ChangePropertyElement()
	{
		_startCalculateDamageCallback = StartCalculateDamage;
		_endCalculateDamageCallback = EndCalculateDamage;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		for (int num = m_changePropertyConditionArrayObjects.Count - 1; num >= 0; num--)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(num);
			if (changePropertyConditionArrayObject.isFree)
			{
				ClassManager.Free(changePropertyConditionArrayObject);
				m_changePropertyConditionArrayObjects.RemoveAt(num);
			}
		}
		bool flag = false;
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject2 = m_changePropertyConditionArrayObjects.get_Item(i);
			if (changePropertyConditionArrayObject2.changePropertyConfig.checkType == ChangePropertyConditionData.ECheckType.Away)
			{
				changePropertyConditionArrayObject2.Execute();
				if (IsRuntimeDataDifferent(changePropertyConditionArrayObject2))
				{
					flag = true;
				}
			}
		}
		if (flag && AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			BuffService.MultipleSyncElement(3, this);
		}
	}

	public override bool BeforeExecute()
	{
		if (WorldAdapter.GetPlayerIsUnbelievable() && p_attacker.entity?.data.campType != p_executor.entity.data.campType)
		{
			return false;
		}
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		float localTime = TimeManager.localTime;
		if (ElementUtility.RecorderDecayElementTimePercent(executor, types, elementConfigId, localTime, out var decayPercent))
		{
			totalTime *= decayPercent;
			if (totalTime == 0f)
			{
				free = true;
				executor.GetData<AliveData>()?.damageRecordProperty.Immune(p_attackerData);
				return false;
			}
		}
		return true;
	}

	private void OnExecuteElement(ChangePropertyInfo info, ref float changeValue, ref float m_lastOutPut, int changeCount)
	{
		if (!m_activeInBigWorld && !tags.Contains(501) && !BattleManager.IsInBattle(attacker))
		{
			free = true;
			return;
		}
		changeValue = 0f;
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		if (info.functionParams != null && info.functionParams.Count > 0)
		{
			functionParams = info.functionParams;
		}
		float num = (m_lastOutPut = elementFormulaConfig.GetId(info.functionId).Calculate(this, info.functionParams, p_attackerData, p_executeData, p_sourceData));
		if (info.changeType == TChangePropertyElementParams.EChangeType.BattleProperty)
		{
			AliveData data = (p_executor.entity as AliveEntity).data;
			int attributeID = (int)info.attributeID;
			float battlePropertyCurrentValue = data.aliveProperty.GetBattlePropertyCurrentValue(attributeID);
			FormulaUtility.ChangeProperty(num, info, p_executor, ref changeValue, changeCount);
			OutputPropertyAppendix(info, num, battlePropertyCurrentValue, data, changeCount);
			if (attributeID != 5)
			{
				return;
			}
			float battlePropertyCurrentValue2 = data.aliveProperty.GetBattlePropertyCurrentValue(attributeID);
			float num2 = battlePropertyCurrentValue2 - battlePropertyCurrentValue;
			if (Macro.IsBattleSimulator || KiboDuelAPI.IsInKiBoDuel())
			{
				if (battlePropertyCurrentValue2 > battlePropertyCurrentValue)
				{
					data.aliveProperty.SetHp(data.aliveProperty.hp + num2);
				}
				else if (battlePropertyCurrentValue2 < battlePropertyCurrentValue && battlePropertyCurrentValue2 < data.aliveProperty.hp)
				{
					data.aliveProperty.SetHp(battlePropertyCurrentValue2);
				}
			}
		}
		else
		{
			if (info.changeType == TChangePropertyElementParams.EChangeType.SpacialProperty || info.changeType != TChangePropertyElementParams.EChangeType.PlayerProperty)
			{
				return;
			}
			PlayerEntity entity = EntityManager.GetPlayer(p_executor.entity.data.playerId).GetEntity<PlayerEntity>();
			changeValue = num;
			if (entity != null)
			{
				if (info.playerProperty == TChangePropertyElementParams.EPlayerProperty.MaxSwitchEnergy)
				{
					entity.data.AddExtraSwitchEnergyPoint(Mathf.FloorToInt(num));
				}
				else if (info.playerProperty == TChangePropertyElementParams.EPlayerProperty.SwitchEnergyRecoverTime)
				{
					entity.data.AddExtraSwitchEnergyRecoverTimePrecent(num);
				}
				OutputPropertyAppendix(info, num, null, (p_executor.entity as AliveEntity).data, 1);
			}
		}
	}

	public override void Execute()
	{
		if (!m_activeInBigWorld && !tags.Contains(501) && !BattleManager.IsInBattle(p_attacker) && !BattleManager.IsInKiBoBattle())
		{
			free = true;
			return;
		}
		base.Execute();
		if (m_changePropertyConditionArrayObjects.Count == 0)
		{
			int index = 0;
			BuildDefaultConditiuon(changePropertyElementParams, ref index);
			BuildConditionArray(changePropertyElementParams.changePeopertyConditionArrayDatas, ref index);
			for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
			{
				ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
				changePropertyConditionArrayObject.sourceEntity = p_source;
				changePropertyConditionArrayObject.executeEntity = p_executor;
				changePropertyConditionArrayObject.AddElementCountChangedHandle();
			}
		}
		p_executor.GetEntity<AliveEntity>().handler.startCalculateDamageHandler.Add(_startCalculateDamageCallback);
		p_executor.GetEntity<AliveEntity>().handler.endCalculateDamageHandler.Add(_endCalculateDamageCallback);
		bool flag = false;
		for (int j = 0; j < m_changePropertyConditionArrayObjects.Count; j++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject2 = m_changePropertyConditionArrayObjects.get_Item(j);
			if (changePropertyConditionArrayObject2.changePropertyConfig.checkType != ChangePropertyConditionData.ECheckType.OnCalculateDamage)
			{
				changePropertyConditionArrayObject2.Execute();
				if (IsRuntimeDataDifferent(changePropertyConditionArrayObject2))
				{
					flag = true;
				}
			}
		}
		if (flag && AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			BuffService.MultipleSyncElement(3, this);
		}
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		if (m_changePropertyConditionArrayObjects.Count == 0)
		{
			int index = 0;
			BuildDefaultConditiuon(changePropertyElementParams, ref index);
			BuildConditionArray(changePropertyElementParams.changePeopertyConditionArrayDatas, ref index);
		}
	}

	public override void DecreaseLayer(int count)
	{
		int num = numberLayers;
		base.DecreaseLayer(count);
		if (numberLayers >= num)
		{
			return;
		}
		bool flag = false;
		int reduceLayer = num - numberLayers;
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			m_changePropertyConditionArrayObjects.get_Item(i).DecreaseLayer(reduceLayer);
			if (IsRuntimeDataDifferent(m_changePropertyConditionArrayObjects.get_Item(i)))
			{
				flag = true;
			}
		}
		if (flag && AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			BuffService.MultipleSyncElement(3, this);
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ParseBase(changePropertyElementParams = param.ReadAs<ConfigTChangePropertyElementParams>(), source, verifyInfo);
		isLasting = true;
		m_activeInBigWorld = changePropertyElementParams.activeInBigWorld;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(changePropertyElementParams.time) / 1000.ToFloat();
	}

	private void BuildDefaultConditiuon(ConfigTChangePropertyElementParams changePropertyElementParam, ref int index, List<ChangePropertyConditionArrayObject> addArrayObjs = null)
	{
		if (changePropertyElementParam.changeType == TChangePropertyElementParams.EChangeType.SpacialProperty)
		{
			List<EBattlePropertyType> list = s_specialPropertyDict.get_Item(changePropertyElementParam.specialPropertyType);
			for (int i = 0; i < list.Count; i++)
			{
				ChangePropertyInfo changePropertyInfo = ClassManager.Get<ChangePropertyInfo>();
				changePropertyInfo.attributeID = list.get_Item(i);
				changePropertyInfo.frequencyType = changePropertyElementParam.frequencyType;
				changePropertyInfo.calculateType = changePropertyElementParam.calculateType;
				changePropertyInfo.frequency = changePropertyElementParam.frequency;
				changePropertyInfo.changeType = TChangePropertyElementParams.EChangeType.BattleProperty;
				changePropertyInfo.playerProperty = changePropertyElementParam.playerProperty;
				changePropertyInfo.functionId = changePropertyElementParam.baseIntParams[1];
				changePropertyInfo.functionParams = functionParams;
				changePropertyInfo.checkType = changePropertyElementParam.checkType;
				ChangePropertyConditionArrayObject changePropertyConditionArrayObject = ClassManager.Get<ChangePropertyConditionArrayObject>();
				changePropertyConditionArrayObject.changePropertyConfig = changePropertyInfo;
				changePropertyConditionArrayObject.OnChangeProperty = (OnExecuteElementDelegate)System.Delegate.Combine(changePropertyConditionArrayObject.OnChangeProperty, new OnExecuteElementDelegate(OnExecuteElement));
				changePropertyConditionArrayObject.OnElementReset = (OnElementResetDelegate)System.Delegate.Combine(changePropertyConditionArrayObject.OnElementReset, new OnElementResetDelegate(OnElementReset));
				changePropertyConditionArrayObject.layer = numberLayers;
				changePropertyConditionArrayObject.SetIndex(index);
				index++;
				if (changePropertyElementParam.defaultConditions != null && changePropertyElementParam.defaultConditions.Count > 0)
				{
					for (int j = 0; j < changePropertyElementParam.defaultConditions.Count; j++)
					{
						ConfigChangePropertyConditionData confitionData = changePropertyElementParam.defaultConditions[j];
						ChangePropertyConditionObject changePropertyConditionObject = ClassManager.Get<ChangePropertyConditionObject>();
						changePropertyConditionObject.confitionData = confitionData;
						changePropertyConditionArrayObject.changePropertyConditionObjects.Add(changePropertyConditionObject);
					}
				}
				m_changePropertyConditionArrayObjects.Add(changePropertyConditionArrayObject);
				addArrayObjs?.Add(changePropertyConditionArrayObject);
			}
			return;
		}
		ChangePropertyInfo changePropertyInfo2 = ClassManager.Get<ChangePropertyInfo>();
		changePropertyInfo2.attributeID = changePropertyElementParam.attributeID;
		changePropertyInfo2.frequencyType = changePropertyElementParam.frequencyType;
		changePropertyInfo2.calculateType = changePropertyElementParam.calculateType;
		changePropertyInfo2.frequency = changePropertyElementParam.frequency;
		changePropertyInfo2.changeType = changePropertyElementParam.changeType;
		changePropertyInfo2.playerProperty = changePropertyElementParam.playerProperty;
		changePropertyInfo2.functionId = changePropertyElementParam.baseIntParams[1];
		changePropertyInfo2.functionParams = functionParams;
		changePropertyInfo2.checkType = changePropertyElementParam.checkType;
		changePropertyInfo2.propertyTags = changePropertyElementParam.defaultPropertyTags.AsList();
		ChangePropertyConditionArrayObject changePropertyConditionArrayObject2 = ClassManager.Get<ChangePropertyConditionArrayObject>();
		changePropertyConditionArrayObject2.changePropertyConfig = changePropertyInfo2;
		changePropertyConditionArrayObject2.OnChangeProperty = (OnExecuteElementDelegate)System.Delegate.Combine(changePropertyConditionArrayObject2.OnChangeProperty, new OnExecuteElementDelegate(OnExecuteElement));
		changePropertyConditionArrayObject2.OnElementReset = (OnElementResetDelegate)System.Delegate.Combine(changePropertyConditionArrayObject2.OnElementReset, new OnElementResetDelegate(OnElementReset));
		changePropertyConditionArrayObject2.layer = numberLayers;
		if (changePropertyElementParam.defaultConditions != null && changePropertyElementParam.defaultConditions.Count > 0)
		{
			for (int k = 0; k < changePropertyElementParam.defaultConditions.Count; k++)
			{
				ConfigChangePropertyConditionData confitionData2 = changePropertyElementParam.defaultConditions[k];
				ChangePropertyConditionObject changePropertyConditionObject2 = ClassManager.Get<ChangePropertyConditionObject>();
				changePropertyConditionObject2.confitionData = confitionData2;
				changePropertyConditionArrayObject2.changePropertyConditionObjects.Add(changePropertyConditionObject2);
			}
		}
		changePropertyConditionArrayObject2.SetIndex(index);
		index++;
		m_changePropertyConditionArrayObjects.Add(changePropertyConditionArrayObject2);
		addArrayObjs?.Add(changePropertyConditionArrayObject2);
	}

	private void BuildConditionArray(ConfigArray<ConfigChangePeopertyConditionArrayData> datas, ref int index, List<ChangePropertyConditionArrayObject> addArrayObjs = null)
	{
		if (!(datas != null) || datas.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < datas.Count; i++)
		{
			ConfigChangePeopertyConditionArrayData arrconfig = datas[i];
			if (arrconfig.changeProperty.functionId != 0)
			{
				if (arrconfig.changeProperty.changeType == TChangePropertyElementParams.EChangeType.SpacialProperty)
				{
					AddFullPropertyArrayObjs(arrconfig, addArrayObjs, ref index);
				}
				else
				{
					AddBattlePropertyArrayObjs(arrconfig, addArrayObjs, ref index);
				}
			}
		}
	}

	private void AddFullPropertyArrayObjs(ConfigChangePeopertyConditionArrayData arrconfig, List<ChangePropertyConditionArrayObject> addArrayObjs, ref int index)
	{
		List<EBattlePropertyType> list = s_specialPropertyDict.get_Item(arrconfig.changeProperty.specialPropertyType);
		for (int i = 0; i < list.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = ClassManager.Get<ChangePropertyConditionArrayObject>();
			ChangePropertyInfo changePropertyInfo = ClassManager.Get<ChangePropertyInfo>();
			changePropertyInfo.attributeID = list.get_Item(i);
			changePropertyInfo.frequencyType = arrconfig.changeProperty.frequencyType;
			changePropertyInfo.calculateType = arrconfig.changeProperty.calculateType;
			changePropertyInfo.frequency = arrconfig.changeProperty.frequency;
			changePropertyInfo.changeType = TChangePropertyElementParams.EChangeType.BattleProperty;
			changePropertyInfo.playerProperty = arrconfig.changeProperty.playerProperty;
			changePropertyInfo.functionId = arrconfig.changeProperty.functionId;
			changePropertyInfo.functionParams = arrconfig.changeProperty.functionParams.AsList();
			changePropertyInfo.checkType = arrconfig.changeProperty.checkType;
			changePropertyInfo.propertyTags = arrconfig.changeProperty.propertyTags.AsList();
			changePropertyConditionArrayObject.changePropertyConfig = changePropertyInfo;
			changePropertyConditionArrayObject.OnChangeProperty = (OnExecuteElementDelegate)System.Delegate.Combine(changePropertyConditionArrayObject.OnChangeProperty, new OnExecuteElementDelegate(OnExecuteElement));
			changePropertyConditionArrayObject.OnElementReset = (OnElementResetDelegate)System.Delegate.Combine(changePropertyConditionArrayObject.OnElementReset, new OnElementResetDelegate(OnElementReset));
			changePropertyConditionArrayObject.layer = numberLayers;
			for (int j = 0; j < arrconfig.conditions.Count; j++)
			{
				ConfigChangePropertyConditionData confitionData = arrconfig.conditions[j];
				ChangePropertyConditionObject changePropertyConditionObject = ClassManager.Get<ChangePropertyConditionObject>();
				changePropertyConditionObject.confitionData = confitionData;
				changePropertyConditionArrayObject.changePropertyConditionObjects.Add(changePropertyConditionObject);
			}
			m_changePropertyConditionArrayObjects.Add(changePropertyConditionArrayObject);
			changePropertyConditionArrayObject.SetIndex(index);
			index++;
			addArrayObjs?.Add(changePropertyConditionArrayObject);
		}
	}

	private void AddBattlePropertyArrayObjs(ConfigChangePeopertyConditionArrayData arrconfig, List<ChangePropertyConditionArrayObject> addArrayObjs, ref int index)
	{
		ChangePropertyConditionArrayObject changePropertyConditionArrayObject = ClassManager.Get<ChangePropertyConditionArrayObject>();
		ChangePropertyInfo changePropertyInfo = ClassManager.Get<ChangePropertyInfo>();
		changePropertyInfo.attributeID = arrconfig.changeProperty.attributeID;
		changePropertyInfo.frequencyType = arrconfig.changeProperty.frequencyType;
		changePropertyInfo.calculateType = arrconfig.changeProperty.calculateType;
		changePropertyInfo.frequency = arrconfig.changeProperty.frequency;
		changePropertyInfo.changeType = arrconfig.changeProperty.changeType;
		changePropertyInfo.playerProperty = arrconfig.changeProperty.playerProperty;
		changePropertyInfo.functionId = arrconfig.changeProperty.functionId;
		changePropertyInfo.functionParams = arrconfig.changeProperty.functionParams.AsList();
		changePropertyInfo.checkType = arrconfig.changeProperty.checkType;
		changePropertyInfo.propertyTags = arrconfig.changeProperty.propertyTags.AsList();
		changePropertyConditionArrayObject.changePropertyConfig = changePropertyInfo;
		changePropertyConditionArrayObject.OnChangeProperty = (OnExecuteElementDelegate)System.Delegate.Combine(changePropertyConditionArrayObject.OnChangeProperty, new OnExecuteElementDelegate(OnExecuteElement));
		changePropertyConditionArrayObject.OnElementReset = (OnElementResetDelegate)System.Delegate.Combine(changePropertyConditionArrayObject.OnElementReset, new OnElementResetDelegate(OnElementReset));
		changePropertyConditionArrayObject.layer = numberLayers;
		for (int i = 0; i < arrconfig.conditions.Count; i++)
		{
			ConfigChangePropertyConditionData confitionData = arrconfig.conditions[i];
			ChangePropertyConditionObject changePropertyConditionObject = ClassManager.Get<ChangePropertyConditionObject>();
			changePropertyConditionObject.confitionData = confitionData;
			changePropertyConditionArrayObject.changePropertyConditionObjects.Add(changePropertyConditionObject);
		}
		m_changePropertyConditionArrayObjects.Add(changePropertyConditionArrayObject);
		changePropertyConditionArrayObject.SetIndex(index);
		index++;
		addArrayObjs?.Add(changePropertyConditionArrayObject);
	}

	private void OnElementReset(ChangePropertyInfo changePropertyInfo, ref float changeValue)
	{
		if (changePropertyInfo.changeType == TChangePropertyElementParams.EChangeType.BattleProperty)
		{
			AliveData data = (p_executor.entity as AliveEntity).data;
			int attributeID = (int)changePropertyInfo.attributeID;
			float battlePropertyCurrentValue = data.aliveProperty.GetBattlePropertyCurrentValue(attributeID);
			FormulaUtility.ResetProperty(changePropertyInfo, p_executor, ref changeValue);
			OutputPropertyAppendix(changePropertyInfo, changeValue, battlePropertyCurrentValue, data, 0);
			if (changePropertyInfo.attributeID != EBattlePropertyType.MAXHP)
			{
				return;
			}
			float battlePropertyCurrentValue2 = data.aliveProperty.GetBattlePropertyCurrentValue((int)changePropertyInfo.attributeID);
			float num = battlePropertyCurrentValue2 - battlePropertyCurrentValue;
			if (Macro.IsBattleSimulator || KiboDuelAPI.IsInKiBoDuel())
			{
				if (battlePropertyCurrentValue2 > battlePropertyCurrentValue && changeValue > 0f)
				{
					data.aliveProperty.SetHp(data.aliveProperty.hp + num);
				}
				else if (battlePropertyCurrentValue2 < battlePropertyCurrentValue && battlePropertyCurrentValue2 < data.aliveProperty.hp)
				{
					data.aliveProperty.SetHp(battlePropertyCurrentValue2);
				}
			}
			return;
		}
		PlayerEntity entity = EntityManager.GetPlayer(p_executor.entity.data.playerId).GetEntity<PlayerEntity>();
		if (entity != null)
		{
			if (changePropertyInfo.playerProperty == TChangePropertyElementParams.EPlayerProperty.MaxSwitchEnergy)
			{
				entity.data.AddExtraSwitchEnergyPoint(Mathf.FloorToInt(0f - changeValue));
			}
			else if (changePropertyInfo.playerProperty == TChangePropertyElementParams.EPlayerProperty.SwitchEnergyRecoverTime)
			{
				entity.data.AddExtraSwitchEnergyRecoverTimePrecent(0f - changeValue);
			}
			OutputPropertyAppendix(changePropertyInfo, 0f - changeValue, null, (p_executor.entity as AliveEntity).data, 0);
		}
	}

	private void OutputPropertyAppendix(ChangePropertyInfo info, float value, float? oldValue, AliveData executorData, int changeCount)
	{
		try
		{
			if (!ShouldOutputPropertyLog(executorData))
			{
				return;
			}
			IExternalServices externalServices = CombatNumericalCalculationUtility.ExternalServices;
			if (externalServices == null || !externalServices.IsBattleSimulator())
			{
				IDPSRecordContext iDPSRecordContext = CombatNumericalCalculationUtility.ExternalServices.CreateDPSRecordContext();
				iDPSRecordContext.skillId = skillId;
				iDPSRecordContext.elementId = elementConfigId;
				iDPSRecordContext.elementUniqueId = uniqueId;
				iDPSRecordContext.appendixCategory = "属性修改";
				string text;
				if (info.changeType != TChangePropertyElementParams.EChangeType.PlayerProperty)
				{
					int attributeID = (int)info.attributeID;
					text = attributeID.ToString();
				}
				else
				{
					text = $"玩家{(int)info.playerProperty}";
				}
				string arg = text;
				string calculateTypeDesc = GetCalculateTypeDesc(info.calculateType);
				float? num = (oldValue.HasValue ? new float?(executorData.aliveProperty.GetBattlePropertyCurrentValue((int)info.attributeID)) : ((float?)null));
				iDPSRecordContext.appendixDetails = $"[属性ID] = {arg}, [计算类型] = {calculateTypeDesc}, [修改值] = {value}, " + "[面板变化] = " + (oldValue.HasValue ? $"{oldValue} -> {num}" : "非面板属性") + ", " + $"[触发条件] = {info.checkType}, 层数 = {numberLayers}, 次数 = {changeCount}, " + $"远端 = {isRemote}";
				iDPSRecordContext.OutputAppendixContext(p_attackerData?.entityId ?? 0, executorData.entityId);
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool ShouldOutputPropertyLog(AliveData target)
	{
		if (!Singleton<DPSRecordManager>.isInstanced || (!DPSRecordManager.GetIsRecording() && !DPSRecordManager.outputConsole))
		{
			return false;
		}
		return (0xD044806 & (1L << (int)target.entityType)) > 0;
	}

	private static string GetCalculateTypeDesc(EPropertyCalculateType type)
	{
		return type switch
		{
			EPropertyCalculateType.Force => "强制赋值", 
			EPropertyCalculateType.Extra => "额外值增加", 
			EPropertyCalculateType.Percentage => "百分比提升", 
			_ => type.ToString(), 
		};
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		free = false;
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		if (numberLayers >= combineNumber || element.combineType != ECombineType.Overlying)
		{
			return;
		}
		int num = numberLayers;
		numberLayers += element.numberLayers;
		numberLayers = MyMath.Min(numberLayers, combineNumber);
		int num2 = numberLayers - num;
		if (num2 <= 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			m_changePropertyConditionArrayObjects.get_Item(i).CombineLayer(num2);
			m_changePropertyConditionArrayObjects.get_Item(i).Parse();
			if (IsRuntimeDataDifferent(m_changePropertyConditionArrayObjects.get_Item(i)))
			{
				flag = true;
			}
		}
		if (flag && AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			BuffService.MultipleSyncElement(3, this);
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ChangePropertyElement obj = element as ChangePropertyElement;
		obj.totalTime = totalTime;
		obj.changePropertyElementParams = changePropertyElementParams;
		obj.m_activeInBigWorld = m_activeInBigWorld;
		int index = 0;
		obj.BuildDefaultConditiuon(changePropertyElementParams, ref index);
		obj.BuildConditionArray(changePropertyElementParams.changePeopertyConditionArrayDatas, ref index);
	}

	public override void SetExecutor(BaseElement sourceElement, EntityHandle sourceExecutor)
	{
		base.SetExecutor(sourceElement, sourceExecutor);
		if (m_changePropertyConditionArrayObjects.Count > 0)
		{
			for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
			{
				ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
				changePropertyConditionArrayObject.sourceEntity = p_source;
				changePropertyConditionArrayObject.executeEntity = p_executor;
				changePropertyConditionArrayObject.AddElementCountChangedHandle();
			}
		}
	}

	protected override void OnReset_Internal()
	{
		totalTime = 0f;
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ClassManager.Free(m_changePropertyConditionArrayObjects.get_Item(i));
		}
		m_changePropertyConditionArrayObjects.Clear();
		p_executor.GetEntity<AliveEntity>().handler.startCalculateDamageHandler.Remove(_startCalculateDamageCallback);
		p_executor.GetEntity<AliveEntity>().handler.endCalculateDamageHandler.Remove(_endCalculateDamageCallback);
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		totalTime = 0f;
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			m_changePropertyConditionArrayObjects.get_Item(i).OnElementReset = null;
			ClassManager.Free(m_changePropertyConditionArrayObjects.get_Item(i));
		}
		m_changePropertyConditionArrayObjects.Clear();
	}

	public bool IsRuntimeDataDifferent(ChangePropertyConditionArrayObject arrayObject)
	{
		int num = m_changePropertyConditionArrayObjects.IndexOf(arrayObject);
		ChangePropertyConditionArrayObjectRuntimeData changePropertyConditionArrayObjectRuntimeData = arrayObject.Parse();
		if (m_runtimeDataList.Count <= num)
		{
			m_runtimeDataList.Add(changePropertyConditionArrayObjectRuntimeData);
			return true;
		}
		if (!m_runtimeDataList.get_Item(num).Equals(changePropertyConditionArrayObjectRuntimeData))
		{
			m_runtimeDataList.set_Item(num, changePropertyConditionArrayObjectRuntimeData);
			return true;
		}
		return false;
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		foreach (ChangePropertyConditionArrayObjectRuntimeData runtimeData in m_runtimeDataList)
		{
			AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
			attributeEntry.key = 6;
			uint[] array = attributeEntry.RentUi32Values(2);
			array[0] = (uint)runtimeData.currentFrequency;
			array[1] = (uint)runtimeData.changeCount;
			long[] array2 = attributeEntry.RentSi64Values(3);
			array2[0] = Converter.ToInt(runtimeData.outPut);
			array2[1] = Converter.ToInt(runtimeData.lastOutPut);
			array2[2] = Converter.ToInt(runtimeData.changeValue);
			bool[] array3 = attributeEntry.RentBoolValues(2);
			array3[0] = runtimeData.executed;
			array3[1] = runtimeData.isFree;
			attributeEntries.Add(attributeEntry);
		}
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		m_runtimeDataList.Clear();
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 6)
			{
				ChangePropertyConditionArrayObjectRuntimeData item = new ChangePropertyConditionArrayObjectRuntimeData
				{
					currentFrequency = (int)attributeEntry.ui32Values[0],
					changeCount = (int)attributeEntry.ui32Values[1],
					outPut = Converter.ToFloat((int)attributeEntry.si64Values[0]),
					lastOutPut = Converter.ToFloat((int)attributeEntry.si64Values[1]),
					changeValue = Converter.ToFloat((int)attributeEntry.si64Values[2]),
					executed = attributeEntry.boolValues[0],
					isFree = attributeEntry.boolValues[1]
				};
				m_runtimeDataList.Add(item);
			}
		}
		if (m_runtimeDataList.Count == m_changePropertyConditionArrayObjects.Count)
		{
			for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
			{
				m_changePropertyConditionArrayObjects.get_Item(i).Load(m_runtimeDataList.get_Item(i));
			}
		}
	}

	public override void OnSycServerElementData(SCElementDataSync scElementDataSync)
	{
		base.OnSycServerElementData(scElementDataSync);
		if (scElementDataSync.elemData.changePropertyData == null)
		{
			return;
		}
		List<ChangePropertyElementConditionArrayObject> arrObjs = scElementDataSync.elemData.changePropertyData.arrObjs;
		if (arrObjs != null)
		{
			for (int i = 0; i < arrObjs.Count; i++)
			{
				ChangePropertyElementConditionArrayObject changePropertyElementConditionArrayObject = arrObjs.get_Item(i);
				uint index = changePropertyElementConditionArrayObject.index;
				GetByIndex(index).OnSyncServerData(new ChangePropertyConditionArrayObject.ServerRuntimeInfo
				{
					changeCount = (float)changePropertyElementConditionArrayObject.changeCount / 10000f,
					layer = changePropertyElementConditionArrayObject.layer,
					lastOutPut = (float)changePropertyElementConditionArrayObject.lastOutPut / 10000f,
					changeValue = (float)changePropertyElementConditionArrayObject.changeValue / 10000f
				});
			}
		}
		uint[] delObjIndexs = scElementDataSync.elemData.changePropertyData.delObjIndexs;
		if (delObjIndexs == null)
		{
			return;
		}
		for (int j = 0; j < delObjIndexs.Length; j++)
		{
			if (GetByIndex(delObjIndexs[j]) != null)
			{
				RemoveByIndex(delObjIndexs[j]);
			}
		}
	}

	private void RemoveByIndex(uint index)
	{
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
			if (changePropertyConditionArrayObject.index == index)
			{
				m_changePropertyConditionArrayObjects.RemoveAt(i);
				ClassManager.Free(changePropertyConditionArrayObject);
			}
		}
	}

	private ChangePropertyConditionArrayObject GetByIndex(uint index)
	{
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
			if (changePropertyConditionArrayObject.index == index)
			{
				return changePropertyConditionArrayObject;
			}
		}
		return null;
	}

	protected override void OnSwitchToLocal()
	{
		base.OnSwitchToLocal();
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
			changePropertyConditionArrayObject.sourceEntity = p_source;
			changePropertyConditionArrayObject.executeEntity = p_executor;
			changePropertyConditionArrayObject.AddElementCountChangedHandle();
		}
	}

	protected override void OnSwitchToRemote()
	{
		base.OnSwitchToRemote();
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
			changePropertyConditionArrayObject.sourceEntity = p_source;
			changePropertyConditionArrayObject.executeEntity = p_executor;
			changePropertyConditionArrayObject.RemoveElementCountChangedHandle();
		}
	}

	private void StartCalculateDamage(EntityHandle target)
	{
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
			if (changePropertyConditionArrayObject.changePropertyConfig.checkType == ChangePropertyConditionData.ECheckType.OnCalculateDamage)
			{
				changePropertyConditionArrayObject.executeEntity = target;
				changePropertyConditionArrayObject.Execute();
			}
		}
	}

	private void EndCalculateDamage(EntityHandle target)
	{
		for (int i = 0; i < m_changePropertyConditionArrayObjects.Count; i++)
		{
			ChangePropertyConditionArrayObject changePropertyConditionArrayObject = m_changePropertyConditionArrayObjects.get_Item(i);
			if (changePropertyConditionArrayObject.changePropertyConfig.checkType == ChangePropertyConditionData.ECheckType.OnCalculateDamage)
			{
				changePropertyConditionArrayObject.ResetValue();
			}
		}
	}
}
