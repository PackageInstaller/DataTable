using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class InputBoxUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputName;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/CanaleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBKButton;

	public UIProcess CreateShowUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SoulPlanNameLengthUpperLimit);
		m_inputName.characterLimit = UIUtility.GetInputFieldCharacterLimit(num);
	}
}
