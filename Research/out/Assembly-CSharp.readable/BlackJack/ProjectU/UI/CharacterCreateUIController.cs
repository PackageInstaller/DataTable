using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterCreateUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputName;

	[AutoBind("./Detail/RandomNameButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_randomNameButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayerNameMaxLength);
		m_inputName.characterLimit = UIUtility.GetInputFieldCharacterLimit(p);
	}
}
