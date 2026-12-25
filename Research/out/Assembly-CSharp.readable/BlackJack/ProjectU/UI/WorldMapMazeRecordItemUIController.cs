using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapMazeRecordItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public void ShowView(int p1, int p2)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		m_text.text = ConfigDataUtils._0024Shb(configDataWayPointEventInfo.DescStrKey);
	}
}
