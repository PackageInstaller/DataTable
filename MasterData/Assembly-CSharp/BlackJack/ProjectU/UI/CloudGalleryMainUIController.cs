using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryMainUIController : UIControllerBase
{
	public GameObjectPool<CloudGalleryScoreItemUI> m_scoreItemPool = new GameObjectPool<CloudGalleryScoreItemUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterBtn;

	[AutoBind("./Button/EquipButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_equipBtn;

	[AutoBind("./Button/IntegralButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_scoreBonusBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./BattleButton/Image", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enterBtnUIState;

	[AutoBind("./BGPanel/BGImagesScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bGImagesScrollView;

	[AutoBind("./BGPanel/TowerGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ElementLimitedScrollRect m_ScoreScrollView;

	[AutoBind("./BGPanel/TowerGroupScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollContent;

	[AutoBind("./BGPanel/TowerGroupScrollView/Viewport/Content/PartTop1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_scoreItemPrefab;

	[AutoBind("./BattleButton/Image/BattleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleText1;

	[AutoBind("./BattleButton/Image/BattleText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleText2;

	[AutoBind("./BattleButton/Image/BattleText (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleText3;

	[AutoBind("./BattleButton/Image/BattleText (3)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleText4;

	[AutoBind("./BattleButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YiShiJiHuiUIPrefab.prefab";

	public event Action<int, GameObject> EventOnRewardBtnClick;

	public event Action EventOnEventBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scoreItemPool.Setup(m_scoreItemPrefab, m_scrollContent);
		m_ScoreScrollView.GetComponent<EmptyImage>().raycastTarget = true;
		m_ScoreScrollView.EventOnSetNormalizePosition += (float verticalNormalizedPosition) =>
		{
			m_bGImagesScrollView.verticalNormalizedPosition = verticalNormalizedPosition;
		};
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(bool _1)
	{
		RefreshScoreScrollView(_1);
		RefreshEnterBtnUI();
	}

	private void RefreshScoreScrollView(bool _1)
	{
		try
		{
			m_scoreItemPool.Deactive();
			ConfigDataCloudGalleryEntryInfo entryInfo = CloudGalleryHelper.GetEntryInfo();
			CloudGalleryHelper.FirstRewardIdAfterPassHardMode();
			for (int num = entryInfo.ScoreRewardIdList.Count - 1; num >= 0; num--)
			{
				int num2 = entryInfo.ScoreRewardIdList.get_Item(num);
				AllocScoreItemUI().RefreshUI(num2);
			}
			AllocScoreItemUI().SetEmptyUI();
			RefreshScrollLimit();
			if (_1)
			{
				m_ScoreScrollView.verticalNormalizedPosition = m_ScoreScrollView.maxNormalizedPosition;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private CloudGalleryScoreItemUI AllocScoreItemUI()
	{
		bool  = false;
		CloudGalleryScoreItemUI scoreItemUI = m_scoreItemPool.Allocate(out );
		if ()
		{
			scoreItemUI.m_rewardBtn.OnClick.AddListener(() =>
			{
				if (EventOnRewardBtnClick != null)
				{
					EventOnRewardBtnClick(scoreItemUI.m_rewardId, scoreItemUI.gameObject);
				}
			});
			scoreItemUI.m_eventBtn.OnClick.AddListener(() =>
			{
				if (EventOnEventBtnClick != null)
				{
					EventOnEventBtnClick();
				}
			});
		}
		return scoreItemUI;
	}

	private void RefreshScrollLimit()
	{
		int num = CloudGalleryHelper.CurrentTotalScore();
		ConfigDataCloudGalleryEntryInfo entryInfo = CloudGalleryHelper.GetEntryInfo();
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(entryInfo.ScoreRewardIdList.get_Item(entryInfo.ScoreRewardIdList.Count - 1));
		if (num >= configDataCloudGalleryScoreRewardInfo.Score)
		{
			m_ScoreScrollView.Clear();
			return;
		}
		int num2 = 0;
		for (int i = 0; i < entryInfo.ScoreRewardIdList.Count; i++)
		{
			int num3 = entryInfo.ScoreRewardIdList.get_Item(i);
			if (ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(num3).Score > num && i != 0)
			{
				num2 = num3;
				break;
			}
		}
		if (num2 == 0)
		{
			Debug.LogError("targetRewardId==0");
			m_ScoreScrollView.Clear();
			return;
		}
		CloudGalleryScoreItemUI cloudGalleryScoreItemUI = null;
		foreach (CloudGalleryScoreItemUI item in m_scoreItemPool.GetList())
		{
			if (item.gameObject.activeSelf && item.m_rewardId == num2)
			{
				cloudGalleryScoreItemUI = item;
			}
		}
		if (!cloudGalleryScoreItemUI)
		{
			Debug.LogError("tagetItemUI==null");
			m_ScoreScrollView.Clear();
		}
		else
		{
			m_ScoreScrollView.SetLimitElement(cloudGalleryScoreItemUI.m_iconGroupUIState.GetComponent<RectTransform>());
		}
	}

	private void RefreshEnterBtnUI()
	{
		bool flag = CloudGalleryHelper.HasActiveLevelList();
		m_battleText1.SetActiveSafely(!flag);
		m_battleText2.SetActiveSafely(!flag);
		m_battleText3.SetActiveSafely(flag);
		m_battleText4.SetActiveSafely(flag);
		m_redPoint.SetActiveSafely(CloudGalleryHelper.HasAnyRewardCanReceive());
	}
}
