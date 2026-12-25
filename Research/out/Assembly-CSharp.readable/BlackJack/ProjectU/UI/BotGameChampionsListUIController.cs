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

public class BotGameChampionsListUIController : UIControllerBase
{
	private const string ItemPoolName = "ChampionList";

	private List<BotGameChampionRedisInfo> m_championList;

	private List<int> m_consecutiveWinCounts;

	private const int m_additionalItem = 3;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./Detail/Prefab/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerItemObj;

	[AutoBind("./Detail/AllScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scrollView;

	[AutoBind("./Detail/AllScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/OldWorldImage", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_gameModeTagObj;

	public event Action<int> EventOnPlayerCharBtnClick;

	public event Action<BotGameChampionRedisInfo> EventOnFormationBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_playerItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_playerItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameChampionsPlayerInfoUIController>(m_playerItemObj);
		m_easyObjectPool.GetPoolInfoByName("ChampionList").prefab = m_playerItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("ChampionList" != p1))
		{
			BotGameChampionsPlayerInfoUIController component = p2.GetComponent<BotGameChampionsPlayerInfoUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnPlayerCharBtnClick += OnUIItemCharBtnClick;
			component.EventOnFormationBtnClick += OnUIItemFormationBtnClick;
		}
	}

	protected void OnItemNeedFill(UIControllerBase p1)
	{
		BotGameChampionsPlayerInfoUIController botGameChampionsPlayerInfoUIController = p1 as BotGameChampionsPlayerInfoUIController;
		if (!(botGameChampionsPlayerInfoUIController == null))
		{
			BotGameChampionRedisInfo p2 = null;
			if (m_championList.Count > botGameChampionsPlayerInfoUIController.ItemIndex)
			{
				p2 = m_championList.get_Item(botGameChampionsPlayerInfoUIController.ItemIndex);
			}
			int p3 = 0;
			if (m_consecutiveWinCounts != null && m_consecutiveWinCounts.Count > botGameChampionsPlayerInfoUIController.ItemIndex)
			{
				p3 = m_consecutiveWinCounts.get_Item(botGameChampionsPlayerInfoUIController.ItemIndex);
			}
			botGameChampionsPlayerInfoUIController.UpdateItem(p2, p3);
		}
	}

	protected void OnUIItemCharBtnClick(int p1)
	{
		if (EventOnPlayerCharBtnClick != null)
		{
			EventOnPlayerCharBtnClick(p1);
		}
	}

	protected void OnUIItemFormationBtnClick(BotGameChampionRedisInfo p1)
	{
		EventOnFormationBtnClick?.Invoke(p1);
	}

	public void UpdateView(List<BotGameChampionRedisInfo> p1, List<int> p2)
	{
		m_championList = p1;
		m_consecutiveWinCounts = p2;
		m_scrollView.totalCount = m_championList.Count + 3;
		m_scrollView.RefillCells();
		bool p3 = BotGameUtility.IsOldWorldMode(GameStaticVar.gamePlayer._0024WlD().EntryId);
		m_gameModeTagObj.SetActiveSafely(p3);
	}
}
