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

	private void ShowToggle(bool p1)
	{
		this.SetActiveSafely(p1);
		if (p1)
		{
			m_mainUIState.SetToUIStateExtra("Show");
		}
	}

	public void ToggleKillEffect(CharacterSkinShowMode p1, bool p2 = false)
	{
		m_skinButtonUIState.SetToUIStateExtra((p1 == CharacterSkinShowMode.CharcterShow) ? "Select" : "Unselect", p2);
		m_effectButtonUIState.SetToUIStateExtra((p1 == CharacterSkinShowMode.KillEffectShow) ? "Select" : "Unselect", p2);
		m_battleEffectState.SetToUIStateExtra((p1 == CharacterSkinShowMode.BattleEffectShow) ? "Select" : "Unselect", p2);
	}

	public void UpdateToggleUI(CharacterSkinShowMode p1, CharacterMode p2, bool p3)
	{
		if (p2 == CharacterMode.MyCharacter && (p1 == CharacterSkinShowMode.CharcterShow || p1 == CharacterSkinShowMode.KillEffectShow || p1 == CharacterSkinShowMode.BattleEffectShow))
		{
			ShowToggle(p1: true);
			ToggleKillEffect(p1, p2: true);
		}
		else
		{
			ShowToggle(p1: false);
		}
		m_battleEffectBtn.SetActiveSafely(p3);
	}
}
