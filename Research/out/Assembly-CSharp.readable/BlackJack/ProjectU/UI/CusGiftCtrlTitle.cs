using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CusGiftCtrlTitle : UIControllerBase
{
	[AutoBind("./NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimit1;

	[AutoBind("./NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimit2;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;
}
