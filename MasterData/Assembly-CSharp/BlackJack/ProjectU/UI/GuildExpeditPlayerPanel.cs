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

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildExpeditPlayerItem guildExpeditPlayerItem = _1.AddComponent<GuildExpeditPlayerItem>();
		guildExpeditPlayerItem.EventOnScrollCellIndex += OnScrollCellIndex;
		guildExpeditPlayerItem.EventOnItemClick += OnPlayerItemClick;
	}

	private void OnScrollCellIndex(GuildExpeditPlayerItem _1)
	{
		GuildMemberInfo guildMemberInfo = ((m_memberListInfo != null && m_memberListInfo.Count > _1.ItemIndex) ? m_memberListInfo.get_Item(_1.ItemIndex) : null);
		_1.ShowPlayerInfo(guildMemberInfo);
	}

	private void OnPlayerItemClick(GuildMemberInfo _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && _1 != null && !(projectUPlayerContext.GamePlayer._0024PeD() == _1.UserId) && EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}

	public void ShowPlayers(ConfigDataGuildExpeditionBossInfo _1)
	{
		m_memberListInfo = GuildUIUtil.GetSortGuildMemberList(GuildUIUtil.MemberListSortType.Expedit);
		m_playerView.totalCount = m_memberListInfo.Count;
		m_playerView.RefillCells();
	}
}
