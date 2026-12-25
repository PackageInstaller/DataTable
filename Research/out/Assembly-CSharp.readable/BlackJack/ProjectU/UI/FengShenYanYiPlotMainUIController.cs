using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenYanYiPlotMainUIController : UIControllerBase
{
	public class CoroutineCancellationTokenSource
	{
		private CoroutineCancellationToken m_token = new CoroutineCancellationToken();

		public CoroutineCancellationToken Token => m_token;

		public void Cancel()
		{
			m_token.IsCanceled = true;
			m_token = new CoroutineCancellationToken();
		}
	}

	public class CoroutineCancellationToken
	{
		public bool IsCanceled { get; set; }
	}

	private int m_currentChapterNum;

	private GameObjectPool<FengShenYanYiPlotMainUIChapterItemController> m_chapterItemPool = new GameObjectPool<FengShenYanYiPlotMainUIChapterItemController>();

	private List<FengShenYanYiPlotMainUIChapterItemController> m_chapterItemCtrlList = new List<FengShenYanYiPlotMainUIChapterItemController>();

	private List<CommonItemIconUIController> m_dropItemCtrlList = new List<CommonItemIconUIController>();

	private List<ConfigDataUnrealSeaInfo> m_unrealSeaInfoList = new List<ConfigDataUnrealSeaInfo>();

	private FengShenYanYiPlotMainUIChapterItemController m_currentChapterItemCtrl;

	private int m_levelID;

	private bool m_isTipsShow;

	private CoroutineCancellationTokenSource m_cts = new CoroutineCancellationTokenSource();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shopButton;

	[AutoBind("./Root/ShopButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleButton;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hungryText;

	[AutoBind("./Root/RightGroup/DescribeGroup/TopicText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterNumText;

	[AutoBind("./Root/RightGroup/DescribeGroup/BigTopicText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterNameText;

	[AutoBind("./Root/RightGroup/DescribeScrollView/Viewport/Content/ContentGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterDescText;

	[AutoBind("./Root/RightGroup/DescribeScrollView/Viewport/Content/ContentGroup1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleWinConditionText;

	[AutoBind("./Root/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipsUIController;

	[AutoBind("./Root/TextGroup/Text2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tip1;

	[AutoBind("./Root/TextGroup/Text1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tip2;

	[AutoBind("./Root/RightGroup/DescribeScrollView/Viewport/Content/ItemJiangLiGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroup;

	[AutoBind("./Root/LowerLeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelContent;

	[AutoBind("./Root/LowerLeftGroup/ScrollView/Viewport/Content/ChapterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapterItemGO;

	[AutoBind("./Root/CardButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_cardButton;

	[AutoBind("./Root/CardButton/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cardBtnText;

	public event Action<int> EventOnLevelButtonClick;

	public event Action<ConfigDataUnrealSeaLevelInfo> EventOnBattleStartButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLevelButtons();
		InitRewardItems();
		SetButtonClickListener("m_battleButton", OnBattleStartButtonClick);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		m_levelID = p1;
		m_unrealSeaInfoList = FengShenYanYiPlotUtil.GetAllUnrealSeaInfos();
		int p2 = (m_currentChapterNum = GetCurrentChapterNum());
		UpdateChapterButtons();
		ChooseChapter(p2);
		ScrollToCurrentChapter();
		UpdateLevelInfo();
		UpdateTips();
		UpdateSummonBtn();
	}

	public void ChooseChapter(int p1, bool p2 = false)
	{
		if (m_currentChapterNum != p1)
		{
			FengShenYanYiPlotMainUIChapterItemController fengShenYanYiPlotMainUIChapterItemController = m_chapterItemCtrlList.get_Item(p1 - 1);
			fengShenYanYiPlotMainUIChapterItemController.SetChapterUIState("Light");
			m_currentChapterItemCtrl.SetChapterUIState("Common");
			m_currentChapterItemCtrl = fengShenYanYiPlotMainUIChapterItemController;
			m_currentChapterNum = p1;
			UpdateLevelInfo();
			m_isTipsShow = false;
			if (p2)
			{
				m_cts.Cancel();
				UpdateTips();
			}
			if (EventOnLevelButtonClick != null)
			{
				EventOnLevelButtonClick(p1);
			}
		}
	}

	public int GetCurrentChapterNum()
	{
		int num = 1;
		if (m_levelID != 0)
		{
			return FengShenYanYiPlotUtil.GetLevelNumByID(m_levelID);
		}
		m_currentChapterItemCtrl = m_chapterItemCtrlList.get_Item(num - 1);
		return num;
	}

	public void ShowTips()
	{
		if (!m_isTipsShow)
		{
			m_isTipsShow = true;
			int iD = m_unrealSeaInfoList.get_Item(m_currentChapterNum - 1).ID;
			ConfigDataFengShenStoreUIComplement configDataFengShenStoreUIComplement = ConfigDataLoader.Instance.GetConfigDataFengShenStoreUIComplement(iD);
			string p = ConfigDataUtils._0024Shb(configDataFengShenStoreUIComplement.TipsStrKey);
			float showTime = configDataFengShenStoreUIComplement.ShowTime;
			StartCoroutine(ShowTipCoroutine(p, showTime, m_cts.Token));
		}
	}

	private void InitLevelButtons()
	{
		m_chapterItemPool.Setup(m_chapterItemGO, m_levelContent);
		m_chapterItemGO.SetActiveSafely(p2: false);
		m_chapterItemPool.Deactive();
		int count = FengShenYanYiPlotUtil.GetAllUnrealSeaInfos().Count;
		for (int i = 1; i <= count; i++)
		{
			FengShenYanYiPlotMainUIChapterItemController item = m_chapterItemPool.Allocate(out var _);
			m_chapterItemCtrlList.Add(item);
		}
	}

	private void InitRewardItems()
	{
		for (int i = 0; i < m_rewardGroup.transform.childCount; i++)
		{
			Transform child = m_rewardGroup.transform.GetChild(i);
			if (child.name.StartsWith("ItemDummy", StringComparison.OrdinalIgnoreCase))
			{
				CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(child, p2: true, p3: false);
				m_dropItemCtrlList.Add(item);
			}
		}
	}

	private void UpdateChapterButtons()
	{
		for (int i = 1; i <= m_unrealSeaInfoList.Count; i++)
		{
			FengShenYanYiPlotMainUIChapterItemController fengShenYanYiPlotMainUIChapterItemController = m_chapterItemCtrlList.get_Item(i - 1);
			ConfigDataUnrealSeaInfo p = m_unrealSeaInfoList.get_Item(i - 1);
			fengShenYanYiPlotMainUIChapterItemController.UpdateView(this, p, i);
		}
		m_currentChapterItemCtrl = m_chapterItemCtrlList.get_Item(m_currentChapterNum - 1);
		m_currentChapterItemCtrl.SetChapterUIState("Light");
	}

	private void ScrollToCurrentChapter()
	{
		float width = m_chapterItemGO.GetComponent<RectTransform>().rect.width;
		float spacing = m_levelContent.GetComponent<HorizontalLayoutGroup>().spacing;
		RectTransform component = m_levelContent.GetComponent<RectTransform>();
		float num = 0f;
		num = ((m_currentChapterNum > 13) ? (12f * (width + spacing)) : ((float)Mathf.Max(m_currentChapterNum - 3, 0) * (width + spacing)));
		component.anchoredPosition = new Vector2(0f - num, 0f);
	}

	private void UpdateLevelInfo()
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(m_currentChapterNum - 1);
		ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(configDataUnrealSeaInfo.ID);
		m_chapterNameText.text = ConfigDataUtils._0024Shb(unrealSeaLevelInfo.DescStrKey);
		m_chapterNumText.text = string.Format(StringTableId.StringTableId_FengShenChapterNum.GetString(), configDataUnrealSeaInfo.Name);
		ConfigDataFengShenStoreUIComplement configDataFengShenStoreUIComplement = ConfigDataLoader.Instance.GetConfigDataFengShenStoreUIComplement(configDataUnrealSeaInfo.ID);
		m_chapterDescText.text = ConfigDataUtils._0024Shb(configDataFengShenStoreUIComplement.ChapterDescStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(unrealSeaLevelInfo.BattleSceneId);
		m_battleWinConditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		if (m_currentChapterItemCtrl.IsComplete())
		{
			m_hungryText.text = unrealSeaLevelInfo.EnergySuccess.ToString();
		}
		else
		{
			m_hungryText.text = unrealSeaLevelInfo.FirstEnergySuccess.ToString();
		}
		m_redMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(FengShenYanYiPlotUtil.GetActivityConfigData().ActivityID));
		UpdateDropItemInfo();
	}

	private void UpdateDropItemInfo()
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(m_unrealSeaInfoList.get_Item(m_currentChapterNum - 1).ID).FirstRewardDropId, out var p);
		bool flag = m_currentChapterItemCtrl.IsComplete();
		for (int i = 0; i < m_dropItemCtrlList.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_dropItemCtrlList.get_Item(i);
			commonItemIconUIController.SetActiveSafely(p2: false);
			if (i < p.Count)
			{
				BagItem bagItem = p.get_Item(i);
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(bagItem, bagItem.m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
				if (flag)
				{
					commonItemIconUIController.ShowTakenState();
				}
			}
		}
	}

	private void UpdateTips()
	{
		int iD = m_unrealSeaInfoList.get_Item(m_currentChapterNum - 1).ID;
		m_tipsUIController.SetActiveSafely(p2: false);
		if (!FengShenYanYiPlotUtil.IsUnlockedSectionVisited(iD))
		{
			ShowTips();
		}
	}

	private IEnumerator ShowTipCoroutine(string p1, float p2, CoroutineCancellationToken p3)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			string[] array = p1.Split(new string[1] { "\\n" }, StringSplitOptions.None);
			string p4 = "Show";
			string closeStateName = "Close";
			if (array.Length == 1)
			{
				m_tip2.text = array[0];
				p4 = "Show1";
				closeStateName = "Close1";
			}
			else if (array.Length == 2)
			{
				m_tip1.text = array[0];
				m_tip2.text = array[1];
				p4 = "Show";
				closeStateName = "Close";
			}
			m_tipsUIController.SetToUIStateExtra(p4);
			yield return new WaitForSeconds(p2);
			if (!p3.IsCanceled)
			{
				m_tipsUIController.SetToUIStateExtra(closeStateName);
				m_isTipsShow = false;
			}
		}
	}

	private void UpdateSummonBtn()
	{
		m_cardButton.SetActiveSafely(p2: false);
		ILBOperationalActivityBase activityInfo = FengShenYanYiPlotUtil.GetActivityInfo();
		if (activityInfo == null)
		{
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityInfo._0024eke());
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			return;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
		if (configDataCardPoolInfo == null)
		{
			Debug.LogError("cardPoolConf == null: " + p);
			return;
		}
		int p2 = 0;
		if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024fyD(p, out p2))
		{
			m_cardButton.SetActiveSafely(p2: true);
		}
		else if (GameStaticVar.gamePlayer._0024byD(p) <= GameStaticVar.playerContext.GetCurrServerTime())
		{
			m_cardButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_cardButton.SetActiveSafely(p2: true);
		}
		m_cardBtnText.SetTextSafely((p2 == 3625) ? StringTableId.StringTableId_CardPoolEnter.GetString() : StringTableId.StringTableId_CardPoolUnlock.GetString());
	}

	private void OnBattleStartButtonClick(UIControllerBase p1)
	{
		ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(m_unrealSeaInfoList.get_Item(m_currentChapterNum - 1).ID);
		if (unrealSeaLevelInfo != null && EventOnBattleStartButtonClick != null)
		{
			EventOnBattleStartButtonClick(unrealSeaLevelInfo);
		}
	}
}
