using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultAbyssOfSoulUIController : BattleResultProcessUIController
{
	[AutoBind("./QauiltyImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_qualityStateCtrl;

	[AutoBind("./RecordText", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_newTipObj;

	[AutoBind("./Record/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_recordText;

	[AutoBind("./Record", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_recordStateCtrl;

	public override bool canStart => false;

	protected override void OnStartProcess()
	{
	}

	public void PlayShow()
	{
		gameObject.SetActiveSafely(p2: true);
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		int num = p1.statInfo._0024Tfb(GameStaticVar.gamePlayer._0024qkD());
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		int p2 = p1.preTotalBossDamage;
		string p3 = string.Empty;
		string p4 = "Harm";
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_SouShenBoss:
		{
			int abyssLevelId2 = p1.abyssLevelId;
			ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(abyssLevelId2);
			if (configDataSouShenBossChallengeInfo == null)
			{
				return;
			}
			int count = configDataSouShenBossChallengeInfo.DamageRewards.Count;
			for (int i = 0; i < count; i++)
			{
				if (num < configDataSouShenBossChallengeInfo.DamageRewards.get_Item(i).Damage)
				{
					p3 = UIUtility.GetRarityStateName((Rarity)configDataSouShenBossChallengeInfo.DamageRewards.get_Item(i).Rarity);
					break;
				}
			}
			if (p3 == string.Empty && count > 0)
			{
				p3 = UIUtility.GetRarityStateName((Rarity)configDataSouShenBossChallengeInfo.DamageRewards.get_Item(count - 1).Rarity);
			}
			SouShenGuildHallInfo souShenGuildHallInfo = GameStaticVar.gamePlayer._0024DFe();
			if (souShenGuildHallInfo != null)
			{
				p2 = souShenGuildHallInfo._0024cMb(abyssLevelId2)?.DamageMax ?? 0;
			}
			break;
		}
		case BattleType.BattleType_XiyouBoss:
			UpdateView4XiYouBoss(p1, num, out p2, out p3);
			p4 = "Score";
			break;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			UpdateView4BotGame(p1, num, out p3);
			p4 = "Score";
			break;
		case BattleType.BattleType_AbysslChallengeNewHard:
		{
			int newHardDamageGroupId = ConfigDataAbysslChallengeExtInfo.Default.NewHardDamageGroupId;
			p3 = GetTargetDamageConf(num, newHardDamageGroupId).DamageEvaluate;
			break;
		}
		case BattleType.BattleType_SixXuanXu:
			UpdateView4SixXuanXu(p1);
			break;
		default:
		{
			int abyssLevelId = p1.abyssLevelId;
			int damageGroupId = ConfigDataHelper.ConfigDataLoader.GetConfigDataAbysslChallengeLevelInfo(abyssLevelId).DamageGroupId;
			p3 = GetTargetDamageConf(num, damageGroupId).DamageEvaluate;
			break;
		}
		}
		m_qualityStateCtrl.SetToUIStateExtra(p3);
		m_recordStateCtrl.SetToUIStateExtra(p4, p2: true);
		bool p5 = num > p2;
		m_newTipObj.SetActiveSafely(p5);
	}

	private void UpdateView4SixXuanXu(BattleResultDataCollection p1)
	{
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(p1.finalScore);
		m_recordStateCtrl.SetToUIStateExtra("Harm", p2: true);
		bool p2 = p1.GetIntParam("sixXuanXuIsRecordUpdated", out var p3) && p3 > 0;
		m_newTipObj.SetActiveSafely(p2);
		string text = string.Empty;
		if (p1.GetIntParam("sixXuanXuEntryId", out var p4))
		{
			text = GetSixXuanXuDamageEvaluate(p4, p1.finalScore);
		}
		m_qualityStateCtrl.SetActiveSafely(!string.IsNullOrEmpty(text));
		if (!string.IsNullOrEmpty(text))
		{
			m_qualityStateCtrl.SetToUIStateExtra(text);
		}
	}

	private string GetSixXuanXuDamageEvaluate(int p1, int p2)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuEntryInfo.DamageRewardGroupId <= 0)
		{
			return string.Empty;
		}
		Dictionary<int, ConfigDataSixXuanXuDamageRewardInfo> allConfigDataSixXuanXuDamageRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuDamageRewardInfo();
		if (allConfigDataSixXuanXuDamageRewardInfo == null)
		{
			return string.Empty;
		}
		List<ConfigDataSixXuanXuDamageRewardInfo> list = new List<ConfigDataSixXuanXuDamageRewardInfo>();
		foreach (KeyValuePair<int, ConfigDataSixXuanXuDamageRewardInfo> item in allConfigDataSixXuanXuDamageRewardInfo)
		{
			ConfigDataSixXuanXuDamageRewardInfo value = item.Value;
			if (value != null && value.GroupId == configDataSixXuanXuEntryInfo.DamageRewardGroupId)
			{
				list.Add(value);
			}
		}
		if (list.Count <= 0)
		{
			return string.Empty;
		}
		list.Sort((ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo3, ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo4) =>
		{
			int num2 = configDataSixXuanXuDamageRewardInfo3.NeedDamage.CompareTo(configDataSixXuanXuDamageRewardInfo4.NeedDamage);
			return (num2 == 0) ? configDataSixXuanXuDamageRewardInfo3.StageIndex.CompareTo(configDataSixXuanXuDamageRewardInfo4.StageIndex) : num2;
		});
		ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo = list.get_Item(0);
		for (int num = 0; num < list.Count; num++)
		{
			ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo2 = list.get_Item(num);
			if (configDataSixXuanXuDamageRewardInfo2.NeedDamage > p2)
			{
				break;
			}
			configDataSixXuanXuDamageRewardInfo = configDataSixXuanXuDamageRewardInfo2;
		}
		return configDataSixXuanXuDamageRewardInfo.DamageEvaluate;
	}

	private void UpdateView4XiYouBoss(BattleResultDataCollection p1, int p2, out int p3, out string p4)
	{
		p4 = string.Empty;
		p3 = 0;
		int abyssLevelId = p1.abyssLevelId;
		ConfigDataXiyouBossChallengeInfo configDataXiyouBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(abyssLevelId);
		if (configDataXiyouBossChallengeInfo == null)
		{
			return;
		}
		long num = p2;
		if (p1.GetIntParam("difficultId", out var p5) && p5 != 0)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(p5);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				num = (long)p2 * (long)configDataXiyouDifficultyEffectInfo.BossDamageRate / 10000;
			}
		}
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		int count = configDataXiyouBossChallengeInfo.DamageRewards.Count;
		for (int i = 0; i < count; i++)
		{
			if (num < configDataXiyouBossChallengeInfo.DamageRewards.get_Item(i).Damage)
			{
				p4 = UIUtility.GetRarityStateName((Rarity)configDataXiyouBossChallengeInfo.DamageRewards.get_Item(i).Rarity);
				break;
			}
		}
		if (p4 == string.Empty && count > 0)
		{
			p4 = UIUtility.GetRarityStateName((Rarity)configDataXiyouBossChallengeInfo.DamageRewards.get_Item(count - 1).Rarity);
		}
		foreach (XiyouBossBattleInfo item in GameStaticVar.gamePlayer._0024vGe())
		{
			if (item.Id == abyssLevelId)
			{
				p3 = item.DamageMax;
				break;
			}
		}
	}

	private void UpdateView4BotGame(BattleResultDataCollection p1, int p2, out string p3)
	{
		p3 = string.Empty;
		long num = p2;
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		int p4 = GameStaticVar.gamePlayer._0024TlD();
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p4);
		int count = configDataBotGameEntryInfo.BattleRewardInfo.Count;
		for (int i = 0; i < count; i++)
		{
			if (num < configDataBotGameEntryInfo.BattleRewardInfo.get_Item(i).Score)
			{
				p3 = BotGameUtility.GetBotGameRarityName(configDataBotGameEntryInfo.BattleRewardInfo.get_Item(i).Rarity);
				break;
			}
		}
		if (p3 == string.Empty && count > 0)
		{
			p3 = BotGameUtility.GetBotGameRarityName(configDataBotGameEntryInfo.BattleRewardInfo.get_Item(count - 1).Rarity);
		}
	}

	private ConfigDataAbysslChallengeDamageInfo GetTargetDamageConf(int p1, int p2)
	{
		List<ConfigDataAbysslChallengeDamageInfo> list = new List<ConfigDataAbysslChallengeDamageInfo>();
		foreach (ConfigDataAbysslChallengeDamageInfo item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataAbysslChallengeDamageInfoEx())
		{
			if (item != null)
			{
				if (item.DamageGroupId == p2)
				{
					list.Add(item);
				}
				if (list.Count > 0 && item.DamageGroupId != p2)
				{
					break;
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		ConfigDataAbysslChallengeDamageInfo result = list.get_Item(0);
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2 = list.get_Item(i);
			if (configDataAbysslChallengeDamageInfo2.StageDamage > p1)
			{
				break;
			}
			result = configDataAbysslChallengeDamageInfo2;
		}
		return result;
	}
}
