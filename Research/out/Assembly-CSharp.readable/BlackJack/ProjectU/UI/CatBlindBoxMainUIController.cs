using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatBlindBoxMainUIController : UIControllerBase
{
	private class BigPrizeItemGroup
	{
		private CatBoxGiftItemUIController[] m_ctrls;

		public BigPrizeItemGroup(params GameObject[] p1)
		{
			m_ctrls = new CatBoxGiftItemUIController[p1.Length];
			for (int i = 0; i < p1.Length; i++)
			{
				CatBoxGiftItemUIController catBoxGiftItemUIController = GameObjectUtility.AddControllerToGameObject<CatBoxGiftItemUIController>(p1[i]);
				m_ctrls[i] = catBoxGiftItemUIController;
			}
		}

		public void FillPrizeItems(IEnumerable<CatBoxRewardItem> p1)
		{
			CatBoxRewardItem[] array = p1.OrderByDescending((CatBoxRewardItem catBoxRewardItem) => catBoxRewardItem.IsGrandPrize).ToArray();
			for (int num = 0; num < m_ctrls.Length; num++)
			{
				if (num < array.Length)
				{
					m_ctrls[num].SetActiveSafely(p2: true);
					m_ctrls[num].FillRewardItemInfo(array[num]);
					GameObject go = m_ctrls[num].gameObject;
					m_ctrls[num].ActionOnItemClick = (BagItem bagItem) =>
					{
						CommonItemIconUIController.ShowDefaultItemClickDesc(bagItem.m_type, bagItem.m_itemId, go);
					};
				}
				else
				{
					m_ctrls[num].SetActiveSafely(p2: false);
				}
			}
		}
	}

	public Action ActionOnClose;

	public Action<int> ActionOnDrawCard;

	public Action<int, NavigateType> ActionOnRewardPreview;

	public Action<int, NavigateType> ActionOnRewardRecord;

	public Action<int> ActionOnSwitchRewardPool;

	public Action<int> ActionOnCostItemClick;

	private const int m_batchRewardCount = 9;

	private int[] m_prizePoolIds;

	private PrizePoolInfo m_currentPoolInfo;

	private BigPrizeItemGroup m_bigPrizeItemGroup;

	private CatBoxCountSlideUIController m_countSliderCtrl;

	private CatBoxCurrencyController m_currencyCtrl;

	private GameObjectPool<CommonItemIconUIController> m_rewardsPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/BoxDetail/CenterPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_drawEffectState;

	[AutoBind("./Root/BoxDetail/BoxBoard", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardBoxState;

	[AutoBind("./Root/BoxDetail/RopeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ropeGroupState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/CenterGift/RopeGroup5/ItemGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftCenter;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/LeftTopGift/RopeGroup1/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftLeftTop;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/LeftBottomGift/RopeGroup2/ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftLeftBottom;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/RightTopGift/RopeGroup/ItemGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftRightTop;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/RightBottomGift/RopeGroup4/ItemGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftRightBottom;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/CenterGift/RopeGroup5/CurrencyBoard", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_topCenterCurrencyBtn;

	[AutoBind("./Root/BoxDetail/BoxBoard/Mask/CenterGift/RopeGroup5/CurrencyBoard/LeftNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topCenterCurrencyRemain;

	[AutoBind("./Root/BoxDetail/BottomBox/CenterBottomFrame", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countSliderObj;

	[AutoBind("./Root/BoxDetail/BottomBox/FrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_drawCardBarState;

	[AutoBind("./Root/BoxDetail/BottomBox/FrameGroup/DrawCardPanel/DrawCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_drawCardBtn;

	[AutoBind("./Root/BoxDetail/BottomBox/FrameGroup/DrawCardPanel/DrawCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_drawCardBtnState;

	[AutoBind("./Root/BoxDetail/BottomBox/SideLightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_drawBtnLightState;

	[AutoBind("./Root/ButtonGroup/RewarPondButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPreviewBtn;

	[AutoBind("./Root/ButtonGroup/RewardRecoedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardRecordBtn;

	[AutoBind("./Root/BoxDetail/RopeGroup/Mask/Rope1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ropeState;

	[AutoBind("./Root/BoxDetail/RopeGroup/Mask/Rope1/Rope2Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_ropeGroup;

	[AutoBind("./Root/BoxDetail/BottomBox/FrameGroup/RandomBox/ElementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardBarState;

	[AutoBind("./Root/BoxDetail/BottomBox/FrameGroup/RandomBox/ElementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./Root/BoxDetail/BottomBox/FrameGroup/RandomBox/ElementGroup/CatBoxItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemPrefab;

	[AutoBind("./Root/BoxDetail/TopFrameGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_poolTitleText;

	[AutoBind("./Root/BoxDetail/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardsPool.Setup(m_rewardItemPrefab, m_rewardItemRoot);
		m_rewardItemPrefab.SetActiveSafely(p2: false);
		m_backBtn.AddClickListener(OnClose);
		m_drawCardBtn.AddClickListener(OnDrawPrizeBtnClick);
		m_rewardPreviewBtn.AddClickListener(OnRewardPreviewBtnClick);
		m_rewardRecordBtn.AddClickListener(OnRewardRecordClick);
		m_topCenterCurrencyBtn.AddClickListener(OnRewardPreviewBtnClick);
		m_bigPrizeItemGroup = new BigPrizeItemGroup(m_giftCenter, m_giftLeftTop, m_giftRightTop, m_giftLeftBottom, m_giftRightBottom);
		m_countSliderCtrl = GameObjectUtility.AddControllerToGameObject<CatBoxCountSlideUIController>(m_countSliderObj);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CatBoxCurrencyController>(m_currencyObj);
		m_currencyCtrl.AvtionOnCostItemClick = OnCostItemClick;
		for (int i = 0; i < m_ropeGroup.childCount; i++)
		{
			int ropeIdx = i;
			m_ropeGroup.GetChild(i).GetComponent<ButtonEx>().AddClickListener(() =>
			{
				OnRopeClick(ropeIdx);
			});
		}
	}

	public void Close(Action p1)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public UIProcess GetShowProcess(PrizePoolManager p1, bool p2)
	{
		CustomUIProcess customUIProcess = UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			RefreshTopBottomInfo(p1);
			m_currencyCtrl.FillContent(p1.CostItem);
			m_bigPrizeItemGroup.FillPrizeItems(p1.CurrentPoolInfo.BigRewardItems);
			m_countSliderCtrl.UpdateContent(p1.CostItem, p1.MaxDrawTimesOnce, p1.RemainPrizeAmount);
			action?.Invoke(obj: true);
		});
		if (p2)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_drawEffectState, "Close", p3: true);
			UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_mainState, "Show");
			CommonUIStateEffectProcess p3 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo, uIPlayingEffectInfo2);
			customUIProcess.AddChild(p3);
		}
		else
		{
			UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_drawEffectState, "Show", p3: true);
			CommonUIStateEffectProcess p4 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo3);
			customUIProcess.AddChild(p4);
			UIPlayingEffectInfo uIPlayingEffectInfo4 = new UIPlayingEffectInfo(m_drawEffectState, "Close");
			UIPlayingEffectInfo uIPlayingEffectInfo5 = new UIPlayingEffectInfo(m_rewardBoxState, "Show", p3: true);
			CommonUIStateEffectProcess p5 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo4, uIPlayingEffectInfo5);
			UIPlayingEffectInfo uIPlayingEffectInfo6 = new UIPlayingEffectInfo(m_drawCardBarState, "DrawCardPanel", p3: false, p4: true);
			CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo6);
			commonUIStateEffectProcess.AddChild(p5);
			customUIProcess.AddChild(commonUIStateEffectProcess);
		}
		CustomUIProcess p6 = UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p7) =>
		{
			RefreshRopeState(p1);
			m_ropeGroupState.SetToUIStateExtra("Drop", p2: false, p3: true, p7);
		});
		customUIProcess.AddChild(p6);
		return customUIProcess;
	}

	public CommonUIStateEffectProcess GetDrawProcess(List<BagItem> p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rewardBoxState, "Close", p3: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_drawEffectState, "Show", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_drawCardBarState, "RandomBox", p3: false, p4: true);
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo2, uIPlayingEffectInfo, uIPlayingEffectInfo3);
		int num;
		for (int i = 0; i < p1.Count; i += num)
		{
			num = Math.Min(9, p1.Count - i);
			if (num <= 0)
			{
				break;
			}
			List<BagItem> batchRewards = p1.GetRange(i, num);
			CustomUIProcess p2 = new CustomUIProcess((Action<bool> action) =>
			{
				m_rewardsPool.Deactive();
				foreach (BagItem item in batchRewards)
				{
					CommonItemIconUIController commonItemIconUIController = m_rewardsPool.Allocate();
					commonItemIconUIController.SetItemInfo(item);
					GameObjectUtility.AddControllerToGameObject<CatBoxRewardIconItemController>(commonItemIconUIController.gameObject).SetToHold();
				}
				action?.Invoke(obj: true);
			}, UIProcess.ProcessExecMode.Serial);
			commonUIStateEffectProcess.AddChild(p2);
			UIPlayingEffectInfo uIPlayingEffectInfo4 = new UIPlayingEffectInfo(m_rewardBarState, "In", p3: false, p4: true);
			CommonUIStateEffectProcess p3 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo4);
			commonUIStateEffectProcess.AddChild(p3);
			CustomUIProcess p4 = UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
			{
				IEnumerable<CatBoxRewardIconItemController> ctrls = from catBoxRewardIconItemController in m_rewardItemRoot.GetComponentsInChildren<CatBoxRewardIconItemController>()
					where catBoxRewardIconItemController.isActiveAndEnabled
					select catBoxRewardIconItemController;
				int endCount = 0;
				foreach (CatBoxRewardIconItemController item2 in ctrls)
				{
					item2.PlayShowCloseProcess((bool flag) =>
					{
						endCount++;
						if (endCount >= ctrls.Count() && action != null)
						{
							action(obj: true);
						}
					});
				}
			});
			commonUIStateEffectProcess.AddChild(p4);
			UIPlayingEffectInfo uIPlayingEffectInfo5 = new UIPlayingEffectInfo(m_rewardBarState, "Out", p3: false, p4: true);
			CommonUIStateEffectProcess p5 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo5);
			commonUIStateEffectProcess.AddChild(p5);
		}
		return commonUIStateEffectProcess;
	}

	public UIProcess GetSwitchProcess(PrizePoolManager p1)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = new CommonUIStateEffectProcess(new UIPlayingEffectInfo(m_rewardBoxState, "Close"), UIProcess.ProcessExecMode.Serial);
		CustomUIProcess p2 = new CustomUIProcess((Action<bool> action) =>
		{
			RefreshTopBottomInfo(p1);
			m_currencyCtrl.FillContent(p1.CostItem);
			m_bigPrizeItemGroup.FillPrizeItems(p1.CurrentPoolInfo.BigRewardItems);
			m_countSliderCtrl.UpdateContent(p1.CostItem, p1.MaxDrawTimesOnce, p1.RemainPrizeAmount);
			action?.Invoke(obj: true);
		}, UIProcess.ProcessExecMode.Serial);
		commonUIStateEffectProcess.AddChild(p2);
		CommonUIStateEffectProcess p3 = new CommonUIStateEffectProcess(new UIPlayingEffectInfo(m_rewardBoxState, "Show"), UIProcess.ProcessExecMode.Serial);
		commonUIStateEffectProcess.AddChild(p3);
		CustomUIProcess p4 = new CustomUIProcess((Action<bool> p5) =>
		{
			RefreshRopeState(p1);
			m_ropeGroupState.SetToUIStateExtra("Drop", p2: false, p3: true, p5);
		}, UIProcess.ProcessExecMode.Parallel);
		commonUIStateEffectProcess.AddChild(p4);
		return commonUIStateEffectProcess;
	}

	private void RefreshRopeState(PrizePoolManager p1)
	{
		m_prizePoolIds = p1.LinkedPoolInfos.Select((PrizePoolInfo prizePoolInfo) => prizePoolInfo.PoolId).ToArray();
		m_ropeState.SetActiveSafely(p2: true);
		for (int num = 0; num < m_ropeGroup.childCount; num++)
		{
			Transform child = m_ropeGroup.GetChild(num);
			if (num >= m_prizePoolIds.Length)
			{
				child.SetActiveSafely(p2: false);
				continue;
			}
			child.SetActiveSafely(p2: true);
			child.GetComponent<CommonUIStateController>().SetToUIStateExtra((p1.CurrentPoolInfo.PoolId == m_prizePoolIds[num]) ? "SelectedImage" : "Unselected");
		}
	}

	private void OnRopeClick(int p1)
	{
		if (m_prizePoolIds == null || p1 >= m_prizePoolIds.Length)
		{
			Debug.LogError("childIdx ", p1, " out of m_prizePoolIds.Length");
		}
		else if (ActionOnSwitchRewardPool != null)
		{
			ActionOnSwitchRewardPool(m_prizePoolIds[p1]);
		}
	}

	private void RefreshTopBottomInfo(PrizePoolManager p1)
	{
		m_currentPoolInfo = p1.CurrentPoolInfo;
		string p2 = ConfigDataUtils._0024Shb(p1.CurrentPoolInfo.ConfigDataPrizePoolInfo.RemarkStrKey);
		m_poolTitleText.SetTextSafely(p2);
		m_drawCardBtnState.SetToUIStateExtra((p1.RemainPrizeAmount > 0) ? "Normal" : "Gray");
		m_topCenterCurrencyRemain.SetTextSafely(p1.CurrentPoolInfo.RemainLittlePrizeAmount);
	}

	private void OnClose()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose();
		}
	}

	private void OnDrawPrizeBtnClick()
	{
		if (!m_currentPoolInfo.IsOpened)
		{
			TipWindowUITask.ShowTipWindow(11302, TipWindowUITask.TipType.Normal);
		}
		else if (!m_currentPoolInfo.IsUnlocked)
		{
			TipWindowUITask.ShowTipWindow(11306, TipWindowUITask.TipType.Normal);
		}
		else if (m_currentPoolInfo.RemainPrizeAmount <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatBoxCurrentPrizePoolEmpty);
		}
		else if (m_countSliderCtrl.SelectCount <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatBoxMinimumLimit);
		}
		else if (ActionOnDrawCard != null)
		{
			ActionOnDrawCard(m_countSliderCtrl.SelectCount);
		}
	}

	private void OnRewardPreviewBtnClick()
	{
		if (ActionOnRewardPreview != null)
		{
			ActionOnRewardPreview(m_currentPoolInfo.PoolId, NavigateType.Curr);
		}
	}

	private void OnRewardRecordClick()
	{
		if (ActionOnRewardRecord != null)
		{
			ActionOnRewardRecord(m_currentPoolInfo.PoolId, NavigateType.Curr);
		}
	}

	private void OnCostItemClick(int p1)
	{
		if (ActionOnCostItemClick != null)
		{
			ActionOnCostItemClick(p1);
		}
	}
}
