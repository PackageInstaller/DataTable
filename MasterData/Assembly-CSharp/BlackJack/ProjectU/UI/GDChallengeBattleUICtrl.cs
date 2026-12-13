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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataGDTribulationChallengeBattleInfo _1, ConfigDataBattleSceneInfo _1)
	{
		m_titleText.SetTextSafely(_1.SceneName);
		m_descText.SetTextSafely(_1.SceneDesc);
		m_levelValueText.SetTextSafely(_1.DefaultNpcLevel);
		UpdateRewardInfo(_1);
		UpdateTeamInfo(_1);
		UpdateAchieveInfo(_1);
	}

	public void UpdateRewardInfo(ConfigDataGDTribulationChallengeBattleInfo _1)
	{
		foreach (GDChallengeBattleRewardUICtrl rewardCtrl in m_rewardCtrls)
		{
			rewardCtrl.SetActiveSafely(_1: false);
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(_1.ID);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(gDTribulationLevelInfo.LevelID);
		int num = 0;
		float num2 = 0f;
		DateTime treasureEndTime = DateTime.MaxValue;
		foreach (LimitTreasureInfo item in _1.LimitTreasureInfo)
		{
			if (num >= m_rewardCtrls.Count)
			{
				break;
			}
			GDChallengeBattleRewardUICtrl gDChallengeBattleRewardUICtrl = m_rewardCtrls.get_Item(num);
			gDChallengeBattleRewardUICtrl.SetActiveSafely(_1: true);
			gDChallengeBattleRewardUICtrl.UpdateView(gDTribulationLevelInfo, item);
			if (gDTribulationLevelInfo.LimitTreasureInfos.TryGetValue(item.TId, out var _))
			{
				num2 += 0.3f;
			}
			Transform transform = gDChallengeBattleRewardUICtrl.transform.Find("IconImage");
			if (item.EndWeeks > 0)
			{
				treasureEndTime = GDTribulationMainUtil.GetChallengeTreasureEndTime(configDataGDTribulationLevelInfo.EntryId, item);
				transform.SetActiveSafely(_1: true);
			}
			else
			{
				transform.SetActiveSafely(_1: false);
			}
			num++;
		}
		m_treasureEndTime = treasureEndTime;
		num2 = ((num2 > 0.8f) ? 1f : num2);
		m_progressBar.fillAmount = num2;
		TimeSpan timeSpan = m_treasureEndTime - GameStaticVar.gamePlayer._0024NTd();
		UpdateTreasureExpiredTime(timeSpan);
	}

	public void OnTick()
	{
		if (!(m_treasureEndTime == DateTime.MaxValue))
		{
			TimeSpan timeSpan = m_treasureEndTime - GameStaticVar.gamePlayer._0024NTd();
			if (timeSpan.Days <= 0)
			{
				UpdateTreasureExpiredTime(timeSpan);
			}
		}
	}

	public void UpdateTeamInfo(ConfigDataGDTribulationChallengeBattleInfo _1)
	{
		if (m_teamCtrls.IsNullOrEmpty() || m_teamCtrls.Count != _1.BattleRecordNum)
		{
			if (m_teamCtrls == null)
			{
				m_teamCtrls = new List<GDChallengeBattleTeamUICtrl>(_1.BattleRecordNum);
			}
			int i;
			for (i = 0; i < _1.BattleRecordNum; i++)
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
					gDChallengeBattleTeamUICtrl2.SetActiveSafely(_1: false);
				}
			}
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(_1.ID);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(gDTribulationLevelInfo.LevelID);
		List<GDTribulationBattleRecordInfo> list = gDTribulationLevelInfo?.BattleRecordInfos;
		int j;
		for (j = 0; j < _1.BattleRecordNum; j++)
		{
			GDChallengeBattleTeamUICtrl gDChallengeBattleTeamUICtrl3 = m_teamCtrls.get_Item(j);
			gDChallengeBattleTeamUICtrl3.SetActiveSafely(_1: true);
			GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = list?.Find((GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo2) => gDTribulationBattleRecordInfo2.Difficulty == _1.BattleSceneIDS.get_Item(j).Diff);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneIDS.get_Item(j).BattleSceneId);
			gDChallengeBattleTeamUICtrl3.UpdateView(gDTribulationBattleRecordInfo, j, configDataBattleSceneInfo.DefaultNpcLevel, _1.BattleSceneIDS.get_Item(j).Diff);
		}
		bool flag = !GDTribulationMainUtil.IsLevelUnlock(configDataGDTribulationLevelInfo.EntryId, _1.ID);
		string text = ((list != null && list.Count >= _1.BattleRecordNum) ? "Gray" : "Normal");
		m_goToBtnState.SetToUIStateExtra(flag ? "Lock" : text);
	}

	private void UpdateTreasureExpiredTime(TimeSpan _1)
	{
		m_rewardTimeRoot.SetActiveSafely(_1: true);
		if (m_treasureEndTime == DateTime.MaxValue)
		{
			m_rewardTimeRoot.SetActiveSafely(_1: false);
			m_rewardTimeText.SetTextSafely(string.Empty);
		}
		else
		{
			string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleStageEndTip);
			m_rewardTimeText.SetTextSafely(UIUtility.TimeSpanToString4(_1, text));
		}
	}

	private void UpdateAchieveInfo(ConfigDataGDTribulationChallengeBattleInfo _1)
	{
		GDChallengeLevelInfo gDChallengeLevelInfo = _1.BattleSceneIDS.get_Item(0);
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024avb(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId), BattleType.BattleType_None);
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

	private void OnTreasureClick(LimitTreasureInfo _1, GDChallengeRewardState _1)
	{
		if (ActionOnTreasureclick != null)
		{
			ActionOnTreasureclick(_1, _1);
		}
	}

	private void OnResetClick(int _1)
	{
		if (ActionOnReset != null)
		{
			ActionOnReset(_1);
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
