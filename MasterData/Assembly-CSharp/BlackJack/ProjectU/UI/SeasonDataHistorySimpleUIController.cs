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

	public void FillInfo(int _1, int _1, int _1)
	{
		Debug.Log("SeasonDataHistorySimpleUIController FillInfo " + _1);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		string text = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
		m_seasonTitle.SetTextSafely(text);
		float num = ((_1 > 0) ? (1f * (float)_1 / (float)_1) : 0f);
		m_winRate.SetTextSafely(num.ToString("P1"));
		m_battleTimes.SetTextSafely(_1);
		m_itemState.SetToUIStateExtra((_1 % 2 != 0) ? "NoBg" : "HaveBg");
	}
}
