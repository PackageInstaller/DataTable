using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LostRewardRetrievalUIController : UIControllerBase
{
	private readonly int TriggerHour = ConfigDataLoader.Instance.GetConfigDataConfigableConst(558).Value;

	private PlayerLostRewardRetrievalInfo m_retrievalInfo;

	private Coroutine m_tickTimeCoroutine;

	private readonly List<BagItem> m_rewardList = new List<BagItem>();

	private readonly GameObjectPool<LostRewardRetrievalItemUIController> m_itemPool = new GameObjectPool<LostRewardRetrievalItemUIController>();

	[AutoBind("./Detail/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./Detail/PlayerCurrency/Crystal", AutoBindAttribute.InitState.NotInit, false)]
	public EmptyImage m_crystalEmptyImage;

	[AutoBind("./Detail/PlayerCurrency/Crystal/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_crystalAddObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/PromptText/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descDayText;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/PromptText/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTimeText;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/LeftGroup/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_freeRewardContainer;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/LeftGroup/ItemScrollView/Viewport/Content/Itemdummy", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardItem;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/RightGroup/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_payRewardContainer;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/LeftGroup/FreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_freeRetrievalButton;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/LeftGroup/FreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_freeButtonStateCtrl;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/RightGroup/PayButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_payRetrievalButton;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/RightGroup/PayButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_payButtonStateCtrl;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/RightGroup/PayButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_payCostIcon;

	[AutoBind("./Detail/MiddleGroup/InternalGroup/RightGroup/PayButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_payCostCount;

	public event Action EventOnNeedClose;

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_rewardItem, m_rewardItem.transform.parent.gameObject);
	}

	public void UpdateView()
	{
		m_retrievalInfo = GameStaticVar.gamePlayer._0024BED();
		if (m_retrievalInfo != null)
		{
			if (m_tickTimeCoroutine != null)
			{
				StopCoroutine(m_tickTimeCoroutine);
			}
			m_tickTimeCoroutine = StartCoroutine(TickTimeCoroutine());
			if (m_crystalEmptyImage != null)
			{
				bool flag = Singleton<GuideManager>.Instance == null || !Singleton<GuideManager>.Instance.isGuiding;
				m_crystalAddObj.SetActiveSafely(flag);
				m_crystalEmptyImage.raycastTarget = flag;
			}
			m_itemPool.Deactive();
			m_rewardList.Clear();
			IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024Vtd(_1: false);
			if (enumerable != null)
			{
				CommonLogicUtil.CovertDropIdsToBagItem(enumerable, m_rewardList);
			}
			int num = Math.Max(m_rewardList.Count, 6);
			for (int i = 0; i < num; i++)
			{
				BagItem bagItem = ((i < m_rewardList.Count) ? m_rewardList.get_Item(i) : null);
				m_itemPool.Allocate(out var _, m_freeRewardContainer).SetItemData(bagItem, m_retrievalInfo.CommonRetrieval);
			}
			m_rewardList.Clear();
			IEnumerable<int> enumerable2 = GameStaticVar.gamePlayer._0024Vtd(_1: true);
			if (enumerable2 != null)
			{
				CommonLogicUtil.CovertDropIdsToBagItem(enumerable2, m_rewardList);
			}
			num = Math.Max(m_rewardList.Count, 6);
			for (int j = 0; j < num; j++)
			{
				BagItem bagItem2 = ((j < m_rewardList.Count) ? m_rewardList.get_Item(j) : null);
				m_itemPool.Allocate(out var _, m_payRewardContainer).SetItemData(bagItem2, m_retrievalInfo.PaidRetrieval);
			}
			m_freeButtonStateCtrl.SetToUIStateExtra(m_retrievalInfo.CommonRetrieval ? "Gray" : "Normal", false, false);
			m_payButtonStateCtrl.SetToUIStateExtra(m_retrievalInfo.PaidRetrieval ? "Gray" : "Normal", false, false);
			ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(m_retrievalInfo.LostDayCount);
			if (configDataLostRewardRetrievalInfo != null)
			{
				UIUtility.SetItemIcon(m_payCostIcon, 2);
				m_payCostCount.text = configDataLostRewardRetrievalInfo.PayCount.ToString();
			}
		}
	}

	private IEnumerator TickTimeCoroutine()
	{
		while (true)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			TimeSpan timeSpan = m_retrievalInfo.TriggerTime.AddHours(TriggerHour) - currServerTime;
			if (timeSpan.TotalMilliseconds <= 0.0)
			{
				break;
			}
			m_descDayText.text = m_retrievalInfo.LostDayCount.ToString();
			m_descTimeText.text = $"{timeSpan.Days * 24 + timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
			yield return new WaitForSeconds(0.5f);
		}
		if (EventOnNeedClose != null)
		{
			EventOnNeedClose();
		}
	}
}
