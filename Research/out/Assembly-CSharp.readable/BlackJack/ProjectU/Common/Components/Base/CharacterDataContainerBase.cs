using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharacterDataContainerBase : ICharacterDataContainerBase
{
	protected CharacterDataSectionBase m_dsBase;

	public virtual void _0024Jwe(CharacterDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public CharacterInfo _0024kwe(int p1)
	{
		return m_dsBase._0024bVc(p1);
	}

	public void _0024Kwe(int p1, int p2)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		if (characterInfo != null)
		{
			characterInfo.Level = p2;
			m_dsBase._0024cVc(characterInfo);
		}
	}

	public void _0024lwe(int p1, int p2)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		if (characterInfo != null)
		{
			characterInfo.Exp = p2;
			m_dsBase._0024cVc(characterInfo);
		}
	}

	public void _0024Lwe(int p1)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		if (characterInfo != null)
		{
			characterInfo.Star++;
			m_dsBase._0024cVc(characterInfo);
		}
	}

	public IEnumerable<CharacterInfo> _0024mwe()
	{
		return m_dsBase._0024BVc();
	}

	public void _0024Mwe(CharacterInfo p1)
	{
		m_dsBase._0024cVc(p1);
	}

	public void _0024nwe(int p1)
	{
		CharacterInfo p2 = m_dsBase._0024bVc(p1);
		m_dsBase._0024cVc(p2);
	}

	public void _0024Nwe(CharacterInfo p1)
	{
		if (p1 != null)
		{
			m_dsBase._0024aVc(p1);
		}
	}

	public void _0024owe(int p1, int p2)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		characterInfo.SelectedActiveSkillIds.Remove(p2);
		m_dsBase._0024cVc(characterInfo);
	}

	public void _0024Owe(int p1, int p2)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		if (!characterInfo.SelectedActiveSkillIds.Contains(p2))
		{
			characterInfo.SelectedActiveSkillIds.Add(p2);
		}
		m_dsBase._0024cVc(characterInfo);
	}

	public void _0024pwe(int p1, int p2)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		characterInfo.SelectedPassiveSkillIds.Remove(p2);
		m_dsBase._0024cVc(characterInfo);
	}

	public void _0024Pwe(int p1, int p2)
	{
		CharacterInfo characterInfo = m_dsBase._0024bVc(p1);
		if (!characterInfo.SelectedPassiveSkillIds.Contains(p2))
		{
			characterInfo.SelectedPassiveSkillIds.Add(p2);
		}
		m_dsBase._0024cVc(characterInfo);
	}

	public int _0024qwe()
	{
		return m_dsBase.m_allCharBattlePower;
	}

	public void _0024Qwe(int p1)
	{
		m_dsBase.m_allCharBattlePower = p1;
		m_dsBase._0024wHd();
	}

	public void _0024rwe(int p1)
	{
		m_dsBase.m_topFiveCharBattlePower = p1;
		m_dsBase._0024wHd();
	}

	public int _0024Rwe()
	{
		return m_dsBase.m_topFiveCharBattlePower;
	}

	public void _0024swe(int p1)
	{
		m_dsBase.m_topFifteenCharBattlePower = p1;
		m_dsBase._0024wHd();
	}

	public int _0024Swe()
	{
		return m_dsBase.m_topFifteenCharBattlePower;
	}

	public void _0024twe(int p1)
	{
		m_dsBase.m_championCharId = p1;
		m_dsBase._0024wHd();
	}

	public int _0024Twe()
	{
		return m_dsBase.m_championCharId;
	}

	public void _0024uwe(int p1)
	{
		m_dsBase.m_championCharBattlePower = p1;
		m_dsBase._0024wHd();
	}

	public int _0024Uwe()
	{
		return m_dsBase.m_championCharBattlePower;
	}

	public bool _0024vwe(int p1)
	{
		if (m_dsBase.m_HXSkins.Add(p1))
		{
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public bool _0024Vwe(int p1)
	{
		if (m_dsBase.m_HXSkins.Remove(p1))
		{
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024wwe()
	{
		return m_dsBase.m_HXSkins;
	}

	public IEnumerable<int> _0024Wwe()
	{
		return m_dsBase.m_listCollections;
	}

	public bool _0024xwe(int p1)
	{
		if (m_dsBase.m_listCollections.Add(p1))
		{
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public bool _0024Xwe(int p1)
	{
		if (m_dsBase.m_listCollections.Remove(p1))
		{
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public CharacterExclusiveMaterialExchangeInfo _0024ywe(int p1)
	{
		foreach (CharacterExclusiveMaterialExchangeInfo item in m_dsBase.m_exclusiveMaterialExchange)
		{
			if (item.CharId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024Ywe(CharacterExclusiveMaterialExchangeInfo p1)
	{
		bool flag = false;
		foreach (CharacterExclusiveMaterialExchangeInfo item in m_dsBase.m_exclusiveMaterialExchange)
		{
			if (item.CharId == p1.CharId)
			{
				flag = true;
				item.InnerPowerMaterialExchangeCount = p1.InnerPowerMaterialExchangeCount;
				item.DivineWeaponMaterialExchangeCount = p1.DivineWeaponMaterialExchangeCount;
				item.InnerForceMaterialExchangeCount = p1.InnerForceMaterialExchangeCount;
				item.ArcaneSkillMaterialExchangeCount = p1.ArcaneSkillMaterialExchangeCount;
				item.StarCrystalAttackExchangeCount = p1.StarCrystalAttackExchangeCount;
				item.StarCrystalDefendExchangeCount = p1.StarCrystalDefendExchangeCount;
				item.StarCrystalHpExchangeCount = p1.StarCrystalHpExchangeCount;
				m_dsBase._0024wHd();
				break;
			}
		}
		if (!flag)
		{
			m_dsBase.m_exclusiveMaterialExchange.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024zwe()
	{
		m_dsBase.m_exclusiveMaterialExchange.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024Zwe(int p1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(p1))
		{
			m_dsBase.m_killEffectDict.get_Item(p1).SlotCount++;
		}
		else
		{
			m_dsBase.m_killEffectDict.set_Item(p1, new KillEffectInfo(p1));
		}
		m_dsBase._0024wHd();
	}

	public void _0024aWe(int p1, int p2)
	{
		CharacterInfo characterInfo = _0024kwe(p1);
		if (characterInfo != null)
		{
			characterInfo.CurrentKillEffectId = p2;
			m_dsBase._0024cVc(characterInfo);
		}
	}

	public void _0024AWe(int p1, int p2)
	{
		CharacterInfo characterInfo = _0024kwe(p1);
		if (characterInfo != null)
		{
			characterInfo.PVPBloodTitleId = p2;
			m_dsBase._0024cVc(characterInfo);
		}
	}

	public void _0024bWe(int p1, int p2)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(p1))
		{
			m_dsBase.m_killEffectDict.get_Item(p1).KillCount += p2;
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<KillEffectInfo> _0024BWe()
	{
		return m_dsBase.m_killEffectDict.Values;
	}

	public KillEffectInfo _0024cWe(int p1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(p1))
		{
			return m_dsBase.m_killEffectDict.get_Item(p1);
		}
		return null;
	}

	public void _0024ApE(Dictionary<int, List<int>> p1)
	{
		m_dsBase.HiddenCharacterSkins = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, List<int>> item in p1)
		{
			m_dsBase.HiddenCharacterSkins.Add(item.Key, new List<int>(item.Value));
		}
	}

	public bool _0024bpE(int p1, int p2)
	{
		if (m_dsBase.HiddenCharacterSkins.TryGetValue(p1, out var value))
		{
			return value.Contains(p2);
		}
		return false;
	}
}
