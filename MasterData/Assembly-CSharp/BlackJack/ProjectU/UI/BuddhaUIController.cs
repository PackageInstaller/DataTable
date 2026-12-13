using System;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaUIController : UIControllerBase
{
	private BuddhaParameterComp m_parameter;

	private BuddhaUIScrollController m_scrollCtrl;

	private BuddhaUITopController m_topCtrl;

	private BuddhaUILeftTopController m_levelInfoCtrl;

	private BuddhaUILeftAffixController m_affixCtrl;

	private int m_buddhaId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BGPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BGPanel/TowerGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	[AutoBind("./BGPanel/BGImagesScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bgScroll;

	[AutoBind("./RightPanel", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightBtnParentTran;

	[AutoBind("./RightPanel/DaliyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_daliyBtn;

	[AutoBind("./RightPanel/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeBtn;

	[AutoBind("./RightPanel/ChallengeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_challengeRedMark;

	[AutoBind("./LeftPanel/ChapterInfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chapterInfoBtn;

	[AutoBind("./LeftPanel/ButtonGroup/AchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achBtn;

	[AutoBind("./LeftPanel/ButtonGroup/AchButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achBtnRedPoint;

	[AutoBind("./LeftPanel/ButtonGroup/ShopButton", AutoBindAttribute.InitState.Active, false)]
	public ButtonEx m_shopBtn;

	[AutoBind("./LeftPanel/ButtonGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./LeftPanel/ButtonGroup/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipButton;

	[AutoBind("./LeftPanel/ButtonGroup/PeiZhuangButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_equipTag;

	[AutoBind("./LeftPanel/NameGroup/LevelGroup/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetBtn;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./BattleEffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleEffectCtrl;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./FuTuTaBuffTipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixTipPanel;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup/InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_enemyAssitDescTxt;

	[AutoBind("./LeftPanel/LeftPrefabs", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_leftPrefabParent;

	[AutoBind("./Prefabs", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_taPrefabParent;

	public event Action<int> EventOnSelectChallengeLevel;

	public event Action<ItemType, int> EventOnOpenItemGetPathTask;

	public event Action<int, int> EventOnAffixItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_parameter = transform.GetComponent<BuddhaParameterComp>();
		m_scrollCtrl = m_scroll.gameObject.AddComponent<BuddhaUIScrollController>();
		m_scrollCtrl.Init(m_bgScroll, m_scroll, m_parameter);
		m_topCtrl = m_playerCurrency.AddComponent<BuddhaUITopController>();
		m_topCtrl.EventOnOpenItemGetPathTask += OnEventOpenItemGetPathTask;
		m_levelInfoCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaUILeftTopController>(gameObject);
		m_affixCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaUILeftAffixController>(gameObject);
		m_affixCtrl.EventOnAffixItemClick += OnEventAffixItemClick;
		m_affixCtrl.EventOnLevelBtnClick += OnEventLevelBtnClick;
	}

	public void SetBelongUITask(UITaskBase _1)
	{
		m_topCtrl.SetBelongUITask(_1);
	}

	public void UpdatePanelInformation(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		m_topCtrl.Show(configDataBuddhaAffixLevelInfo);
		EquipSeparatorType buddhaCityEquipType = BuddhaUIUtil.GetBuddhaCityEquipType(_1);
		m_equipButton.SetActiveSafely(buddhaCityEquipType != EquipSeparatorType.EquipSeparatorType_Unknow);
		m_equipTag.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(buddhaCityEquipType));
		m_achBtnRedPoint.SetActiveSafely(BuddhaUIUtil.IsActivityAchievementPanelShowRedPoint(configDataBuddhaAffixLevelInfo?.BuddhaId ?? 0));
		m_challengeRedMark.SetActiveSafely(BuddhaUIUtil.IsActivityAchievementPanelShowRedPoint(configDataBuddhaAffixLevelInfo?.BuddhaId ?? 0));
	}

	public UIProcess CreateShowEffect()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Show");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateBattleEffect()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_battleEffectCtrl, "Show");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowLevel(int _1, int _1)
	{
		m_buddhaId = _1;
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		m_parameter.ShowLevel(_1);
		SetUIStateByType(configDataBuddhaAffixLevelInfo.LevelType);
		UpdatePanelInformation(_1);
		m_scrollCtrl.CreateScoreItems(_1);
		m_affixCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, _1, configDataBuddhaAffixLevelInfo.Group);
		m_levelInfoCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, _1);
		UpdateSelectAffixScore(_1, _1: true);
		Invoke("UpdatePanelUIActive", 0.01f);
	}

	public void ChallengeLevelChange(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		m_parameter.ShowLevel(_1);
		m_affixCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, _1, configDataBuddhaAffixLevelInfo.Group);
		m_levelInfoCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, _1);
		m_scrollCtrl.CreateScoreItems(_1);
		UpdateSelectAffixScore(_1, _1: true);
	}

	public void ChangeAffix(int _1, int _1)
	{
		bool flag = m_parameter.selectAffixIds.Contains(_1);
		m_parameter.UpdateSelectAffix(_1);
		m_levelInfoCtrl.UpdateAffix(_1, _1, !flag);
		m_affixCtrl.UpdateAffixState();
		UpdateSelectAffixScore(_1, _1: false);
	}

	public void ResetSelectAffix(int _1)
	{
		m_parameter.ResetSelectAffixs();
		m_affixCtrl.UpdateAffixState();
		m_levelInfoCtrl.ResetSelectAffixs();
		UpdateSelectAffixScore(_1, _1: false);
	}

	public void TestSetTotalCore()
	{
		m_scrollCtrl.CreateScoreItems(1);
	}

	public void TestScrollToEndPoint()
	{
		m_scrollCtrl.Scroll2Score(m_parameter.m_scrollToScore, _1: false);
	}

	private void SetUIStateByType(BuddhaLevelType _1)
	{
		string strState = ((_1 == BuddhaLevelType.BuddhaLevelType_Daily) ? "Daliy" : "Challenge");
		string text = ((_1 == BuddhaLevelType.BuddhaLevelType_Daily) ? "ChallengeToDaliy" : "DaliyToChallenge");
		m_battleBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(strState);
		CommonUIStateController component = m_daliyBtn.GetComponent<CommonUIStateController>();
		CommonUIStateController component2 = m_challengeBtn.GetComponent<CommonUIStateController>();
		component.SetToUIStateExtra((_1 == BuddhaLevelType.BuddhaLevelType_Daily) ? "Select" : "Unselect");
		component2.SetToUIStateExtra((_1 == BuddhaLevelType.BuddhaLevelType_Challenge) ? "Select" : "Unselect");
		m_bgStateCtrl.SetToUIStateExtra(text, _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				m_bgStateCtrl.SetToUIStateExtra(strState);
			}
		});
		m_achBtn.SetActiveSafely(_1 == BuddhaLevelType.BuddhaLevelType_Challenge);
		m_rankBtn.SetActiveSafely(_1 == BuddhaLevelType.BuddhaLevelType_Challenge);
	}

	private void UpdatePanelUIActive()
	{
		m_rightBtnParentTran.SetActiveSafely(BuddhaUIUtil.HaveDailyLevel(m_buddhaId));
		m_shopBtn.SetActiveSafely(BuddhaUIUtil.HaveStore(m_buddhaId));
	}

	private void UpdateSelectAffixScore(int _1, bool _1)
	{
		int affixListScore = BuddhaUIUtil.GetAffixListScore(_1, m_parameter.SelectEnemyAffixIds);
		m_parameter.UpdateSelectAffixScore(affixListScore, _1);
		m_scrollCtrl.Scroll2Score(m_parameter.selectScore, _1);
		m_levelInfoCtrl.UpdateAffixScore(m_parameter.selectScore);
		ChangeBattleAssitByScore(m_parameter.selectScore);
	}

	private void OnEventOpenItemGetPathTask(ItemType _1, int _1)
	{
		if (EventOnOpenItemGetPathTask != null)
		{
			EventOnOpenItemGetPathTask(_1, _1);
		}
	}

	private void OnEventAffixItemClick(int _1, int _1)
	{
		if (EventOnAffixItemClick != null)
		{
			EventOnAffixItemClick(_1, _1);
		}
	}

	private void OnEventLevelBtnClick(ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (EventOnSelectChallengeLevel != null)
		{
			EventOnSelectChallengeLevel(_1.ID);
		}
	}

	private void ChangeBattleAssitByScore(int _1)
	{
		int num = _1 - 1;
		RepeatedField<int> difficultyScoreBattleAssistIds = m_parameter.m_curLevelInfo.DifficultyScoreBattleAssistIds;
		int num2 = 0;
		if (difficultyScoreBattleAssistIds.Count > 0 && difficultyScoreBattleAssistIds.Count > num && num >= 0)
		{
			num2 = difficultyScoreBattleAssistIds.get_Item(num);
		}
		((null != m_enemyAssitDescTxt) ? m_enemyAssitDescTxt.transform.parent : null).SetActiveSafely(num2 > 0);
		if (num2 > 0)
		{
			string input = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num2).AssistDescStrKey);
			string pattern = "[+-]?\\d+%?";
			string text = Regex.Replace(input, pattern, "<color=#D24E4DFF>$0</color>");
			if (null != m_enemyAssitDescTxt)
			{
				m_enemyAssitDescTxt.text = text;
			}
		}
	}
}
