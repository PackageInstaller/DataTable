using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemPlayMain : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./TextGroup/TextTitle", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./TextGroup/TextName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	public override void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		UpdateTimeText(p1, m_timeTxt);
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)p1.MilestoneItemType);
		if (p1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Main)
		{
			ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1.KeyId);
			m_titleTxt.text = string.Format(ConfigDataUtils._0024Shb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024Shb(configDataWayPointChapterInfo.NameStrKey));
			m_nameTxt.text = ConfigDataUtils._0024Shb(configDataWayPointChapterInfo.DescStrKey);
		}
		else if (p1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SouShen_MainEvent)
		{
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1.KeyId);
			m_titleTxt.text = ConfigDataUtils._0024Shb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
			m_nameTxt.text = ConfigDataUtils._0024Shb(configDataSouShenExploreEventInfo.NameStrKey);
		}
	}
}
