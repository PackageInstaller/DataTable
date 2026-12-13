using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeCollectUIController : UIControllerBase
{
	private CommonCurrencyItemsUIController m_currencyCtrl;

	private List<JianghuSweepRewardItemDummyUIController> m_sweepItemList = new List<JianghuSweepRewardItemDummyUIController>();

	private GameObjectPool<JiuanghuSweepUnlockTipUIController> m_unlockTipPool = new GameObjectPool<JiuanghuSweepUnlockTipUIController>();

	private List<GameObject> m_exRewardProcessItemList = new List<GameObject>();

	private List<JianghuSweepRewardItemUIController> m_centerItemList = new List<JianghuSweepRewardItemUIController>();

	private CommonResourceGroupUIController m_resourceCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardItemStateCtrl;

	[AutoBind("./Detail/IconDetail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency/Time", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sweepTimeRoot;

	[AutoBind("./PlayerCurrency/Time/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTimeText;

	[AutoBind("./Detail/SpiritualWay", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./Tip/MainRoot/PropertyGroup/ScrollRect/ViewPort/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTipObj;

	[AutoBind("./Tip/MainRoot/PropertyGroup/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTipRoot;

	[AutoBind("./Detail/UnitingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/UnitingButton/EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Detail/UnitingButton/EngryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyGroup;

	[AutoBind("./Tip/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unlockTipShowButton;

	[AutoBind("./Tip", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockTipStateCtrl;

	[AutoBind("./Detail/Prefab/ItemBlue", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_blueItemObj;

	[AutoBind("./Detail/Prefab/ItemGold", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goldItemObj;

	[AutoBind("./Tip/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipCloseButton;

	[AutoBind("./Detail/ItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exRewardRoot;

	[AutoBind("./Detail/ItemBig/ImageLineLightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exRewardProcessRoot;

	[AutoBind("./Detail/ItemBig/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exRewardButton;

	[AutoBind("./PlayerCurrency/Time/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addTimeButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./Detail/ItemBig/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_exRewardImage;

	[AutoBind("./Detail/ItemBig/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_exRewardNumText;

	[AutoBind("./Detail/Centre", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerItemRoot;

	[AutoBind("./PlayerCurrency/HighTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_collectExtRoot;

	[AutoBind("./PlayerCurrency/HighTip/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_collectExtText;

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
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_currencyCtrl.Init(0, null);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CliqueAccumulateCollectRewardShowDropId), list);
		ItemInfo itemInfo = ((list.Count > 0) ? list.get_Item(0) : null);
		if (itemInfo != null)
		{
			UIUtility.SetItemIcon(m_exRewardImage, itemInfo.ItemId, itemInfo.ItemType);
			m_exRewardNumText.text = itemInfo.Count.ToString();
		}
		foreach (GameObject child2 in m_centerItemRoot.GetChildren())
		{
			JianghuSweepRewardItemUIController jianghuSweepRewardItemUIController = GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(child2);
			m_centerItemList.Add(jianghuSweepRewardItemUIController);
			jianghuSweepRewardItemUIController.SetButtonClickListener("m_button", OnCenterItemClick);
		}
		m_resourceCtrl = m_playerCurrencyRoot.AddComponent<CommonResourceGroupUIController>();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetSweepResultUIProcess(bool _1, bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, _1 ? "Other" : "OutGold", false, true));
	}

	public void UpdatePanel(CliqueChallengeCliqueType _1, int _1, bool _1, int _1 = 0)
	{
		m_resourceCtrl.UpdateAllCountText();
		m_energyText.text = ((_1 == 0) ? string.Empty : _1.ToString());
		m_energyGroup.SetActiveSafely(_1 != 0);
		CommonUIStateController titleStateCtrl = m_titleStateCtrl;
		string text;
		if (_1 != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			int num = (int)_1;
			text = num.ToString();
		}
		else
		{
			text = "None";
		}
		titleStateCtrl.SetToUIStateExtra(text);
		m_currencyCtrl.Refresh();
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.RefreshItem();
		}
		UpdateExRewardProcess(JianghuPracticeUtil.GetAccumulateCollectTimes(), _1);
		bool flag = JianghuPracticeUtil.IsCollectLimitOpen(2);
		m_collectExtRoot.SetActiveSafely(flag);
		if (flag)
		{
			m_collectExtText.SetTextSafely("+" + JianghuPracticeUtil.GetCollectExtraCount());
		}
		if (_1 > 0)
		{
			JianghuSweepRewardItemDummyUIController jianghuSweepRewardItemDummyUIController = m_sweepItemList.Find((JianghuSweepRewardItemDummyUIController jianghuSweepRewardItemDummyUIController2) => jianghuSweepRewardItemDummyUIController2.ItemId == _1);
			if (jianghuSweepRewardItemDummyUIController != null)
			{
				EventOnRewardItemClick?.Invoke(jianghuSweepRewardItemDummyUIController.SweepRewardItemCtrl);
			}
		}
	}

	public void InitPanel(List<int> _1)
	{
		CommonResourceGroupUIController.EType resourceType = JianghuPracticeUtil.GetResourceType(_1.get_Item(0));
		m_resourceCtrl.SetInfoList(new List<CommonResourceGroupUIController.ResourceInfo>
		{
			new CommonResourceGroupUIController.ResourceInfo
			{
				type = resourceType,
				root = m_sweepTimeRoot,
				countText = m_sweepTimeText
			}
		});
		m_addTimeButton.SetActiveSafely(_1: true);
		m_rewardItemStateCtrl.SetToUIStateExtra("Normal");
		m_unlockTipPool.Deactive();
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.SetActiveSafely(_1: false);
		}
		m_sweepButton.SetActiveSafely(_1: false);
		m_unlockTipStateCtrl.SetToUIStateExtra("Close", true, false);
	}

	public void AddSweepItem(List<JianghuSweepItemInfo> _1)
	{
		int index = 0;
		List<JiuanghuSweepUnlockTipUIController> list = new List<JiuanghuSweepUnlockTipUIController>();
		for (; index < m_sweepItemList.Count && index < _1.Count; index++)
		{
			JianghuSweepItemInfo jianghuSweepItemInfo = _1.get_Item(index);
			m_sweepItemList.get_Item(index).SetActiveSafely(_1: true);
			m_sweepItemList.get_Item(index).UpdateItem(index, jianghuSweepItemInfo.ItemId, jianghuSweepItemInfo.GetCurStoryLevelItemCount(), jianghuSweepItemInfo.IsRare);
			if (jianghuSweepItemInfo is JianghuSweepItemInfoLinBao)
			{
				continue;
			}
			foreach (int story in _1.get_Item(index).StoryList)
			{
				if (!JianghuPracticeUtil.IsStoryCanShow(story))
				{
					continue;
				}
				JiuanghuSweepUnlockTipUIController jiuanghuSweepUnlockTipUIController = null;
				JiuanghuSweepUnlockTipUIController jiuanghuSweepUnlockTipUIController2 = list.Find((JiuanghuSweepUnlockTipUIController jiuanghuSweepUnlockTipUIController3) => jiuanghuSweepUnlockTipUIController3.ItemId == _1.get_Item(index).ItemId);
				if (jiuanghuSweepUnlockTipUIController2 == null || (jiuanghuSweepUnlockTipUIController2.NextUnlockLevel != -1 && _1.get_Item(index).GetNextUnlockLevel(story) != -1))
				{
					jiuanghuSweepUnlockTipUIController = m_unlockTipPool.Allocate();
					list.Add(jiuanghuSweepUnlockTipUIController);
				}
				else
				{
					if (jiuanghuSweepUnlockTipUIController2.NextUnlockLevel != -1 && _1.get_Item(index).GetNextUnlockLevel(story) == -1)
					{
						continue;
					}
					jiuanghuSweepUnlockTipUIController = jiuanghuSweepUnlockTipUIController2;
				}
				jiuanghuSweepUnlockTipUIController.UpdateItem(story, _1.get_Item(index).ItemId, _1.get_Item(index).GetItemCount(story), _1.get_Item(index).GetNextUnlockLevel(story));
			}
		}
	}

	public void UpdateCenterSweepItem(int _1, int _1, int _1, bool _1)
	{
		m_centerItemList.get_Item(0).UpdateItem(_1, _1, _1);
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.SetItemSelected(_1);
		}
		m_sweepButton.SetActiveSafely(_1: true);
	}

	public UIProcess GetRewardItemShowOrHideUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, "Collect", false, true));
	}

	public void UpdateExRewardProcess(int _1, bool _1)
	{
		m_exRewardRoot.SetActiveSafely(_1);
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
