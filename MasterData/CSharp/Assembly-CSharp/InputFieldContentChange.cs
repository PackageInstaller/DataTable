using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldContentChange : MonoBehaviour
{
	[SerializeField]
	private LInputField m_LInputField;

	[SerializeField]
	private LToggle m_Toggle;

	private string m_InputString;

	private void Start()
	{
		m_Toggle.isOn = false;
		m_Toggle.onValueChanged.RemoveAllListeners();
		m_Toggle.onValueChanged.AddListener(OnToggleTypeChnage);
		OnToggleTypeChnage(m_Toggle.isOn);
	}

	private void OnToggleTypeChnage(bool isOn)
	{
		m_InputString = m_LInputField.text;
		m_LInputField.text = string.Empty;
		m_LInputField.contentType = InputField.ContentType.Custom;
		if (isOn)
		{
			m_LInputField.inputType = InputField.InputType.Standard;
			m_LInputField.characterValidation = InputField.CharacterValidation.EmailAddress;
		}
		else
		{
			m_LInputField.inputType = InputField.InputType.Password;
			m_LInputField.characterValidation = InputField.CharacterValidation.EmailAddress;
		}
		m_LInputField.text = m_InputString;
	}
}
