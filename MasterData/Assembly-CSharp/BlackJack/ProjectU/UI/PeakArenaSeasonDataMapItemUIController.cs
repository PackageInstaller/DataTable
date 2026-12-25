using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaSeasonDataMapItemUIController : UIControllerBase
{
	[AutoBind("./Map/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImg;

	[AutoBind("./Map/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapName;

	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winRate;

	[AutoBind("./TextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTimes;

	public void FillInfo(PeakArenaBattleMapInfo p1)
	{
		ConfigDataArenaBattlePracticeMapInfo configDataArenaBattlePracticeMapInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattlePracticeMapInfo(p1.MapId);
		m_mapImg.SetSpriteSafely(AssetUtility.GetSprite(configDataArenaBattlePracticeMapInfo.MapImage));
		m_mapName.SetTextSafely(configDataArenaBattlePracticeMapInfo.MapName);
		float num = ((p1.BattleNum > 0) ? (1f * (float)p1.WinNum / (float)p1.BattleNum) : 0f);
		m_winRate.SetTextSafely(num.ToString("P1"));
		m_battleTimes.SetTextSafely(p1.BattleNum);
	}
}
