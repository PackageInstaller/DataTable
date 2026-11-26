using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingFilterShow : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string BTN_REMOVE = "btn_remove";

	protected const string GO_ICON = "go_icon";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LButtonBinderWrap<UnityAction> m_btnRemove;

	protected GameObjectBinderWrapBool m_goIcon;

	private ModuleAccessorySmeltingSortFilter.FilterElementData _data;

	private Action _onRemove;

	private LButton m_navCellButton;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_btnRemove = new LButtonBinderWrap<UnityAction>("btn_remove", bind);
		m_goIcon = new GameObjectBinderWrapBool("go_icon", bind);
	}

	public override void Created()
	{
		m_btnRemove.Add = OnClick_Remove;
	}

	public void SetData(ModuleAccessorySmeltingSortFilter.FilterElementData data, Action onRemove)
	{
		_data = data;
		m_imgIcon.Value = data.Icon;
		m_txtName.Value = data.Name;
		m_goIcon.Value = data.ShowIcon;
		_onRemove = onRemove;
		RefreshGamepadNavButton();
	}

	private void OnClick_Remove()
	{
		_data.IsOn = false;
		_onRemove?.Invoke();
	}

	private void RefreshGamepadNavButton()
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		LButton component = bind.GetComponent<LButton>("btn_remove");
		if (component != null)
		{
			component.SetShouldBeManaged(!isEnableGamePad);
			component.SetNavigation(!isEnableGamePad);
		}
		if (isEnableGamePad)
		{
			if (m_navCellButton == null)
			{
				m_navCellButton = gameObject.GetComponent<LButton>();
				if (m_navCellButton == null)
				{
					m_navCellButton = gameObject.AddComponent<LButton>();
				}
			}
			m_navCellButton.SetShouldBeManaged(shouldBeNavigated: true);
			m_navCellButton.SetNavigation(enabled: true);
			m_navCellButton.interactable = true;
			m_navCellButton.onClick.RemoveAllListeners();
			m_navCellButton.onClick.AddListener(OnClick_Remove);
		}
		else if (m_navCellButton != null)
		{
			m_navCellButton.SetShouldBeManaged(shouldBeNavigated: false);
			m_navCellButton.SetNavigation(enabled: false);
			m_navCellButton.interactable = false;
		}
	}
}
