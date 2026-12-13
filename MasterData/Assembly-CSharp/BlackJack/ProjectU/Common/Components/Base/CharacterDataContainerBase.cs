using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharacterDataContainerBase : ICharacterDataContainerBase
{
	protected CharacterDataSectionBase m_dsBase;

	public virtual void _0024UUe(CharacterDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public CharacterInfo _0024vUe(int _1)
	{
		return m_dsBase._0024gUc(_1);
	}

	public void _0024VUe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		if (characterInfo != null)
		{
			characterInfo.Level = _1;
			m_dsBase._0024hUc(characterInfo);
		}
	}

	public void _0024wUe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		if (characterInfo != null)
		{
			characterInfo.Exp = _1;
			m_dsBase._0024hUc(characterInfo);
		}
	}

	public void _0024WUe(int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		if (characterInfo != null)
		{
			characterInfo.Star++;
			m_dsBase._0024hUc(characterInfo);
		}
	}

	public IEnumerable<CharacterInfo> _0024xUe()
	{
		return m_dsBase._0024GUc();
	}

	public void _0024XUe(CharacterInfo _1)
	{
		m_dsBase._0024hUc(_1);
	}

	public void _0024yUe(int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		m_dsBase._0024hUc(characterInfo);
	}

	public void _0024YUe(CharacterInfo _1)
	{
		if (_1 != null)
		{
			m_dsBase._0024fUc(_1);
		}
	}

	public void _0024zUe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		characterInfo.SelectedActiveSkillIds.Remove(_1);
		m_dsBase._0024hUc(characterInfo);
	}

	public void _0024ZUe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		if (!characterInfo.SelectedActiveSkillIds.Contains(_1))
		{
			characterInfo.SelectedActiveSkillIds.Add(_1);
		}
		m_dsBase._0024hUc(characterInfo);
	}

	public void _0024ave(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		characterInfo.SelectedPassiveSkillIds.Remove(_1);
		m_dsBase._0024hUc(characterInfo);
	}

	public void _0024Ave(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024gUc(_1);
		if (!characterInfo.SelectedPassiveSkillIds.Contains(_1))
		{
			characterInfo.SelectedPassiveSkillIds.Add(_1);
		}
		m_dsBase._0024hUc(characterInfo);
	}

	public int _0024bve()
	{
		return m_dsBase.m_allCharBattlePower;
	}

	public void _0024Bve(int _1)
	{
		m_dsBase.m_allCharBattlePower = _1;
		m_dsBase._0024uGd();
	}

	public void _0024cve(int _1)
	{
		m_dsBase.m_topFiveCharBattlePower = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Cve()
	{
		return m_dsBase.m_topFiveCharBattlePower;
	}

	public void _0024dve(int _1)
	{
		m_dsBase.m_topFifteenCharBattlePower = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Dve()
	{
		return m_dsBase.m_topFifteenCharBattlePower;
	}

	public void _0024eve(int _1)
	{
		m_dsBase.m_championCharId = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Eve()
	{
		return m_dsBase.m_championCharId;
	}

	public void _0024fve(int _1)
	{
		m_dsBase.m_championCharBattlePower = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Fve()
	{
		return m_dsBase.m_championCharBattlePower;
	}

	public bool _0024gve(int _1)
	{
		if (m_dsBase.m_HXSkins.Add(_1))
		{
			m_dsBase._0024uGd();
			return true;
		}
		return false;
	}

	public bool _0024Gve(int _1)
	{
		if (m_dsBase.m_HXSkins.Remove(_1))
		{
			m_dsBase._0024uGd();
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024hve()
	{
		return m_dsBase.m_HXSkins;
	}

	public IEnumerable<int> _0024Hve()
	{
		return m_dsBase.m_listCollections;
	}

	public bool _0024ive(int _1)
	{
		if (m_dsBase.m_listCollections.Add(_1))
		{
			m_dsBase._0024uGd();
			return true;
		}
		return false;
	}

	public bool _0024Ive(int _1)
	{
		if (m_dsBase.m_listCollections.Remove(_1))
		{
			m_dsBase._0024uGd();
			return true;
		}
		return false;
	}

	public CharacterExclusiveMaterialExchangeInfo _0024jve(int _1)
	{
		foreach (CharacterExclusiveMaterialExchangeInfo item in m_dsBase.m_exclusiveMaterialExchange)
		{
			if (item.CharId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024Jve(CharacterExclusiveMaterialExchangeInfo _1)
	{
		bool flag = false;
		foreach (CharacterExclusiveMaterialExchangeInfo item in m_dsBase.m_exclusiveMaterialExchange)
		{
			if (item.CharId == _1.CharId)
			{
				flag = true;
				item.InnerPowerMaterialExchangeCount = _1.InnerPowerMaterialExchangeCount;
				item.DivineWeaponMaterialExchangeCount = _1.DivineWeaponMaterialExchangeCount;
				item.InnerForceMaterialExchangeCount = _1.InnerForceMaterialExchangeCount;
				item.ArcaneSkillMaterialExchangeCount = _1.ArcaneSkillMaterialExchangeCount;
				item.StarCrystalAttackExchangeCount = _1.StarCrystalAttackExchangeCount;
				item.StarCrystalDefendExchangeCount = _1.StarCrystalDefendExchangeCount;
				item.StarCrystalHpExchangeCount = _1.StarCrystalHpExchangeCount;
				m_dsBase._0024uGd();
				break;
			}
		}
		if (!flag)
		{
			m_dsBase.m_exclusiveMaterialExchange.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024kve()
	{
		m_dsBase.m_exclusiveMaterialExchange.Clear();
		m_dsBase._0024uGd();
	}

	public void _0024Kve(int _1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(_1))
		{
			m_dsBase.m_killEffectDict.get_Item(_1).SlotCount++;
		}
		else
		{
			m_dsBase.m_killEffectDict.set_Item(_1, new KillEffectInfo(_1));
		}
		m_dsBase._0024uGd();
	}

	public void _0024lve(int _1, int _1)
	{
		CharacterInfo characterInfo = _0024vUe(_1);
		if (characterInfo != null)
		{
			characterInfo.CurrentKillEffectId = _1;
			m_dsBase._0024hUc(characterInfo);
		}
	}

	public void _0024Lve(int _1, int _1)
	{
		CharacterInfo characterInfo = _0024vUe(_1);
		if (characterInfo != null)
		{
			characterInfo.PVPBloodTitleId = _1;
			m_dsBase._0024hUc(characterInfo);
		}
	}

	public void _0024mve(int _1, int _1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(_1))
		{
			m_dsBase.m_killEffectDict.get_Item(_1).KillCount += _1;
			m_dsBase._0024uGd();
		}
	}

	public IEnumerable<KillEffectInfo> _0024Mve()
	{
		return m_dsBase.m_killEffectDict.Values;
	}

	public KillEffectInfo _0024nve(int _1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(_1))
		{
			return m_dsBase.m_killEffectDict.get_Item(_1);
		}
		return null;
	}
}
