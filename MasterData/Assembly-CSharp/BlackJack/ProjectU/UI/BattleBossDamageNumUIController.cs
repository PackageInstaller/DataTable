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
		m_accomplishStateCtrl.SetActiveSafely(_1: false);
	}

	public void InitAbyssDamageInfo(int _1, AbysslChallengeLevel _1)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_SouShenBoss:
			InitSouShenBossDamageInfo(_1);
			return;
		case BattleType.BattleType_XiyouBoss:
			InitXiYouBossDamageInfo(_1);
			return;
		case BattleType.BattleType_AbyssReappear:
			ShowAbyssReappearBossDamageInfo(_1: true);
			return;
		case BattleType.BattleType_AbysslChallengeNewHard:
			ShowNewHardBossDamageInfo(_1: true, _1);
			return;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			ShowBogGameDamageInfo(_1: true, _1);
			return;
		case BattleType.BattleType_BossChallenge:
			ShowBossChallengeTotalDamage(_1);
			return;
		case BattleType.BattleType_SixXuanXu:
			ShowSixXuanXuDamageInfo(_1: true, _1);
			return;
		}
		m_abyssLevelInfo = _1;
		if (m_abyssLevelInfo != null)
		{
			m_abyssConfList = m_abyssLevelInfo._0024QEE().ToList();
			int num = _1._0024qEE(_1);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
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
			ShowEnd(_1: true);
		}
	}

	public void ShowBossTotalDamage(int _1)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_SouShenBoss:
			ShowSouShenBossTotalDamage(_1);
			return;
		case BattleType.BattleType_XiyouBoss:
			ShowXiYouBossTotalDamage(_1);
			return;
		case BattleType.BattleType_AbyssReappear:
			ShowAbyssReappearBossDamageInfo(_1: false);
			return;
		case BattleType.BattleType_AbysslChallengeNewHard:
			ShowNewHardBossDamageInfo(_1: false, _1);
			return;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			ShowBogGameDamageInfo(_1: false, _1);
			return;
		case BattleType.BattleType_BossChallenge:
			if (BattleHelper._0024avb())
			{
				ShowBossChallengeTotalDamage(_1);
			}
			return;
		case BattleType.BattleType_SixXuanXu:
			ShowSixXuanXuDamageInfo(_1: false, _1);
			return;
		}
		if (m_abyssLevelInfo == null)
		{
			return;
		}
		m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
		m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		int num = m_abyssLevelInfo._0024qEE(_1);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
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
		m_accomplishStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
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

	public void HideBossTotalDamage(bool _1 = false)
	{
		m_totalDamageRoot.SetToUIStateExtra("Close", _1, _1: false, delegate
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(_1: false);
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_abyssLevelInfo = null;
		m_abyssConfList.Clear();
		m_sixXuanXuDamageRewardList.Clear();
	}

	private void ShowEnd(bool _1)
	{
		string text = ((BattleStaticVar.battleType == BattleType.BattleType_XiyouBoss || BattleStaticVar.battleType == BattleType.BattleType_BotGame || BattleStaticVar.battleType == BattleType.BattleType_BotGameReward || BattleStaticVar.battleType == BattleType.BattleType_BotGameOldWorld || BattleStaticVar.battleType == BattleType.BattleType_BotGameRewardOldWorld) ? "Xiyou" : "Normal");
		if (BattleHelper._0024avb())
		{
			text = "SanGuo";
		}
		m_damageState.SetToUIStateExtra(text);
	}

	private int GetTargetStageIndex(int _1)
	{
		int num = m_abyssConfList.Max((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex);
		if (_1 == num)
		{
			return -1;
		}
		int num2 = m_abyssLevelInfo._0024pjB();
		if (num2 + 1 > _1 && num2 + 1 <= num)
		{
			return num2 + 1;
		}
		return _1 + 1;
	}

	private void SetCurrStage(int _1)
	{
		if (_1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = m_abyssLevelInfo._0024QEE().ToList().get_Item(_1);
		m_stageStateCtrl.SetToUIStateExtra(configDataAbysslChallengeDamageInfo.DamageEvaluate);
	}

	private void ShowAbyssReappearBossDamageInfo(bool _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_AbyssReappear).FirstOrDefault();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024LCe())
		{
			Debug.LogError("没有开启的妄执之渊活动");
			return;
		}
		AbyssReappearLevelInfo abyssReappearLevelInfo = GameStaticVar.gamePlayer._0024God(iLBOperationalActivityBase._0024dCe());
		if (abyssReappearLevelInfo == null)
		{
			Debug.LogError($"找不到妄执之渊levelInfo id{iLBOperationalActivityBase._0024dCe()}");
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
		if (!_1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		}
		int abyssReappearDamageStageIndex = GetAbyssReappearDamageStageIndex(configDataAbyssReappearLevelInfo);
		if (abyssReappearDamageStageIndex < 0)
		{
			return;
		}
		AbyssReappearDamageReward abyssReappearDamageReward = configDataAbyssReappearLevelInfo.DamageRewards.get_Item(abyssReappearDamageStageIndex);
		SetAbyssReappearCurrStage(abyssReappearDamageReward.Rarity);
		BattleActorChar battleActorChar = BattleHelper._0024uUb();
		if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
		{
			float num = 1f - ((battleActorChar == null) ? 0f : ((float)battleActorChar.GetHpPercent() * 1f / 10000f));
			m_totalDamageText.text = $"{Mathf.CeilToInt(num * 100f)}%";
		}
		else
		{
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(BattleStaticVar.mainBattle._0024UZC(BattleStaticVar.hostUserId));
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
		if (_1)
		{
			ShowEnd(_1: true);
		}
	}

	private int GetAbyssReappearDamageStageIndex(ConfigDataAbyssReappearLevelInfo _1)
	{
		if (_1.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
		{
			BattleActorChar battleActorChar = BattleHelper._0024uUb();
			if (battleActorChar == null)
			{
				return _1.DamageRewards.Count - 1;
			}
			float num = (float)battleActorChar.GetHpPercent() * 1f / 10000f;
			for (int i = 0; i < _1.DamageRewards.Count; i++)
			{
				float num2 = 1f - (float)_1.DamageRewards.get_Item(i).EvaluateValue * 1f / 10000f;
				if (num > num2)
				{
					return i;
				}
			}
			return _1.DamageRewards.Count - 1;
		}
		int num3 = BattleStaticVar.mainBattle._0024UZC(BattleStaticVar.hostUserId);
		for (int j = 0; j < _1.DamageRewards.Count; j++)
		{
			int evaluateValue = _1.DamageRewards.get_Item(j).EvaluateValue;
			if (num3 < evaluateValue)
			{
				return j;
			}
		}
		return _1.DamageRewards.Count - 1;
	}

	private void SetAbyssReappearCurrStage(int _1)
	{
		if (_1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
		}
		else
		{
			m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)_1));
		}
	}

	private void ShowBogGameDamageInfo(bool _1, int _1)
	{
		if (m_botRewardInfo.IsNullOrEmpty())
		{
			if (m_botRewardInfo == null)
			{
				m_botRewardInfo = new List<BotBattleRewardInfo>();
			}
			m_botRewardInfo.Clear();
			int num = GameStaticVar.gamePlayer._0024tfD();
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(num);
			if (configDataBotGameEntryInfo != null)
			{
				m_botRewardInfo.AddRange(configDataBotGameEntryInfo.BattleRewardInfo);
			}
		}
		if (!_1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		}
		int bogGameDamageStageIndex = GetBogGameDamageStageIndex(_1);
		SetBogGameCurrStage(bogGameDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
		int num2 = GameStaticVar.gamePlayer._0024Xpd();
		num2 = ((num2 > _1) ? num2 : _1);
		int bogGameDamageStageIndex2 = GetBogGameDamageStageIndex(num2);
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
		if (_1)
		{
			ShowEnd(_1: true);
		}
	}

	private int GetBogGameDamageStageIndex(int _1)
	{
		for (int num = m_botRewardInfo.Count - 1; num >= 0; num--)
		{
			if (m_botRewardInfo.get_Item(num).Score <= _1)
			{
				return num;
			}
		}
		return -1;
	}

	private void SetBogGameCurrStage(int _1)
	{
		if (_1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		string botGameRarityName = BotGameUtility.GetBotGameRarityName(m_botRewardInfo.get_Item(_1).Rarity);
		m_stageStateCtrl.SetToUIStateExtra(botGameRarityName);
	}

	private int GetBogGameTargetStageIndex(int _1)
	{
		int num = m_botRewardInfo.Count - 1;
		if (_1 >= num)
		{
			return -1;
		}
		return _1 + 1;
	}

	private void ShowBossChallengeTotalDamage(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024Gfd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(num);
		if (configDataBossChallengeLevelInfo != null)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
			long num2 = CalBossChallengeTotalDamage(configDataBossChallengeLevelInfo, _1);
			int bossChallengeDamageStageIndex = GetBossChallengeDamageStageIndex(configDataBossChallengeLevelInfo, num2);
			SetBossChallengeCurrStage(bossChallengeDamageStageIndex);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
			m_targetDamageText.SetTextSafely(num2.ToString());
		}
	}

	private long CalBossChallengeTotalDamage(ConfigDataBossChallengeLevelInfo _1, int _1)
	{
		return _1.BaseScore + (long)_1 * (long)_1.BaseScorePara / 10000;
	}

	private int GetBossChallengeDamageStageIndex(ConfigDataBossChallengeLevelInfo _1, long _1)
	{
		int count = _1.Stage.Count;
		if (count == 0)
		{
			return -1;
		}
		int num = Math.Min(count, 4);
		for (int i = 0; i < count; i++)
		{
			if (_1 < _1.Stage.get_Item(i))
			{
				return Math.Min(i + 1, num);
			}
		}
		return num;
	}

	private void SetBossChallengeCurrStage(int _1)
	{
		if (_1 <= 0)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		Rarity rarity = (Rarity)Math.Min(_1, 4);
		m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(rarity));
	}

	private void ShowNewHardBossDamageInfo(bool _1, int _1)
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
		if (!_1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		}
		int newHardDamageStageIndex = GetNewHardDamageStageIndex(_1);
		SetNewHardCurrStage(newHardDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
		if (abyssChallengeRoundInfo != null)
		{
			int secondTopDamage = abyssChallengeRoundInfo.SecondTopDamage;
			secondTopDamage = ((secondTopDamage > _1) ? secondTopDamage : _1);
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
			if (_1)
			{
				ShowEnd(_1: true);
			}
		}
	}

	private int GetNewHardDamageStageIndex(int _1)
	{
		return m_abyssConfList.LastOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => _1 >= configDataAbysslChallengeDamageInfo.StageDamage)?.StageIndex ?? (-1);
	}

	private void SetNewHardCurrStage(int _1)
	{
		if (_1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = m_abyssConfList.get_Item(_1);
		m_stageStateCtrl.SetToUIStateExtra(configDataAbysslChallengeDamageInfo.DamageEvaluate);
	}

	private int GetNewHardTargetStageIndex(int _1)
	{
		int num = m_abyssConfList.Max((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex);
		if (_1 >= num)
		{
			return -1;
		}
		return _1 + 1;
	}

	private void ShowSixXuanXuDamageInfo(bool _1, int _1)
	{
		int num = GameStaticVar.gamePlayer._0024Gfd(2);
		InitSixXuanXuDamageRewardConfigs(num);
		if (m_sixXuanXuDamageRewardList.Count == 0)
		{
			HideBossTotalDamage(_1: true);
			return;
		}
		if (!_1)
		{
			m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
			m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		}
		int num2 = GameStaticVar.gamePlayer._0024Gfd(0);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num2);
		_1 = ((configDataSixXuanXuLevelInfo == null || configDataSixXuanXuLevelInfo.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE) ? BattleStaticVar.mainBattle._0024UZC(BattleStaticVar.hostUserId) : BattleStaticVar.mainBattle._0024uZC(BattleStaticVar.hostUserId));
		int sixXuanXuDamageStageIndex = GetSixXuanXuDamageStageIndex(_1);
		SetSixXuanXuCurrStage(sixXuanXuDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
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
		if (_1)
		{
			ShowEnd(_1: true);
		}
	}

	private void InitSixXuanXuDamageRewardConfigs(int _1)
	{
		if (m_sixXuanXuDamageRewardList.Count <= 0)
		{
			m_sixXuanXuDamageRewardList.Clear();
			List<ConfigDataSixXuanXuDamageRewardInfo> damageRewardConfigs = SixXuanXuUtil.GetDamageRewardConfigs(_1);
			if (damageRewardConfigs != null)
			{
				m_sixXuanXuDamageRewardList.AddRange(damageRewardConfigs);
			}
		}
	}

	private int GetSixXuanXuDamageStageIndex(int _1)
	{
		for (int num = m_sixXuanXuDamageRewardList.Count - 1; num >= 0; num--)
		{
			if (_1 >= m_sixXuanXuDamageRewardList.get_Item(num).NeedDamage)
			{
				return num;
			}
		}
		return -1;
	}

	private int GetSixXuanXuTargetStageIndex(int _1)
	{
		int num = m_sixXuanXuDamageRewardList.Count - 1;
		if (_1 >= num)
		{
			return -1;
		}
		return _1 + 1;
	}

	private void SetSixXuanXuCurrStage(int _1)
	{
		if (_1 < 0 || _1 >= m_sixXuanXuDamageRewardList.Count)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
			return;
		}
		ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo = m_sixXuanXuDamageRewardList.get_Item(_1);
		m_stageStateCtrl.SetToUIStateExtra(configDataSixXuanXuDamageRewardInfo.DamageEvaluate);
	}

	private void InitSouShenBossDamageInfo(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024Gfd(2);
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(num);
		if (configDataSouShenBossChallengeInfo == null)
		{
			return;
		}
		int souShenDamageStageIndex = GetSouShenDamageStageIndex(configDataSouShenBossChallengeInfo, _1);
		if (souShenDamageStageIndex >= 0)
		{
			BossDamageRewardInfo bossDamageRewardInfo = configDataSouShenBossChallengeInfo.DamageRewards.get_Item(souShenDamageStageIndex);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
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
			ShowEnd(_1: true);
		}
	}

	private void ShowSouShenBossTotalDamage(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024Gfd(2);
		ConfigDataSouShenBossChallengeInfo challengeConfig = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(num);
		if (challengeConfig == null)
		{
			return;
		}
		m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
		m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		int souShenDamageStageIndex = GetSouShenDamageStageIndex(challengeConfig, _1);
		if (souShenDamageStageIndex < 0 || souShenDamageStageIndex >= challengeConfig.DamageRewards.Count)
		{
			return;
		}
		BossDamageRewardInfo bossDamageRewardInfo = challengeConfig.DamageRewards.get_Item(souShenDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(_1);
		SetSouShenCurrStage(bossDamageRewardInfo.Rarity);
		int num2 = ((souShenDamageStageIndex < challengeConfig.DamageRewards.Count) ? souShenDamageStageIndex : (-1));
		if (num2 == m_targetStageIndex)
		{
			return;
		}
		m_targetStageIndex = num2;
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			UpdateSouShenTargetDamageInfo(challengeConfig);
			return;
		}
		m_accomplishStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			UpdateSouShenTargetDamageInfo(challengeConfig);
		});
	}

	private void UpdateSouShenTargetDamageInfo(ConfigDataSouShenBossChallengeInfo _1)
	{
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			return;
		}
		BossDamageRewardInfo bossDamageRewardInfo = _1.DamageRewards.get_Item(m_targetStageIndex);
		m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(bossDamageRewardInfo.Damage);
	}

	private int GetSouShenDamageStageIndex(ConfigDataSouShenBossChallengeInfo _1, int _1)
	{
		int count = _1.DamageRewards.Count;
		for (int i = 0; i < count; i++)
		{
			if (_1 < _1.DamageRewards.get_Item(i).Damage)
			{
				return i;
			}
		}
		return _1.DamageRewards.Count - 1;
	}

	private void SetSouShenCurrStage(int _1)
	{
		if (_1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
		}
		else
		{
			m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)_1));
		}
	}

	private void InitXiYouBossDamageInfo(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024izd();
		ConfigDataXiyouBossChallengeInfo configDataXiyouBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(num);
		if (configDataXiyouBossChallengeInfo == null)
		{
			return;
		}
		int xiYouDamageStageIndex = GetXiYouDamageStageIndex(configDataXiyouBossChallengeInfo, _1);
		if (xiYouDamageStageIndex >= 0)
		{
			long num2 = CalTotalDamage(_1);
			m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(num2);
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
			ShowEnd(_1: true);
		}
	}

	private void ShowXiYouBossTotalDamage(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024izd();
		ConfigDataXiyouBossChallengeInfo challengeConfig = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(num);
		if (challengeConfig == null)
		{
			return;
		}
		m_totalDamageRoot.gameObject.SetActiveSafely(_1: true);
		m_totalDamageRoot.SetToUIStateExtra("Show", _1: false, _1: false, ShowEnd);
		long num2 = CalTotalDamage(_1);
		int xiYouDamageStageIndex = GetXiYouDamageStageIndex(challengeConfig, num2);
		if (xiYouDamageStageIndex < 0 || xiYouDamageStageIndex >= challengeConfig.DamageRewards.Count)
		{
			return;
		}
		DamageRewardInfo damageRewardInfo = challengeConfig.DamageRewards.get_Item(xiYouDamageStageIndex);
		m_totalDamageText.text = SoulAbyssUtility.GetFormatDamageNum(num2);
		SetXiYouCurrStage(damageRewardInfo.Rarity);
		int num3 = ((xiYouDamageStageIndex < challengeConfig.DamageRewards.Count) ? xiYouDamageStageIndex : (-1));
		if (num3 == m_targetStageIndex)
		{
			return;
		}
		m_targetStageIndex = num3;
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			UpdateXiYouTargetDamageInfo(challengeConfig);
			return;
		}
		m_accomplishStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			UpdateXiYouTargetDamageInfo(challengeConfig);
		});
	}

	private long CalTotalDamage(int _1)
	{
		long result = _1;
		XiyouGameRecordInfo xiyouGameRecordInfo = GameStaticVar.gamePlayer._0024jzd();
		if (xiyouGameRecordInfo != null)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameRecordInfo.DifficultyConfId);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				result = (long)_1 * (long)configDataXiyouDifficultyEffectInfo.BossDamageRate / 10000;
			}
		}
		return result;
	}

	private void UpdateXiYouTargetDamageInfo(ConfigDataXiyouBossChallengeInfo _1)
	{
		if (m_targetStageIndex == -1)
		{
			m_targetNumStateCtrl.SetToUIStateExtra("ShowOne");
			return;
		}
		DamageRewardInfo damageRewardInfo = _1.DamageRewards.get_Item(m_targetStageIndex);
		m_targetDamageText.text = SoulAbyssUtility.GetFormatDamageNum(damageRewardInfo.Damage);
	}

	private int GetXiYouDamageStageIndex(ConfigDataXiyouBossChallengeInfo _1, long _1)
	{
		int count = _1.DamageRewards.Count;
		for (int i = 0; i < count; i++)
		{
			if (_1 < _1.DamageRewards.get_Item(i).Damage)
			{
				return i;
			}
		}
		return _1.DamageRewards.Count - 1;
	}

	private void SetXiYouCurrStage(int _1)
	{
		if (_1 == -1)
		{
			m_stageStateCtrl.SetToUIStateExtra("N");
		}
		else
		{
			m_stageStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)_1));
		}
	}
}
