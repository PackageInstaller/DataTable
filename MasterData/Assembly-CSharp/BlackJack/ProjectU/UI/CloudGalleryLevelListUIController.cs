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

public class CloudGalleryLevelListUIController : UIControllerBase
{
	public GameObjectPool<CloudGallerySliderItemUI> m_sliderItemPool = new GameObjectPool<CloudGallerySliderItemUI>();

	public GameObjectPool<CloudGalleryFormationLimitActorItemUI> m_limitActorPool = new GameObjectPool<CloudGalleryFormationLimitActorItemUI>();

	public List<int> m_tempCharList = new List<int>();

	public Vector3 m_originalButtonGroupPos;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Group/EquipButon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipBtn;

	[AutoBind("./Group/SweepButon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_giveupBtn;

	[AutoBind("./Button/TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleReportBtn;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./ButtonGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Button/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./TopGroup/ProgressBarGroup/BarRoot/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./TopGroup/ProgressBarGroup/BattleGroup/EventItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_sliderItem;

	[AutoBind("./TopGroup/ProgressBarGroup/BattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sliderItemRoot;

	[AutoBind("./TopGroup/ProgressValueGroup/NumberText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalScoreNumText;

	[AutoBind("./TopGroup/ProgressValueGroup/NumberText02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelScoreNumText;

	[AutoBind("./BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomGroup;

	[AutoBind("./BottomGroup/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_actorScrollView;

	[AutoBind("./BottomGroup/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_actorContent;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroItem;

	[AutoBind("./Button/RewardButton/ProfTagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardBtnRedPointImage;

	[AutoBind("./Group/EquipButon/ChuanGongTip (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongTip;

	public ButtonEx m_formationLimitBtn;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiScrollUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sliderItemPool.Setup(m_sliderItem, m_sliderItemRoot);
		m_limitActorPool.Setup(m_heroItem, m_actorContent);
		m_originalButtonGroupPos = m_buttonGroup.transform.position;
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Hide", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		RefreshSliderUI();
		RefreshScoreUI();
		RefreshFormationLimitUI();
		RefreshRewardBtnRedPoint();
		m_chuanGongTip.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_CloudGallery));
	}

	public void RefreshScoreUI()
	{
		int num = CloudGalleryHelper.CurrentTotalScore();
		int num2 = CloudGalleryHelper.CurrentLevelListTotalScore();
		m_totalScoreNumText.text = num.ToString();
		m_levelScoreNumText.text = num2.ToString();
	}

	public void RefreshSliderUI()
	{
		m_sliderItemPool.Deactive();
		int? num = CloudGalleryHelper.CurrentEntryId();
		if (num.HasValue && GameStaticVar.gamePlayer._0024AQd(num.Value, out var ))
		{
			ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo();
			for (int i = 0; i < configDataCloudGalleryDifficultyInfo.RandomLevelNum; i++)
			{
				CloudGallerySliderItemUI cloudGallerySliderItemUI = m_sliderItemPool.Allocate();
				float horzRatePos = (float)(i + 1) / (float)configDataCloudGalleryDifficultyInfo.RandomLevelNum;
				cloudGallerySliderItemUI.SetHorzRatePos(horzRatePos);
			}
			int num2 = CloudGalleryHelper.CurrentCanStartLevelIndex();
			SetSliderItemState(num2, CloudGallerySliderItemUI.EState.Arrived);
			m_progressBar.fillAmount = 1f * (float)(num2 + 1) / (float)configDataCloudGalleryDifficultyInfo.RandomLevelNum;
		}
	}

	public void SetSliderItemState(int _1, CloudGallerySliderItemUI.EState _1)
	{
		for (int i = 0; i < m_sliderItemPool.GetList().Count; i++)
		{
			CloudGallerySliderItemUI cloudGallerySliderItemUI = m_sliderItemPool.GetList().get_Item(i);
			if (i < _1)
			{
				cloudGallerySliderItemUI.SetState(CloudGallerySliderItemUI.EState.Completed);
			}
			else if (i > _1)
			{
				cloudGallerySliderItemUI.SetState(CloudGallerySliderItemUI.EState.NotArrived);
			}
			else
			{
				cloudGallerySliderItemUI.SetState(_1);
			}
		}
	}

	public void RefreshFormationLimitUI()
	{
		m_limitActorPool.Deactive();
		if (CloudGalleryHelper.CurrentCanStartLevelIndex() == 0)
		{
			m_bottomGroup.SetToUIStateExtra("Text", true);
			return;
		}
		m_bottomGroup.SetToUIStateExtra("Hero", true);
		GetSortedFormationCharList(ref m_tempCharList);
		foreach (int tempChar in m_tempCharList)
		{
			m_limitActorPool.Allocate().RefreshUI(tempChar);
		}
		m_actorScrollView.ScrollToTop();
	}

	public void RefreshRewardBtnRedPoint()
	{
		m_rewardBtnRedPointImage.SetActiveSafely(CloudGalleryHelper.HasAnyRewardCanReceive());
	}

	private void GetSortedFormationCharList(ref List<int> _1)
	{
		_1.Clear();
		int value = CloudGalleryHelper.CurrentEntryId().Value;
		foreach (CloudGalleryLevelInfo item in GameStaticVar.gamePlayer._0024bQd(value))
		{
			if (item.CompleteCharIdList == null || item.CompleteCharIdList.Count <= 0)
			{
				continue;
			}
			foreach (int completeCharId in item.CompleteCharIdList)
			{
				if (!_1.Contains(completeCharId))
				{
					_1.Add(completeCharId);
				}
			}
		}
		_1.Sort((int num, int num2) =>
		{
			StaticActor staticActor = EquipSeparatorWrapper.GetStaticActor(num);
			StaticActor staticActor2 = EquipSeparatorWrapper.GetStaticActor(num2);
			int num3 = CloudGalleryHelper.ActorLeftUseCount(num);
			int num4 = CloudGalleryHelper.ActorLeftUseCount(num2);
			int num5 = Mathf.Clamp(staticActor2._0024GfC() - staticActor._0024GfC(), -1, 1);
			int leftCountSortWeight = GetLeftCountSortWeight(num3);
			int num6 = Mathf.Clamp(GetLeftCountSortWeight(num4) - leftCountSortWeight, -1, 1) << 2;
			num5 <<= 1;
			return Mathf.Clamp(num6 + num5, -1, 1);
		});
	}

	private int GetLeftCountSortWeight(int _1)
	{
		return _1 switch
		{
			2 => 4, 
			1 => 3, 
			0 => 2, 
			3 => 1, 
			_ => 0, 
		};
	}
}
