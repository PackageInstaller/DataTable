using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeSweepUIController : UIControllerBase
{
	private List<JianghuSweepRewardItemDummyUIController> m_sweepItemList = new List<JianghuSweepRewardItemDummyUIController>();

	private List<JianghuSweepRewardItemUIController> m_centerItemList = new List<JianghuSweepRewardItemUIController>();

	private GameObjectPool<JiuanghuSweepUnlockTipUIController> m_unlockTipPool = new GameObjectPool<JiuanghuSweepUnlockTipUIController>();

	private List<GameObject> m_exRewardProcessItemList = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardItemStateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./PlayerCurrency/Time", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepTimeRoot;

	[AutoBind("./PlayerCurrency/Time/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTimeText;

	[AutoBind("./Detail/SpiritualWay ", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./Detail/Centre", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerItemRoot;

	[AutoBind("./Tip/MainRoot/PropertyGroup/ScrollRect/ViewPort/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTipObj;

	[AutoBind("./Tip/MainRoot/PropertyGroup/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTipRoot;

	[AutoBind("./Detail/UnitingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/UnitingButton/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Tip/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unlockTipShowButton;

	[AutoBind("./Tip", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockTipStateCtrl;

	[AutoBind("./Detail/SpiritualWay /ItemDummy1/ItemBlue", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_blueItemObj;

	[AutoBind("./Detail/SpiritualWay /ItemDummy4/ItemGold", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goldItemObj;

	[AutoBind("./Tip/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipCloseButton;

	[AutoBind("./Detail/ItemBig/ImageLineLightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exRewardProcessRoot;

	[AutoBind("./Detail/ItemBig/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exRewardButton;

	[AutoBind("./PlayerCurrency/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addTimeButton;

	public bool IsSkipChangeShow { get; set; }

	public event Action<UIControllerBase> EventOnRewardItemClick;

	public event Action<UIControllerBase> EventOnCenterItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(m_blueItemObj);
		GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(m_goldItemObj);
		foreach (GameObject child in m_rewardItemRoot.GetChildren())
		{
			if (child.transform.name.Contains("ItemDummy"))
			{
				JianghuSweepRewardItemDummyUIController jianghuSweepRewardItemDummyUIController = child.AddComponent<JianghuSweepRewardItemDummyUIController>();
				jianghuSweepRewardItemDummyUIController.Init(m_blueItemObj, m_goldItemObj, OnRewardItemClick);
				m_sweepItemList.Add(jianghuSweepRewardItemDummyUIController);
			}
		}
		foreach (GameObject child2 in m_centerItemRoot.GetChildren())
		{
			JianghuSweepRewardItemUIController jianghuSweepRewardItemUIController = GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(child2);
			m_centerItemList.Add(jianghuSweepRewardItemUIController);
			jianghuSweepRewardItemUIController.SetButtonClickListener("m_button", OnCenterItemClick);
		}
		m_blueItemObj.SetActiveSafely(_1: false);
		m_goldItemObj.SetActiveSafely(_1: false);
		m_blueItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<JiuanghuSweepUnlockTipUIController>(m_unlockTipObj);
		m_unlockTipPool.Setup(m_unlockTipObj, m_unlockTipRoot);
		m_unlockTipObj.SetActiveSafely(_1: false);
		SetButtonClickListener("m_unlockTipShowButton", OnUnlockTipButtonClick);
		SetButtonClickListener("m_tipCloseButton", OnUnlockTipCloseButtonClick);
		m_exRewardProcessItemList.Clear();
		m_exRewardProcessItemList.AddRange(m_exRewardProcessRoot.GetChildren());
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetSweepResultUIProcess(bool _1, bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, _1 ? "Other" : (_1 ? "OutGold" : "OutBlue"), false, true));
	}

	public void UpdatePanel(int _1, bool _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		m_energyText.text = ((configDataCliqueChallengeLevelInfo != null) ? configDataCliqueChallengeLevelInfo.SweepEnergyCost.ToString() : string.Empty);
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.RefreshItem();
		}
		UpdateExRewardProcess(JianghuPracticeUtil.GetAccumulateSweepTimes(), _1);
	}

	public void ClearPanel()
	{
		m_rewardItemStateCtrl.SetToUIStateExtra("Normal");
		m_unlockTipPool.Deactive();
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.SetActiveSafely(_1: false);
		}
		m_sweepButton.SetActiveSafely(_1: false);
		m_unlockTipStateCtrl.SetToUIStateExtra("Close");
	}

	public void AddSweepItem(List<JianghuSweepItemInfo> _1)
	{
		for (int i = 0; i < m_sweepItemList.Count && i < _1.Count; i++)
		{
			JianghuSweepItemInfo jianghuSweepItemInfo = _1.get_Item(i);
			m_sweepItemList.get_Item(i).SetActiveSafely(_1: true);
			m_sweepItemList.get_Item(i).UpdateItem(i, jianghuSweepItemInfo.ItemId, jianghuSweepItemInfo.GetCurStoryLevelItemCount(), jianghuSweepItemInfo.IsRare);
			foreach (int story in _1.get_Item(i).StoryList)
			{
				m_unlockTipPool.Allocate().UpdateItem(story, _1.get_Item(i).ItemId, _1.get_Item(i).GetItemCount(story), _1.get_Item(i).GetNextUnlockLevel(story));
			}
		}
	}

	public void UpdateCenterSweepItem(int _1, int _1, int _1, bool _1)
	{
		m_centerItemList.get_Item(_1 ? 1 : 0).UpdateItem(_1, _1, _1);
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.SetItemSelected(_1);
		}
		m_sweepButton.SetActiveSafely(_1: true);
	}

	public UIProcess GetRewardItemShowOrHideUIProcess(bool _1)
	{
		string text = (_1 ? "Gold" : "Blue");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, text + "Ani+Stay", false, true));
	}

	public void UpdateExRewardProcess(int _1, bool _1)
	{
		m_exRewardProcessRoot.SetActiveSafely(_1);
		if (_1)
		{
			for (int i = 0; i < m_exRewardProcessItemList.Count; i++)
			{
				m_exRewardProcessItemList.get_Item(i).SetActiveSafely(i < _1);
			}
		}
	}

	private void OnRewardItemClick(UIControllerBase _1)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(_1);
		}
	}

	private void OnUnlockTipButtonClick(UIControllerBase _1)
	{
		UIStateDesc currentUIState = m_unlockTipStateCtrl.GetCurrentUIState();
		m_unlockTipStateCtrl.SetToUIStateExtra((currentUIState != null && currentUIState.StateName == "Show") ? "Close" : "Show");
	}

	private void OnUnlockTipCloseButtonClick(UIControllerBase _1)
	{
		m_unlockTipStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnCenterItemClick(UIControllerBase _1)
	{
		if (EventOnCenterItemClick != null)
		{
			EventOnCenterItemClick(_1);
		}
	}
}
