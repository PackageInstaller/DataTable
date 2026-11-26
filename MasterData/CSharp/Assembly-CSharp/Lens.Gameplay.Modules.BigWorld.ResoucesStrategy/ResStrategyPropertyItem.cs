using Lens.Framework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyPropertyItem : MonoBehaviour
{
	[Header("UI References")]
	public LTextMeshProUGUI LabelText;

	public LToggle ToggleControl;

	public TMP_InputField InputFieldControl;

	private int propertyKey;

	private IResStrategyProperty property;

	public void Initialize(int key, IResStrategyProperty property)
	{
		propertyKey = key;
		this.property = property;
		if (property == null)
		{
			Debug.LogError($"ResStrategyPropertyItem: Property is null for key {key}");
			return;
		}
		gameObject.SetActive(value: true);
		SetupLabel();
		if (property.Type == typeof(bool))
		{
			SetupToggle();
		}
		else if (property.Type == typeof(int) || property.Type == typeof(float) || property.Type == typeof(double) || property.Type == typeof(string) || property.Type.IsEnum)
		{
			SetupInputField();
		}
	}

	private void SetupLabel()
	{
		if (LabelText != null && property != null)
		{
			LabelText.text = property.Name;
		}
	}

	private void SetupToggle()
	{
		if (!(ToggleControl == null))
		{
			ToggleControl.gameObject.SetActive(value: false);
			if (InputFieldControl != null)
			{
				InputFieldControl.gameObject.SetActive(value: false);
			}
			if (property.UIGetter != null && bool.TryParse(property.UIGetter(), out var result))
			{
				ToggleControl.isOn = result;
			}
			ToggleControl.onValueChanged.RemoveAllListeners();
			ToggleControl.onValueChanged.AddListener(OnToggleValueChanged);
		}
	}

	private void SetupInputField()
	{
		if (InputFieldControl == null)
		{
			return;
		}
		InputFieldControl.gameObject.SetActive(value: true);
		if (ToggleControl != null)
		{
			ToggleControl.gameObject.SetActive(value: false);
		}
		SetInputFieldValidation();
		if (InputFieldControl.placeholder != null)
		{
			Text text = InputFieldControl.placeholder as Text;
			if (text != null)
			{
				text.text = GetPlaceholderText();
			}
		}
		if (property.UIGetter != null)
		{
			InputFieldControl.text = property.UIGetter();
		}
		InputFieldControl.onEndEdit.RemoveAllListeners();
		InputFieldControl.onEndEdit.AddListener(OnInputFieldValueChanged);
	}

	private void SetInputFieldValidation()
	{
		if (!(InputFieldControl == null) && property != null)
		{
			if (property.Type == typeof(int) || property.Type.IsEnum)
			{
				InputFieldControl.contentType = TMP_InputField.ContentType.IntegerNumber;
			}
			else if (property.Type == typeof(float) || property.Type == typeof(double))
			{
				InputFieldControl.contentType = TMP_InputField.ContentType.DecimalNumber;
			}
			else if (property.Type == typeof(string))
			{
				InputFieldControl.contentType = TMP_InputField.ContentType.Standard;
			}
		}
	}

	private string GetPlaceholderText()
	{
		if (property == null)
		{
			return "Enter value...";
		}
		if (property.Type == typeof(int) || property.Type.IsEnum)
		{
			return "Enter integer...";
		}
		if (property.Type == typeof(float))
		{
			return "Enter float...";
		}
		if (property.Type == typeof(double))
		{
			return "Enter double...";
		}
		if (property.Type == typeof(string))
		{
			return "Enter string...";
		}
		return "Enter value...";
	}

	private void OnToggleValueChanged(bool value)
	{
		if (property?.UISetter != null)
		{
			property.UISetter(value.ToString());
		}
	}

	private void OnInputFieldValueChanged(string value)
	{
		if (property == null)
		{
			return;
		}
		if (ValidateAndSetValue(value))
		{
			if (property.UIGetter != null)
			{
				InputFieldControl.text = property.UIGetter();
			}
		}
		else if (property.UIGetter != null)
		{
			InputFieldControl.text = property.UIGetter();
		}
	}

	private bool ValidateAndSetValue(string value)
	{
		if (property?.UISetter == null)
		{
			return false;
		}
		if (property.Type == typeof(int) || property.Type.IsEnum)
		{
			if (int.TryParse(value, out var _))
			{
				property.UISetter(value);
				return true;
			}
			return false;
		}
		if (property.Type == typeof(float))
		{
			if (float.TryParse(value, out var _))
			{
				property.UISetter(value);
				return true;
			}
			return false;
		}
		if (property.Type == typeof(double))
		{
			if (double.TryParse(value, out var _))
			{
				property.UISetter(value);
				return true;
			}
			return false;
		}
		if (property.Type == typeof(string))
		{
			property.UISetter(value);
			return true;
		}
		return false;
	}

	public void Refresh()
	{
		if (property != null)
		{
			if (ToggleControl != null && ToggleControl.gameObject.activeSelf && property.UIGetter != null && bool.TryParse(property.UIGetter(), out var result))
			{
				ToggleControl.isOn = result;
			}
			if (InputFieldControl != null && InputFieldControl.gameObject.activeSelf && property.UIGetter != null)
			{
				InputFieldControl.text = property.UIGetter();
			}
		}
	}
}
