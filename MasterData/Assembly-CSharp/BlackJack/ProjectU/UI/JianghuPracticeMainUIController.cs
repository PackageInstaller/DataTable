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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		if (_1)
		{
			if (m_bgCtrl.AnimationState == null)
			{
				m_bgCtrl.Initialize(overwrite: false);
			}
			m_bgCtrl.AnimationState.SetAnimation(0, "idle1", loop: false);
			m_bgCtrl.AnimationState.AddAnimation(0, "idle2", loop: true, 0f);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetEnterUIProcess(int _1)
	{
		string text = ((m_enterStateCtrl.GetUIStateDescByName(_1.ToString()) != null) ? _1.ToString() : "1");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_enterStateCtrl, text, false, true));
	}

	public void UpdateMenPaiEnter(bool _1)
	{
		int curSeasonID = SBSectHomeUIUtil.GetCurSeasonID();
		CommonUIStateController menpaiStateCtrl = m_menpaiStateCtrl;
		string text;
		if (curSeasonID <= 0 || !SBSectHomeUIUtil.CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildSect, _1: false))
		{
			text = "Close";
		}
		else
		{
			text = (SBSectHomeUIUtil.IsOffSeason() ? "Show2" : "Show");
		}
		menpaiStateCtrl.SetToUIStateExtra(text, _1: false, _1);
		if (_1)
		{
			SBSectHomeUIUtil.UpdateRedMark();
		}
	}

	public void UpdateSMatchActivity(bool _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchOPATShow);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(currServerTime) || iLBOperationalActivityBase._0024sIe() <= currServerTime)
		{
			m_sMatchActivityStateCtrl.SetToUIStateExtra("Close", _1: false, _1);
			m_sMatchActivityRedPoint.SetActiveSafely(_1: false);
			return;
		}
		m_sMatchActivityStateCtrl.SetToUIStateExtra("Show", _1: false, _1);
		m_sMatchActivityTimeText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Common_Remain) + UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024sIe() - currServerTime));
		if (_1)
		{
			m_sMatchActivityRedPoint.SetActiveSafely(_1: false);
			JianghuPracticeUtil.UpdateSMatchActivityRedPoint(() =>
			{
				m_sMatchActivityRedPoint.SetActiveSafely(_1: true);
			});
		}
	}

	public void UpdatePanel(List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		UpdateTop();
		for (int i = 0; i < m_storyItemList.Count; i++)
		{
			m_storyItemList.get_Item(i).UpdateItem(i + 1, _1.Contains(i + 1), _1.Contains(i + 1), _1.Contains(i + 1));
		}
		m_doorWithTearItemBtn.SetActiveSafely(FlopGameUtils.CheckFlopOpen(_1: false));
		m_main.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBao, _1: false));
		foreach (JianghuPracticeSweepButtonUIController sweepButtonCtrl in m_sweepButtonCtrlList)
		{
			sweepButtonCtrl.UpdateItem();
		}
	}

	public void UpdateFaBaoEnergyInfo(int _1)
	{
		m_faBaoEnergyActivityRoot.SetActiveSafely(_1: false);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024vIe(currServerTime))
		{
			TimeSpan timeSpan = iLBOperationalActivityBase._0024sIe() - currServerTime;
			for (int i = 0; i < m_storyItemList.Count; i++)
			{
				m_storyItemList.get_Item(i).UpdateFaBaoEnergyTime(timeSpan);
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

	private void OnStoryItemClick(int _1)
	{
		if (EventOnStoryItemClick != null)
		{
			EventOnStoryItemClick(_1);
		}
	}

	private void OnSweepButtonClick(int _1)
	{
		if (EventOnSweepButtonClick != null)
		{
			EventOnSweepButtonClick(_1);
		}
	}

	private void OnFaBaoEnergyDetailButtonClick(int _1, GameObject _1)
	{
		if (EventOnFaBaoEnergyDetailButtonClick != null)
		{
			EventOnFaBaoEnergyDetailButtonClick(_1, _1);
		}
	}
}
