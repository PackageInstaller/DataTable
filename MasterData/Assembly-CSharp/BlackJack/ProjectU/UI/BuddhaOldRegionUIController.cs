using System;
using System.Collections.Generic;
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

public class BuddhaOldRegionUIController : UIControllerBase
{
	private List<BagItem> m_rewardTempList = new List<BagItem>();

	private List<int> m_rewardScore = new List<int>();

	private BuddhaParameterComp m_parameter;

	private BuddhaUIScrollController m_scrollCtrl;

	private BuddhaUILeftTopController m_levelInfoCtrl;

	private BuddhaUILeftAffixController m_affixCtrl;

	private bool m_lastDangerous;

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

	[AutoBind("./LeftPanel/ChapterInfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chapterInfoBtn;

	[AutoBind("./ButtonGroup/AchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achBtn;

	[AutoBind("./ButtonGroup/AchButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achBtnRedPoint;

	[AutoBind("./ButtonGroup/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shopBtn;

	[AutoBind("./ButtonGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./LeftPanel/NameGroup/LevelGroup/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetBtn;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./BattleEffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleEffectCtrl;

	[AutoBind("./FuTuTaBuffTipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixTipPanel;

	[AutoBind("./RewardGroup/Detail/RewardItemGroupScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardParent;

	[AutoBind("./LeftPanel/BuffGroup/InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_enemyAssitDescTxt;

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_openSweepBtn;

	[AutoBind("./SweepPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_sweepPanel;

	public event Action<int, int> EventOnAffixItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_parameter = transform.GetComponent<BuddhaParameterComp>();
		m_scrollCtrl = m_scroll.gameObject.AddComponent<BuddhaUIScrollController>();
		m_scrollCtrl.Init(m_bgScroll, m_scroll, m_parameter);
		m_levelInfoCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaUILeftTopController>(gameObject);
		m_affixCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaUILeftAffixController>(gameObject);
		m_affixCtrl.EventOnAffixItemClick += OnEventAffixItemClick;
	}

	public void UpdatePanelInformation(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		m_achBtnRedPoint.SetActiveSafely(BuddhaUIUtil.IsActivityAchievementPanelShowRedPoint(configDataBuddhaAffixLevelInfo?.BuddhaId ?? 0));
	}

	public UIProcess CreateBattleEffect()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_battleEffectCtrl, "Show");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowLevel(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		m_parameter.ShowLevel(p1, ENBuddhaType.OldRegion);
		UpdatePanelInformation(p1);
		InitLevelRewardInfo();
		m_scrollCtrl.CreateScoreItems(p1);
		m_affixCtrl.InitLevelAffixs(p1);
		m_levelInfoCtrl.ShowLevel(configDataBuddhaAffixLevelInfo.LevelType, p1);
		UpdateSelectAffixScore(p1, p2: true);
		UpdateSweep(p1);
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

	private void UpdateSelectAffixScore(int p1, bool p2)
	{
		int affixListScore = BuddhaUIUtil.GetAffixListScore(p1, m_parameter.SelectEnemyAffixIds);
		m_parameter.UpdateSelectAffixScore(affixListScore, p2);
		m_scrollCtrl.Scroll2Score(m_parameter.selectScore, p2);
		m_levelInfoCtrl.UpdateAffixScore(m_parameter.selectScore);
		ChangeBackgroudByScore(affixListScore);
		ChangeRewardByScore(affixListScore);
		ChangeBattleAssitByScore(affixListScore);
	}

	private void ChangeBackgroudByScore(int p1)
	{
		bool flag = BuddhaUIUtil.isDangerous(p1, m_parameter.m_curLevelInfo.BuddhaId);
		bool num = flag ^ m_lastDangerous;
		string strState = ((!flag) ? "Daliy" : "Challenge");
		string p2 = ((!flag) ? "ChallengeToDaliy" : "DaliyToChallenge");
		if (num)
		{
			m_bgStateCtrl.SetToUIStateExtra(p2, p2: false, p3: true, (bool flag2) =>
			{
				if (flag2)
				{
					m_bgStateCtrl.SetToUIStateExtra(strState);
				}
			});
		}
		else
		{
			m_bgStateCtrl.SetToUIStateExtra(strState, p2: true, p3: false);
		}
		m_lastDangerous = flag;
	}

	private void ChangeRewardByScore(int p1)
	{
		m_rewardTempList.Clear();
		int highestDifficultyScore = m_parameter.highestDifficultyScore;
		for (int i = 0; i < m_rewardScore.Count; i++)
		{
			int num = m_rewardScore.get_Item(i);
			if (num > highestDifficultyScore && num <= p1)
			{
				ConfigDataBuddhaScoreRewardInfo configDataBuddhaScoreRewardInfo = (m_parameter.scoreRewardConfig.ContainsKey(num) ? m_parameter.scoreRewardConfig.get_Item(num) : null);
				if (configDataBuddhaScoreRewardInfo != null)
				{
					CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataBuddhaScoreRewardInfo.Reward, m_rewardTempList);
				}
			}
		}
		OperateActivityUIUtil.SetItemGroup(m_rewardParent, m_rewardTempList);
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
		if (num2 <= 0)
		{
			m_enemyAssitDescTxt.text = string.Empty;
			return;
		}
		string input = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num2).AssistDescStrKey);
		string pattern = "[+-]?\\d+%?";
		string text = Regex.Replace(input, pattern, "<color=#D24E4DFF>$0</color>");
		m_enemyAssitDescTxt.text = text;
	}

	public bool UpdateSweep(int p1)
	{
		bool flag = CanShowSweep(p1);
		m_openSweepBtn.SetActiveSafely(flag);
		return flag;
	}

	public bool CanShowSweep(int p1)
	{
		if (p1 == 0)
		{
			return false;
		}
		bool flag = GameStaticVar.gamePlayer._0024tLD(p1, out var p2);
		Debug.Log($"[BuddhaOldRegionUIController] CanShowSweep {flag}, code {p2}");
		return flag;
	}

	private void InitLevelRewardInfo()
	{
		m_rewardScore.Clear();
		m_rewardScore.AddRange(m_parameter.scoreRewardConfig.Keys);
		m_rewardScore.Sort();
	}

	private void OnEventAffixItemClick(int p1, int p2)
	{
		if (EventOnAffixItemClick != null)
		{
			EventOnAffixItemClick(p1, p2);
		}
	}
}
