using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SummaryDataContainerBase : ISummaryDataContainerBase
{
	protected SummaryDataSectionBase m_dsBase;

	public virtual void _0024EaE(SummaryDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024uZe(string _1)
	{
		m_dsBase.m_userSummary.UserId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024UZe(string _1)
	{
		m_dsBase.m_userSummary.Name = _1;
		m_dsBase._0024uGd();
	}

	public void _0024vZe(int _1)
	{
		m_dsBase.m_userSummary.Level = _1;
		m_dsBase._0024uGd();
	}

	public void _0024VZe(long _1)
	{
		m_dsBase.m_userSummary.HeadIcon = _1;
		m_dsBase._0024uGd();
	}

	public void _0024wZe(long _1)
	{
		m_dsBase.m_userSummary.BattleShowIcon = _1;
		m_dsBase._0024uGd();
	}

	public void _0024WZe(DateTime _1)
	{
		m_dsBase.m_userSummary.LogoutTime = _1;
		m_dsBase._0024uGd();
	}

	public void _0024xZe(int _1)
	{
		m_dsBase.m_userSummary.CurrChannelId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024XZe(string _1)
	{
		m_dsBase.m_userSummary.GuildName = _1;
		m_dsBase._0024uGd();
	}

	public void _0024yZe(int _1)
	{
		m_dsBase.m_userSummary.PeakArenaPlayOffRank = _1;
		m_dsBase._0024uGd();
	}

	public void _0024YZe(int _1)
	{
		m_dsBase.m_userSummary.ChampionCharId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024zZe(int _1)
	{
		m_dsBase.m_userSummary.AllCharBattlePower = _1;
		m_dsBase._0024uGd();
	}

	public void _0024ZZe(int _1)
	{
		m_dsBase.m_userSummary.SBSectPlaqueStyleId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024aaE(PeakArenaFlag _1)
	{
		m_dsBase.m_userSummary.PeakArenaFlag.SetABit((int)_1);
		m_dsBase._0024uGd();
	}

	public void _0024AaE(PeakArenaFlag _1)
	{
		if (m_dsBase.m_userSummary.PeakArenaFlag.IsBitSet((int)_1))
		{
			m_dsBase.m_userSummary.PeakArenaFlag.CleanABit((int)_1);
			m_dsBase._0024uGd();
		}
	}

	public UserSummary _0024baE()
	{
		return m_dsBase.m_userSummary;
	}

	public void _0024BaE(UserSummary _1)
	{
		m_dsBase.m_userSummary = _1;
		m_dsBase._0024uGd();
	}

	public void _0024caE(Dictionary<int, int> _1)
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
		m_dsBase._0024uGd();
	}

	public void _0024CaE(int _1, int _1)
	{
		if (m_dsBase.m_userSummary.FriendAidCharInfos.TryGetValue(_1, out var value) && value != _1)
		{
			m_dsBase.m_userSummary.FriendAidCharInfos.set_Item(_1, _1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024daE(int _1)
	{
		m_dsBase.m_userSummary.EquipTitleId = _1;
		m_dsBase._0024uGd();
	}

	public int _0024DaE()
	{
		return m_dsBase.m_userSummary.EquipTitleId;
	}

	public void _0024jfD(UserSummary _1)
	{
		m_dsBase.m_userSummary = _1;
		m_dsBase._0024uGd();
	}

	public void _0024eaE(CharacterShowSwitchType _1, bool _1)
	{
		if (!m_dsBase.m_userSummary.CharacterShowSwitchState.TryGetValue(_1, out var value) || value != _1)
		{
			m_dsBase.m_userSummary.CharacterShowSwitchState.set_Item(_1, _1);
			m_dsBase._0024uGd();
		}
	}
}
