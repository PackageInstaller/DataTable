using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[RequireComponent(typeof(InputField))]
public class UIInputFieldFilter : MonoBehaviour
{
	private static readonly List<string> m_emojPatten = new List<string> { "\\p{Cs}", "\\p{Co}", "\\p{Cn}", "[\\u2702-\\u27B0]" };

	protected void Start()
	{
		GetComponent<InputField>().onValidateInput = ValidateInput;
	}

	protected char ValidateInput(string _1, int _1, char _1)
	{
		if (char.GetUnicodeCategory(_1) == UnicodeCategory.Surrogate)
		{
			return '\0';
		}
		string input = $"{_1}";
		foreach (string item in m_emojPatten)
		{
			if (Regex.IsMatch(input, item))
			{
				return '\0';
			}
		}
		return _1;
	}
}
