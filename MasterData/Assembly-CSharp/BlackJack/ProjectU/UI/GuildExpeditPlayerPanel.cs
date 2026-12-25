using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditPlayerPanel : MonoBehaviour
{
	public LoopVerticalScrollRect m_playerView;

	public EasyObjectPool m_playerPool;

	public List<GuildMemberInfo> m_memberListInfo;

	public event Action<GuildMemberInfo> EventOnItemClick;

	private void Awake()
	{
		m_playerView = transform.Find("PlayerListScrollView").GetComponent<LoopVerticalScrollRect>();
		m_playerPool = transform.Find("PlayerListScrollView").GetComponent<EasyObjectPool>();
		m_playerPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_playerPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GuildExpeditPlayerItem guildExpeditPlayerItem = p2.AddComponent<GuildExpeditPlayerItem>();
		guildExpeditPlayerItem.EventOnScrollCellIndex += OnScrollCellIndex;
		guildExpeditPlayerItem.EventOnItemClick += OnPlayerItemClick;
	}

	private void OnScrollCellIndex(GuildExpeditPlayerItem p1)
	{
		GuildMemberInfo p2 = ((m_memberListInfo != null && m_memberListInfo.Count > p1.ItemIndex) ? m_memberListInfo.get_Item(p1.ItemIndex) : null);
		p1.ShowPlayerInfo(p2);
	}

	private void OnPlayerItemClick(GuildMemberInfo p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && p1 != null && !(projectUPlayerContext.GamePlayer._0024qkD() == p1.UserId) && EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}

	public void ShowPlayers(ConfigDataGuildExpeditionBossInfo p1)
	{
		m_memberListInfo = GuildUIUtil.GetSortGuildMemberList(GuildUIUtil.MemberListSortType.Expedit);
		m_playerView.totalCount = m_memberListInfo.Count;
		m_playerView.RefillCells();
	}
}
