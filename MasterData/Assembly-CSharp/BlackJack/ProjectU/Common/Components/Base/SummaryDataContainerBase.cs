using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SummaryDataContainerBase : ISummaryDataContainerBase
{
	protected SummaryDataSectionBase m_dsBase;

	public virtual void _0024KTe(SummaryDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024aTe(string _1)
	{
		m_dsBase.m_userSummary.UserId = _1;
		m_dsBase._0024scd();
	}

	public void _0024ATe(string _1)
	{
		m_dsBase.m_userSummary.Name = _1;
		m_dsBase._0024scd();
	}

	public void _0024bTe(int _1)
	{
		m_dsBase.m_userSummary.Level = _1;
		m_dsBase._0024scd();
	}

	public void _0024BTe(long _1)
	{
		m_dsBase.m_userSummary.HeadIcon = _1;
		m_dsBase._0024scd();
	}

	public void _0024cTe(long _1)
	{
		m_dsBase.m_userSummary.BattleShowIcon = _1;
		m_dsBase._0024scd();
	}

	public void _0024CTe(DateTime _1)
	{
		m_dsBase.m_userSummary.LogoutTime = _1;
		m_dsBase._0024scd();
	}

	public void _0024dTe(int _1)
	{
		m_dsBase.m_userSummary.CurrChannelId = _1;
		m_dsBase._0024scd();
	}

	public void _0024DTe(string _1)
	{
		m_dsBase.m_userSummary.GuildName = _1;
		m_dsBase._0024scd();
	}

	public void _0024eTe(int _1)
	{
		m_dsBase.m_userSummary.PeakArenaPlayOffRank = _1;
		m_dsBase._0024scd();
	}

	public void _0024ETe(int _1)
	{
		m_dsBase.m_userSummary.ChampionCharId = _1;
		m_dsBase._0024scd();
	}

	public void _0024fTe(int _1)
	{
		m_dsBase.m_userSummary.AllCharBattlePower = _1;
		m_dsBase._0024scd();
	}

	public void _0024FTe(int _1)
	{
		m_dsBase.m_userSummary.SBSectPlaqueStyleId = _1;
		m_dsBase._0024scd();
	}

	public void _0024gTe(PeakArenaFlag _1)
	{
		m_dsBase.m_userSummary.PeakArenaFlag.SetABit((int)_1);
		m_dsBase._0024scd();
	}

	public void _0024GTe(PeakArenaFlag _1)
	{
		if (m_dsBase.m_userSummary.PeakArenaFlag.IsBitSet((int)_1))
		{
			m_dsBase.m_userSummary.PeakArenaFlag.CleanABit((int)_1);
			m_dsBase._0024scd();
		}
	}

	public UserSummary _0024hTe()
	{
		return m_dsBase.m_userSummary;
	}

	public void _0024HTe(UserSummary _1)
	{
		m_dsBase.m_userSummary = _1;
		m_dsBase._0024scd();
	}

	public void _0024iTe(Dictionary<int, int> _1)
	{
		bool flag = true;
		if (_1.Count == m_dsBase.m_userSummary.FriendAidCharInfos.Count)
		{
			flag = false;
			foreach (KeyValuePair<int, int> item in _1)
			{
				if (!m_dsBase.m_userSummary.FriendAidCharInfos.TryGetValue(item.Key, out var value) || value != item.Value)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		m_dsBase.m_userSummary.FriendAidCharInfos.Clear();
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			m_dsBase.m_userSummary.FriendAidCharInfos.Add(item2.Key, item2.Value);
		}
		m_dsBase._0024scd();
	}

	public void _0024ITe(int _1, int _1)
	{
		if (m_dsBase.m_userSummary.FriendAidCharInfos.TryGetValue(_1, out var value) && value != _1)
		{
			m_dsBase.m_userSummary.FriendAidCharInfos.set_Item(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public void _0024jTe(int _1)
	{
		m_dsBase.m_userSummary.EquipTitleId = _1;
		m_dsBase._0024scd();
	}

	public int _0024JTe()
	{
		return m_dsBase.m_userSummary.EquipTitleId;
	}

	public void _0024LaD(UserSummary _1)
	{
		m_dsBase.m_userSummary = _1;
		m_dsBase._0024scd();
	}

	public void _0024kTe(CharacterShowSwitchType _1, bool _1)
	{
		if (!m_dsBase.m_userSummary.CharacterShowSwitchState.TryGetValue(_1, out var value) || value != _1)
		{
			m_dsBase.m_userSummary.CharacterShowSwitchState.set_Item(_1, _1);
			m_dsBase._0024scd();
		}
	}
}
