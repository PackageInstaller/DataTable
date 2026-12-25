using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingMaterialDecoration : UIControllerBase
{
	[AutoBind("./ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	[AutoBind("./DarkCover2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_darkMask;

	public void UpdateDecoration(string p1, bool p2)
	{
		m_valueText.text = p1;
		m_darkMask.SetActiveSafely(p2);
	}
}
