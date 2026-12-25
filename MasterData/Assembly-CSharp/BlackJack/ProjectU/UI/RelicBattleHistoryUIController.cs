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
		m_historyItemObj.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!(ItemPoolName != p1))
		{
			RelicBattleHistoryItemUIController component = p2.GetComponent<RelicBattleHistoryItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(List<RelicBattleEntryInfo> p1)
	{
		m_historyEntryInfoList = p1;
		m_scrollRect.totalCount = p1.Count;
		m_scrollRect.RefillCells();
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		RelicBattleHistoryItemUIController relicBattleHistoryItemUIController = p1 as RelicBattleHistoryItemUIController;
		if (!(relicBattleHistoryItemUIController == null))
		{
			relicBattleHistoryItemUIController.UpdateItem(m_historyEntryInfoList.get_Item(relicBattleHistoryItemUIController.Index));
		}
	}
}
