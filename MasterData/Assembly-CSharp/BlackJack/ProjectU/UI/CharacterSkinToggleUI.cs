using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterSkinToggleUI : UIControllerBase
{
	[AutoBind("./SkinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skinButton;

	[AutoBind("./EffectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_effectButton;

	[AutoBind("./BattleEffectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleEffectBtn;

	[AutoBind("./SkinButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skinButtonUIState;

	[AutoBind("./EffectButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectButtonUIState;

	[AutoBind("./BattleEffectButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleEffectState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroSkinTogglePanel.prefab";

	private void ShowToggle(bool _1)
	{
		this.SetActiveSafely(_1);
		if (_1)
		{
			m_mainUIState.SetToUIStateExtra("Show");
		}
	}

	public void ToggleKillEffect(CharacterSkinShowMode _1, bool _1 = false)
	{
		m_skinButtonUIState.SetToUIStateExtra((_1 == CharacterSkinShowMode.CharcterShow) ? "Select" : "Unselect", _1);
		m_effectButtonUIState.SetToUIStateExtra((_1 == CharacterSkinShowMode.KillEffectShow) ? "Select" : "Unselect", _1);
		m_battleEffectState.SetToUIStateExtra((_1 == CharacterSkinShowMode.BattleEffectShow) ? "Select" : "Unselect", _1);
	}

	public void UpdateToggleUI(CharacterSkinShowMode _1, CharacterMode _1, bool _1)
	{
		if (_1 == CharacterMode.MyCharacter && (_1 == CharacterSkinShowMode.CharcterShow || _1 == CharacterSkinShowMode.KillEffectShow || _1 == CharacterSkinShowMode.BattleEffectShow))
		{
			ShowToggle(_1: true);
			ToggleKillEffect(_1, _1: true);
		}
		else
		{
			ShowToggle(_1: false);
		}
		m_battleEffectBtn.SetActiveSafely(_1);
	}
}
