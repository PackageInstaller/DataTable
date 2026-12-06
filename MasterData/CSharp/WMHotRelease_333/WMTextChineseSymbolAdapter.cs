using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class WMTextChineseSymbolAdapter : HotBehaviour
{
	public Text textCom;

	public static readonly string Non_breaking_space = "\u00a0";

	private readonly string _strPunctuation = "[\\，\\。\\?\\？\\！\\!\\…\\》\\）\\：\\”\\’\\、\\；\\＞\\＜\\%]";

	private readonly string _strNumber = "[\\d]";

	private StringBuilder _tempText;

	private IList<UILineInfo> _textLine;

	private const string _endString = "\u3000";

	private bool _isReplacing;

	private void OnEnable()
	{
		GetTextComponent();
	}

	public override void Update()
	{
		if (!(textCom == null))
		{
			string text = textCom.text;
			if (!string.IsNullOrEmpty(text) && !text.EndsWith("\u3000"))
			{
				ReplaceTextFun();
			}
		}
	}

	private void GetTextComponent()
	{
		if (!(textCom != null))
		{
			textCom = gameObject.GetComponent<Text>();
		}
	}

	private void ReplaceTextFun()
	{
		if (!(textCom == null) && !_isReplacing)
		{
			StartCoroutine(ClearUpPunctuationMode(textCom));
		}
	}

	private IEnumerator ClearUpPunctuationMode(Text component)
	{
		_isReplacing = true;
		yield return 0;
		_textLine = component.cachedTextGenerator.lines;
		int changeIndex = -1;
		_tempText = new StringBuilder(component.text);
		for (int i = 1; i < _textLine.Count; i++)
		{
			int startCharIdx = _textLine.get_Item(i).startCharIdx;
			if (_tempText.Length <= startCharIdx)
			{
				continue;
			}
			bool flag = Regex.IsMatch(_tempText.get_Chars(startCharIdx).ToString(), _strPunctuation) && startCharIdx - 1 >= 0 && _tempText.get_Chars(startCharIdx - 1).ToString() != ">";
			if (!flag && _tempText.get_Chars(startCharIdx).ToString() == Non_breaking_space)
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			bool flag2 = _tempText.get_Chars(startCharIdx).ToString() == "%";
			changeIndex = startCharIdx;
			while (flag)
			{
				changeIndex--;
				if (changeIndex < 0)
				{
					break;
				}
				flag = Regex.IsMatch(_tempText.get_Chars(changeIndex).ToString(), _strPunctuation);
				if (_tempText.get_Chars(changeIndex).ToString() == Non_breaking_space || (flag2 && changeIndex - 1 >= 0 && Regex.IsMatch(_tempText.get_Chars(changeIndex - 1).ToString(), _strNumber)))
				{
					flag = true;
				}
			}
			if (changeIndex >= 0 && _tempText.get_Chars(changeIndex - 1) != '\n')
			{
				_tempText.Insert(changeIndex, "\n");
			}
		}
		string replaceStr = _tempText.ToString();
		replaceStr += "\u3000";
		component.text = replaceStr;
		_isReplacing = false;
	}
}
