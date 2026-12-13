using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleHistoryUIController : UIControllerBase
{
	private List<RelicBattleEntryInfo> m_historyEntryInfoList;

	private static string ItemPoolName = "HistoryItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/RankScrollView/ViewPort/Prefab/RankItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_historyItemObj;

	[AutoBind("./Detail/RankScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/RankScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_historyItemObj);
		GameObjectUtility.AddControllerToGameObject<RelicBattleHistoryItemUIController>(m_historyItemObj);
		m_easyObjectPool.GetPoolInfoByName(ItemPoolName).prefab = m_historyItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_historyItemObj.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!(ItemPoolName != _1))
		{
			RelicBattleHistoryItemUIController component = _1.GetComponent<RelicBattleHistoryItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(List<RelicBattleEntryInfo> _1)
	{
		m_historyEntryInfoList = _1;
		m_scrollRect.totalCount = _1.Count;
		m_scrollRect.RefillCells();
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		RelicBattleHistoryItemUIController relicBattleHistoryItemUIController = _1 as RelicBattleHistoryItemUIController;
		if (!(relicBattleHistoryItemUIController == null))
		{
			relicBattleHistoryItemUIController.UpdateItem(m_historyEntryInfoList.get_Item(relicBattleHistoryItemUIController.Index));
		}
	}
}
