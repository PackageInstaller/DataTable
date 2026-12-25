using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SoulFilterCtrl : UIControllerBase
{
	public Rarity FilterRarity;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortGroupPanelUIState;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/All", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_AllToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_SSRToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/SR", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_SRToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/R", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_RToggle;

	[AutoBind("./Panel/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ConfirmBtn;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_AllToggle.onValueChanged.AddListener(OnAll);
		m_SSRToggle.onValueChanged.AddListener(OnSSR);
		m_SRToggle.onValueChanged.AddListener(OnSR);
		m_RToggle.onValueChanged.AddListener(OnR);
	}

	private void OnAll(bool p1)
	{
		FilterRarity = Rarity.Rarity_None;
	}

	private void OnSSR(bool p1)
	{
		FilterRarity = Rarity.Rarity_SSR;
	}

	private void OnSR(bool p1)
	{
		FilterRarity = Rarity.Rarity_SR;
	}

	private void OnR(bool p1)
	{
		FilterRarity = Rarity.Rarity_R;
	}

	private void OnN(bool p1)
	{
		FilterRarity = Rarity.Rarity_N;
	}

	private void OnClose()
	{
	}

	public void Show(Rarity p1)
	{
		m_sortGroupPanelUIState.SetToUIStateExtra("Show");
		m_AllToggle.isOn = p1 == Rarity.Rarity_None;
		m_SSRToggle.isOn = p1 == Rarity.Rarity_SSR;
		m_SRToggle.isOn = p1 == Rarity.Rarity_SR;
		m_RToggle.isOn = p1 == Rarity.Rarity_R;
		FilterRarity = p1;
	}

	public void Close(bool p1)
	{
		m_sortGroupPanelUIState.SetToUIStateExtra("Close", p1);
	}
}
