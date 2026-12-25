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

	public override void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		UpdateTimeText(p1, m_timeTxt);
		UpdateArenaPick(p1);
	}

	private void UpdateArenaPick(TianDiJourneyMilestoneItem p1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)p1.MilestoneItemType);
		if (configDataTianDiJourneyMilestoneTypeInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024Shb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p1.KeyId);
		if (configDataPeakArenaSeasonInfo != null)
		{
			m_seasonObj.SetActive(value: true);
			m_seasonIndexText.text = configDataPeakArenaSeasonInfo.PlayOffSeasonNum.ToString();
		}
		else
		{
			m_seasonObj.SetActive(value: false);
		}
		switch (p1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonStart:
			m_rankingText.SetActiveSafely(p2: false);
			m_iconImage.SetActiveSafely(p2: false);
			m_desText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CourseArenaTaotaiOpen);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonRecord:
		{
			TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff = p1 as TianDiJourneyMilestoneItem_PeakArenaPlayOff;
			m_rankingText.SetActiveSafely(p2: true);
			m_iconImage.SetActiveSafely(p2: false);
			if (tianDiJourneyMilestoneItem_PeakArenaPlayOff != null)
			{
				m_rankingText.text = ((tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank <= 0 || tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank >= int.MaxValue) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeNoCondition) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOGrade), tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank));
			}
			m_desText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CourseArenaTaotai);
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonStart:
			m_rankingText.SetActiveSafely(p2: false);
			m_iconImage.SetActiveSafely(p2: false);
			m_desText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CourseArenaDuanweiOpen);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonRecord:
		{
			m_rankingText.SetActiveSafely(p2: false);
			m_iconImage.SetActiveSafely(p2: true);
			if (!(p1 is TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank))
			{
				break;
			}
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(tianDiJourneyMilestoneItem_PeakArenaRank.Grade);
			if (configDataPeakArenaDanInfo != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataPeakArenaDanInfo.Icon);
				if (configDataPeakArenaDanInfo.DanGroup >= PeakArenaUITask.TopDanRank)
				{
					m_desText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CourseArenaDuanwei), ConfigDataUtils._0024Shb(configDataPeakArenaDanInfo.NameStrKey), tianDiJourneyMilestoneItem_PeakArenaRank.Score);
				}
				else
				{
					m_desText.text = ConfigDataUtils._0024Shb(configDataPeakArenaDanInfo.NameStrKey);
				}
			}
			break;
		}
		}
	}
}
