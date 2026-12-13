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

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
		if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Main)
		{
			ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1.KeyId);
			m_titleTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataWayPointChapterInfo.NameStrKey));
			m_nameTxt.text = ConfigDataUtils._0024MGb(configDataWayPointChapterInfo.DescStrKey);
		}
		else if (_1.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SouShen_MainEvent)
		{
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1.KeyId);
			m_titleTxt.text = ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey);
			m_nameTxt.text = ConfigDataUtils._0024MGb(configDataSouShenExploreEventInfo.NameStrKey);
		}
	}
}
