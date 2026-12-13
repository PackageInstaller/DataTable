using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldCharacterFilter : MonoBehaviour
{
	private const string pattern = "\\p{Cs}|\\u200d";

	private void Awake()
	{
		InputField component = gameObject.GetComponent<InputField>();
		if (component != null)
		{
			component.onValidateInput = CharacterFilterFunc;
		}
	}

	private char CharacterFilterFunc(string _1, int _1, char _1)
	{
		if (Regex.IsMatch($"{_1}", "\\p{Cs}|\\u200d"))
		{
			return '\0';
		}
		return _1;
	}

	private void OnDestroy()
	{
		InputField component = gameObject.GetComponent<InputField>();
		if (component != null)
		{
			component.onValidateInput = (InputField.OnValidateInput)Delegate.Remove(component.onValidateInput, new InputField.OnValidateInput(CharacterFilterFunc));
		}
	}
}
