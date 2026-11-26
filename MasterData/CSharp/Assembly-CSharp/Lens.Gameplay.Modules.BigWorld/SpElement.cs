using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class SpElement : BaseElement
{
	private ConfigTSpElementParams realConfig;

	private TSpElementParams.RecoverType m_recoverType;

	private TSpElementParams.ERecoverTagType m_recoverTageType;

	private TSpElementParams.ESPShareType m_shareType;

	private int m_slot;

	private bool stopSharing;

	private TSpElementParams.ECDRecoveryType m_cdRecoveryType;

	private TSpElementParams.ESwitchEnergyPointType m_switchEnergyPointType;

	private TSpElementParams.ESPShareType m_petShareType;

	private TSpElementParams.ESPShareType m_mainPetShareType;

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
		if (m_recoverType == TSpElementParams.RecoverType.Sp)
		{
			AliveData aliveData = p_executeData;
			float delta = num;
			if (realConfig.enhanceable)
			{
				delta = num * (1f + aliveData.aliveProperty.GetBattlePropertyCurrentValue(105, isRatio: true));
			}
			using RecoverSPArgs recoverSPArgs = ClassManager.Get<RecoverSPArgs>();
			recoverSPArgs.id = sourceParam;
			recoverSPArgs.skillId = skillId;
			recoverSPArgs.baseDelta = num;
			recoverSPArgs.delta = delta;
			recoverSPArgs.tagType = TSpElementParams.ERecoverTagType.AttackRecoverySp;
			float sharePercent;
			if (m_shareType == TSpElementParams.ESPShareType.ShareAll)
			{
				sharePercent = 1f;
			}
			else
			{
				sharePercent = ((m_shareType == TSpElementParams.ESPShareType.ShareHalf) ? BattleConfigManager.Data.shareEnergyPercent : 0f);
			}
			recoverSPArgs.sharePercent = sharePercent;
			float petSharePercent;
			if (m_petShareType == TSpElementParams.ESPShareType.ShareAll)
			{
				petSharePercent = 1f;
			}
			else
			{
				petSharePercent = ((m_shareType == TSpElementParams.ESPShareType.ShareHalf) ? BattleConfigManager.Data.petShareEnergyPercent : 0f);
			}
			recoverSPArgs.petSharePercent = petSharePercent;
			recoverSPArgs.petDelta = num;
			recoverSPArgs.petUseAtkUp = false;
			float mainPetSharePercent;
			if (m_mainPetShareType == TSpElementParams.ESPShareType.ShareAll)
			{
				mainPetSharePercent = 1f;
			}
			else
			{
				mainPetSharePercent = ((m_shareType == TSpElementParams.ESPShareType.ShareHalf) ? BattleConfigManager.Data.petShareEnergyPercent : 0f);
			}
			recoverSPArgs.mainPetSharePercent = mainPetSharePercent;
			p_executor.entity.Transmit(ETransmitType.RecoverSP, recoverSPArgs);
			return;
		}
		if (m_recoverType == TSpElementParams.RecoverType.WarPath)
		{
			return;
		}
		if (m_recoverType == TSpElementParams.RecoverType.SwitchEnergyPoint)
		{
			if (!(p_executor?.entity?.data is AliveData { entityType: EEntityType.Hero }))
			{
				return;
			}
			PlayerEntity playerEntity = EntityManager.GetPlayer(p_executeData.playerId)?.GetEntity<PlayerEntity>();
			if (playerEntity != null)
			{
				switch (m_switchEnergyPointType)
				{
				case TSpElementParams.ESwitchEnergyPointType.Add:
				{
					int maxSwitchEnergyPoint = playerEntity.data.maxSwitchEnergyPoint;
					int switchEnergyPoint2 = playerEntity.data.switchEnergyPoint;
					switchEnergyPoint2 = Mathf.FloorToInt((float)switchEnergyPoint2 + num);
					switchEnergyPoint2 = ((switchEnergyPoint2 > maxSwitchEnergyPoint) ? maxSwitchEnergyPoint : switchEnergyPoint2);
					switchEnergyPoint2 = ((switchEnergyPoint2 >= 0) ? switchEnergyPoint2 : 0);
					playerEntity.data.SetSwitchEnergyPoint(switchEnergyPoint2);
					break;
				}
				case TSpElementParams.ESwitchEnergyPointType.Set:
				{
					int switchEnergyPoint = Mathf.FloorToInt(Mathf.Min(num, playerEntity.data.maxSwitchEnergyPoint));
					playerEntity.data.SetSwitchEnergyPoint(switchEnergyPoint);
					break;
				}
				case TSpElementParams.ESwitchEnergyPointType.SetMax:
					break;
				}
			}
		}
		else
		{
			if (m_recoverType != TSpElementParams.RecoverType.CoolDown)
			{
				return;
			}
			AliveData aliveData3 = p_executeData;
			SetCoolDown(aliveData3, m_slot, num);
			if (aliveData3.entityType != EEntityType.Hero || stopSharing)
			{
				return;
			}
			PlayerEntity entity = EntityManager.GetPlayer(aliveData3.playerId).GetEntity<PlayerEntity>();
			if (entity == null)
			{
				return;
			}
			List<EntityHandle> childEntities = entity.data.childEntities;
			for (int i = 0; i < childEntities.Count; i++)
			{
				AliveEntity aliveEntity = childEntities.get_Item(i)?.GetEntity<AliveEntity>();
				if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.data.entityId != aliveData3.entityId)
				{
					SetCoolDown(aliveEntity.data, m_slot, num);
				}
			}
		}
	}

	private void SetCoolDown(AliveData data, int slot, float outputValue)
	{
		if (slot < 0)
		{
			List<SkillProperty.Skill> skills = data.skillProperty.skills;
			for (int i = 0; i < skills.Count; i++)
			{
				SkillProperty.Skill skill = skills.get_Item(i);
				if (skill != null && skill.coolDown.InCD())
				{
					float num = ((m_cdRecoveryType == TSpElementParams.ECDRecoveryType.Fixed) ? outputValue : ((float)(skill.coolDown.coolTime * outputValue)));
					SkillCDManager.SetSkillCoolTime(data, skill.id, skill.coolDown.coolTime + num);
				}
			}
		}
		else
		{
			SkillProperty.Skill skillBySlot = data.skillProperty.GetSkillBySlot(slot);
			if (skillBySlot != null)
			{
				float num2 = ((m_cdRecoveryType == TSpElementParams.ECDRecoveryType.Fixed) ? outputValue : ((float)(skillBySlot.coolDown.coolTime * outputValue)));
				SkillCDManager.SetSkillCoolTime(data, skillBySlot.id, skillBySlot.coolDown.coolTime + num2);
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTSpElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTSpElementParams configTSpElementParams = realConfig;
		m_recoverType = configTSpElementParams.recoverType;
		m_shareType = configTSpElementParams.shareType;
		m_recoverTageType = configTSpElementParams.recoverTagType;
		m_slot = configTSpElementParams.slot;
		stopSharing = configTSpElementParams.stopSharing;
		m_cdRecoveryType = configTSpElementParams.cdRecoveryType;
		m_switchEnergyPointType = configTSpElementParams.switchEnergyPointType;
		m_petShareType = configTSpElementParams.petShareType;
		m_mainPetShareType = configTSpElementParams.mainPetShareType;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		element.Execute();
		ClassManager.Free(element);
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		SpElement obj = element as SpElement;
		obj.m_recoverType = m_recoverType;
		obj.m_shareType = m_shareType;
		obj.m_recoverTageType = m_recoverTageType;
		obj.m_slot = m_slot;
		obj.stopSharing = stopSharing;
		obj.m_cdRecoveryType = m_cdRecoveryType;
		obj.realConfig = realConfig;
	}

	protected override void OnReset_Internal()
	{
		m_recoverType = TSpElementParams.RecoverType.Sp;
		m_recoverTageType = TSpElementParams.ERecoverTagType.AttackRecoverySp;
		realConfig = default;
	}
}
