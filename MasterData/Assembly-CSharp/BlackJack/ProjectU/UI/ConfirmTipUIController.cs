using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ConfirmTipUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateInfo(string _1)
	{
		m_text.text = _1;
		gameObject.SetActiveSafely(_1: true);
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}
}
