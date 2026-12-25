using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeBattleUICtrl : UIControllerBase
{
	public Action<int> ActionOnReset;

	public Action ActionOnTeamClick;

	public Action<LimitTreasureInfo, GDChallengeRewardState> ActionOnTreasureclick;

	private List<GDChallengeBattleTeamUICtrl> m_teamCtrls;

	private List<GDChallengeBattleRewardUICtrl> m_rewardCtrls;

	private DateTime m_treasureEndTime = DateTime.MaxValue;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goToButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goToBtnState;

	[AutoBind("./Detail/LevelAndAchieveGroup/LevelGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_levelGroupRoot;

	[AutoBind("./Detail/LevelAndAchieveGroup/LevelGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./Detail/LevelAndAchieveGroup/AchieveGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_achieveGroupRoot;

	[AutoBind("./Detail/LevelAndAchieveGroup/AchieveGroup/AchieveValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveValueText;

	[AutoBind("./Detail/LevelAndAchieveGroup", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_levelAndAchieveGroup;

	[AutoBind("./Detail/LevelAndAchieveGroup/AchieveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveButton;

	[AutoBind("./Detail/RewardGroup/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardTimeRoot;

	[AutoBind("./Detail/RewardGroup/TimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeText;

	[AutoBind("./Detail/RewardGroup/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./Detail/RewardGroup/ChestButton1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chestBox1;

	[AutoBind("./Detail/RewardGroup/ChestButton2", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chestBox2;

	[AutoBind("./Detail/RewardGroup/ChestButton3", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chestBox3;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/HeroBigItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_teamPrefab;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GDChallengeBattleRewardUICtrl gDChallengeBattleRewardUICtrl = m_chestBox1.AddPrefabController<GDChallengeBattleRewardUICtrl>();
		GDChallengeBattleRewardUICtrl gDChallengeBattleRewardUICtrl2 = m_chestBox2.AddPrefabController<GDChallengeBattleRewardUICtrl>();
		GDChallengeBattleRewardUICtrl gDChallengeBattleRewardUICtrl3 = m_chestBox3.AddPrefabController<GDChallengeBattleRewardUICtrl>();
		gDChallengeBattleRewardUICtrl.ActionOnTreasureClick = OnTreasureClick;
		gDChallengeBattleRewardUICtrl2.ActionOnTreasureClick = OnTreasureClick;
		gDChallengeBattleRewardUICtrl3.ActionOnTreasureClick = OnTreasureClick;
		m_rewardCtrls = new List<GDChallengeBattleRewardUICtrl>(3) { gDChallengeBattleRewardUICtrl, gDChallengeBattleRewardUICtrl2, gDChallengeBattleRewardUICtrl3 };
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataGDTribulationChallengeBattleInfo p1, ConfigDataBattleSceneInfo p2)
	{
		m_titleText.SetTextSafely(p2.SceneName);
		m_descText.SetTextSafely(p1.SceneDesc);
		m_levelValueText.SetTextSafely(p2.DefaultNpcLevel);
		UpdateRewardInfo(p1);
		UpdateTeamInfo(p1);
		UpdateAchieveInfo(p1);
	}

	public void UpdateRewardInfo(ConfigDataGDTribulationChallengeBattleInfo p1)
	{
		foreach (GDChallengeBattleRewardUICtrl rewardCtrl in m_rewardCtrls)
		{
			rewardCtrl.SetActiveSafely(p2: false);
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1.ID);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(gDTribulationLevelInfo.LevelID);
		int num = 0;
		float num2 = 0f;
		DateTime treasureEndTime = DateTime.MaxValue;
		foreach (LimitTreasureInfo item in p1.LimitTreasureInfo)
		{
			if (num >= m_rewardCtrls.Count)
			{
				break;
			}
			GDChallengeBattleRewardUICtrl gDChallengeBattleRewardUICtrl = m_rewardCtrls.get_Item(num);
			gDChallengeBattleRewardUICtrl.SetActiveSafely(p2: true);
			gDChallengeBattleRewardUICtrl.UpdateView(gDTribulationLevelInfo, item);
			if (gDTribulationLevelInfo.LimitTreasureInfos.TryGetValue(item.TId, out var _))
			{
				num2 += 0.3f;
			}
			Transform p2 = gDChallengeBattleRewardUICtrl.transform.Find("IconImage");
			if (item.EndWeeks > 0)
			{
				treasureEndTime = GDTribulationMainUtil.GetChallengeTreasureEndTime(configDataGDTribulationLevelInfo.EntryId, item);
				p2.SetActiveSafely(p2: true);
			}
			else
			{
				p2.SetActiveSafely(p2: false);
			}
			num++;
		}
		m_treasureEndTime = treasureEndTime;
		num2 = ((num2 > 0.8f) ? 1f : num2);
		m_progressBar.fillAmount = num2;
		TimeSpan p3 = m_treasureEndTime - GameStaticVar.gamePlayer._0024PUd();
		UpdateTreasureExpiredTime(p3);
	}

	public void OnTick()
	{
		if (!(m_treasureEndTime == DateTime.MaxValue))
		{
			TimeSpan p = m_treasureEndTime - GameStaticVar.gamePlayer._0024PUd();
			if (p.Days <= 0)
			{
				UpdateTreasureExpiredTime(p);
			}
		}
	}

	public void UpdateTeamInfo(ConfigDataGDTribulationChallengeBattleInfo p1)
	{
		if (m_teamCtrls.IsNullOrEmpty() || m_teamCtrls.Count != p1.BattleRecordNum)
		{
			if (m_teamCtrls == null)
			{
				m_teamCtrls = new List<GDChallengeBattleTeamUICtrl>(p1.BattleRecordNum);
			}
			int i;
			for (i = 0; i < p1.BattleRecordNum; i++)
			{
				if (i >= m_teamCtrls.Count)
				{
					GDChallengeBattleTeamUICtrl gDChallengeBattleTeamUICtrl = GameObjectInstanteUtil.Instantiate(m_teamPrefab, m_teamPrefab.transform.parent).AddPrefabController<GDChallengeBattleTeamUICtrl>();
					gDChallengeBattleTeamUICtrl.Init(m_heroPrefab);
					gDChallengeBattleTeamUICtrl.ActionOnReset = OnResetClick;
					gDChallengeBattleTeamUICtrl.ActionOnTeamClick = OnTeamClick;
					m_teamCtrls.Add(gDChallengeBattleTeamUICtrl);
				}
			}
			for (; i < m_teamCtrls.Count; i++)
			{
				GDChallengeBattleTeamUICtrl gDChallengeBattleTeamUICtrl2 = m_teamCtrls.get_Item(i);
				if (!(gDChallengeBattleTeamUICtrl2 == null))
				{
					gDChallengeBattleTeamUICtrl2.SetActiveSafely(p2: false);
				}
			}
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1.ID);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(gDTribulationLevelInfo.LevelID);
		List<GDTribulationBattleRecordInfo> list = gDTribulationLevelInfo?.BattleRecordInfos;
		int j;
		for (j = 0; j < p1.BattleRecordNum; j++)
		{
			GDChallengeBattleTeamUICtrl gDChallengeBattleTeamUICtrl3 = m_teamCtrls.get_Item(j);
			gDChallengeBattleTeamUICtrl3.SetActiveSafely(p2: true);
			gDChallengeBattleTeamUICtrl3.UpdateView(list?.Find((GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo) => gDTribulationBattleRecordInfo.Difficulty == p1.BattleSceneIDS.get_Item(j).Diff), p3: ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneIDS.get_Item(j).BattleSceneId).DefaultNpcLevel, p2: j, p4: p1.BattleSceneIDS.get_Item(j).Diff);
		}
		bool flag = !GDTribulationMainUtil.IsLevelUnlock(configDataGDTribulationLevelInfo.EntryId, p1.ID);
		string text = ((list != null && list.Count >= p1.BattleRecordNum) ? "Gray" : "Normal");
		m_goToBtnState.SetToUIStateExtra(flag ? "Lock" : text);
	}

	private void UpdateTreasureExpiredTime(TimeSpan p1)
	{
		m_rewardTimeRoot.SetActiveSafely(p2: true);
		if (m_treasureEndTime == DateTime.MaxValue)
		{
			m_rewardTimeRoot.SetActiveSafely(p2: false);
			m_rewardTimeText.SetTextSafely(string.Empty);
		}
		else
		{
			string p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip);
			m_rewardTimeText.SetTextSafely(UIUtility.TimeSpanToString4(p1, p2));
		}
	}

	private void UpdateAchieveInfo(ConfigDataGDTribulationChallengeBattleInfo p1)
	{
		GDChallengeLevelInfo gDChallengeLevelInfo = p1.BattleSceneIDS.get_Item(0);
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024HVb(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId), BattleType.BattleType_None);
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataBattleAchievementInfo item in list)
		{
			if (!item.IsHide)
			{
				if (AchievementUtility.IsAchievementCompleted(item.ID))
				{
					num2++;
				}
				num++;
			}
		}
		m_achieveValueText.SetTextSafely($"{num2}/{num}");
		m_achieveGroupRoot.SetActiveSafely(num > 0);
	}

	private void OnTreasureClick(LimitTreasureInfo p1, GDChallengeRewardState p2)
	{
		if (ActionOnTreasureclick != null)
		{
			ActionOnTreasureclick(p1, p2);
		}
	}

	private void OnResetClick(int p1)
	{
		if (ActionOnReset != null)
		{
			ActionOnReset(p1);
		}
	}

	private void OnTeamClick()
	{
		if (ActionOnTeamClick != null)
		{
			ActionOnTeamClick();
		}
	}
}
