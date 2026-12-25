using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemGDTribulationChallenge : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./TopText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desText;

	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Tag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonIndexText;

	public override void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		UpdateTimeText(p1, m_timeTxt);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1.KeyId);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1.Value);
		m_bgImage.sprite = AssetUtility.GetSprite(configDataGDTribulationEntryInfo.TianDiJourneyIcon1);
		m_desText.text = ((configDataGDTribulationLevelInfo != null) ? configDataGDTribulationLevelInfo.TDJourneyName : string.Empty);
		m_seasonIndexText.text = ((configDataGDTribulationEntryInfo != null) ? configDataGDTribulationEntryInfo.ID.ToString() : string.Empty);
		m_nameText.text = ((configDataGDTribulationEntryInfo != null) ? configDataGDTribulationEntryInfo.Name : string.Empty);
	}
}
