using System.Text.RegularExpressions;
using TMPro;

namespace CSnap.Client;

public class UITMP_Input : TMP_InputField
{
	private const string CJKRegexPattern = "[\\u4e00-\\u9fff\\u3040-\\u309f\\u30a0-\\u30ff\\uac00-\\ud7a3]";

	public void SetText(string str)
	{
		text = str;
	}

	public void SetText(ulong strId)
	{
		LocalizationManager.Instance.TryGetLanguage(strId, out var value);
		text = value;
	}

	public void SetCharacterLimit(int num)
	{
		characterLimit = num;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		onValueChanged.RemoveListener(OnInputValueChanged);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		onValueChanged.AddListener(OnInputValueChanged);
	}

	private void OnInputValueChanged(string str)
	{
		if (characterLimit > 0 && CalculateEffectiveLength(str) > characterLimit)
		{
			onValueChanged.RemoveListener(OnInputValueChanged);
			text = GetValidSubstring(str);
			onValueChanged.AddListener(OnInputValueChanged);
		}
	}

	public int CalculateEffectiveLength(string str)
	{
		int num = 0;
		for (int i = 0; i < str.Length; i++)
		{
			char c = str.get_Chars(i);
			num += ((!IsCJKCharacter(c)) ? 1 : 2);
		}
		return num;
	}

	private bool IsCJKCharacter(char c)
	{
		return Regex.IsMatch(c.ToString(), "[\\u4e00-\\u9fff\\u3040-\\u309f\\u30a0-\\u30ff\\uac00-\\ud7a3]");
	}

	private string GetValidSubstring(string original)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < original.Length; i++)
		{
			int num3 = ((!IsCJKCharacter(original.get_Chars(i))) ? 1 : 2);
			if (num + num3 > characterLimit)
			{
				break;
			}
			num += num3;
			num2++;
		}
		return original.Substring(0, num2);
	}
}
