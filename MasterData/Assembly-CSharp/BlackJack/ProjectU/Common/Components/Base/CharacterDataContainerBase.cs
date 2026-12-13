using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CharacterDataContainerBase : ICharacterDataContainerBase
{
	protected CharacterDataSectionBase m_dsBase;

	public virtual void _0024AOe(CharacterDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public CharacterInfo _0024bOe(int _1)
	{
		return m_dsBase._0024lqc(_1);
	}

	public void _0024BOe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		if (characterInfo != null)
		{
			characterInfo.Level = _1;
			m_dsBase._0024mqc(characterInfo);
		}
	}

	public void _0024cOe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		if (characterInfo != null)
		{
			characterInfo.Exp = _1;
			m_dsBase._0024mqc(characterInfo);
		}
	}

	public void _0024COe(int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		if (characterInfo != null)
		{
			characterInfo.Star++;
			m_dsBase._0024mqc(characterInfo);
		}
	}

	public IEnumerable<CharacterInfo> _0024dOe()
	{
		return m_dsBase._0024Lqc();
	}

	public void _0024DOe(CharacterInfo _1)
	{
		m_dsBase._0024mqc(_1);
	}

	public void _0024eOe(int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		m_dsBase._0024mqc(characterInfo);
	}

	public void _0024EOe(CharacterInfo _1)
	{
		if (_1 != null)
		{
			m_dsBase._0024kqc(_1);
		}
	}

	public void _0024fOe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		characterInfo.SelectedActiveSkillIds.Remove(_1);
		m_dsBase._0024mqc(characterInfo);
	}

	public void _0024FOe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		if (!characterInfo.SelectedActiveSkillIds.Contains(_1))
		{
			characterInfo.SelectedActiveSkillIds.Add(_1);
		}
		m_dsBase._0024mqc(characterInfo);
	}

	public void _0024gOe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		characterInfo.SelectedPassiveSkillIds.Remove(_1);
		m_dsBase._0024mqc(characterInfo);
	}

	public void _0024GOe(int _1, int _1)
	{
		CharacterInfo characterInfo = m_dsBase._0024lqc(_1);
		if (!characterInfo.SelectedPassiveSkillIds.Contains(_1))
		{
			characterInfo.SelectedPassiveSkillIds.Add(_1);
		}
		m_dsBase._0024mqc(characterInfo);
	}

	public int _0024hOe()
	{
		return m_dsBase.m_allCharBattlePower;
	}

	public void _0024HOe(int _1)
	{
		m_dsBase.m_allCharBattlePower = _1;
		m_dsBase._0024scd();
	}

	public void _0024iOe(int _1)
	{
		m_dsBase.m_topFiveCharBattlePower = _1;
		m_dsBase._0024scd();
	}

	public int _0024IOe()
	{
		return m_dsBase.m_topFiveCharBattlePower;
	}

	public void _0024jOe(int _1)
	{
		m_dsBase.m_topFifteenCharBattlePower = _1;
		m_dsBase._0024scd();
	}

	public int _0024JOe()
	{
		return m_dsBase.m_topFifteenCharBattlePower;
	}

	public void _0024kOe(int _1)
	{
		m_dsBase.m_championCharId = _1;
		m_dsBase._0024scd();
	}

	public int _0024KOe()
	{
		return m_dsBase.m_championCharId;
	}

	public void _0024lOe(int _1)
	{
		m_dsBase.m_championCharBattlePower = _1;
		m_dsBase._0024scd();
	}

	public int _0024LOe()
	{
		return m_dsBase.m_championCharBattlePower;
	}

	public bool _0024mOe(int _1)
	{
		if (m_dsBase.m_HXSkins.Add(_1))
		{
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public bool _0024MOe(int _1)
	{
		if (m_dsBase.m_HXSkins.Remove(_1))
		{
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024nOe()
	{
		return m_dsBase.m_HXSkins;
	}

	public IEnumerable<int> _0024NOe()
	{
		return m_dsBase.m_listCollections;
	}

	public bool _0024oOe(int _1)
	{
		if (m_dsBase.m_listCollections.Add(_1))
		{
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public bool _0024OOe(int _1)
	{
		if (m_dsBase.m_listCollections.Remove(_1))
		{
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public CharacterExclusiveMaterialExchangeInfo _0024pOe(int _1)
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

	public void _0024POe(CharacterExclusiveMaterialExchangeInfo _1)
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
				m_dsBase._0024scd();
				break;
			}
		}
		if (!flag)
		{
			m_dsBase.m_exclusiveMaterialExchange.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024qOe()
	{
		m_dsBase.m_exclusiveMaterialExchange.Clear();
		m_dsBase._0024scd();
	}

	public void _0024QOe(int _1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(_1))
		{
			m_dsBase.m_killEffectDict.get_Item(_1).SlotCount++;
		}
		else
		{
			m_dsBase.m_killEffectDict.set_Item(_1, new KillEffectInfo(_1));
		}
		m_dsBase._0024scd();
	}

	public void _0024rOe(int _1, int _1)
	{
		CharacterInfo characterInfo = _0024bOe(_1);
		if (characterInfo != null)
		{
			characterInfo.CurrentKillEffectId = _1;
			m_dsBase._0024mqc(characterInfo);
		}
	}

	public void _0024ROe(int _1, int _1)
	{
		CharacterInfo characterInfo = _0024bOe(_1);
		if (characterInfo != null)
		{
			characterInfo.PVPBloodTitleId = _1;
			m_dsBase._0024mqc(characterInfo);
		}
	}

	public void _0024sOe(int _1, int _1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(_1))
		{
			m_dsBase.m_killEffectDict.get_Item(_1).KillCount += _1;
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<KillEffectInfo> _0024SOe()
	{
		return m_dsBase.m_killEffectDict.Values;
	}

	public KillEffectInfo _0024tOe(int _1)
	{
		if (m_dsBase.m_killEffectDict.ContainsKey(_1))
		{
			return m_dsBase.m_killEffectDict.get_Item(_1);
		}
		return null;
	}
}
