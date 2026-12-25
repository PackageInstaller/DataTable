using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SummaryDataContainerBase : ISummaryDataContainerBase
{
	protected SummaryDataSectionBase m_dsBase;

	public virtual void _0024TbE(SummaryDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024jbE(string p1)
	{
		m_dsBase.m_userSummary.UserId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024JbE(string p1)
	{
		m_dsBase.m_userSummary.Name = p1;
		m_dsBase._0024wHd();
	}

	public void _0024kbE(int p1)
	{
		m_dsBase.m_userSummary.Level = p1;
		m_dsBase._0024wHd();
	}

	public void _0024KbE(long p1)
	{
		m_dsBase.m_userSummary.HeadIcon = p1;
		m_dsBase._0024wHd();
	}

	public void _0024lbE(long p1)
	{
		m_dsBase.m_userSummary.BattleShowIcon = p1;
		m_dsBase._0024wHd();
	}

	public void _0024LbE(DateTime p1)
	{
		m_dsBase.m_userSummary.LogoutTime = p1;
		m_dsBase._0024wHd();
	}

	public void _0024mbE(int p1)
	{
		m_dsBase.m_userSummary.CurrChannelId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024MbE(string p1)
	{
		m_dsBase.m_userSummary.GuildName = p1;
		m_dsBase._0024wHd();
	}

	public void _0024nbE(int p1)
	{
		m_dsBase.m_userSummary.PeakArenaPlayOffRank = p1;
		m_dsBase._0024wHd();
	}

	public void _0024NbE(int p1)
	{
		m_dsBase.m_userSummary.ChampionCharId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024obE(int p1)
	{
		m_dsBase.m_userSummary.AllCharBattlePower = p1;
		m_dsBase._0024wHd();
	}

	public void _0024ObE(int p1)
	{
		m_dsBase.m_userSummary.SBSectPlaqueStyleId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024pbE(PeakArenaFlag p1)
	{
		m_dsBase.m_userSummary.PeakArenaFlag.SetABit((int)p1);
		m_dsBase._0024wHd();
	}

	public void _0024PbE(PeakArenaFlag p1)
	{
		if (m_dsBase.m_userSummary.PeakArenaFlag.IsBitSet((int)p1))
		{
			m_dsBase.m_userSummary.PeakArenaFlag.CleanABit((int)p1);
			m_dsBase._0024wHd();
		}
	}

	public UserSummary _0024qbE()
	{
		return m_dsBase.m_userSummary;
	}

	public void _0024QbE(UserSummary p1)
	{
		m_dsBase.m_userSummary = p1;
		m_dsBase._0024wHd();
	}

	public void _0024rbE(Dictionary<int, int> p1)
	{
		bool flag = true;
		if (p1.Count == m_dsBase.m_userSummary.FriendAidCharInfos.Count)
		{
			flag = false;
			foreach (KeyValuePair<int, int> item in p1)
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
		foreach (KeyValuePair<int, int> item2 in p1)
		{
			m_dsBase.m_userSummary.FriendAidCharInfos.Add(item2.Key, item2.Value);
		}
		m_dsBase._0024wHd();
	}

	public void _0024RbE(int p1, int p2)
	{
		if (m_dsBase.m_userSummary.FriendAidCharInfos.TryGetValue(p1, out var value) && value != p2)
		{
			m_dsBase.m_userSummary.FriendAidCharInfos.set_Item(p1, p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024sbE(int p1)
	{
		m_dsBase.m_userSummary.EquipTitleId = p1;
		m_dsBase._0024wHd();
	}

	public int _0024SbE()
	{
		return m_dsBase.m_userSummary.EquipTitleId;
	}

	public void _0024lgD(UserSummary p1)
	{
		m_dsBase.m_userSummary = p1;
		m_dsBase._0024wHd();
	}

	public void _0024tbE(CharacterShowSwitchType p1, bool p2)
	{
		if (!m_dsBase.m_userSummary.CharacterShowSwitchState.TryGetValue(p1, out var value) || value != p2)
		{
			m_dsBase.m_userSummary.CharacterShowSwitchState.set_Item(p1, p2);
			m_dsBase._0024wHd();
		}
	}
}
