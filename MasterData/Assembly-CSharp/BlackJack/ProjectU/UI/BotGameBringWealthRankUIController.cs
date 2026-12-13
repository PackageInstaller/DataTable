using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBringWealthRankUIController : UIControllerBase
{
	private RankingListInfo m_rankInfo;

	private Dictionary<string, int> m_userRankDic;

	private const string ItemPoolName = "Item";

	[AutoBind("./Scroll1", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Scroll1", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Prefab/Item01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemObj;

	[AutoBind("./Scroll1/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemRoot;

	public event Action<UserSummary> EventOnPlayerStrongCharClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_rankItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameBringWealthRankItemUIController>(m_rankItemObj);
		m_rankItemObj.SetActiveSafely(_1: false);
		m_easyObjectPool.GetPoolInfoByName("Item").prefab = m_rankItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("Item" != _1))
		{
			BotGameBringWealthRankItemUIController component = _1.GetComponent<BotGameBringWealthRankItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnStrongCharBtnClick += OnUIItemStrongCharBtnClick;
		}
	}

	public void UpdatePanel(RankingListInfo _1, Dictionary<string, int> _1)
	{
		m_rankInfo = _1;
		m_userRankDic = _1;
		m_scrollView.totalCount = _1?.PlayerList.Count ?? 0;
		m_scrollView.RefillCells();
	}

	protected virtual void OnItemNeedFill(UIControllerBase _1)
	{
		BotGameBringWealthRankItemUIController botGameBringWealthRankItemUIController = _1 as BotGameBringWealthRankItemUIController;
		if (!(botGameBringWealthRankItemUIController == null))
		{
			RankingListPlayerInfo rankingListPlayerInfo = m_rankInfo.PlayerList.get_Item(botGameBringWealthRankItemUIController.ItemIndex);
			if (rankingListPlayerInfo != null)
			{
				botGameBringWealthRankItemUIController.UpdateItem(botGameBringWealthRankItemUIController.ItemIndex, rankingListPlayerInfo, (m_userRankDic != null && m_userRankDic.ContainsKey(rankingListPlayerInfo.UserSummary.UserId)) ? m_userRankDic.get_Item(rankingListPlayerInfo.UserSummary.UserId) : 0);
			}
		}
	}

	protected void OnUIItemStrongCharBtnClick(UserSummary _1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(_1);
		}
	}
}
