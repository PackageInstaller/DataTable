using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianReviewUIController : UIControllerBase
{
	private GameObjectPool<XianJianReviewChapterBtnUIController> m_chapterBtnPool = new GameObjectPool<XianJianReviewChapterBtnUIController>();

	private XianJianReviewChapterBtnUIController m_curChapterBtnCtrl;

	private GameObjectPool<XianJianReviewItemUIController> m_eventItemPool = new GameObjectPool<XianJianReviewItemUIController>();

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/TabsGroup/Tab", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tab;

	[AutoBind("./Detail/TabsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabGroup;

	[AutoBind("./Detail/PageGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/PageGroup/ScrollView/Viewport/Content/ReviewInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reviewInfoItem;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ShowChapterList();
		ShowEventList();
	}

	public void CleanCache()
	{
		m_curChapterBtnCtrl = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tab.SetActiveSafely(p2: false);
		m_reviewInfoItem.SetActiveSafely(p2: false);
		m_chapterBtnPool.Setup(m_tab.gameObject, m_tabGroup);
		m_eventItemPool.Setup(m_reviewInfoItem, m_content);
	}

	private void ShowEventList()
	{
		if (m_curChapterBtnCtrl == null)
		{
			Debug.LogError("in ShowEventList, conf is error !");
			return;
		}
		m_eventItemPool.Destroy();
		List<ConfigDataWayPointEventInfo> events = m_curChapterBtnCtrl.ChapterConf.Events;
		int num = 0;
		foreach (ConfigDataWayPointEventInfo item in events)
		{
			bool p = false;
			GameStaticVar.gamePlayer._0024fXD(item.ID);
			if (CampDiaryUtils.CanShowChapterList(item) && item.FuncType != WayPointEventFuncType.WayPointEventFuncType_Dialog && GameStaticVar.gamePlayer._0024fXD(item.ID))
			{
				m_eventItemPool.Allocate(out p).ShowView(item, m_curChapterBtnCtrl.ChapterConf, ++num);
			}
		}
	}

	private void ShowChapterList()
	{
		m_chapterBtnPool.Deactive();
		Dictionary<int, ConfigDataWayPointChapterInfo> allConfigDataWayPointChapterInfo = ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo();
		List<ConfigDataWayPointChapterInfo> list = new List<ConfigDataWayPointChapterInfo>();
		list.AddRange(allConfigDataWayPointChapterInfo.Values);
		list.Sort(SortOperationInCamp);
		int num = 0;
		foreach (ConfigDataWayPointChapterInfo item in list)
		{
			bool p = false;
			bool flag = GameStaticVar.gamePlayer._0024eMD(item.ID);
			if (ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(item.WorldMapID) == null || item.WorldMapID != 16 || !flag)
			{
				continue;
			}
			List<ConfigDataWayPointEventInfo> list2 = item.Events.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster);
			if (list2.Count != 0 && list2.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => GameStaticVar.gamePlayer._0024fXD(configDataWayPointEventInfo.ID)).Count != 0)
			{
				XianJianReviewChapterBtnUIController xianJianReviewChapterBtnUIController = m_chapterBtnPool.Allocate(out p);
				if (p)
				{
					xianJianReviewChapterBtnUIController.EventOnClick += OnChapterItemClick;
				}
				xianJianReviewChapterBtnUIController.ShowView(item, num++);
				if (m_curChapterBtnCtrl == null)
				{
					m_curChapterBtnCtrl = xianJianReviewChapterBtnUIController;
				}
			}
		}
		if (m_curChapterBtnCtrl != null)
		{
			m_curChapterBtnCtrl.SetSelect(p1: true);
		}
	}

	private void OnChapterItemClick(XianJianReviewChapterBtnUIController p1)
	{
		if (!m_curChapterBtnCtrl.Equals(p1))
		{
			m_curChapterBtnCtrl.SetSelect(p1: false);
			m_curChapterBtnCtrl = p1;
			m_curChapterBtnCtrl.SetSelect(p1: true);
			ShowEventList();
		}
	}

	public static int SortOperationInCamp(ConfigDataWayPointChapterInfo p1, ConfigDataWayPointChapterInfo p2)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = obj.GamePlayer._0024eMD(p1.ID);
		bool flag2 = obj.GamePlayer._0024eMD(p2.ID);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		return p1.ID - p2.ID;
	}
}
