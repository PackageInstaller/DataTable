using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSortPanel : UIControllerBase
{
	public enum SortType
	{
		Default,
		New,
		Level,
		Type,
		Rarity,
		Prop
	}

	public SortType m_sortType;

	public ToggleEx m_selectedToggle;

	private bool m_isLockChange;

	public Action m_onToggleSelectedAction;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ToggleGroup/MoRenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_defaultSortToggle;

	[AutoBind("./Detail/ToggleGroup/RuShouToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_newToggleEx;

	[AutoBind("./Detail/ToggleGroup/DengJiToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_levelToggleEx;

	[AutoBind("./Detail/ToggleGroup/LeiXingToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_typeToggleEx;

	[AutoBind("./Detail/ToggleGroup/PinZhiToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rarityToggleEx;

	[AutoBind("./Detail/ToggleGroup/HunShiToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_propToggleEx;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultSortToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleClick(flag, SortType.Default);
		});
		m_newToggleEx.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleClick(flag, SortType.New);
		});
		m_levelToggleEx.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleClick(flag, SortType.Level);
		});
		m_typeToggleEx.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleClick(flag, SortType.Type);
		});
		m_rarityToggleEx.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleClick(flag, SortType.Rarity);
		});
		m_propToggleEx.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleClick(flag, SortType.Prop);
		});
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		UpdateToggleState();
	}

	public void UpdateToggleState()
	{
		m_isLockChange = true;
		switch (m_sortType)
		{
		case SortType.Default:
			m_defaultSortToggle.isOn = true;
			m_selectedToggle = m_defaultSortToggle;
			break;
		case SortType.New:
			m_newToggleEx.isOn = true;
			m_selectedToggle = m_newToggleEx;
			break;
		case SortType.Level:
			m_levelToggleEx.isOn = true;
			m_selectedToggle = m_levelToggleEx;
			break;
		case SortType.Type:
			m_typeToggleEx.isOn = true;
			m_selectedToggle = m_typeToggleEx;
			break;
		case SortType.Rarity:
			m_rarityToggleEx.isOn = true;
			m_selectedToggle = m_rarityToggleEx;
			break;
		case SortType.Prop:
			m_propToggleEx.isOn = true;
			m_selectedToggle = m_propToggleEx;
			break;
		}
		m_isLockChange = false;
	}

	public void Close(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra("Close", _1);
	}

	private void OnToggleClick(bool _1, SortType _1)
	{
		if (_1 && !m_isLockChange)
		{
			m_sortType = _1;
			UpdateToggleState();
			if (m_onToggleSelectedAction != null)
			{
				m_onToggleSelectedAction();
			}
		}
	}
}
