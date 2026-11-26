using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[Binder(typeof(LInputField))]
public class LInputFieldBinder : BinderBase
{
	public enum AttributeType
	{
		shouldHideMobileInput = 10003,
		text = 20005,
		caretBlinkRate = 30006,
		caretWidth = 40004,
		caretColor = 50007,
		customCaretColor = 60003,
		selectionColor = 70007,
		onEndEdit = 80104,
		onValueChanged = 90104,
		characterLimit = 110004,
		readOnly = 110003,
		asteriskChar = 120009,
		caretPosition = 130004,
		selectionAnchorPosition = 140004,
		selectionFocusPosition = 150004,
		interactable = 160003,
		enabled = 170003
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.shouldHideMobileInput:
				inputField.shouldHideMobileInput = value;
				break;
			case AttributeType.customCaretColor:
				inputField.customCaretColor = value;
				break;
			case AttributeType.readOnly:
				inputField.readOnly = value;
				break;
			case AttributeType.interactable:
				inputField.interactable = value;
				break;
			case AttributeType.enabled:
				inputField.enabled = value;
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			if (linkerType == 20005)
			{
				inputField.text = value;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			if (linkerType == 30006)
			{
				inputField.caretBlinkRate = value;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.caretWidth:
				inputField.caretWidth = value;
				break;
			case AttributeType.characterLimit:
				inputField.characterLimit = value;
				break;
			case AttributeType.caretPosition:
				inputField.caretPosition = value;
				break;
			case AttributeType.selectionAnchorPosition:
				inputField.selectionAnchorPosition = value;
				break;
			case AttributeType.selectionFocusPosition:
				inputField.selectionFocusPosition = value;
				break;
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.caretColor:
				inputField.caretColor = value;
				break;
			case AttributeType.selectionColor:
				inputField.selectionColor = value;
				break;
			}
		}
	}

	public override void SetActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onEndEdit:
				inputField.onEndEdit.AddListener(action);
				break;
			case AttributeType.onValueChanged:
				inputField.onValueChanged.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onEndEdit:
				inputField.onEndEdit.RemoveListener(action);
				break;
			case AttributeType.onValueChanged:
				inputField.onValueChanged.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetChar(Object mono, int linkerType, char value)
	{
		base.SetChar(mono, linkerType, value);
		if (!(mono == null))
		{
			InputField inputField = mono as InputField;
			if (linkerType == 120009)
			{
				inputField.asteriskChar = value;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			InputField obj = mono as InputField;
			obj.onEndEdit.RemoveAllListeners();
			obj.onValueChanged.RemoveAllListeners();
		}
	}
}
