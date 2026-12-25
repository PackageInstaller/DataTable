using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewUIController : UIControllerBase
{
	public Action<int> EventOnShowIndexCurrency;

	public Action<int> EventOnClickHero;

	private ConfigDataRiftReviewInfo m_confRiftInfo;

	public RiftReviewItemCtrl m_curChapterItemCtrl;

	private List<RiftReviewItemCtrl> m_chapterCtrlPool = new List<RiftReviewItemCtrl>();

	private GameObjectPool<RiftReviewHeroItemCtrl> m_heroCtrlPool = new GameObjectPool<RiftReviewHeroItemCtrl>();

	private RiftChapterDifficult m_difficult;

	public RiftReviewEnterLevelUIController m_enterLvCtrl;

	public RiftReviewMercenaryUIController m_mercenaryCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DifficultyState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_difficultyState;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup1_R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup1_R;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup2_R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup2_R;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup3_R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup3_R;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup1_L", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup1_L;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup2_L", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup2_L;

	[AutoBind("./ZongPanel/CheckpointGroup/ItemGroup3_L", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemGroup3_L;

	[AutoBind("./BGGroup/BG/BG_Blur", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bG;

	[AutoBind("./ZongPanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ZongPanel/CurrencyGroup/RCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rCurrency;

	[AutoBind("./ZongPanel/CurrencyGroup/SRCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sRCurrency;

	[AutoBind("./ZongPanel/CurrencyGroup/SSRCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sSRCurrency;

	[AutoBind("./ZongPanel/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./ZongPanel/HeroGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./ZongPanel/HeroGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ZongPanel/HeroGroup/ItemGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_charImage;

	[AutoBind("./ZongPanel/HeroGroup/ClickImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_clickImage;

	[AutoBind("./ZongPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_difficultySelection;

	[AutoBind("./ZongPanel/DifficultySelection/TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvRecommandText;

	[AutoBind("./ZongPanel/DifficultySelection/TagGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ZongPanel/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_exchangeButton;

	[AutoBind("./ZongPanel/LoadoutButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_loadoutButton;

	[AutoBind("./ZongPanel/LoadoutButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_loadTagImage;

	[AutoBind("./ZongPanel/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./ZongPanel/YongBingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yongBingButton;

	[AutoBind("./StageInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stageInfoPanel;

	[AutoBind("./YongBingPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_yongBingPanel;

	public ConfigDataRiftReviewSectionInfo CurRiftReviewSectionInfo
	{
		get
		{
			if (m_curChapterItemCtrl != null)
			{
				return m_curChapterItemCtrl.ChapterConfInfo;
			}
			return null;
		}
	}

	public ConfigDataRiftReviewLevelInfo CurRiftReviewLevelInfo
	{
		get
		{
			ConfigDataRiftReviewSectionInfo curRiftReviewSectionInfo = CurRiftReviewSectionInfo;
			if (curRiftReviewSectionInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(curRiftReviewSectionInfo.RiftLevelId);
		}
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftReviewInfo p1, RiftChapterDifficult p2)
	{
		m_confRiftInfo = p1;
		m_difficult = p2;
		if (m_confRiftInfo == null)
		{
			Debug.LogError("in ConfigDataRiftReviewInfo error ~~~~~ ");
			return;
		}
		m_difficultyState.SetToUIStateExtra((m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard) ? "Hard" : "Challenge");
		m_difficultyState.SetToUIStateExtra((m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard) ? "Hard" : "Challenge");
		UpdateEnhanceView();
		ShowBottomUI();
		UpdateCurBg();
		UpdateTitleGroup();
		UpdateLoadImage();
	}

	private void UpdateEnhanceView()
	{
		RepeatedField<int> repeatedField = m_confRiftInfo.SectionIds;
		if (m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard)
		{
			repeatedField = m_confRiftInfo.HardSectionIds;
		}
		else if (m_difficult == RiftChapterDifficult.RiftChapterDifficult_Difficult)
		{
			repeatedField = m_confRiftInfo.RealSectionIds;
		}
		if (repeatedField.Count == 0)
		{
			Debug.LogError("Cur Difficult  has no ids");
			repeatedField = m_confRiftInfo.SectionIds;
		}
		int num = 0;
		foreach (int item in repeatedField)
		{
			RiftReviewItemCtrl riftReviewItemCtrl = m_chapterCtrlPool.get_Item(num);
			if (riftReviewItemCtrl != null)
			{
				ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(item);
				riftReviewItemCtrl.Initialize(configDataRiftReviewSectionInfo, num);
			}
			num++;
		}
		if (m_curChapterItemCtrl == null)
		{
			m_curChapterItemCtrl = m_chapterCtrlPool.get_Item(0);
		}
	}

	private void UpdateTitleGroup()
	{
		SetTitleValue(m_rCurrency.gameObject, (m_confRiftInfo.ShowReward.Count > 0) ? m_confRiftInfo.ShowReward.get_Item(0) : null);
		SetTitleValue(m_sRCurrency.gameObject, (m_confRiftInfo.ShowReward.Count > 1) ? m_confRiftInfo.ShowReward.get_Item(1) : null);
		SetTitleValue(m_sSRCurrency.gameObject, (m_confRiftInfo.ShowReward.Count > 2) ? m_confRiftInfo.ShowReward.get_Item(2) : null);
	}

	private void SetTitleValue(GameObject p1, RiftShowReward p2)
	{
		if (null == p1)
		{
			return;
		}
		if (p2 == null)
		{
			p1.SetActiveSafely(p2: false);
			return;
		}
		p1.SetActiveSafely(p2: true);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2.ItemId);
		Text component = p1.transform.Find("Text").GetComponent<Text>();
		if ((bool)component)
		{
			component.text = GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType) + "/" + p2.MaxCount;
		}
		Image component2 = p1.transform.Find("CoinIcon").GetComponent<Image>();
		if ((bool)component2)
		{
			component2.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
	}

	private void UpdateCurBg()
	{
		if (CurRiftReviewSectionInfo != null && !string.IsNullOrEmpty(CurRiftReviewSectionInfo.MapBg))
		{
			m_bG.sprite = AssetUtility.GetSprite(CurRiftReviewSectionInfo.MapBg);
		}
	}

	private void ShowBottomUI()
	{
		ShowHeroLimit();
		ShowHardUI();
		string text = string.Empty;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RiftReview);
		if (activityInfo != null)
		{
			text = XiYouUtils.GetFormatDateTime(activityInfo._0024Gke(), activityInfo._0024hke());
		}
		m_timeText.text = text;
		m_timeText.gameObject.SetActiveSafely(!string.IsNullOrEmpty(text));
	}

	private void ShowHeroLimit()
	{
		m_heroCtrlPool.Deactive();
		RepeatedField<int> limitHeroIds = m_confRiftInfo.LimitHeroIds;
		bool p = false;
		foreach (int item in limitHeroIds)
		{
			RiftReviewHeroItemCtrl riftReviewHeroItemCtrl = m_heroCtrlPool.Allocate(out p);
			riftReviewHeroItemCtrl.ShowInfo(item);
			if (p)
			{
				riftReviewHeroItemCtrl.EventOnClick = OnClick;
			}
		}
		RiftReviewHeroItemCtrl riftReviewHeroItemCtrl2 = m_heroCtrlPool.Allocate(out p);
		riftReviewHeroItemCtrl2.ShowInfo(0);
		if (p)
		{
			riftReviewHeroItemCtrl2.EventOnClick = OnClick;
		}
	}

	private void OnClick(int p1)
	{
		if (EventOnClickHero != null)
		{
			EventOnClickHero(p1);
		}
	}

	private void ShowHardUI()
	{
		CommonUIStateController component = m_difficultySelection.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			if (m_difficult == RiftChapterDifficult.RiftChapterDifficult_Normal)
			{
				component.SetToUIStateExtra("Normal");
			}
			else if (m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard)
			{
				component.SetToUIStateExtra("Hard");
			}
			else
			{
				component.SetToUIStateExtra("Challenge");
			}
		}
		ConfigDataRiftReviewDifficultyInfo difficultConf = RiftReviewUtils.GetDifficultConf(m_difficult);
		m_lvRecommandText.text = difficultConf.RecommendLevel.ToString();
		RepeatedField<RiftShowReward> maxReward = difficultConf.MaxReward;
		if (maxReward.Count > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(maxReward.get_Item(0).ItemId);
			m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
	}

	private void UpdateLoadImage()
	{
		m_loadTagImage.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_RiftReview));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RiftReview);
		});
		m_explainButton.SetActiveSafely(p2: false);
		Button[] array = new Button[6] { m_itemGroup1_R, m_itemGroup2_R, m_itemGroup3_R, m_itemGroup1_L, m_itemGroup2_L, m_itemGroup3_L };
		for (int num = 0; num < array.Length; num++)
		{
			RiftReviewItemCtrl riftReviewItemCtrl = GameObjectUtility.AddControllerToGameObject<RiftReviewItemCtrl>(array[num].gameObject);
			riftReviewItemCtrl.EventOnChapterItemClick = OnChapterIconClick;
			m_chapterCtrlPool.Add(riftReviewItemCtrl);
		}
		m_enterLvCtrl = GameObjectUtility.AddControllerToGameObject<RiftReviewEnterLevelUIController>(m_stageInfoPanel.gameObject);
		m_enterLvCtrl.SetActiveSafely(p2: false);
		m_enterLvCtrl.EventOnClsoe = EventOnClsoe;
		m_mercenaryCtrl = GameObjectUtility.AddControllerToGameObject<RiftReviewMercenaryUIController>(m_yongBingPanel.gameObject);
		m_mercenaryCtrl.SetActiveSafely(p2: false);
		m_heroCtrlPool.Setup(m_charImage.gameObject, m_itemGroup);
		m_charImage.SetActiveSafely(p2: false);
		m_rCurrency.onClick.AddListener(() =>
		{
			OnShowIndexCurrency(0);
		});
		m_sRCurrency.onClick.AddListener(() =>
		{
			OnShowIndexCurrency(1);
		});
		m_sSRCurrency.onClick.AddListener(() =>
		{
			OnShowIndexCurrency(2);
		});
		m_yongBingButton.onClick.AddListener(OnYongBinCb);
		m_clickImage.onClick.AddListener(() =>
		{
			OnClick(0);
		});
	}

	private void OnShowIndexCurrency(int p1)
	{
		if (EventOnShowIndexCurrency != null)
		{
			EventOnShowIndexCurrency(p1);
		}
	}

	private void EventOnClsoe()
	{
		UpdateEnhanceView();
	}

	private void OnChapterIconClick(RiftReviewItemCtrl p1)
	{
		if (p1.IsUnLock)
		{
			m_curChapterItemCtrl = p1;
			m_enterLvCtrl.UpdateView(p1.ChapterConfInfo, m_difficult);
			UpdateCurBg();
		}
	}

	private void OnYongBinCb()
	{
		m_mercenaryCtrl.UpdateView(m_confRiftInfo);
	}
}
