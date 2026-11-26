using System;
using System.Collections.Generic;
using System.Text;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ShieldElement : BaseElement
{
	private bool m_isAdd;

	private int m_calculateType;

	private int m_id;

	public int interruptLevel;

	public bool isTeamShield;

	private int combineMaxShieldFuncId;

	private AliveEntity m_currentEntity;

	private ConfigTShieldElementParams realConfig;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		if (isTeamShield && p_executor.GetEntity<PlayerEntity>() == null)
		{
			return false;
		}
		return true;
	}

	private int GetCombineMaxValue()
	{
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		return Mathf.FloorToInt(FormulaUtility.Calculate(target: m_currentEntity.data, formulaData: elementFormulaConfig.GetId(combineMaxShieldFuncId), element: this, functionParams: functionParams, self: p_attackerData, source: p_sourceData));
	}

	private int GetAddShieldHp()
	{
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		AliveData data = m_currentEntity.data;
		AliveData aliveData = p_attackerData;
		float num = elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, data, p_sourceData);
		int calculateType = m_calculateType;
		bool flag = aliveData.aliveState == EEntityAliveState.Dead || aliveData.aliveState == EEntityAliveState.Dying;
		if (calculateType == 0)
		{
			float num2 = float.MinValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			if (snapshot)
			{
				num2 = Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(data.entityId, snapshotKey, 124, isRatio: true);
				num3 = Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(data.entityId, snapshotKey, 123, isRatio: true);
				num4 = Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(aliveData.entityId, (ulong)aliveData.entityId, 122, isRatio: true);
			}
			else if (flag)
			{
				num2 = data.aliveProperty.GetBattlePropertyCurrentValue(124, isRatio: true);
				num3 = data.aliveProperty.GetBattlePropertyCurrentValue(123, isRatio: true);
				num4 = Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(aliveData.entityId, (ulong)aliveData.entityId, 122, isRatio: true);
			}
			else
			{
				num2 = data.aliveProperty.GetBattlePropertyCurrentValue(124, isRatio: true);
				num3 = data.aliveProperty.GetBattlePropertyCurrentValue(123, isRatio: true);
				num4 = aliveData.aliveProperty.GetBattlePropertyCurrentValue(122, isRatio: true);
			}
			float num5 = 1f + num2 + num3;
			float num6 = 1f + num4;
			num *= num5;
			num *= num6;
		}
		return Math.Max(Mathf.FloorToInt(num), 1);
	}

	public void SetShield()
	{
		_ = BattleConfigManager.elementFormulaConfig;
		AliveData data = m_currentEntity.data;
		m_effectExecutorHandler = m_currentEntity.BindHandle;
		m_isAdd = true;
		int addShieldHp = GetAddShieldHp();
		ConfigTShieldElementParams shieldParam = realConfig;
		if (!isRemote)
		{
			m_id = data.GetShieldId();
		}
		ShieldData shieldData = ShieldData.Create(m_id, addShieldHp, totalTime, shieldParam);
		shieldData.removeShieldHandler = RemoveShieldHandler;
		if (DPSRecordManager.outputConsole)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<color=#F88AD8>添加护盾</color>");
			stringBuilder.AppendLine($"<color=#F88AD8>[护盾值] = {shieldData.shieldHp},</color>");
			stringBuilder.AppendLine($"<color=#F88AD8>[元素ID] = {shieldData.elementId},</color>");
			stringBuilder.Append("<color=#F88AD8>");
			stringBuilder.Append($" [施加护盾方] = [{p_attackerData.entityId}-{p_attackerData.configId}-{p_attackerData.configName}],");
			stringBuilder.Append($" [来源] = [{source.entity.data.entityId}-{data.configId}-{source.entity.data.configName}],");
			stringBuilder.AppendLine($"[接受护盾方] = [{data.entityId}-{data.configId}-{data.configName}]");
			stringBuilder.Append("</color>");
		}
		SkillUtility.InvokeTriggerElementHandle(p_source, m_effectExecutorHandler, null, EElementTriggerEventType.OnGotShield, config);
		data.aliveProperty.AddShield(shieldData);
		foreach (BaseElement existElement in m_currentEntity.data.elementProperty.existElements)
		{
			if (existElement.elementId == elementId)
			{
				existElement.RefreshTotalTime(totalTime);
				existElement.RefreshDuration(duration);
			}
		}
		if (!isRemote)
		{
			ServiceProxy.Instance.Get<DamageService>().AddShieldData(m_currentEntity, shieldData);
		}
		if (shieldParam.showShield)
		{
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = shieldData.shieldMaxHp;
			e.entityId = data.entityId;
			ExternalManager.DispatchEvent(EExternalEventType.AddShield, e);
			ClassManager.Free(e);
			if (data.campType == ECampType.Monster && (data as MonsterData).config.enemyType == 1)
			{
				MediaPackUtility.CustomMediaPackPlay(m_currentEntity.BindHandle, EMediaPackBattleEvent.AddBossShield);
			}
		}
	}

	public void SwitchShield()
	{
		PlayerEntity entity = p_executor.GetEntity<PlayerEntity>();
		if (!isTeamShield || entity == null || isRemote)
		{
			return;
		}
		ConfigTShieldElementParams shieldParam = realConfig;
		ShieldData shieldData = ((m_calculateType == 0) ? m_currentEntity.data.aliveProperty.GetDamageShield(m_id) : m_currentEntity.data.aliveProperty.GetHitShield(m_id));
		ServiceProxy.Instance.Get<DamageService>().RemoveShieldData(m_currentEntity, m_id);
		int shieldHp = shieldData.shieldHp;
		if (m_calculateType == 0)
		{
			m_currentEntity.data.aliveProperty.RemoveDamageShield(m_id);
		}
		else
		{
			m_currentEntity.data.aliveProperty.RemoveHitShield(m_id);
		}
		m_currentEntity = entity.data.controllingEntity.GetEntity<AliveEntity>();
		m_id = m_currentEntity.data.GetShieldId();
		SkillUtility.InvokeTriggerElementHandle(p_source, m_currentEntity.BindHandle, null, EElementTriggerEventType.OnGotShield, config);
		ShieldData shieldData2 = ShieldData.Create(m_id, shieldHp, totalTime, shieldParam);
		shieldData2.removeShieldHandler = RemoveShieldHandler;
		m_currentEntity.data.aliveProperty.AddShield(shieldData2);
		ServiceProxy.Instance.Get<DamageService>().AddShieldData(m_currentEntity, shieldData2);
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			BuffService.MultipleSyncElement(3, this);
		}
		ClearEffect();
		m_effectExecutorHandler = m_currentEntity.BindHandle;
		InitEffect();
		if (shieldParam.showShield)
		{
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = shieldData.shieldMaxHp;
			e.entityId = m_currentEntity.data.entityId;
			ExternalManager.DispatchEvent(EExternalEventType.AddShield, e);
			ClassManager.Free(e);
			if (m_currentEntity.data.campType == ECampType.Monster && (m_currentEntity.data as MonsterData).config.enemyType == 1)
			{
				MediaPackUtility.CustomMediaPackPlay(m_currentEntity.BindHandle, EMediaPackBattleEvent.AddBossShield);
			}
		}
	}

	public override void Execute()
	{
		m_effectExecutorHandler = m_currentEntity.BindHandle;
		base.Execute();
		SetShield();
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		SetShield();
	}

	public override void OnSycServerElementData(SCElementDataSync scElementDataSync)
	{
		base.OnSycServerElementData(scElementDataSync);
	}

	private void RemoveShieldHandler(int entityId)
	{
		if (!isTeamShield || entityId == m_currentEntity.data.entityId)
		{
			free = true;
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTShieldElementParams>();
		isTeamShield = realConfig.teamShield;
		ParseBase(realConfig, source, verifyInfo);
		ConfigTShieldElementParams configTShieldElementParams = realConfig;
		isLasting = true;
		m_calculateType = (int)configTShieldElementParams.calculateType;
		interruptLevel = configTShieldElementParams.interruptionLevel;
		combineMaxShieldFuncId = configTShieldElementParams.combineMaxShieldFuncId;
	}

	protected override void OnInitTotalTime()
	{
		if (isTeamShield)
		{
			if (p_executor.GetEntity<PlayerEntity>() == null)
			{
				MJLog.LogError("[护盾元素]团队护盾元素{0}需要注入给Player，请联系策划修改配置", elementId);
				m_currentEntity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<AliveEntity>();
			}
			else
			{
				m_currentEntity = p_executor.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<AliveEntity>();
			}
		}
		else
		{
			m_currentEntity = p_executor.GetEntity<AliveEntity>();
		}
		AliveData data = m_currentEntity.data;
		float time = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, data, p_sourceData);
		totalTime = CheckIsForeverFloat(time) / 1000f;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		if (combineType == ECombineType.Overlying)
		{
			ShieldData shieldData = ((m_calculateType == 0) ? m_currentEntity.data.aliveProperty.GetDamageShield(m_id) : m_currentEntity.data.aliveProperty.GetHitShield(m_id));
			if (shieldData != null)
			{
				RefreshTotalTime(totalTime);
				RefreshDuration(0f);
				shieldData.endTime = endTime;
				int combineMaxValue = GetCombineMaxValue();
				shieldData.shieldHp += GetAddShieldHp();
				shieldData.shieldHp = Math.Min(shieldData.shieldHp, combineMaxValue);
				shieldData.shieldMaxHp += GetAddShieldHp();
				shieldData.shieldMaxHp = Math.Min(shieldData.shieldMaxHp, combineMaxValue);
				m_currentEntity.data.aliveProperty.RefreshSheild(shieldData);
			}
			AliveData data = m_currentEntity.data;
			ConfigTShieldElementParams configTShieldElementParams = realConfig;
			if (configTShieldElementParams.showShield)
			{
				CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
				e.intArg = shieldData.shieldMaxHp;
				e.entityId = data.entityId;
				ExternalManager.DispatchEvent(EExternalEventType.AddShield, e);
				ClassManager.Free(e);
			}
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ShieldElement shieldElement = element as ShieldElement;
		shieldElement.totalTime = totalTime;
		shieldElement.m_isAdd = m_isAdd;
		shieldElement.m_calculateType = m_calculateType;
		if (combineType == ECombineType.Overlying)
		{
			shieldElement.combineMaxShieldFuncId = combineMaxShieldFuncId;
		}
		shieldElement.realConfig = realConfig;
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = 0;
		attributeEntry.i32Value = m_id;
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 0)
			{
				m_id = attributeEntry.i32Value;
			}
		}
	}

	protected override void OnReset_Internal()
	{
		if (p_executed && m_currentEntity != null && m_currentEntity.IsValid())
		{
			if (m_calculateType == 0)
			{
				if (m_currentEntity.data.aliveProperty.GetDamageShield(m_id).isShowShieldUI)
				{
					CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
					e.entityId = m_currentEntity.data.entityId;
					ExternalManager.DispatchEvent(EExternalEventType.RemoveShield, e);
					ClassManager.Free(e);
					if (m_currentEntity.data.campType == ECampType.Monster && (m_currentEntity.data as MonsterData).config.enemyType == 1)
					{
						MediaPackUtility.CustomMediaPackPlay(m_currentEntity.BindHandle, EMediaPackBattleEvent.BreakBossShield);
					}
				}
				m_currentEntity.data.aliveProperty.RemoveDamageShield(m_id);
			}
			else
			{
				if (m_currentEntity.data.aliveProperty.GetHitShield(m_id).isShowShieldUI)
				{
					CommonIntEventArgs e2 = ClassManager.Get<CommonIntEventArgs>();
					e2.entityId = m_currentEntity.data.entityId;
					ExternalManager.DispatchEvent(EExternalEventType.RemoveShield, e2);
					ClassManager.Free(e2);
					if (m_currentEntity.data.campType == ECampType.Monster && (m_currentEntity.data as MonsterData).config.enemyType == 1)
					{
						MediaPackUtility.CustomMediaPackPlay(m_currentEntity.BindHandle, EMediaPackBattleEvent.BreakBossShield);
					}
				}
				m_currentEntity.data.aliveProperty.RemoveHitShield(m_id);
			}
			if (m_currentEntity.data.aliveProperty.shieldHitValueList.Count == 0 && m_currentEntity.data.aliveProperty.shieldOutputValueList.Count == 0)
			{
				SkillUtility.InvokeTriggerElementHandle(p_source, m_currentEntity.BindHandle, null, EElementTriggerEventType.OnLostShield, config);
			}
		}
		totalTime = 0f;
		m_currentEntity = null;
		realConfig = default;
	}

	protected override void OnRemoteReset_Internal()
	{
		if (p_executed)
		{
			if (m_calculateType == 0)
			{
				if (m_currentEntity.data.aliveProperty.GetDamageShield(m_id).isShowShieldUI)
				{
					CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
					e.entityId = m_currentEntity.data.entityId;
					ExternalManager.DispatchEvent(EExternalEventType.RemoveShield, e);
					ClassManager.Free(e);
					if (m_currentEntity.data.campType == ECampType.Monster && (m_currentEntity.data as MonsterData).config.enemyType == 1)
					{
						MediaPackUtility.CustomMediaPackPlay(m_currentEntity.BindHandle, EMediaPackBattleEvent.BreakBossShield);
					}
				}
				m_currentEntity.data.aliveProperty.RemoveDamageShield(m_id);
			}
			else
			{
				if (m_currentEntity.data.aliveProperty.GetHitShield(m_id).isShowShieldUI)
				{
					CommonIntEventArgs e2 = ClassManager.Get<CommonIntEventArgs>();
					e2.entityId = m_currentEntity.data.entityId;
					ExternalManager.DispatchEvent(EExternalEventType.RemoveShield, e2);
					ClassManager.Free(e2);
					if (m_currentEntity.data.campType == ECampType.Monster && (m_currentEntity.data as MonsterData).config.enemyType == 1)
					{
						MediaPackUtility.CustomMediaPackPlay(m_currentEntity.BindHandle, EMediaPackBattleEvent.BreakBossShield);
					}
				}
				m_currentEntity.data.aliveProperty.RemoveHitShield(m_id);
			}
			if (m_currentEntity.data.aliveProperty.shieldHitValueList.Count == 0 && m_currentEntity.data.aliveProperty.shieldOutputValueList.Count == 0)
			{
				SkillUtility.InvokeTriggerElementHandle(p_source, m_currentEntity.BindHandle, null, EElementTriggerEventType.OnLostShield, config);
			}
		}
		totalTime = 0f;
		m_currentEntity = null;
	}
}
