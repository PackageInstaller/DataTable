using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditFightInfoPanel : MonoBehaviour
{
	public ChatLoopVerticalScrollRect m_teamDynamicView;

	public Transform m_teamDynamicNone;

	public EasyObjectPool m_teamDynamicPool;

	public Button m_closeBtn;

	public CommonUIStateController m_stateCtrl;

	private List<GuildExpeditionFightInfo> m_tempFightInfoList = new List<GuildExpeditionFightInfo>();

	private ConfigDataGuildExpeditionBossInfo m_bossInfo;

	public event Action<GuildMemberInfo> EventOnItemClick;

	private void Awake()
	{
		m_teamDynamicView = transform.Find("Detail/DescScrollView").GetComponent<ChatLoopVerticalScrollRect>();
		m_teamDynamicPool = transform.Find("Detail/DescScrollView").GetComponent<EasyObjectPool>();
		m_teamDynamicNone = transform.Find("Detail/DescScrollView/Viewport/NoneTip");
		m_closeBtn = transform.Find("BlackBGButton").GetComponent<Button>();
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_teamDynamicPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_teamDynamicPool.CreatePools();
	}

	private void OnCloseBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		p2.AddComponent<GuildExpeditDynamicItemNew>().EventOnScrollCellIndex += OnScrollCellIndex;
	}

	private void OnScrollCellIndex(GuildExpeditDynamicItemNew p1)
	{
		p1.ShowDynamicInfo((m_tempFightInfoList.Count > p1.ItemIndex) ? m_tempFightInfoList.get_Item(p1.ItemIndex) : null);
	}

	private List<GuildExpeditionFightInfo> GetFightInfoList()
	{
		m_tempFightInfoList.Clear();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return m_tempFightInfoList;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase?._0024VbC((m_bossInfo != null) ? m_bossInfo.ID : 0);
		if (iLBGuildExpeditionActivityBase == null || iLBExpeditionBossBase == null)
		{
			return m_tempFightInfoList;
		}
		List<GuildExpeditionFightInfo> list = iLBExpeditionBossBase._0024tbC();
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			GuildExpeditionFightInfo guildExpeditionFightInfo = list.get_Item(i);
			if (GuildUIUtil.GetGuildMemeberInfoByUserId(guildExpeditionFightInfo.UserId) != null)
			{
				m_tempFightInfoList.Add(guildExpeditionFightInfo);
			}
		}
		return m_tempFightInfoList;
	}

	public void UpdateDynamicInfo(ConfigDataGuildExpeditionBossInfo p1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_bossInfo = p1;
		int num = GetFightInfoList()?.Count ?? 0;
		m_teamDynamicView.totalCount = num;
		m_teamDynamicView.RefillCellsFromEnd(p1: false);
		m_teamDynamicNone.SetActiveSafely(num <= 0);
	}
}
