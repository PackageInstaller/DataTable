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

	private char CharacterFilterFunc(string p1, int p2, char p3)
	{
		if (Regex.IsMatch($"{p3}", "\\p{Cs}|\\u200d"))
		{
			return '\0';
		}
		return p3;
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
