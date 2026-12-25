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

	public void SetBelongUITask(UITaskBase p1)
	{
		m_topCtrl.SetBelongUITask(p1);
	}

	public void UpdatePanelInformation(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		m_topCtrl.Show(configDataBuddhaAffixLevelInfo);
		EquipSeparatorType buddhaCityEquipType = BuddhaUIUtil.GetBuddhaCityEquipType(p1);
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

	public void ShowLevel(int p1, int p2)
	{
		m_buddhaId = p2;
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		m_parameter.ShowLevel(p1);
		SetUIStateByType(configDataBuddhaAffixLevelInfo.LevelType);
		UpdatePanelInformation(p1);
		m_scrollCtrl.CreateScoreItems(p1);
		m_affixCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, p1, configDataBuddhaAffixLevelInfo.Group);
		m_levelInfoCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, p1);
		UpdateSelectAffixScore(p1, p2: true);
		Invoke("UpdatePanelUIActive", 0.01f);
	}

	public void ChallengeLevelChange(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		m_parameter.ShowLevel(p1);
		m_affixCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, p1, configDataBuddhaAffixLevelInfo.Group);
		m_levelInfoCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, p1);
		m_scrollCtrl.CreateScoreItems(p1);
		UpdateSelectAffixScore(p1, p2: true);
	}

	public void ChangeAffix(int p1, int p2)
	{
		bool flag = m_parameter.selectAffixIds.Contains(p2);
		m_parameter.UpdateSelectAffix(p2);
		m_levelInfoCtrl.UpdateAffix(p1, p2, !flag);
		m_affixCtrl.UpdateAffixState();
		UpdateSelectAffixScore(p1, p2: false);
	}

	public void ResetSelectAffix(int p1)
	{
		m_parameter.ResetSelectAffixs();
		m_affixCtrl.UpdateAffixState();
		m_levelInfoCtrl.ResetSelectAffixs();
		UpdateSelectAffixScore(p1, p2: false);
	}

	public void TestSetTotalCore()
	{
		m_scrollCtrl.CreateScoreItems(1);
	}

	public void TestScrollToEndPoint()
	{
		m_scrollCtrl.Scroll2Score(m_parameter.m_scrollToScore, p2: false);
	}

	private void SetUIStateByType(BuddhaLevelType p1)
	{
		string strState = ((p1 == BuddhaLevelType.BuddhaLevelType_Daily) ? "Daliy" : "Challenge");
		string p2 = ((p1 == BuddhaLevelType.BuddhaLevelType_Daily) ? "ChallengeToDaliy" : "DaliyToChallenge");
		m_battleBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(strState);
		CommonUIStateController component = m_daliyBtn.GetComponent<CommonUIStateController>();
		CommonUIStateController component2 = m_challengeBtn.GetComponent<CommonUIStateController>();
		component.SetToUIStateExtra((p1 == BuddhaLevelType.BuddhaLevelType_Daily) ? "Select" : "Unselect");
		component2.SetToUIStateExtra((p1 == BuddhaLevelType.BuddhaLevelType_Challenge) ? "Select" : "Unselect");
		m_bgStateCtrl.SetToUIStateExtra(p2, p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				m_bgStateCtrl.SetToUIStateExtra(strState);
			}
		});
		m_achBtn.SetActiveSafely(p1 == BuddhaLevelType.BuddhaLevelType_Challenge);
		m_rankBtn.SetActiveSafely(p1 == BuddhaLevelType.BuddhaLevelType_Challenge);
	}

	private void UpdatePanelUIActive()
	{
		m_rightBtnParentTran.SetActiveSafely(BuddhaUIUtil.HaveDailyLevel(m_buddhaId));
		m_shopBtn.SetActiveSafely(BuddhaUIUtil.HaveStore(m_buddhaId));
	}

	private void UpdateSelectAffixScore(int p1, bool p2)
	{
		int affixListScore = BuddhaUIUtil.GetAffixListScore(p1, m_parameter.SelectEnemyAffixIds);
		m_parameter.UpdateSelectAffixScore(affixListScore, p2);
		m_scrollCtrl.Scroll2Score(m_parameter.selectScore, p2);
		m_levelInfoCtrl.UpdateAffixScore(m_parameter.selectScore);
		ChangeBattleAssitByScore(m_parameter.selectScore);
	}

	private void OnEventOpenItemGetPathTask(ItemType p1, int p2)
	{
		if (EventOnOpenItemGetPathTask != null)
		{
			EventOnOpenItemGetPathTask(p1, p2);
		}
	}

	private void OnEventAffixItemClick(int p1, int p2)
	{
		if (EventOnAffixItemClick != null)
		{
			EventOnAffixItemClick(p1, p2);
		}
	}

	private void OnEventLevelBtnClick(ConfigDataBuddhaAffixLevelInfo p1)
	{
		if (EventOnSelectChallengeLevel != null)
		{
			EventOnSelectChallengeLevel(p1.ID);
		}
	}

	private void ChangeBattleAssitByScore(int p1)
	{
		int num = p1 - 1;
		RepeatedField<int> difficultyScoreBattleAssistIds = m_parameter.m_curLevelInfo.DifficultyScoreBattleAssistIds;
		int num2 = 0;
		if (difficultyScoreBattleAssistIds.Count > 0 && difficultyScoreBattleAssistIds.Count > num && num >= 0)
		{
			num2 = difficultyScoreBattleAssistIds.get_Item(num);
		}
		((null != m_enemyAssitDescTxt) ? m_enemyAssitDescTxt.transform.parent : null).SetActiveSafely(num2 > 0);
		if (num2 > 0)
		{
			string input = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num2).AssistDescStrKey);
			string pattern = "[+-]?\\d+%?";
			string text = Regex.Replace(input, pattern, "<color=#D24E4DFF>$0</color>");
			if (null != m_enemyAssitDescTxt)
			{
				m_enemyAssitDescTxt.text = text;
			}
		}
	}
}
