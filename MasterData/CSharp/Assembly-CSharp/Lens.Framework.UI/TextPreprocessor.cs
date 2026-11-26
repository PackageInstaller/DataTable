using System;
using System.Collections.Generic;
using System.Text;
using TMPro;

namespace Lens.Framework.UI;

public class TextPreprocessor : ITextPreprocessor
{
	public struct CustomRichResult
	{
		public int from;

		public int to;

		public int originFrom;

		public int originTo;

		public string option;
	}

	public struct RichLabel
	{
		public string label;

		public string startLabel;

		public string endLabel;
	}

	private List<ITextPreprocessor> preprocessorHolder;

	private List<RichLabel> customRichLabel;

	private Dictionary<string, List<CustomRichResult>> customRichPos;

	private StringBuilder cleanTextBuilder;

	private Dictionary<string, CustomRichResult> currentRich;

	public string PreprocessText(string text)
	{
		if (customRichLabel != null && customRichLabel.Count > 0)
		{
			text = ProcessCustomRichLabel(text);
		}
		if (preprocessorHolder != null)
		{
			foreach (ITextPreprocessor item in preprocessorHolder)
			{
				text = item.PreprocessText(text);
			}
		}
		return text;
	}

	public List<CustomRichResult> GetCustomRichResult(string label)
	{
		if (customRichPos.TryGetValue(label, out var value))
		{
			return value;
		}
		return null;
	}

	public void AddCustomRichLabel(string label)
	{
		if (customRichLabel == null)
		{
			customRichLabel = new List<RichLabel>();
		}
		if (customRichPos == null)
		{
			customRichPos = new Dictionary<string, List<CustomRichResult>>();
		}
		if (cleanTextBuilder == null)
		{
			cleanTextBuilder = new StringBuilder();
		}
		if (currentRich == null)
		{
			currentRich = new Dictionary<string, CustomRichResult>();
		}
		customRichLabel.Add(new RichLabel
		{
			label = label,
			startLabel = "<" + label,
			endLabel = "</" + label + ">"
		});
		customRichPos.Add(label, new List<CustomRichResult>());
	}

	public void RemoveCustomRichLabel(string label)
	{
		for (int i = 0; i < customRichLabel.Count; i++)
		{
			if (string.Equals(customRichLabel.get_Item(i).label, label))
			{
				customRichLabel.RemoveAt(i);
				break;
			}
		}
		customRichPos.Remove(label);
	}

	public void AddPreprocessor(ITextPreprocessor preprocessor)
	{
		if (preprocessorHolder == null)
		{
			preprocessorHolder = new List<ITextPreprocessor>();
		}
		if (!preprocessorHolder.Contains(preprocessor))
		{
			preprocessorHolder.Add(preprocessor);
		}
	}

	public void RemovePreprocessor(ITextPreprocessor preprocessor)
	{
		preprocessorHolder?.Remove(preprocessor);
	}

	private bool IsTMPInvisibleChar(char c)
	{
		if (c != ' ' && c != '\n' && c != '\r' && c != '\t')
		{
			return c == '\u200b';
		}
		return true;
	}

	private string ProcessCustomRichLabel(string text)
	{
		int num = 0;
		int num2 = 0;
		cleanTextBuilder.Clear();
		currentRich.Clear();
		foreach (KeyValuePair<string, List<CustomRichResult>> customRichPo in customRichPos)
		{
			customRichPo.Value.Clear();
		}
		int num3 = 0;
		while (num3 < text.Length)
		{
			if (text.get_Chars(num3) == '<')
			{
				int num4 = text.IndexOf('>', num3);
				if (num4 == -1)
				{
					cleanTextBuilder.Append(text.get_Chars(num3));
					num++;
					num2++;
					num3++;
					continue;
				}
				bool flag = false;
				string text2 = text.Substring(num3, num4 - num3 + 1);
				foreach (RichLabel item in customRichLabel)
				{
					if (text2.StartsWith(item.startLabel, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						CustomRichResult value = new CustomRichResult
						{
							from = num2,
							originFrom = num
						};
						if (text2.Length > item.startLabel.Length + 2)
						{
							value.option = text2.Substring(item.startLabel.Length + 1, text2.Length - item.startLabel.Length - 2);
						}
						currentRich.set_Item(item.label, value);
						break;
					}
					if (string.Equals(text2, item.endLabel, StringComparison.OrdinalIgnoreCase) && currentRich.ContainsKey(item.label))
					{
						flag = true;
						CustomRichResult customRichResult = currentRich.get_Item(item.label);
						customRichPos.get_Item(item.label).Add(new CustomRichResult
						{
							from = customRichResult.from,
							to = num2 - 1,
							originFrom = customRichResult.originFrom,
							originTo = num - 1,
							option = customRichResult.option
						});
						currentRich.Remove(item.label);
						break;
					}
				}
				if (!flag)
				{
					cleanTextBuilder.Append(text2);
					num += text2.Length;
				}
				num3 = num4 + 1;
			}
			else
			{
				cleanTextBuilder.Append(text.get_Chars(num3));
				num++;
				if (!IsTMPInvisibleChar(text.get_Chars(num3)))
				{
					num2++;
				}
				num3++;
			}
		}
		return cleanTextBuilder.ToString();
	}
}
