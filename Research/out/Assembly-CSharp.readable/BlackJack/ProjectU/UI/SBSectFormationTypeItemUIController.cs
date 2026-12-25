using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationTypeItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_selectedStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	public ConfigDataSelfBuildSectOrganRepelInfo TypeInfo { get; private set; }

	public void UpdateView(ConfigDataSelfBuildSectOrganRepelInfo p1)
	{
		TypeInfo = p1;
		m_nameText.text = p1.Name;
	}

	public void SetSelected(bool p1)
	{
		m_selectedStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect", p2: false, p3: false);
	}
}
