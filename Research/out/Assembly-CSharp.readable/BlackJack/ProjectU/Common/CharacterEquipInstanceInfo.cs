using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipInstanceInfo
{
	public int m_charId;

	public CharacterEquipType m_equipType;

	public int m_section;

	public InstanceBagItem m_scrollInfo;

	public CharacterEquipInstanceInfo()
	{
	}

	public CharacterEquipInstanceInfo(int p1, CharacterEquipType p2)
	{
		m_charId = p1;
		m_equipType = p2;
		m_section = 1;
	}

	public CharacterEquipInstanceInfo(CharacterEquipInfo p1, InstanceBagItem p2)
	{
		if (p1 == null)
		{
			throw new NullReferenceException("param equip is null!");
		}
		m_charId = p1.CharId;
		m_equipType = p1.EquipType;
		m_section = p1.Section;
		m_scrollInfo = p2;
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is CharacterEquipInstanceInfo characterEquipInstanceInfo))
		{
			return false;
		}
		if (m_charId != characterEquipInstanceInfo.m_charId)
		{
			DebugUtility._0024WDb("CharacterEquipInstanceInfo::Equals m_charId != dest.m_charId)");
			return false;
		}
		if (m_equipType != characterEquipInstanceInfo.m_equipType)
		{
			DebugUtility._0024WDb("CharacterEquipInstanceInfo::Equals m_equipType != dest.m_equipType)");
			return false;
		}
		if (m_section != characterEquipInstanceInfo.m_section)
		{
			DebugUtility._0024WDb("CharacterEquipInstanceInfo::Equals m_section != dest.m_section)");
			return false;
		}
		if ((m_scrollInfo != null && characterEquipInstanceInfo.m_scrollInfo == null) || (m_scrollInfo == null && characterEquipInstanceInfo.m_scrollInfo != null))
		{
			DebugUtility._0024WDb("CharacterEquipInstanceInfo::Equals m_scrollId != dest.m_scrollId)");
			return false;
		}
		if (m_scrollInfo != null && !m_scrollInfo.Equals(characterEquipInstanceInfo.m_scrollInfo))
		{
			DebugUtility._0024WDb("CharacterEquipInstanceInfo::Equals m_scrollId != dest.m_scrollId)");
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharacterEquipInstanceInfo _0024BGb()
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = new CharacterEquipInstanceInfo();
		characterEquipInstanceInfo.m_charId = m_charId;
		characterEquipInstanceInfo.m_equipType = m_equipType;
		characterEquipInstanceInfo.m_section = m_section;
		if (m_scrollInfo != null)
		{
			characterEquipInstanceInfo.m_scrollInfo = (InstanceBagItem)m_scrollInfo._0024fid();
		}
		return characterEquipInstanceInfo;
	}
}
