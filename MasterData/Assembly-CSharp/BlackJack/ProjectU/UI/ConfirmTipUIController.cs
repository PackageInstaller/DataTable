using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ConfirmTipUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateInfo(string p1)
	{
		m_text.text = p1;
		gameObject.SetActiveSafely(p2: true);
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}
}
