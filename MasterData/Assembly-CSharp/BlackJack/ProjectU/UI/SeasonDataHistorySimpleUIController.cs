using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataHistorySimpleUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonTitle;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winRate;

	[AutoBind("./Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTimes;

	public void FillInfo(int p1, int p2, int p3)
	{
		Debug.Log("SeasonDataHistorySimpleUIController FillInfo " + p1);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p1);
		string p4 = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
		m_seasonTitle.SetTextSafely(p4);
		float num = ((p2 > 0) ? (1f * (float)p3 / (float)p2) : 0f);
		m_winRate.SetTextSafely(num.ToString("P1"));
		m_battleTimes.SetTextSafely(p2);
		m_itemState.SetToUIStateExtra((p1 % 2 != 0) ? "NoBg" : "HaveBg");
	}
}
