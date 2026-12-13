using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./DetailGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scrollStateCtrl;

	[AutoBind("./DetailGroup/Detail/BottomSection/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterButton;

	[AutoBind("./DetailGroup/Detail/BottomSection/FilterSelectedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterSelectedButton;

	[AutoBind("./DetailGroup/Detail/BottomSection/KeepGroup/NumTextGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_haveNumText;

	[AutoBind("./DetailGroup/Detail/BottomSection/KeepGroup/NumTextGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sumNumText;

	[AutoBind("./DetailGroup/Detail/BottomSection/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroButton;

	[AutoBind("./DetailGroup/Detail/BottomSection/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroButtonStateCtrl;

	[AutoBind("./DetailGroup/Detail/BottomSection/JeweryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enchantmentButton;

	[AutoBind("./DetailGroup/Detail/BottomSection/JeweryButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantmentButtonStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshAtlasType(EAtlasType _1)
	{
		m_scrollStateCtrl.SetToUIStateExtra((_1 == EAtlasType.Hero) ? "HeroScrollViewPanel" : "JeweryScrollViewPanel");
		m_heroButtonStateCtrl.SetToUIStateExtra((_1 == EAtlasType.Hero) ? "Selected" : "Unselected");
		m_enchantmentButtonStateCtrl.SetToUIStateExtra((_1 == EAtlasType.Enchantment) ? "Selected" : "Unselected");
	}

	public void RefreshKeepNum(int _1, int _1)
	{
		m_haveNumText.text = _1.ToString();
		m_sumNumText.text = _1.ToString();
	}

	public void RefreshFilterButtonState(bool _1)
	{
		m_filterSelectedButton.SetActiveSafely(_1);
		m_filterButton.SetActiveSafely(!_1);
	}
}
