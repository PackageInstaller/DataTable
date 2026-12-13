using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemPlayerInfo : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Item/TextName", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enterObj;

	[AutoBind("./Item/TextLevel", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		switch (_1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_CreateRole:
			m_enterObj.SetActiveSafely(_1: true);
			m_levelTxt.SetActiveSafely(_1: false);
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_ReachLevel:
		{
			m_enterObj.SetActiveSafely(_1: false);
			m_levelTxt.SetActiveSafely(_1: true);
			ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
			m_levelTxt.text = string.Format(ConfigDataUtils._0024kGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), _1.KeyId);
			break;
		}
		default:
			Debug.LogError("TianDiJourneyItemPlayerInfo no valid Type");
			break;
		}
	}
}
