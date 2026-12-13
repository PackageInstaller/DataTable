using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemActivity : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconUp/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./IconUp/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./IconUp/TextGroup/TextBlack", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./IconUp/MagnifyinGlass", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailBtn;

	[AutoBind("./IconUp/TextReplica", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_repeat;

	[AutoBind("./Completion", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeGroup;

	[AutoBind("./Completion/ItemCompletion", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completePercentGroup;

	[AutoBind("./Completion/ItemCompletion/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completePercentText;

	[AutoBind("./Completion/ItemDamage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_damageGroup;

	[AutoBind("./Completion/ItemDamage/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageText;

	[AutoBind("./Completion/ItemRank", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeRankGroup;

	[AutoBind("./Completion/ItemRank/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeRankText;

	[AutoBind("./Completion/ItemPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeScoreGroup;

	[AutoBind("./Completion/ItemPoint/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeScoreText;

	[AutoBind("./Completion/ItemDifficult", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_difficultGroup;

	[AutoBind("./Completion/ItemDifficult/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultText;

	[AutoBind("./IconUp/TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./IconUp/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_levelGroup;

	[AutoBind("./IconUp/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailBtn.OnClick.AddListener(OnDetailBtnClick);
	}

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		string text = "Normal";
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Miss)
		{
			text = "Uncommitted";
		}
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join)
		{
			text = "Light";
		}
		m_stateCtrl.SetToUIStateExtra(text);
		m_completeGroup.SetActiveSafely(_1: false);
		m_completePercentGroup.SetActiveSafely(_1: false);
		m_completeRankGroup.SetActiveSafely(_1: false);
		m_completeScoreGroup.SetActiveSafely(_1: false);
		m_difficultGroup.SetActiveSafely(_1: false);
		m_damageGroup.SetActiveSafely(_1: false);
		m_detailBtn.SetActiveSafely(_1: false);
		m_text1.SetActiveSafely(_1: true);
		m_text2.SetActiveSafely(_1: false);
		m_repeat.SetActiveSafely(_1: false);
		m_levelGroup.SetActiveSafely(_1: false);
		m_icon.sprite = null;
		m_text1.text = string.Empty;
		ConfigDataTianDiJourneyMilestoneActivityInfo configDataTianDiJourneyMilestoneActivityInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneActivityInfo(_1.KeyId);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.KeyId);
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
		m_repeat.SetActiveSafely(configDataTianDiJourneyMilestoneActivityInfo?.Repeat ?? false);
		if (configDataTianDiJourneyMilestoneActivityInfo != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(configDataTianDiJourneyMilestoneActivityInfo.ItemIcon);
		}
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join)
		{
			TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase = _1 as TianDiJourneyMilestoneItem_ActivityBase;
			bool flag = configDataTianDiJourneyMilestoneActivityInfo.ActivityProgress || configDataTianDiJourneyMilestoneActivityInfo.ActivityPoints || configDataTianDiJourneyMilestoneActivityInfo.ActivityRank || configDataTianDiJourneyMilestoneActivityInfo.ActivityModel;
			m_completeGroup.SetActiveSafely(flag);
			m_detailBtn.SetActiveSafely(flag);
			m_completePercentGroup.SetActiveSafely(configDataTianDiJourneyMilestoneActivityInfo.ActivityProgress);
			m_completePercentText.text = $"{tianDiJourneyMilestoneItem_ActivityBase.CompleteRate}%";
			m_completeRankGroup.SetActiveSafely(configDataTianDiJourneyMilestoneActivityInfo.ActivityRank);
			m_completeRankText.text = ((tianDiJourneyMilestoneItem_ActivityBase.Rank != int.MaxValue && tianDiJourneyMilestoneItem_ActivityBase.Rank != 0) ? tianDiJourneyMilestoneItem_ActivityBase.Rank.ToString() : ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeNoCondition));
			m_completeScoreGroup.SetActiveSafely(configDataTianDiJourneyMilestoneActivityInfo.ActivityPoints);
			m_completeScoreText.text = tianDiJourneyMilestoneItem_ActivityBase.Score.ToString();
			m_difficultGroup.SetActiveSafely(configDataTianDiJourneyMilestoneActivityInfo.ActivityModel);
			m_difficultText.text = tianDiJourneyMilestoneItem_ActivityBase.Difficulty.ToString();
		}
		if (configDataOperationalActivityInfo != null)
		{
			string text2 = ConfigDataUtils._0024kGb(configDataOperationalActivityInfo.TitleStrKey);
			string arg = ((text2.Length > 0) ? text2.Substring(0, 1) : string.Empty);
			string arg2;
			if (text2.Length > 2)
			{
				arg2 = text2.Substring(1, text2.Length - 2);
			}
			else
			{
				arg2 = ((text2.Length > 1) ? text2.Substring(1, text2.Length - 1) : text2);
			}
			string arg3 = ((text2.Length > 2) ? text2.Substring(text2.Length - 1, 1) : string.Empty);
			m_text1.text = $"{arg}<size=45>{arg2}</size>{arg3}";
		}
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeNormal)
		{
			m_levelGroup.SetActiveSafely(_1: true);
			m_qualityState.SetToUIStateExtra("SSSR");
			string format = string.Empty;
			string arg4 = string.Empty;
			if (configDataTianDiJourneyMilestoneTypeInfo != null)
			{
				format = ConfigDataUtils._0024kGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
			}
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_1.KeyId);
			if (configDataAbysslChallengeLevelInfo != null)
			{
				arg4 = ConfigDataUtils._0024kGb(configDataAbysslChallengeLevelInfo.NameStrKey);
			}
			if (configDataAbysslChallengeLevelInfo != null)
			{
				m_icon.sprite = AssetUtility.GetSprite(configDataAbysslChallengeLevelInfo.ItemIcon);
			}
			m_text1.text = string.Format(format, arg4);
		}
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeHard)
		{
			TianDiJourneyMilestoneItem_AbysslChallenge tianDiJourneyMilestoneItem_AbysslChallenge = _1 as TianDiJourneyMilestoneItem_AbysslChallenge;
			string text3 = "SSSR";
			string format2 = string.Empty;
			string arg5 = string.Empty;
			if (tianDiJourneyMilestoneItem_AbysslChallenge.IsNewHard)
			{
				List<ConfigDataAbysslChallengeDamageInfo> damageGroupInfo = ConfigDataAbysslChallengeExtInfo.Default.DamageGroupInfo;
				for (int num = damageGroupInfo.Count - 1; num >= 0; num--)
				{
					if (damageGroupInfo.get_Item(num).StageDamage <= tianDiJourneyMilestoneItem_AbysslChallenge.Score)
					{
						text3 = damageGroupInfo.get_Item(num).DamageEvaluate;
						break;
					}
				}
				ConfigDataAbysslChallengeExTianDiJourney configDataAbysslChallengeExTianDiJourney = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeExTianDiJourney(_1.KeyId);
				if (configDataAbysslChallengeExTianDiJourney != null)
				{
					format2 = ConfigDataUtils._0024kGb(configDataAbysslChallengeExTianDiJourney.ShowTextStrKey);
				}
				if (configDataAbysslChallengeExTianDiJourney != null)
				{
					arg5 = ConfigDataUtils._0024kGb(configDataAbysslChallengeExTianDiJourney.NameStrKey);
				}
				if (configDataAbysslChallengeExTianDiJourney != null)
				{
					m_icon.sprite = AssetUtility.GetSprite(configDataAbysslChallengeExTianDiJourney.ItemIcon);
				}
			}
			else
			{
				if (configDataTianDiJourneyMilestoneTypeInfo != null)
				{
					format2 = ConfigDataUtils._0024kGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
				}
				ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_1.KeyId);
				for (int num2 = configDataAbysslChallengeLevelInfo2.ChallengeDamageInfos.Count - 1; num2 >= 0; num2--)
				{
					if (configDataAbysslChallengeLevelInfo2.ChallengeDamageInfos.get_Item(num2).StageDamage <= tianDiJourneyMilestoneItem_AbysslChallenge.Score)
					{
						text3 = configDataAbysslChallengeLevelInfo2.ChallengeDamageInfos.get_Item(num2).DamageEvaluate;
						break;
					}
				}
				if (configDataAbysslChallengeLevelInfo2 != null)
				{
					arg5 = ConfigDataUtils._0024kGb(configDataAbysslChallengeLevelInfo2.NameStrKey);
				}
				if (configDataAbysslChallengeLevelInfo2 != null)
				{
					m_icon.sprite = AssetUtility.GetSprite(configDataAbysslChallengeLevelInfo2.ItemIcon);
				}
			}
			m_levelGroup.SetActiveSafely(_1: true);
			m_text1.text = string.Format(format2, arg5);
			m_qualityState.SetToUIStateExtra(text3);
			m_completeGroup.SetActiveSafely(_1: true);
			m_detailBtn.SetActiveSafely(_1: true);
			m_damageGroup.SetActiveSafely(_1: true);
			m_damageText.text = SoulAbyssUtility.GetFormatDamageNum(tianDiJourneyMilestoneItem_AbysslChallenge.Score);
			m_completeRankGroup.SetActiveSafely(_1: true);
			m_completeRankText.text = ((tianDiJourneyMilestoneItem_AbysslChallenge.Rank != int.MaxValue && tianDiJourneyMilestoneItem_AbysslChallenge.Rank != 0) ? tianDiJourneyMilestoneItem_AbysslChallenge.Rank.ToString() : ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeNoCondition));
		}
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_TearlessGameReachMax)
		{
			string format3 = string.Empty;
			if (configDataTianDiJourneyMilestoneTypeInfo != null)
			{
				format3 = ConfigDataUtils._0024kGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
			}
			m_text1.text = string.Format(format3, _1.KeyId);
			m_icon.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/NoTag/CourseSunianzhimen.png@CourseSunianzhimen");
		}
	}

	private void OnDetailBtnClick()
	{
		m_completeGroup.SetActiveSafely(!m_completeGroup.gameObject.activeSelf);
	}
}
