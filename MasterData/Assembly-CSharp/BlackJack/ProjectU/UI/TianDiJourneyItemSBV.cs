using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemSBV : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Tag/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_seasonIndexText;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./TextOpen", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_openObj;

	[AutoBind("./TopText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rankingText;

	[AutoBind("./BorderImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rankObj;

	[AutoBind("./BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText;

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		TianDiJourneyMilestoneItem_SelfBuildSectRecord tianDiJourneyMilestoneItem_SelfBuildSectRecord = _1 as TianDiJourneyMilestoneItem_SelfBuildSectRecord;
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
		ConfigDataSelfBuildSectSeasonInfo configDataSelfBuildSectSeasonInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(_1.KeyId);
		if (configDataTianDiJourneyMilestoneTypeInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
		}
		switch (_1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonStart:
			m_openObj.SetActive(value: true);
			m_rankObj.SetActive(value: false);
			m_rankingText.transform.parent.SetActiveSafely(_1: false);
			m_seasonIndexText.text = ((configDataSelfBuildSectSeasonInfo != null) ? configDataSelfBuildSectSeasonInfo.PlayOffSeasonNum.ToString() : string.Empty);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonEnd:
			m_openObj.SetActive(value: false);
			m_rankObj.SetActive(value: true);
			m_rankingText.transform.parent.SetActiveSafely(_1: true);
			if (tianDiJourneyMilestoneItem_SelfBuildSectRecord != null)
			{
				m_seasonIndexText.text = ((configDataSelfBuildSectSeasonInfo != null) ? configDataSelfBuildSectSeasonInfo.PlayOffSeasonNum.ToString() : string.Empty);
				m_scoreText.text = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Score.ToString();
				m_rankingText.text = ((tianDiJourneyMilestoneItem_SelfBuildSectRecord.Rank <= 0 || tianDiJourneyMilestoneItem_SelfBuildSectRecord.Rank >= int.MaxValue) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotInRank) : string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaRankNum), tianDiJourneyMilestoneItem_SelfBuildSectRecord.Rank.ToString()));
			}
			break;
		}
	}
}
