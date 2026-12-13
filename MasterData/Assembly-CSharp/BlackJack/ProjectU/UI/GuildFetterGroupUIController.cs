using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildFetterGroupUIController : UIControllerBase
{
	private GuildFetterEffectUIController m_guildFetterEffectCtrl;

	private GuildCharacterEffectUIController m_guildCharacterEffectCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Close", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_panelUIState;

	[AutoBind("./Root/ButtonGroup/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_fetterButton;

	[AutoBind("./Root/ButtonGroup/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_fetterButtonUIState;

	[AutoBind("./Root/ButtonGroup/CharacterButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_characterButton;

	[AutoBind("./Root/ButtonGroup/CharacterButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_characterButtonUIState;

	[AutoBind("./Root/FetterEffectPanel", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_fetterEffectPanel;

	[AutoBind("./Root/CharacterEffectPanel", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_characterEffectPanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_guildFetterEffectCtrl = GameObjectUtility.AddControllerToGameObject<GuildFetterEffectUIController>(m_fetterEffectPanel);
		m_guildCharacterEffectCtrl = GameObjectUtility.AddControllerToGameObject<GuildCharacterEffectUIController>(m_characterEffectPanel);
		SetButtonClickListener("m_fetterButton", OnFetterButtonClick);
		SetButtonClickListener("m_characterButton", OnCharacterButtonClick);
	}

	public void UpdateView()
	{
		m_guildFetterEffectCtrl.Initialize();
		m_guildCharacterEffectCtrl.Initialize();
		m_mainUIState.SetToUIStateExtra("Show");
		m_panelUIState.SetToUIStateExtra("Fetter");
		m_characterButtonUIState.SetToUIStateExtra("UnSelect");
		m_fetterButtonUIState.SetToUIStateExtra("Selected");
	}

	private void OnFetterButtonClick(UIControllerBase _1)
	{
		m_fetterButtonUIState.SetToUIStateExtra("Selected");
		m_characterButtonUIState.SetToUIStateExtra("UnSelect");
		m_panelUIState.SetToUIStateExtra("Fetter");
	}

	private void OnCharacterButtonClick(UIControllerBase _1)
	{
		m_characterButtonUIState.SetToUIStateExtra("Selected");
		m_fetterButtonUIState.SetToUIStateExtra("UnSelect");
		m_panelUIState.SetToUIStateExtra("Character");
	}
}
