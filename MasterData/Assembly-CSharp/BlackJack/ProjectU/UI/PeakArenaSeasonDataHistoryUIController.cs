using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaSeasonDataHistoryUIController : UIControllerBase
{
	private GameObjectPool<SeasonDataHistoryItemUIController> m_historyItemPool = new GameObjectPool<SeasonDataHistoryItemUIController>();

	private PeakArenaSeasonDataOverviewUIController m_historyDetailCtrl;

	[AutoBind("./SaiJScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_historyItemProto;

	[AutoBind("./SaiJScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_historyItemsRoot;

	[AutoBindWithParent("../DataPop", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_historyDetailState;

	[AutoBindWithParent("../DataPop/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_historyDetailRootGo;

	[AutoBindWithParent("../DataPop/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_historyDetailBgBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_historyItemPool.Setup(m_historyItemProto, m_historyItemsRoot);
		m_historyDetailBgBtn.AddClickListener(OnHistoryDetailBgBtnClick);
	}

	public void ShowUI()
	{
		int currentSeasonId = GameStaticVar.gamePlayer._0024QAe();
		List<PeakArenaPlayerSeasonInfo> list = (from p1 in GameStaticVar.gamePlayer._0024IYD()
			where p1.SeasonId != currentSeasonId
			orderby p1.SeasonId descending
			select p1).ToList();
		m_historyItemPool.Deactive();
		foreach (PeakArenaPlayerSeasonInfo item in list)
		{
			SeasonDataHistoryItemUIController seasonDataHistoryItemUIController = m_historyItemPool.Allocate();
			seasonDataHistoryItemUIController.FillInfo(item.SeasonId);
			seasonDataHistoryItemUIController.ActionOnViewBtnClick = OnViewBtnClick;
		}
	}

	private void OnViewBtnClick(int p1)
	{
		if (m_historyDetailCtrl == null)
		{
			m_historyDetailCtrl = m_historyDetailRootGo.AddPrefabController<PeakArenaSeasonDataOverviewUIController>();
			m_historyDetailCtrl.ActionOnCloseBtnClick = OnHistoryDetailBgBtnClick;
		}
		m_historyDetailCtrl.ShowUI(p1);
		m_historyDetailState.SetToUIStateExtra("Show");
	}

	private void OnHistoryDetailBgBtnClick()
	{
		m_historyDetailState.SetToUIStateExtra("Close");
	}
}
