using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemArenaPick : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Tag", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonObj;

	[AutoBind("./Tag/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_seasonIndexText;

	[AutoBind("./TextTop", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rankingText;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Item/TextOpen", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_desText;

	[AutoBind("./Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		UpdateArenaPick(_1);
	}

	private void UpdateArenaPick(TianDiJourneyMilestoneItem _1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
		if (configDataTianDiJourneyMilestoneTypeInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1.KeyId);
		if (configDataPeakArenaSeasonInfo != null)
		{
			m_seasonObj.SetActive(value: true);
			m_seasonIndexText.text = configDataPeakArenaSeasonInfo.PlayOffSeasonNum.ToString();
		}
		else
		{
			m_seasonObj.SetActive(value: false);
		}
		switch (_1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonStart:
			m_rankingText.SetActiveSafely(_1: false);
			m_iconImage.SetActiveSafely(_1: false);
			m_desText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CourseArenaTaotaiOpen);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonRecord:
		{
			TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff = _1 as TianDiJourneyMilestoneItem_PeakArenaPlayOff;
			m_rankingText.SetActiveSafely(_1: true);
			m_iconImage.SetActiveSafely(_1: false);
			if (tianDiJourneyMilestoneItem_PeakArenaPlayOff != null)
			{
				m_rankingText.text = ((tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank <= 0 || tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank >= int.MaxValue) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeNoCondition) : string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOGrade), tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank));
			}
			m_desText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CourseArenaTaotai);
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonStart:
			m_rankingText.SetActiveSafely(_1: false);
			m_iconImage.SetActiveSafely(_1: false);
			m_desText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CourseArenaDuanweiOpen);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonRecord:
		{
			m_rankingText.SetActiveSafely(_1: false);
			m_iconImage.SetActiveSafely(_1: true);
			if (!(_1 is TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank))
			{
				break;
			}
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(tianDiJourneyMilestoneItem_PeakArenaRank.Grade);
			if (configDataPeakArenaDanInfo != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataPeakArenaDanInfo.Icon);
				if (configDataPeakArenaDanInfo.DanGroup >= PeakArenaUITask.TopDanRank)
				{
					m_desText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CourseArenaDuanwei), ConfigDataUtils._0024MGb(configDataPeakArenaDanInfo.NameStrKey), tianDiJourneyMilestoneItem_PeakArenaRank.Score);
				}
				else
				{
					m_desText.text = ConfigDataUtils._0024MGb(configDataPeakArenaDanInfo.NameStrKey);
				}
			}
			break;
		}
		}
	}
}
