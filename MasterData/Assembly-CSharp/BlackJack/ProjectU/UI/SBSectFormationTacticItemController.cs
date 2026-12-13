using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationTacticItemController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	public ConfigDataSBSectActorAiTacticInfo TacticConfig { get; private set; }

	public void UpdateView(ConfigDataSBSectActorAiTacticInfo _1)
	{
		TacticConfig = _1;
		m_nameText.text = TacticConfig.Name;
	}

	public void SetSelect(bool _1)
	{
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", false, false);
	}
}
