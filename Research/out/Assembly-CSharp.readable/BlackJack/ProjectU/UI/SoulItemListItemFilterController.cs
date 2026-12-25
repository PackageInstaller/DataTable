using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SoulItemListItemFilterController : UIControllerBase
{
	public bool mbShow;

	public Action OnClose;

	public Rarity selFilterRarity;

	public SoulStoneType selFilterType;

	public Rarity FilterRarity;

	public SoulStoneType FilterType;

	private UIItemList<SoulFilterItemCtrl> m_itemList = new UIItemList<SoulFilterItemCtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Panel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Panel/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/All", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_allToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_ssrToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/SR", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_srToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/R", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/All", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_typeAllToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Tian", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_typeTianToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Di", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_typeDiToggle;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Huang", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_typeHuangToggle;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.OnClick.AddListener(OnConfirm);
		m_allToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleQuality(Rarity.Rarity_None);
		});
		m_ssrToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleQuality(Rarity.Rarity_SSR);
		});
		m_srToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleQuality(Rarity.Rarity_SR);
		});
		m_rToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleQuality(Rarity.Rarity_R);
		});
		m_typeAllToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleType(SoulStoneType.SoulStoneType_None);
		});
		m_typeTianToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleType(SoulStoneType.SoulStoneType_Heaven);
		});
		m_typeDiToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleType(SoulStoneType.SoulStoneType_Earth);
		});
		m_typeHuangToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleType(SoulStoneType.SoulStoneType_Desolate);
		});
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		mbShow = true;
		switch (FilterRarity)
		{
		case Rarity.Rarity_None:
			m_allToggle.isOn = true;
			break;
		case Rarity.Rarity_SSR:
			m_ssrToggle.isOn = true;
			break;
		case Rarity.Rarity_SR:
			m_srToggle.isOn = true;
			break;
		case Rarity.Rarity_R:
			m_rToggle.isOn = true;
			break;
		}
		switch (FilterType)
		{
		case SoulStoneType.SoulStoneType_None:
			m_typeAllToggle.isOn = true;
			break;
		case SoulStoneType.SoulStoneType_Heaven:
			m_typeTianToggle.isOn = true;
			break;
		case SoulStoneType.SoulStoneType_Earth:
			m_typeDiToggle.isOn = true;
			break;
		case SoulStoneType.SoulStoneType_Desolate:
			m_typeHuangToggle.isOn = true;
			break;
		}
	}

	public void Close(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", p1);
		mbShow = false;
	}

	private void OnToggleQuality(Rarity p1)
	{
		selFilterRarity = p1;
	}

	private void OnToggleType(SoulStoneType p1)
	{
		selFilterType = p1;
	}

	public void OnCancel()
	{
	}

	public void OnConfirm()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
		FilterRarity = selFilterRarity;
		FilterType = selFilterType;
		if (OnClose != null)
		{
			OnClose();
		}
	}
}
