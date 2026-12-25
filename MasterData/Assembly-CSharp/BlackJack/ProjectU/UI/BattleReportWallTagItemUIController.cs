using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallTagItemUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagNameText;

	public void UpdateTag(string p1)
	{
		m_tagNameText.text = ConfigDataUtils._0024Shb(p1);
	}
}
