using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemArena : TianDiJourneyUIDetailItemBase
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

	public override void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		UpdateTimeText(p1, m_timeTxt);
		TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = p1 as TianDiJourneyMilestoneItem_ArenaRecord;
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)p1.MilestoneItemType);
		if (configDataTianDiJourneyMilestoneTypeInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024Shb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
		}
		switch (p1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonStart:
			m_openObj.SetActive(value: true);
			m_rankObj.SetActive(value: false);
			m_rankingText.transform.parent.SetActiveSafely(p2: false);
			if (tianDiJourneyMilestoneItem_ArenaRecord != null)
			{
				m_seasonIndexText.text = tianDiJourneyMilestoneItem_ArenaRecord.SeasonId.ToString();
			}
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord:
			m_openObj.SetActive(value: false);
			m_rankObj.SetActive(value: true);
			m_rankingText.transform.parent.SetActiveSafely(p2: true);
			if (tianDiJourneyMilestoneItem_ArenaRecord != null)
			{
				m_seasonIndexText.text = tianDiJourneyMilestoneItem_ArenaRecord.SeasonId.ToString();
				m_scoreText.text = tianDiJourneyMilestoneItem_ArenaRecord.Score.ToString();
				m_rankingText.text = ((tianDiJourneyMilestoneItem_ArenaRecord.Rank <= 0 || tianDiJourneyMilestoneItem_ArenaRecord.Rank >= int.MaxValue) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_NotInRank) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaRankNum), tianDiJourneyMilestoneItem_ArenaRecord.Rank.ToString()));
			}
			break;
		}
	}
}
