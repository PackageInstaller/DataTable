using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public class SyncBattlePropertyDataBlock : IClass
{
	private HashSet<uint> m_syncTypes = new HashSet<uint>(8);

	private BattlePropertyData m_battlePropertyData;

	public uint propertyId { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetPropertyValue(List<BattleAttrValue> attrValues)
	{
		if (m_battlePropertyData == null)
		{
			m_battlePropertyData = ClassManager.Get<BattlePropertyData>();
			m_battlePropertyData.SetPropertyId((int)propertyId);
		}
		foreach (BattleAttrValue attrValue in attrValues)
		{
			EntitySyncBattleProperty.BattleAttrSubType attrType = (EntitySyncBattleProperty.BattleAttrSubType)attrValue.attrType;
			if (!m_syncTypes.Contains(attrValue.attrType))
			{
				m_syncTypes.Add(attrValue.attrType);
			}
			switch (attrType)
			{
			case EntitySyncBattleProperty.BattleAttrSubType.BaseValue:
				m_battlePropertyData.SetExternalBaseProperty(attrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraValue:
				m_battlePropertyData.SetExternalExtraValue(attrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.PercentValue:
				m_battlePropertyData.SetExternalPercentValue(attrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.BaseChangeValue:
				m_battlePropertyData.SetDynamicBaseChangeValue(attrValue.value, (int)attrValue.attrTag);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraChangeValue:
				m_battlePropertyData.SetDynamicExtraChangeValue(attrValue.value, (int)attrValue.attrTag);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ChangePercent:
				m_battlePropertyData.SetDynamicChangePercent(attrValue.value, (int)attrValue.attrTag);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ForceValue:
				m_battlePropertyData.SetForceValue(attrValue.value);
				break;
			}
		}
	}

	public void SyncToTarget(BattlePropertyData target)
	{
		foreach (uint syncType in m_syncTypes)
		{
			switch ((EntitySyncBattleProperty.BattleAttrSubType)syncType)
			{
			case EntitySyncBattleProperty.BattleAttrSubType.BaseValue:
				target.SetExternalBaseProperty(m_battlePropertyData.externalBaseProperty);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraValue:
				target.SetExternalExtraValue(m_battlePropertyData.externalExtraValue);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.PercentValue:
				target.SetExternalPercentValue(m_battlePropertyData.externalPercentValue);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.BaseChangeValue:
				m_battlePropertyData.dynamicBaseChangeValue.CopyTo(target.dynamicBaseChangeValue);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraChangeValue:
				m_battlePropertyData.dynamicExtraChangeValue.CopyTo(target.dynamicExtraChangeValue);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ChangePercent:
				m_battlePropertyData.dynamicChangePercentValue.CopyTo(target.dynamicChangePercentValue);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ForceValue:
				target.SetForceValue(m_battlePropertyData.forceValue);
				break;
			}
		}
	}

	public void OnReset()
	{
		propertyId = 0u;
		if (m_battlePropertyData != null)
		{
			ClassManager.Free(m_battlePropertyData);
			m_battlePropertyData = null;
		}
		m_syncTypes.Clear();
	}
}
