using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouGuardChallengeItemUIController : UIControllerBase
{
	public Action<int> ActionOnStartBattle;

	public Action<int> ActionOnRewardReview;

	private XiyouBossBattleInfo m_bossInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockState;

	[AutoBind("./LeftGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImg;

	[AutoBind("./LeftGroup/TitleGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossProperty;

	[AutoBind("./LeftGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossName;

	[AutoBind("./LeftGroup/RewardGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gotRewardCount;

	[AutoBind("./LeftGroup/RewardGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardReviewBtn;

	[AutoBind("./HarmGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_highestDamage;

	[AutoBind("./HarmGroup/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_damageLevelState;

	[AutoBind("./AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startBattleBtn;

	[AutoBind("./Lock/LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTimeTip;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardReviewBtn.AddClickListener(OnReviewRewardBtnClick);
		m_startBattleBtn.AddClickListener(OnStartBattleBtnClick);
	}

	public void FillInfo(XiyouBossBattleInfo _1)
	{
		m_bossInfo = _1;
		bool flag = GameStaticVar.gamePlayer._0024nZD(_1.Id);
		m_unlockState.SetToUIStateExtra(flag ? "Normal" : "Gray");
		if (!flag)
		{
			TimeSpan timeSpan = ((GamePlayer)GameStaticVar.gamePlayer)._0024Jzd(_1.Id) - GameStaticVar.playerContext.GetCurrServerTime();
			string text = string.Format(StringTableId.StringTableId_XiYouBossChallengeUnlockTip.GetString(), Mathf.CeilToInt((float)timeSpan.TotalDays));
			m_unlockTimeTip.SetTextSafely(text);
		}
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(_1.DamageMax);
		m_highestDamage.SetTextSafely(formatDamageNum);
		DamageRewardInfo damageRewardInfo = null;
		int num = 0;
		foreach (DamageRewardInfo damageReward in _1.BossConf.DamageRewards)
		{
			if (damageReward.Damage <= _1.DamageMax)
			{
				damageRewardInfo = damageReward;
				num++;
				continue;
			}
			break;
		}
		m_damageLevelState.SetToUIStateExtra("None", true);
		if (damageRewardInfo != null)
		{
			string rarityStateName = UIUtility.GetRarityStateName((Rarity)damageRewardInfo.Rarity);
			m_damageLevelState.SetToUIStateExtra(rarityStateName);
		}
		string text2 = $"{num}/{_1.BossConf.DamageRewards.Count}";
		m_gotRewardCount.SetTextSafely(text2);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.BossConf.ShowBossId);
		if (configDataCharacterInfo != null)
		{
			m_bossName.text = configDataCharacterInfo.Name;
			m_bossImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
			m_bossProperty.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign));
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
			if (configDataActorSignInfo != null)
			{
				m_bossProperty.SetSpriteSafely(AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath));
			}
		}
	}

	private void OnStartBattleBtnClick()
	{
		if (ActionOnStartBattle != null)
		{
			ActionOnStartBattle(m_bossInfo.Id);
		}
	}

	private void OnReviewRewardBtnClick()
	{
		if (ActionOnRewardReview != null)
		{
			ActionOnRewardReview(m_bossInfo.Id);
		}
	}
}
