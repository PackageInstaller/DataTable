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
		m_blueItemObj.SetActiveSafely(p2: false);
		m_goldItemObj.SetActiveSafely(p2: false);
		m_blueItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<JiuanghuSweepUnlockTipUIController>(m_unlockTipObj);
		m_unlockTipPool.Setup(m_unlockTipObj, m_unlockTipRoot);
		m_unlockTipObj.SetActiveSafely(p2: false);
		SetButtonClickListener("m_unlockTipShowButton", OnUnlockTipButtonClick);
		SetButtonClickListener("m_tipCloseButton", OnUnlockTipCloseButtonClick);
		m_exRewardProcessItemList.Clear();
		m_exRewardProcessItemList.AddRange(m_exRewardProcessRoot.GetChildren());
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_currencyCtrl.Init(0, null);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CliqueAccumulateCollectRewardShowDropId), list);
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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetSweepResultUIProcess(bool p1, bool p2)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, p2 ? "Other" : "OutGold", p3: false, p4: true));
	}

	public void UpdatePanel(CliqueChallengeCliqueType p1, int p2, bool p3, int p4 = 0)
	{
		m_resourceCtrl.UpdateAllCountText();
		m_energyText.text = ((p2 == 0) ? string.Empty : p2.ToString());
		m_energyGroup.SetActiveSafely(p2 != 0);
		CommonUIStateController titleStateCtrl = m_titleStateCtrl;
		string p5;
		if (p1 != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			int num = (int)p1;
			p5 = num.ToString();
		}
		else
		{
			p5 = "None";
		}
		titleStateCtrl.SetToUIStateExtra(p5);
		m_currencyCtrl.Refresh();
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.RefreshItem();
		}
		UpdateExRewardProcess(JianghuPracticeUtil.GetAccumulateCollectTimes(), p3);
		bool flag = JianghuPracticeUtil.IsCollectLimitOpen(2);
		m_collectExtRoot.SetActiveSafely(flag);
		if (flag)
		{
			m_collectExtText.SetTextSafely("+" + JianghuPracticeUtil.GetCollectExtraCount());
		}
		if (p4 > 0)
		{
			JianghuSweepRewardItemDummyUIController jianghuSweepRewardItemDummyUIController = m_sweepItemList.Find((JianghuSweepRewardItemDummyUIController jianghuSweepRewardItemDummyUIController2) => jianghuSweepRewardItemDummyUIController2.ItemId == p4);
			if (jianghuSweepRewardItemDummyUIController != null)
			{
				EventOnRewardItemClick?.Invoke(jianghuSweepRewardItemDummyUIController.SweepRewardItemCtrl);
			}
		}
	}

	public void InitPanel(List<int> p1)
	{
		CommonResourceGroupUIController.EType resourceType = JianghuPracticeUtil.GetResourceType(p1.get_Item(0));
		m_resourceCtrl.SetInfoList(new List<CommonResourceGroupUIController.ResourceInfo>
		{
			new CommonResourceGroupUIController.ResourceInfo
			{
				type = resourceType,
				root = m_sweepTimeRoot,
				countText = m_sweepTimeText
			}
		});
		m_addTimeButton.SetActiveSafely(p2: true);
		m_rewardItemStateCtrl.SetToUIStateExtra("Normal");
		m_unlockTipPool.Deactive();
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.SetActiveSafely(p2: false);
		}
		m_sweepButton.SetActiveSafely(p2: false);
		m_unlockTipStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
	}

	public void AddSweepItem(List<JianghuSweepItemInfo> p1)
	{
		int index = 0;
		List<JiuanghuSweepUnlockTipUIController> list = new List<JiuanghuSweepUnlockTipUIController>();
		for (; index < m_sweepItemList.Count && index < p1.Count; index++)
		{
			JianghuSweepItemInfo jianghuSweepItemInfo = p1.get_Item(index);
			m_sweepItemList.get_Item(index).SetActiveSafely(p2: true);
			m_sweepItemList.get_Item(index).UpdateItem(index, jianghuSweepItemInfo.ItemId, jianghuSweepItemInfo.GetCurStoryLevelItemCount(), jianghuSweepItemInfo.IsRare);
			if (jianghuSweepItemInfo is JianghuSweepItemInfoLinBao)
			{
				continue;
			}
			foreach (int story in p1.get_Item(index).StoryList)
			{
				if (!JianghuPracticeUtil.IsStoryCanShow(story))
				{
					continue;
				}
				JiuanghuSweepUnlockTipUIController jiuanghuSweepUnlockTipUIController = null;
				JiuanghuSweepUnlockTipUIController jiuanghuSweepUnlockTipUIController2 = list.Find((JiuanghuSweepUnlockTipUIController jiuanghuSweepUnlockTipUIController3) => jiuanghuSweepUnlockTipUIController3.ItemId == p1.get_Item(index).ItemId);
				if (jiuanghuSweepUnlockTipUIController2 == null || (jiuanghuSweepUnlockTipUIController2.NextUnlockLevel != -1 && p1.get_Item(index).GetNextUnlockLevel(story) != -1))
				{
					jiuanghuSweepUnlockTipUIController = m_unlockTipPool.Allocate();
					list.Add(jiuanghuSweepUnlockTipUIController);
				}
				else
				{
					if (jiuanghuSweepUnlockTipUIController2.NextUnlockLevel != -1 && p1.get_Item(index).GetNextUnlockLevel(story) == -1)
					{
						continue;
					}
					jiuanghuSweepUnlockTipUIController = jiuanghuSweepUnlockTipUIController2;
				}
				jiuanghuSweepUnlockTipUIController.UpdateItem(story, p1.get_Item(index).ItemId, p1.get_Item(index).GetItemCount(story), p1.get_Item(index).GetNextUnlockLevel(story));
			}
		}
	}

	public void UpdateCenterSweepItem(int p1, int p2, int p3, bool p4)
	{
		m_centerItemList.get_Item(0).UpdateItem(p1, p2, p3);
		foreach (JianghuSweepRewardItemDummyUIController sweepItem in m_sweepItemList)
		{
			sweepItem.SetItemSelected(p1);
		}
		m_sweepButton.SetActiveSafely(p2: true);
	}

	public UIProcess GetRewardItemShowOrHideUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_rewardItemStateCtrl, "Collect", p3: false, p4: true));
	}

	public void UpdateExRewardProcess(int p1, bool p2)
	{
		m_exRewardRoot.SetActiveSafely(p2);
		if (p2)
		{
			for (int i = 0; i < m_exRewardProcessItemList.Count; i++)
			{
				m_exRewardProcessItemList.get_Item(i).SetActiveSafely(i < p1);
			}
		}
	}

	private void OnRewardItemClick(UIControllerBase p1)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(p1);
		}
	}

	private void OnUnlockTipButtonClick(UIControllerBase p1)
	{
		UIStateDesc currentUIState = m_unlockTipStateCtrl.GetCurrentUIState();
		m_unlockTipStateCtrl.SetToUIStateExtra((currentUIState != null && currentUIState.StateName == "Show") ? "Close" : "Show");
	}

	private void OnUnlockTipCloseButtonClick(UIControllerBase p1)
	{
		m_unlockTipStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnCenterItemClick(UIControllerBase p1)
	{
		if (EventOnCenterItemClick != null)
		{
			EventOnCenterItemClick(p1);
		}
	}
}
