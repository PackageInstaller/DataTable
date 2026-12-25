using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringSpectrumUIController : UIControllerBase
{
	public List<ShowRewardListInfo> m_confs = new List<ShowRewardListInfo>();

	private GameObjectPool<HotSpringSpectrumItemUICtrl> m_items = new GameObjectPool<HotSpringSpectrumItemUICtrl>();

	private const int PAGE_SIZE = 5;

	public int m_page;

	private int m_maxPage;

	public Action<HotSpringSpectrumItemUICtrl> EventOnItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./DetailGroup/PageButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pageButton1;

	[AutoBind("./DetailGroup/PageButton2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pageButton2;

	[AutoBind("./DetailGroup/PageButton1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_preCtrl;

	[AutoBind("./DetailGroup/PageButton2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nextCtrl;

	[AutoBind("./DetailGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./DetailGroup/ListScrollViewPanel/Viewport/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_detailGroup;

	[AutoBind("./DetailGroup/ListScrollViewPanel/Viewport/DetailGroup/LevelItem", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelItem;

	[AutoBind("./DetailGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<ShowRewardListInfo> p1)
	{
		m_confs = p1;
		m_maxPage = p1.Count / 5 - 1;
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		m_page = (festivalInfo._0024hKe() - 1) / 5;
		ShowList();
		ShowTitle();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_items.Setup(m_levelItem.gameObject, m_detailGroup);
		m_levelItem.SetActiveSafely(p2: false);
		m_pageButton1.onClick.AddListener(OnPreCb);
		m_pageButton2.onClick.AddListener(OnNextCb);
	}

	private void ShowList()
	{
		m_items.Deactive();
		for (int i = 0; i < 5; i++)
		{
			bool p = false;
			int p2 = 5 * m_page + i;
			ShowRewardListInfo valueSafely = m_confs.GetValueSafely(p2);
			HotSpringSpectrumItemUICtrl hotSpringSpectrumItemUICtrl = m_items.Allocate(out p);
			hotSpringSpectrumItemUICtrl.ShowItem(valueSafely);
			if (p)
			{
				hotSpringSpectrumItemUICtrl.EventOnClick = OnItemClick;
			}
		}
		m_preCtrl.SetToUIStateExtra((m_page <= 0) ? "Gray" : "Normal");
		m_nextCtrl.SetToUIStateExtra((m_page >= m_maxPage) ? "Gray" : "Normal");
	}

	private void ShowTitle()
	{
		ShowRewardListInfo valueSafely = m_confs.GetValueSafely(5 * m_page);
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(FestivalUtility.GetFestivalInfo()._0024gKe(), valueSafely.m_level);
		m_titleText.text = config.PageTitle;
	}

	protected void OnItemClick(HotSpringSpectrumItemUICtrl p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}

	private void OnPreCb()
	{
		if (m_page > 0)
		{
			m_page--;
			ShowList();
			ShowTitle();
		}
	}

	private void OnNextCb()
	{
		if (m_page < m_maxPage)
		{
			m_page++;
			ShowList();
			ShowTitle();
		}
	}
}
