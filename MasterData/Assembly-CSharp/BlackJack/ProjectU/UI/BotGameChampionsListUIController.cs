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
		m_playerItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_playerItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameChampionsPlayerInfoUIController>(m_playerItemObj);
		m_easyObjectPool.GetPoolInfoByName("ChampionList").prefab = m_playerItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("ChampionList" != _1))
		{
			BotGameChampionsPlayerInfoUIController component = _1.GetComponent<BotGameChampionsPlayerInfoUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnPlayerCharBtnClick += OnUIItemCharBtnClick;
			component.EventOnFormationBtnClick += OnUIItemFormationBtnClick;
		}
	}

	protected void OnItemNeedFill(UIControllerBase _1)
	{
		BotGameChampionsPlayerInfoUIController botGameChampionsPlayerInfoUIController = _1 as BotGameChampionsPlayerInfoUIController;
		if (!(botGameChampionsPlayerInfoUIController == null))
		{
			BotGameChampionRedisInfo botGameChampionRedisInfo = null;
			if (m_championList.Count > botGameChampionsPlayerInfoUIController.ItemIndex)
			{
				botGameChampionRedisInfo = m_championList.get_Item(botGameChampionsPlayerInfoUIController.ItemIndex);
			}
			int num = 0;
			if (m_consecutiveWinCounts != null && m_consecutiveWinCounts.Count > botGameChampionsPlayerInfoUIController.ItemIndex)
			{
				num = m_consecutiveWinCounts.get_Item(botGameChampionsPlayerInfoUIController.ItemIndex);
			}
			botGameChampionsPlayerInfoUIController.UpdateItem(botGameChampionRedisInfo, num);
		}
	}

	protected void OnUIItemCharBtnClick(int _1)
	{
		if (EventOnPlayerCharBtnClick != null)
		{
			EventOnPlayerCharBtnClick(_1);
		}
	}

	protected void OnUIItemFormationBtnClick(BotGameChampionRedisInfo _1)
	{
		EventOnFormationBtnClick?.Invoke(_1);
	}

	public void UpdateView(List<BotGameChampionRedisInfo> _1, List<int> _1)
	{
		m_championList = _1;
		m_consecutiveWinCounts = _1;
		m_scrollView.totalCount = m_championList.Count + 3;
		m_scrollView.RefillCells();
		bool flag = BotGameUtility.IsOldWorldMode(GameStaticVar.gamePlayer._0024UkD().EntryId);
		m_gameModeTagObj.SetActiveSafely(flag);
	}
}
