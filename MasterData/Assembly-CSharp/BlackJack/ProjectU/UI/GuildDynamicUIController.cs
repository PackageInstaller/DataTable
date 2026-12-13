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

	public void ShowDynamic(List<GuildMomentInfo> _1, IEnumerable<GuildMomentInfo> _1, bool _1)
	{
		int num = _1?.Count ?? 0;
		_1?.Count();
		m_serverList = _1;
		m_momentList = _1;
		m_noneTip.SetActiveSafely(num <= 0);
		m_scrollView.totalCount = num;
		if (!_1 && num > 0)
		{
			Vector2 normalizedPosition = m_scrollView.normalizedPosition;
			int num2 = ((m_scrollView.StartItemIndex < num - 1) ? m_scrollView.StartItemIndex : 0);
			m_scrollView.RefillCells(num2, _1: false);
			m_scrollView.normalizedPosition = normalizedPosition;
		}
		else
		{
			m_scrollView.RefillCellsFromEnd(_1: false);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildDynamicItemManagerUIController component = _1.GetComponent<GuildDynamicItemManagerUIController>();
		if (!(null == component))
		{
			component.InitPool(m_scrollPool);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
			component.EventOnItemMomentClick = (Action<GuildMomentInfo>)Delegate.Combine(component.EventOnItemMomentClick, new Action<GuildMomentInfo>(OnItemMomentClick));
			component.EventOnHeadClick = (Action<GuildMomentInfo>)Delegate.Combine(component.EventOnHeadClick, new Action<GuildMomentInfo>(OnItemHeadClick));
		}
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GuildDynamicItemManagerUIController guildDynamicItemManagerUIController = _1 as GuildDynamicItemManagerUIController;
		GuildMomentInfo guildMomentInfo = m_momentList.get_Item(guildDynamicItemManagerUIController.ItemIndex);
		guildDynamicItemManagerUIController.UpdateInfo(guildMomentInfo, IsServerDel(guildMomentInfo));
	}

	private bool IsServerDel(GuildMomentInfo _1)
	{
		if (_1 == null || m_serverList == null || m_serverList.Count() < 1)
		{
			return true;
		}
		return !m_serverList.Contains(_1);
	}

	private void OnItemMomentClick(GuildMomentInfo _1)
	{
		if (EventOnItemMomentClick != null)
		{
			EventOnItemMomentClick(_1);
		}
	}

	private void OnItemHeadClick(GuildMomentInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && !(_1.UserId == projectUPlayerContext.GamePlayer._0024PeD()))
		{
			GuildMemberInfo guildMemeberInfoByUserId = GuildUIUtil.GetGuildMemeberInfoByUserId(_1.UserId);
			if (guildMemeberInfoByUserId != null && EventOnItemHeadClick != null)
			{
				EventOnItemHeadClick(guildMemeberInfoByUserId);
			}
		}
	}
}
