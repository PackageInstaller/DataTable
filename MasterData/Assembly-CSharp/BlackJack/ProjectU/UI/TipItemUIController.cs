using System;
using System.Text;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TipItemUIController : UIControllerBase
{
	public Action OnStateEnd;

	public int m_longTimeShowTipTextLength = 39;

	protected readonly StringBuilder m_stringBuilder = new StringBuilder();

	private Regex m_colorRegex = new Regex("<color(.*?)>(?<CONTENT>.*?)</color>", RegexOptions.Singleline);

	private Regex m_sizeRegex = new Regex("<size(.*?)>(?<CONTENT>.*?)</size>", RegexOptions.Singleline);

	private Regex m_boldRegex = new Regex("<b>(?<CONTENT>.*?)</b>", RegexOptions.Singleline);

	private Regex m_italicRegex = new Regex("<i>(?<CONTENT>.*?)</i>", RegexOptions.Singleline);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./TipsWindowText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(string p1, Action p2 = null)
	{
		OnStateEnd = p2;
		m_text.text = p1;
		m_mainState.SetToUIStateExtra((p1.Length > m_longTimeShowTipTextLength) ? "LongTimeShow" : "NormalShow", p2: false, p3: true, UIStateEnd);
	}

	private void UIStateEnd(bool p1)
	{
		if (OnStateEnd != null)
		{
			OnStateEnd();
		}
	}

	private string ReplaceLink(string p1, Regex p2)
	{
		m_stringBuilder.Length = 0;
		int num = 0;
		foreach (Match item in p2.Matches(p1))
		{
			m_stringBuilder.Append(p1.Substring(num, item.Index - num));
			m_stringBuilder.Append(item.Groups.get_Item("CONTENT").Value);
			num = item.Index + item.Length;
		}
		m_stringBuilder.Append(p1.Substring(num, p1.Length - num));
		return m_stringBuilder.ToString();
	}
}
