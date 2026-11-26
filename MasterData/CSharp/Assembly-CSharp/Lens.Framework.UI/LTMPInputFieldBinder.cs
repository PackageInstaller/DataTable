using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LTMPInputField))]
public class LTMPInputFieldBinder : BinderBase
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
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.shouldHideMobileInput:
				lTMPInputField.shouldHideMobileInput = value;
				break;
			case AttributeType.customCaretColor:
				lTMPInputField.customCaretColor = value;
				break;
			case AttributeType.readOnly:
				lTMPInputField.readOnly = value;
				break;
			case AttributeType.interactable:
				lTMPInputField.interactable = value;
				break;
			case AttributeType.enabled:
				lTMPInputField.enabled = value;
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			if (linkerType == 20005)
			{
				lTMPInputField.text = value;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			if (linkerType == 30006)
			{
				lTMPInputField.caretBlinkRate = value;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.caretWidth:
				lTMPInputField.caretWidth = value;
				break;
			case AttributeType.characterLimit:
				lTMPInputField.characterLimit = value;
				break;
			case AttributeType.caretPosition:
				lTMPInputField.caretPosition = value;
				break;
			case AttributeType.selectionAnchorPosition:
				lTMPInputField.selectionAnchorPosition = value;
				break;
			case AttributeType.selectionFocusPosition:
				lTMPInputField.selectionFocusPosition = value;
				break;
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.caretColor:
				lTMPInputField.caretColor = value;
				break;
			case AttributeType.selectionColor:
				lTMPInputField.selectionColor = value;
				break;
			}
		}
	}

	public override void SetActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onEndEdit:
				lTMPInputField.onEndEdit.AddListener(action);
				break;
			case AttributeType.onValueChanged:
				lTMPInputField.onValueChanged.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onEndEdit:
				lTMPInputField.onEndEdit.RemoveListener(action);
				break;
			case AttributeType.onValueChanged:
				lTMPInputField.onValueChanged.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetChar(Object mono, int linkerType, char value)
	{
		base.SetChar(mono, linkerType, value);
		if (!(mono == null))
		{
			LTMPInputField lTMPInputField = mono as LTMPInputField;
			if (linkerType == 120009)
			{
				lTMPInputField.asteriskChar = value;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LTMPInputField obj = mono as LTMPInputField;
			obj.onEndEdit.RemoveAllListeners();
			obj.onValueChanged.RemoveAllListeners();
		}
	}
}
