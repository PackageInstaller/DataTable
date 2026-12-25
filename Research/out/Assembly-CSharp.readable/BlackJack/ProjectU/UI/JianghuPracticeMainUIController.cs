using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeMainUIController : UIControllerBase
{
	private List<JianghuPracticeStoryItemUIController> m_storyItemList = new List<JianghuPracticeStoryItemUIController>();

	private List<JianghuPracticeSweepButtonUIController> m_sweepButtonCtrlList = new List<JianghuPracticeSweepButtonUIController>();

	private CommonCurrencyItemsUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./EnterState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enterStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./PlayerCurrency/Times2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTimeText;

	[AutoBind("./PlayerCurrency/Times1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_collectTimeText;

	[AutoBind("./PlayerCurrency/Times3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preCollectTimeText;

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ButtonFa", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepButtonRoot;

	[AutoBind("./Detail/ButtonFa/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/ButtonFa/Collect", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_collectButton;

	[AutoBind("./PlayerCurrency/Times2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepTimeRoot;

	[AutoBind("./PlayerCurrency/Times1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_collectTimeRoot;

	[AutoBind("./PlayerCurrency/Times3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_preCollectTimeRoot;

	[AutoBind("./Detail/ButtonFa/Button", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sweepButtonStateCtrl;

	[AutoBind("./Detail/ButtonFa/Collect", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_collectButtonStateCtrl;

	[AutoBind("./BlackBGButton/SpineDummy/Scene_Menpai_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public SkeletonGraphic m_bgCtrl;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quickButton;

	[AutoBind("./Detail/FabaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fabao;

	[AutoBind("./Detail/FabaoButton/Main", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_main;

	[AutoBind("./Detail/MenPaiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_menpai;

	[AutoBind("./Detail/MenPaiButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_menpaiStateCtrl;

	[AutoBind("./Detail/WenDingJiangHuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sMatchActivityButton;

	[AutoBind("./Detail/WenDingJiangHuButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sMatchActivityStateCtrl;

	[AutoBind("./Detail/WenDingJiangHuButton/Main/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sMatchActivityRedPoint;

	[AutoBind("./Detail/WenDingJiangHuButton/Main/RemainGroup/RemainTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sMatchActivityTimeText;

	[AutoBind("./Detail/ToggleGroup/DoorWithoutTearsDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_doorWithoutTearsDummy;

	[AutoBind("./Detail/ToggleGroup/DoorWithoutTearsDummy/PortItem (2)", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_doorWithTearItemBtn;

	[AutoBind("./PlayerCurrency/Times2/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addSweepTimeButton;

	[AutoBind("./PlayerCurrency/Times1/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addCollectTimeButton;

	[AutoBind("./PlayerCurrency/Times3/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addCollect2TimeButton;

	[AutoBind("./Detail/BottomText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoEnergyActivityRoot;

	[AutoBind("./Detail/BottomText/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_faBaoEnergyActivityTimeText;

	public event Action<int> EventOnStoryItemClick;

	public event Action<int> EventOnSweepButtonClick;

	public event Action<int, GameObject> EventOnFaBaoEnergyDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_currencyCtrl.Init(0, null);
		foreach (GameObject child in m_itemRoot.GetChildren())
		{
			List<GameObject> list = new List<GameObject>(child.GetChildren());
			if (list.Any() && child.name != "DoorWithoutTearsDummy")
			{
				JianghuPracticeStoryItemUIController jianghuPracticeStoryItemUIController = GameObjectUtility.AddControllerToGameObject<JianghuPracticeStoryItemUIController>(list.get_Item(0));
				jianghuPracticeStoryItemUIController.Init(OnStoryItemClick, OnFaBaoEnergyDetailButtonClick);
				m_storyItemList.Add(jianghuPracticeStoryItemUIController);
			}
		}
		m_sweepButtonCtrlList.Clear();
		List<GameObject> list2 = new List<GameObject>(m_sweepButtonRoot.GetChildren());
		List<GameObject> list3 = new List<GameObject> { m_sweepTimeRoot, m_collectTimeRoot, m_preCollectTimeRoot };
		for (int i = 0; i < list2.Count; i++)
		{
			JianghuPracticeSweepButtonUIController jianghuPracticeSweepButtonUIController = GameObjectUtility.AddControllerToGameObject<JianghuPracticeSweepButtonUIController>(list2.get_Item(i));
			jianghuPracticeSweepButtonUIController.Init(i + 1, list3.get_Item(i));
			jianghuPracticeSweepButtonUIController.EventOnSweepButtonClick += OnSweepButtonClick;
			m_sweepButtonCtrlList.Add(jianghuPracticeSweepButtonUIController);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		if (p1)
		{
			if (m_bgCtrl.AnimationState == null)
			{
				m_bgCtrl.Initialize(overwrite: false);
			}
			m_bgCtrl.AnimationState.SetAnimation(0, "idle1", loop: false);
			m_bgCtrl.AnimationState.AddAnimation(0, "idle2", loop: true, 0f);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetEnterUIProcess(int p1)
	{
		string p2 = ((m_enterStateCtrl.GetUIStateDescByName(p1.ToString()) != null) ? p1.ToString() : "1");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_enterStateCtrl, p2, p3: false, p4: true));
	}

	public void UpdateMenPaiEnter(bool p1)
	{
		int curSeasonID = SBSectHomeUIUtil.GetCurSeasonID();
		CommonUIStateController menpaiStateCtrl = m_menpaiStateCtrl;
		string p2;
		if (curSeasonID <= 0 || !SBSectHomeUIUtil.CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildSect, p2: false))
		{
			p2 = "Close";
		}
		else
		{
			p2 = (SBSectHomeUIUtil.IsOffSeason() ? "Show2" : "Show");
		}
		menpaiStateCtrl.SetToUIStateExtra(p2, p2: false, p1);
		if (p1)
		{
			SBSectHomeUIUtil.UpdateRedMark();
		}
	}

	public void UpdateSMatchActivity(bool p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchOPATShow);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(currServerTime) || iLBOperationalActivityBase._0024hke() <= currServerTime)
		{
			m_sMatchActivityStateCtrl.SetToUIStateExtra("Close", p2: false, p1);
			m_sMatchActivityRedPoint.SetActiveSafely(p2: false);
			return;
		}
		m_sMatchActivityStateCtrl.SetToUIStateExtra("Show", p2: false, p1);
		m_sMatchActivityTimeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_Common_Remain) + UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024hke() - currServerTime));
		if (p1)
		{
			m_sMatchActivityRedPoint.SetActiveSafely(p2: false);
			JianghuPracticeUtil.UpdateSMatchActivityRedPoint(() =>
			{
				m_sMatchActivityRedPoint.SetActiveSafely(p2: true);
			});
		}
	}

	public void UpdatePanel(List<int> p1, List<int> p2, List<int> p3, List<int> p4)
	{
		UpdateTop();
		for (int i = 0; i < m_storyItemList.Count; i++)
		{
			m_storyItemList.get_Item(i).UpdateItem(i + 1, p2.Contains(i + 1), p3.Contains(i + 1), p4.Contains(i + 1));
		}
		m_doorWithTearItemBtn.SetActiveSafely(FlopGameUtils.CheckFlopOpen(p1: false));
		m_main.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBao, p2: false));
		foreach (JianghuPracticeSweepButtonUIController sweepButtonCtrl in m_sweepButtonCtrlList)
		{
			sweepButtonCtrl.UpdateItem();
		}
	}

	public void UpdateFaBaoEnergyInfo(int p1)
	{
		m_faBaoEnergyActivityRoot.SetActiveSafely(p2: false);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024kke(currServerTime))
		{
			TimeSpan p2 = iLBOperationalActivityBase._0024hke() - currServerTime;
			for (int i = 0; i < m_storyItemList.Count; i++)
			{
				m_storyItemList.get_Item(i).UpdateFaBaoEnergyTime(p2);
			}
		}
	}

	public void UpdateTop()
	{
		m_currencyCtrl.Refresh();
	}

	public void HideSweepButton()
	{
		foreach (JianghuPracticeSweepButtonUIController sweepButtonCtrl in m_sweepButtonCtrlList)
		{
			sweepButtonCtrl.HideButton();
		}
	}

	private void OnStoryItemClick(int p1)
	{
		if (EventOnStoryItemClick != null)
		{
			EventOnStoryItemClick(p1);
		}
	}

	private void OnSweepButtonClick(int p1)
	{
		if (EventOnSweepButtonClick != null)
		{
			EventOnSweepButtonClick(p1);
		}
	}

	private void OnFaBaoEnergyDetailButtonClick(int p1, GameObject p2)
	{
		if (EventOnFaBaoEnergyDetailButtonClick != null)
		{
			EventOnFaBaoEnergyDetailButtonClick(p1, p2);
		}
	}
}
