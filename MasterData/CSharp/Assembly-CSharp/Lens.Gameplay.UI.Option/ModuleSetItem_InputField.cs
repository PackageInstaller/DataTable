using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_InputField : ModuleSetItemBase
{
	private const string ON_CLICK = "onClick";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private const string INPUT_FIELD = "inputField";

	private LInputField m_inputField;

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputField = bind.GetComponent<LInputField>("inputField");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void InitShow()
	{
	}

	public override void RefreshShow()
	{
	}

	private void OnClick()
	{
		string text = m_inputField.text;
		if (settingItem is SettingItemInputField settingItemInputField)
		{
			settingItemInputField.ApplySubmit(text);
		}
	}
}
