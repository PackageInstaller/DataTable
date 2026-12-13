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
		gameObject.SetActiveSafely(_1: true);
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		int num = _1.statInfo._0024NEb(GameStaticVar.gamePlayer._0024ojD());
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		int _2 = _1.preTotalBossDamage;
		string _3 = string.Empty;
		string text = "Harm";
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_SouShenBoss:
		{
			int abyssLevelId2 = _1.abyssLevelId;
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
					_3 = UIUtility.GetRarityStateName((Rarity)configDataSouShenBossChallengeInfo.DamageRewards.get_Item(i).Rarity);
					break;
				}
			}
			if (_3 == string.Empty && count > 0)
			{
				_3 = UIUtility.GetRarityStateName((Rarity)configDataSouShenBossChallengeInfo.DamageRewards.get_Item(count - 1).Rarity);
			}
			SouShenGuildHallInfo souShenGuildHallInfo = GameStaticVar.gamePlayer._0024vee();
			if (souShenGuildHallInfo != null)
			{
				_2 = souShenGuildHallInfo._0024wLb(abyssLevelId2)?.DamageMax ?? 0;
			}
			break;
		}
		case BattleType.BattleType_XiyouBoss:
			UpdateView4XiYouBoss(_1, num, out _2, out _3);
			text = "Score";
			break;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			UpdateView4BotGame(_1, num, out _3);
			text = "Score";
			break;
		case BattleType.BattleType_AbysslChallengeNewHard:
		{
			int newHardDamageGroupId = ConfigDataAbysslChallengeExtInfo.Default.NewHardDamageGroupId;
			_3 = GetTargetDamageConf(num, newHardDamageGroupId).DamageEvaluate;
			break;
		}
		case BattleType.BattleType_SixXuanXu:
			UpdateView4SixXuanXu(_1);
			break;
		default:
		{
			int abyssLevelId = _1.abyssLevelId;
			int damageGroupId = ConfigDataHelper.ConfigDataLoader.GetConfigDataAbysslChallengeLevelInfo(abyssLevelId).DamageGroupId;
			_3 = GetTargetDamageConf(num, damageGroupId).DamageEvaluate;
			break;
		}
		}
		m_qualityStateCtrl.SetToUIStateExtra(_3);
		m_recordStateCtrl.SetToUIStateExtra(text, true);
		bool flag = num > _2;
		m_newTipObj.SetActiveSafely(flag);
	}

	private void UpdateView4SixXuanXu(BattleResultDataCollection _1)
	{
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(_1.finalScore);
		m_recordStateCtrl.SetToUIStateExtra("Harm", true);
		bool flag = _1.GetIntParam("sixXuanXuIsRecordUpdated", out var _2) && _2 > 0;
		m_newTipObj.SetActiveSafely(flag);
		string text = string.Empty;
		if (_1.GetIntParam("sixXuanXuEntryId", out var _3))
		{
			text = GetSixXuanXuDamageEvaluate(_3, _1.finalScore);
		}
		m_qualityStateCtrl.SetActiveSafely(!string.IsNullOrEmpty(text));
		if (!string.IsNullOrEmpty(text))
		{
			m_qualityStateCtrl.SetToUIStateExtra(text);
		}
	}

	private string GetSixXuanXuDamageEvaluate(int _1, int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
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
			if (configDataSixXuanXuDamageRewardInfo2.NeedDamage > _1)
			{
				break;
			}
			configDataSixXuanXuDamageRewardInfo = configDataSixXuanXuDamageRewardInfo2;
		}
		return configDataSixXuanXuDamageRewardInfo.DamageEvaluate;
	}

	private void UpdateView4XiYouBoss(BattleResultDataCollection _1, int _1, out int _1, out string _1)
	{
		_1 = string.Empty;
		_1 = 0;
		int abyssLevelId = _1.abyssLevelId;
		ConfigDataXiyouBossChallengeInfo configDataXiyouBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(abyssLevelId);
		if (configDataXiyouBossChallengeInfo == null)
		{
			return;
		}
		long num = _1;
		if (_1.GetIntParam("difficultId", out var _2) && _2 != 0)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(_2);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				num = (long)_1 * (long)configDataXiyouDifficultyEffectInfo.BossDamageRate / 10000;
			}
		}
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		int count = configDataXiyouBossChallengeInfo.DamageRewards.Count;
		for (int i = 0; i < count; i++)
		{
			if (num < configDataXiyouBossChallengeInfo.DamageRewards.get_Item(i).Damage)
			{
				_1 = UIUtility.GetRarityStateName((Rarity)configDataXiyouBossChallengeInfo.DamageRewards.get_Item(i).Rarity);
				break;
			}
		}
		if (_1 == string.Empty && count > 0)
		{
			_1 = UIUtility.GetRarityStateName((Rarity)configDataXiyouBossChallengeInfo.DamageRewards.get_Item(count - 1).Rarity);
		}
		foreach (XiyouBossBattleInfo item in GameStaticVar.gamePlayer._0024KFe())
		{
			if (item.Id == abyssLevelId)
			{
				_1 = item.DamageMax;
				break;
			}
		}
	}

	private void UpdateView4BotGame(BattleResultDataCollection _1, int _1, out string _1)
	{
		_1 = string.Empty;
		long num = _1;
		m_recordText.text = SoulAbyssUtility.GetFormatDamageNum(num);
		int num2 = GameStaticVar.gamePlayer._0024RkD();
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(num2);
		int count = configDataBotGameEntryInfo.BattleRewardInfo.Count;
		for (int i = 0; i < count; i++)
		{
			if (num < configDataBotGameEntryInfo.BattleRewardInfo.get_Item(i).Score)
			{
				_1 = BotGameUtility.GetBotGameRarityName(configDataBotGameEntryInfo.BattleRewardInfo.get_Item(i).Rarity);
				break;
			}
		}
		if (_1 == string.Empty && count > 0)
		{
			_1 = BotGameUtility.GetBotGameRarityName(configDataBotGameEntryInfo.BattleRewardInfo.get_Item(count - 1).Rarity);
		}
	}

	private ConfigDataAbysslChallengeDamageInfo GetTargetDamageConf(int _1, int _1)
	{
		List<ConfigDataAbysslChallengeDamageInfo> list = new List<ConfigDataAbysslChallengeDamageInfo>();
		foreach (ConfigDataAbysslChallengeDamageInfo item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataAbysslChallengeDamageInfoEx())
		{
			if (item != null)
			{
				if (item.DamageGroupId == _1)
				{
					list.Add(item);
				}
				if (list.Count > 0 && item.DamageGroupId != _1)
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
			if (configDataAbysslChallengeDamageInfo2.StageDamage > _1)
			{
				break;
			}
			result = configDataAbysslChallengeDamageInfo2;
		}
		return result;
	}
}
