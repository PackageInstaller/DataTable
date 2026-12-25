using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBossDamageNumUIController : UIControllerBase
{
	private int m_targetStageIndex;

	private AbysslChallengeLevel m_abyssLevelInfo;

	private List<ConfigDataAbysslChallengeDamageInfo> m_abyssConfList = new List<ConfigDataAbysslChallengeDamageInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_totalDamageRoot;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_damageState;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_stageStateCtrl;

	[AutoBind("./AccomplishGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_accomplishStateCtrl;

	[AutoBind("./ShowStateChage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_targetNumStateCtrl;

	[AutoBind("./ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_totalDamageText;

	[AutoBind("./ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_targetDamageText;

	private List<BotBattleRewardInfo> m_botRewardInfo;

	private readonly List<ConfigDataSixXuanXuDamageRewardInfo> m_sixXuanXuDamageRewardList = new List<ConfigDataSixXuanXuDamageRewardInfo>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_accomplishStateCtrl.SetActiveSafely(p2: false);
	}

	public void InitAbyssDamageInfo(int p1, AbysslChallengeLevel p2)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_SouShenBoss:
			InitSouShenBossDamageInfo(p1);
			return;
		case BattleType.BattleType_XiyouBoss:
			InitXiYouBossDamageInfo(p1);
			return;
		case BattleType.BattleType_AbyssReappear:
			ShowAbyssReappearBossDamageInfo(p1: true);
			return;
		case BattleType.BattleType_AbysslChallengeNewHard:
			ShowNewHardBossDamageInfo(p1: true, p1);
			return;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			ShowBogGameDamageInfo(p1: true, p1);
			return;
		case BattleType.BattleType_BossChallenge:
			ShowBossChallengeTotalDamage(p1);
			return;
		case BattleType.BattleType_SixXuanXu:
			ShowSixXuanXuDamageInfo(p1: true, p1);
			return;
		}
		m_abyssLevelInfo = p2;
		if (m_abyssLevelInfo != null)
		{
			m_abyssConfList = m_abyssLevelInfo._0024YnE().ToList();
			int num = p2._0024ynE(p1);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p1);
			SetCurrStage(num);
			m_targetStageIndex = GetTargetStageIndex(num);
			if (m_targetStageIndex == -1)
			{
				m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			}
			else
			{
				ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = m_abyssConfList.get_Item(m_targetStageIndex);
				m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(configDataAbysslChallengeDamageInfo.StageDamage);
				m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
			}
			ShowEnd(p1: true);
		}
	}

	public void ShowBossTotalDamage(int p1)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_SouShenBoss:
			ShowSouShenBossTotalDamage(p1);
			return;
		case BattleType.BattleType_XiyouBoss:
			ShowXiYouBossTotalDamage(p1);
			return;
		case BattleType.BattleType_AbyssReappear:
			ShowAbyssReappearBossDamageInfo(p1: false);
			return;
		case BattleType.BattleType_AbysslChallengeNewHard:
			ShowNewHardBossDamageInfo(p1: false, p1);
			return;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			ShowBogGameDamageInfo(p1: false, p1);
			return;
		case BattleType.BattleType_BossChallenge:
			if (BattleHelper._0024mVb())
			{
				ShowBossChallengeTotalDamage(p1);
			}
			return;
		case BattleType.BattleType_SixXuanXu:
			ShowSixXuanXuDamageInfo(p1: false, p1);
			return;
		}
		if (m_abyssLevelInfo == null)
		{
			return;
		}
		m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
		m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		int num = m_abyssLevelInfo._0024ynE(p1);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p1);
		SetCurrStage(num);
		int targetStageIndex = GetTargetStageIndex(num);
		if (targetStageIndex == m_targetStageIndex)
		{
			return;
		}
		m_targetStageIndex = targetStageIndex;
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			UpdateTargetDamageInfo();
			return;
		}
		m_accomplishStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			UpdateTargetDamageInfo();
		});
	}

	private void UpdateTargetDamageInfo()
	{
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			return;
		}
		int stageDamage = m_abyssConfList.get_Item(m_targetStageIndex).StageDamage;
		m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(stageDamage);
	}

	public void HideBossTotalDamage(bool p1 = false)
	{
		m_totalDamageRoot.SetToUIStateExtra("Close", p1, p3: false, (bool flag) =>
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(p2: false);
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_abyssLevelInfo = null;
		m_abyssConfList.Clear();
		m_sixXuanXuDamageRewardList.Clear();
	}

	private void ShowEnd(bool p1)
	{
		string p2 = ((BattleStaticVar.battleType == BattleType.BattleType_XiyouBoss || BattleStaticVar.battleType == BattleType.BattleType_BotGame || BattleStaticVar.battleType == BattleType.BattleType_BotGameReward || BattleStaticVar.battleType == BattleType.BattleType_BotGameOldWorld || BattleStaticVar.battleType == BattleType.BattleType_BotGameRewardOldWorld) ? "Xiyou" : "Normal");
		if (BattleHelper._0024mVb())
		{
			p2 = "SanGuo";
		}
		m_damageState.SetToUIStateExtra(p2);
	}

	private int GetTargetStageIndex(int p1)
	{
		int num = m_abyssConfList.Max((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex);
		if (p1 == num)
		{
			return -1;
		}
		int num2 = m_abyssLevelInfo._0024WKB();
		if (num2 + 1 > p1 && num2 + 1 <= num)
		{
			return num2 + 1;
		}
		return p1 + 1;
	}

	private void SetCurrStage(int p1)
	{
		if (p1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = m_abyssLevelInfo._0024YnE().ToList().get_Item(p1);
		m_stageStateCtrl.SetToUIStateExtra(configDataAbysslChallengeDamageInfo.DamageEvaluate);
	}

	private void ShowAbyssReappearBossDamageInfo(bool p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_AbyssReappear).FirstOrDefault();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024Mke())
		{
			Debug.LogError("没有开启的妄执之渊活动");
			return;
		}
		AbyssReappearLevelInfo abyssReappearLevelInfo = GameStaticVar.gamePlayer._0024MTd(iLBOperationalActivityBase._0024eke());
		if (abyssReappearLevelInfo == null)
		{
			Debug.LogError($"找不到妄执之渊levelInfo id{iLBOperationalActivityBase._0024eke()}");
			return;
		}
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(abyssReappearLevelInfo.LevelId);
		if (configDataAbyssReappearLevelInfo == null)
		{
			Debug.LogError($"找不到妄执之渊levelConfig id{abyssReappearLevelInfo.LevelId}");
			return;
		}
		if (configDataAbyssReappearLevelInfo.DamageRewards.Count == 0)
		{
			Debug.LogError("DamageRewards 字段为空");
			return;
		}
		if (!p1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		}
		int abyssReappearDamageStageIndex = GetAbyssReappearDamageStageIndex(configDataAbyssReappearLevelInfo);
		if (abyssReappearDamageStageIndex < 0)
		{
			return;
		}
		AbyssReappearDamageReward abyssReappearDamageReward = configDataAbyssReappearLevelInfo.DamageRewards.get_Item(abyssReappearDamageStageIndex);
		SetAbyssReappearCurrStage(abyssReappearDamageReward.Rarity);
		BattleActorChar battleActorChar = BattleHelper._0024gVb();
		if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
		{
			float num = 1f - ((battleActorChar == null) ? 0f : ((float)battleActorChar.GetHpPercent() * 1f / 10000f));
			m_totalDamageText.text = $"{Mathf.CeilToInt(num * 100f)}%";
		}
		else
		{
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId));
		}
		m_targetStageIndex = ((abyssReappearDamageStageIndex < configDataAbyssReappearLevelInfo.DamageRewards.Count) ? abyssReappearDamageStageIndex : (-1));
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
		}
		else
		{
			AbyssReappearDamageReward abyssReappearDamageReward2 = configDataAbyssReappearLevelInfo.DamageRewards.get_Item(m_targetStageIndex);
			m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
			if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
			{
				float num2 = (float)abyssReappearDamageReward2.EvaluateValue * 1f / 10000f;
				m_targetDamageText.text = num2.ToString("0%");
			}
			else
			{
				m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(abyssReappearDamageReward2.EvaluateValue);
			}
		}
		if (p1)
		{
			ShowEnd(p1: true);
		}
	}

	private int GetAbyssReappearDamageStageIndex(ConfigDataAbyssReappearLevelInfo p1)
	{
		if (p1.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
		{
			BattleActorChar battleActorChar = BattleHelper._0024gVb();
			if (battleActorChar == null)
			{
				return p1.DamageRewards.Count - 1;
			}
			float num = (float)battleActorChar.GetHpPercent() * 1f / 10000f;
			for (int i = 0; i < p1.DamageRewards.Count; i++)
			{
				float num2 = 1f - (float)p1.DamageRewards.get_Item(i).EvaluateValue * 1f / 10000f;
				if (num > num2)
				{
					return i;
				}
			}
			return p1.DamageRewards.Count - 1;
		}
		int num3 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
		for (int j = 0; j < p1.DamageRewards.Count; j++)
		{
			int evaluateValue = p1.DamageRewards.get_Item(j).EvaluateValue;
			if (num3 < evaluateValue)
			{
				return j;
			}
		}
		return p1.DamageRewards.Count - 1;
	}

	private void SetAbyssReappearCurrStage(int p1)
	{
		if (p1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
		}
		else
		{
			m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)p1));
		}
	}

	private void ShowBogGameDamageInfo(bool p1, int p2)
	{
		if (m_botRewardInfo.IsNullOrEmpty())
		{
			if (m_botRewardInfo == null)
			{
				m_botRewardInfo = new List<BotBattleRewardInfo>();
			}
			m_botRewardInfo.Clear();
			int p3 = GameStaticVar.gamePlayer._0024TlD();
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p3);
			if (configDataBotGameEntryInfo != null)
			{
				m_botRewardInfo.AddRange(configDataBotGameEntryInfo.BattleRewardInfo);
			}
		}
		if (!p1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		}
		int bogGameDamageStageIndex = GetBogGameDamageStageIndex(p2);
		SetBogGameCurrStage(bogGameDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p2);
		int num = GameStaticVar.gamePlayer._0024Dvd();
		num = ((num > p2) ? num : p2);
		int bogGameDamageStageIndex2 = GetBogGameDamageStageIndex(num);
		m_targetStageIndex = GetBogGameTargetStageIndex(bogGameDamageStageIndex2);
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
		}
		else
		{
			BotBattleRewardInfo botBattleRewardInfo = m_botRewardInfo.get_Item(m_targetStageIndex);
			m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(botBattleRewardInfo.Score);
			m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
		}
		if (p1)
		{
			ShowEnd(p1: true);
		}
	}

	private int GetBogGameDamageStageIndex(int p1)
	{
		for (int num = m_botRewardInfo.Count - 1; num >= 0; num--)
		{
			if (m_botRewardInfo.get_Item(num).Score <= p1)
			{
				return num;
			}
		}
		return -1;
	}

	private void SetBogGameCurrStage(int p1)
	{
		if (p1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		string botGameRarityName = BotGameUtility.GetBotGameRarityName(m_botRewardInfo.get_Item(p1).Rarity);
		m_stageStateCtrl.SetToUIStateExtra(botGameRarityName);
	}

	private int GetBogGameTargetStageIndex(int p1)
	{
		int num = m_botRewardInfo.Count - 1;
		if (p1 >= num)
		{
			return -1;
		}
		return p1 + 1;
	}

	private void ShowBossChallengeTotalDamage(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024KKd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p2);
		if (configDataBossChallengeLevelInfo != null)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
			long p3 = CalBossChallengeTotalDamage(configDataBossChallengeLevelInfo, p1);
			int bossChallengeDamageStageIndex = GetBossChallengeDamageStageIndex(configDataBossChallengeLevelInfo, p3);
			SetBossChallengeCurrStage(bossChallengeDamageStageIndex);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p1);
			m_targetDamageText.SetTextSafely(p3.ToString());
		}
	}

	private long CalBossChallengeTotalDamage(ConfigDataBossChallengeLevelInfo p1, int p2)
	{
		return p1.BaseScore + (long)p2 * (long)p1.BaseScorePara / 10000;
	}

	private int GetBossChallengeDamageStageIndex(ConfigDataBossChallengeLevelInfo p1, long p2)
	{
		int count = p1.Stage.Count;
		if (count == 0)
		{
			return -1;
		}
		int num = Math.Min(count, 4);
		for (int i = 0; i < count; i++)
		{
			if (p2 < p1.Stage.get_Item(i))
			{
				return Math.Min(i + 1, num);
			}
		}
		return num;
	}

	private void SetBossChallengeCurrStage(int p1)
	{
		if (p1 <= 0)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		Rarity p2 = (Rarity)Math.Min(p1, 4);
		m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(p2));
	}

	private void ShowNewHardBossDamageInfo(bool p1, int p2)
	{
		if (m_abyssConfList.IsNullOrEmpty())
		{
			m_abyssConfList.Clear();
			int newHardDamageGroupId = ConfigDataAbysslChallengeExtInfo.Default.NewHardDamageGroupId;
			foreach (KeyValuePair<int, ConfigDataAbysslChallengeDamageInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeDamageInfo())
			{
				if (item.Value.DamageGroupId == newHardDamageGroupId)
				{
					m_abyssConfList.Add(item.Value);
				}
			}
		}
		if (!p1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		}
		int newHardDamageStageIndex = GetNewHardDamageStageIndex(p2);
		SetNewHardCurrStage(newHardDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p2);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		if (abyssChallengeRoundInfo != null)
		{
			int secondTopDamage = abyssChallengeRoundInfo.SecondTopDamage;
			secondTopDamage = ((secondTopDamage > p2) ? secondTopDamage : p2);
			int newHardDamageStageIndex2 = GetNewHardDamageStageIndex(secondTopDamage);
			m_targetStageIndex = GetNewHardTargetStageIndex(newHardDamageStageIndex2);
			if (m_targetStageIndex == -1)
			{
				m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			}
			else
			{
				ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = m_abyssConfList.get_Item(m_targetStageIndex);
				m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(configDataAbysslChallengeDamageInfo.StageDamage);
				m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
			}
			if (p1)
			{
				ShowEnd(p1: true);
			}
		}
	}

	private int GetNewHardDamageStageIndex(int p1)
	{
		return m_abyssConfList.LastOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => p1 >= configDataAbysslChallengeDamageInfo.StageDamage)?.StageIndex ?? (-1);
	}

	private void SetNewHardCurrStage(int p1)
	{
		if (p1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = m_abyssConfList.get_Item(p1);
		m_stageStateCtrl.SetToUIStateExtra(configDataAbysslChallengeDamageInfo.DamageEvaluate);
	}

	private int GetNewHardTargetStageIndex(int p1)
	{
		int num = m_abyssConfList.Max((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex);
		if (p1 >= num)
		{
			return -1;
		}
		return p1 + 1;
	}

	private void ShowSixXuanXuDamageInfo(bool p1, int p2)
	{
		int p3 = GameStaticVar.gamePlayer._0024KKd(2);
		InitSixXuanXuDamageRewardConfigs(p3);
		if (m_sixXuanXuDamageRewardList.Count == 0)
		{
			HideBossTotalDamage(p1: true);
			return;
		}
		if (!p1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		}
		int p4 = GameStaticVar.gamePlayer._0024KKd(0);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p4);
		p2 = ((configDataSixXuanXuLevelInfo == null || configDataSixXuanXuLevelInfo.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE) ? BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId) : BattleStaticVar.mainBattle._0024yfd(BattleStaticVar.hostUserId));
		int sixXuanXuDamageStageIndex = GetSixXuanXuDamageStageIndex(p2);
		SetSixXuanXuCurrStage(sixXuanXuDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p2);
		m_targetStageIndex = GetSixXuanXuTargetStageIndex(sixXuanXuDamageStageIndex);
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
		}
		else
		{
			ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo = m_sixXuanXuDamageRewardList.get_Item(m_targetStageIndex);
			m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(configDataSixXuanXuDamageRewardInfo.NeedDamage);
			m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
		}
		if (p1)
		{
			ShowEnd(p1: true);
		}
	}

	private void InitSixXuanXuDamageRewardConfigs(int p1)
	{
		if (m_sixXuanXuDamageRewardList.Count <= 0)
		{
			m_sixXuanXuDamageRewardList.Clear();
			List<ConfigDataSixXuanXuDamageRewardInfo> damageRewardConfigs = SixXuanXuUtil.GetDamageRewardConfigs(p1);
			if (damageRewardConfigs != null)
			{
				m_sixXuanXuDamageRewardList.AddRange(damageRewardConfigs);
			}
		}
	}

	private int GetSixXuanXuDamageStageIndex(int p1)
	{
		for (int num = m_sixXuanXuDamageRewardList.Count - 1; num >= 0; num--)
		{
			if (p1 >= m_sixXuanXuDamageRewardList.get_Item(num).NeedDamage)
			{
				return num;
			}
		}
		return -1;
	}

	private int GetSixXuanXuTargetStageIndex(int p1)
	{
		int num = m_sixXuanXuDamageRewardList.Count - 1;
		if (p1 >= num)
		{
			return -1;
		}
		return p1 + 1;
	}

	private void SetSixXuanXuCurrStage(int p1)
	{
		if (p1 < 0 || p1 >= m_sixXuanXuDamageRewardList.Count)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo = m_sixXuanXuDamageRewardList.get_Item(p1);
		m_stageStateCtrl.SetToUIStateExtra(configDataSixXuanXuDamageRewardInfo.DamageEvaluate);
	}

	private void InitSouShenBossDamageInfo(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024KKd(2);
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(p2);
		if (configDataSouShenBossChallengeInfo == null)
		{
			return;
		}
		int souShenDamageStageIndex = GetSouShenDamageStageIndex(configDataSouShenBossChallengeInfo, p1);
		if (souShenDamageStageIndex >= 0)
		{
			BossDamageRewardInfo bossDamageRewardInfo = configDataSouShenBossChallengeInfo.DamageRewards.get_Item(souShenDamageStageIndex);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p1);
			SetSouShenCurrStage(bossDamageRewardInfo.Rarity);
			m_targetStageIndex = ((souShenDamageStageIndex < configDataSouShenBossChallengeInfo.DamageRewards.Count) ? souShenDamageStageIndex : (-1));
			if (m_targetStageIndex == -1)
			{
				m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			}
			else
			{
				BossDamageRewardInfo bossDamageRewardInfo2 = configDataSouShenBossChallengeInfo.DamageRewards.get_Item(m_targetStageIndex);
				m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(bossDamageRewardInfo2.Damage);
				m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
			}
			ShowEnd(p1: true);
		}
	}

	private void ShowSouShenBossTotalDamage(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024KKd(2);
		ConfigDataSouShenBossChallengeInfo challengeConfig = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(p2);
		if (challengeConfig == null)
		{
			return;
		}
		m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
		m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		int souShenDamageStageIndex = GetSouShenDamageStageIndex(challengeConfig, p1);
		if (souShenDamageStageIndex < 0 || souShenDamageStageIndex >= challengeConfig.DamageRewards.Count)
		{
			return;
		}
		BossDamageRewardInfo bossDamageRewardInfo = challengeConfig.DamageRewards.get_Item(souShenDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p1);
		SetSouShenCurrStage(bossDamageRewardInfo.Rarity);
		int num = ((souShenDamageStageIndex < challengeConfig.DamageRewards.Count) ? souShenDamageStageIndex : (-1));
		if (num == m_targetStageIndex)
		{
			return;
		}
		m_targetStageIndex = num;
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			UpdateSouShenTargetDamageInfo(challengeConfig);
			return;
		}
		m_accomplishStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			UpdateSouShenTargetDamageInfo(challengeConfig);
		});
	}

	private void UpdateSouShenTargetDamageInfo(ConfigDataSouShenBossChallengeInfo p1)
	{
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			return;
		}
		BossDamageRewardInfo bossDamageRewardInfo = p1.DamageRewards.get_Item(m_targetStageIndex);
		m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(bossDamageRewardInfo.Damage);
	}

	private int GetSouShenDamageStageIndex(ConfigDataSouShenBossChallengeInfo p1, int p2)
	{
		int count = p1.DamageRewards.Count;
		for (int i = 0; i < count; i++)
		{
			if (p2 < p1.DamageRewards.get_Item(i).Damage)
			{
				return i;
			}
		}
		return p1.DamageRewards.Count - 1;
	}

	private void SetSouShenCurrStage(int p1)
	{
		if (p1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
		}
		else
		{
			m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)p1));
		}
	}

	private void InitXiYouBossDamageInfo(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024HfD();
		ConfigDataXiyouBossChallengeInfo configDataXiyouBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(p2);
		if (configDataXiyouBossChallengeInfo == null)
		{
			return;
		}
		int xiYouDamageStageIndex = GetXiYouDamageStageIndex(configDataXiyouBossChallengeInfo, p1);
		if (xiYouDamageStageIndex >= 0)
		{
			long p3 = CalTotalDamage(p1);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(p3);
			DamageRewardInfo damageRewardInfo = configDataXiyouBossChallengeInfo.DamageRewards.get_Item(xiYouDamageStageIndex);
			SetXiYouCurrStage(damageRewardInfo.Rarity);
			m_targetStageIndex = ((xiYouDamageStageIndex < configDataXiyouBossChallengeInfo.DamageRewards.Count) ? xiYouDamageStageIndex : (-1));
			if (m_targetStageIndex == -1)
			{
				m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			}
			else
			{
				DamageRewardInfo damageRewardInfo2 = configDataXiyouBossChallengeInfo.DamageRewards.get_Item(m_targetStageIndex);
				m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(damageRewardInfo2.Damage);
				m_targetNumStateCtrl.SetToUIStateExtra("ShowTwo");
			}
			ShowEnd(p1: true);
		}
	}

	private void ShowXiYouBossTotalDamage(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024HfD();
		ConfigDataXiyouBossChallengeInfo challengeConfig = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(p2);
		if (challengeConfig == null)
		{
			return;
		}
		m_totalDamageRoot.gameObject.SetActiveSafely(p2: true);
		m_totalDamageRoot.SetToUIStateExtra("Show", p2: false, p3: false, ShowEnd);
		long num = CalTotalDamage(p1);
		int xiYouDamageStageIndex = GetXiYouDamageStageIndex(challengeConfig, num);
		if (xiYouDamageStageIndex < 0 || xiYouDamageStageIndex >= challengeConfig.DamageRewards.Count)
		{
			return;
		}
		DamageRewardInfo damageRewardInfo = challengeConfig.DamageRewards.get_Item(xiYouDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		SetXiYouCurrStage(damageRewardInfo.Rarity);
		int num2 = ((xiYouDamageStageIndex < challengeConfig.DamageRewards.Count) ? xiYouDamageStageIndex : (-1));
		if (num2 == m_targetStageIndex)
		{
			return;
		}
		m_targetStageIndex = num2;
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			UpdateXiYouTargetDamageInfo(challengeConfig);
			return;
		}
		m_accomplishStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			UpdateXiYouTargetDamageInfo(challengeConfig);
		});
	}

	private long CalTotalDamage(int p1)
	{
		long result = p1;
		XiyouGameRecordInfo xiyouGameRecordInfo = GameStaticVar.gamePlayer._0024IfD();
		if (xiyouGameRecordInfo != null)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameRecordInfo.DifficultyConfId);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				result = (long)p1 * (long)configDataXiyouDifficultyEffectInfo.BossDamageRate / 10000;
			}
		}
		return result;
	}

	private void UpdateXiYouTargetDamageInfo(ConfigDataXiyouBossChallengeInfo p1)
	{
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			return;
		}
		DamageRewardInfo damageRewardInfo = p1.DamageRewards.get_Item(m_targetStageIndex);
		m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(damageRewardInfo.Damage);
	}

	private int GetXiYouDamageStageIndex(ConfigDataXiyouBossChallengeInfo p1, long p2)
	{
		int count = p1.DamageRewards.Count;
		for (int i = 0; i < count; i++)
		{
			if (p2 < p1.DamageRewards.get_Item(i).Damage)
			{
				return i;
			}
		}
		return p1.DamageRewards.Count - 1;
	}

	private void SetXiYouCurrStage(int p1)
	{
		if (p1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
		}
		else
		{
			m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)p1));
		}
	}
}
