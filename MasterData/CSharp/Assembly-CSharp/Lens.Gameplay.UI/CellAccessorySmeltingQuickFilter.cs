using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingQuickFilter : UIModule
{
	protected const string TXT_NAME_OFF = "txt_nameOff";

	protected const string TXT_NAME_ON = "txt_nameOn";

	protected const string BTN_CLICK = "btn_click";

	protected const string GO_OFF = "go_off";

	protected const string GO_ON = "go_on";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected GameObjectBinderWrapBool m_goOff;

	protected GameObjectBinderWrapBool m_goOn;

	private PageAccessorySmeltingQuickSelect.FilterOptionData _data;

	private Action<PageAccessorySmeltingQuickSelect.FilterOptionData> _onCellClick;

	private bool _isOn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_goOff = new GameObjectBinderWrapBool("go_off", bind);
		m_goOn = new GameObjectBinderWrapBool("go_on", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnToggleClick;
	}

	public void Init(PageAccessorySmeltingQuickSelect.FilterOptionData data, Action<PageAccessorySmeltingQuickSelect.FilterOptionData> onCellClick)
	{
		if (data != null)
		{
			_data = data;
			_onCellClick = onCellClick;
			InitView();
		}
	}

	public void RefreshView()
	{
		_isOn = _data.IsOn;
		InitView();
	}

	private void OnToggleClick()
	{
		_isOn = !_isOn;
		_data.IsOn = _isOn;
		_onCellClick?.Invoke(_data);
		InitView();
	}

	private void InitView()
	{
		m_goOff.Value = !_isOn;
		m_goOn.Value = _isOn;
		m_txtNameOn.Value = _data.Name;
		m_txtNameOff.Value = _data.Name;
	}
}
