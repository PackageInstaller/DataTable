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

	public void UpdateView(string _1, Action _1 = null)
	{
		OnStateEnd = _1;
		m_text.text = _1;
		m_mainState.SetToUIStateExtra((_1.Length > m_longTimeShowTipTextLength) ? "LongTimeShow" : "NormalShow", _1: false, _1: true, UIStateEnd);
	}

	private void UIStateEnd(bool _1)
	{
		if (OnStateEnd != null)
		{
			OnStateEnd();
		}
	}

	private string ReplaceLink(string _1, Regex _1)
	{
		m_stringBuilder.Length = 0;
		int num = 0;
		foreach (Match item in _1.Matches(_1))
		{
			m_stringBuilder.Append(_1.Substring(num, item.Index - num));
			m_stringBuilder.Append(item.Groups.get_Item("CONTENT").Value);
			num = item.Index + item.Length;
		}
		m_stringBuilder.Append(_1.Substring(num, _1.Length - num));
		return m_stringBuilder.ToString();
	}
}
