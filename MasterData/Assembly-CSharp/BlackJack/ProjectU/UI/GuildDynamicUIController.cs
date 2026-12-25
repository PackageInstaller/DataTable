using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicUIController : UIControllerBase
{
	private List<GuildMomentInfo> m_momentList;

	private IEnumerable<GuildMomentInfo> m_serverList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ChatLoopVerticalScrollRect m_scrollView;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollPool;

	[AutoBind("./NoneTip", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_noneTip;

	public event Action<GuildMomentInfo> EventOnItemMomentClick;

	public event Action<GuildMemberInfo> EventOnItemHeadClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollPool.CreatePools();
		m_scrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollPool.GetPoolInfoByName(GuildDynamicItemManagerUIController.m_managerPool).prefab.GetOrAddComponent<GuildDynamicItemManagerUIController>();
	}

	public void ShowDynamic(List<GuildMomentInfo> p1, IEnumerable<GuildMomentInfo> p2, bool p3)
	{
		int num = p1?.Count ?? 0;
		p2?.Count();
		m_serverList = p2;
		m_momentList = p1;
		m_noneTip.SetActiveSafely(num <= 0);
		m_scrollView.totalCount = num;
		if (!p3 && num > 0)
		{
			Vector2 normalizedPosition = m_scrollView.normalizedPosition;
			int p4 = ((m_scrollView.StartItemIndex < num - 1) ? m_scrollView.StartItemIndex : 0);
			m_scrollView.RefillCells(p4, p2: false);
			m_scrollView.normalizedPosition = normalizedPosition;
		}
		else
		{
			m_scrollView.RefillCellsFromEnd(p1: false);
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GuildDynamicItemManagerUIController component = p2.GetComponent<GuildDynamicItemManagerUIController>();
		if (!(null == component))
		{
			component.InitPool(m_scrollPool);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
			component.EventOnItemMomentClick = (Action<GuildMomentInfo>)Delegate.Combine(component.EventOnItemMomentClick, new Action<GuildMomentInfo>(OnItemMomentClick));
			component.EventOnHeadClick = (Action<GuildMomentInfo>)Delegate.Combine(component.EventOnHeadClick, new Action<GuildMomentInfo>(OnItemHeadClick));
		}
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		GuildDynamicItemManagerUIController guildDynamicItemManagerUIController = p1 as GuildDynamicItemManagerUIController;
		GuildMomentInfo p2 = m_momentList.get_Item(guildDynamicItemManagerUIController.ItemIndex);
		guildDynamicItemManagerUIController.UpdateInfo(p2, IsServerDel(p2));
	}

	private bool IsServerDel(GuildMomentInfo p1)
	{
		if (p1 == null || m_serverList == null || m_serverList.Count() < 1)
		{
			return true;
		}
		return !m_serverList.Contains(p1);
	}

	private void OnItemMomentClick(GuildMomentInfo p1)
	{
		if (EventOnItemMomentClick != null)
		{
			EventOnItemMomentClick(p1);
		}
	}

	private void OnItemHeadClick(GuildMomentInfo p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && !(p1.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			GuildMemberInfo guildMemeberInfoByUserId = GuildUIUtil.GetGuildMemeberInfoByUserId(p1.UserId);
			if (guildMemeberInfoByUserId != null && EventOnItemHeadClick != null)
			{
				EventOnItemHeadClick(guildMemeberInfoByUserId);
			}
		}
	}
}
