using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RichTextClick : HotBehaviour
{
	public TMP_Text text;

	public Toggle toggle;

	private static string underLine = "span style=\"text-decoration: underline;\"";

	private static string lineThrough = "span style=\"text-decoration: line-through;\"";

	private static string color = "span style=\"color:";

	private static string size = "span style=\"font-size:";

	private static string link = "a href";

	private static string span = "/span";

	private static string str;

	public static RichTextClick Init(TextMeshProUGUI text)
	{
		str = text.text;
		return text.gameObject.RequireHotComponent<RichTextClick>();
	}

	public void DisposeRichText()
	{
		toggle.onValueChanged.AddListener(Toggle);
		Blank();
		Bold();
		Italic();
		str = IndexOf(str, underLine, "u");
		str = IndexOf(str, lineThrough, "s");
		str = IndexOf(str, color, "color");
		str = IndexOf(str, size, "size");
		Link();
		str = str.Replace("<p style=\"text-indent: 2em;\">", "  ");
		str = str.Replace("&lt;", "<");
		str = str.Replace("&gt;", ">");
		text.text = str;
	}

	private string IndexOf(string oldString, string param, string insert, string value = "/span")
	{
		int num = oldString.IndexOf(param);
		string result = oldString;
		if (num != -1)
		{
			if (insert == "color" || insert == "size")
			{
				string newString = oldString.Remove(num, param.Length + 1).Insert(num, insert + "=");
				string text = IndexOfSpan(newString, num, insert, value);
				int num2 = text.IndexOf(">", num, text.Length - num);
				result = text.Remove(num2 - 2, 2);
				if (insert == "size")
				{
					int num3 = int.Parse(result.Substring(num2 - 6, 2));
					result = result.Remove(num2 - 6, 2).Insert(num2 - 6, (num3 * 2).ToString());
				}
			}
			else
			{
				string newString2 = oldString.Remove(num, param.Length).Insert(num, insert);
				result = IndexOfSpan(newString2, num, insert, value);
			}
			result = IndexOf(result, param, insert, value);
		}
		return result;
	}

	private string IndexOfSpan(string newString, int start, string insert = "", string value = "/span")
	{
		int startIndex = newString.IndexOf(value, start, newString.Length - start);
		return newString.Remove(startIndex, value.Length).Insert(startIndex, "/" + insert);
	}

	public void Toggle(bool isChanged)
	{
		OnPointerClick();
	}

	public void OnPointerClick()
	{
		int num = TMP_TextUtilities.FindIntersectingLink(text, Input.mousePosition, UIRootCtrl.inst.uiCamera);
		if (num != -1)
		{
			TMP_LinkInfo tMP_LinkInfo = text.textInfo.linkInfo[num];
			Application.OpenURL(tMP_LinkInfo.GetLinkID());
		}
	}

	private void Link()
	{
		str = IndexOf(str, link, "link", "/a");
		int num = str.IndexOf("<link=");
		if (num != -1)
		{
			string text = str.Insert(num, "<u>");
			int startIndex = text.IndexOf("</link>");
			str = text.Insert(startIndex, "<u>");
		}
	}

	private void Bold()
	{
		str = str.Replace("<strong>", "<b>").Replace("</strong>", "</b>");
	}

	private void Italic()
	{
		str = str.Replace("<em>", "<i>").Replace("</em>", "</i>");
	}

	private void Blank()
	{
		str = str.Replace("&nbsp;", " ");
	}
}
