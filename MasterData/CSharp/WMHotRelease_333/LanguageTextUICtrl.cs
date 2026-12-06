using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LanguageTextUICtrl : HotBehaviour
{
	public int cn_fontsize = -1;

	public int jp_fontsize = -1;

	public int en_fontsize = -1;

	public bool en_hide;

	public bool is_need_change_bestFit;

	public bool en_bestFit;

	public bool is_need_change_WrapMode;

	public VerticalWrapMode en_verticaloverflow;

	public HorizontalWrapMode en_horizontalOverflow;

	public int en_minfontsize = -1;

	public int en_maxfontsize = -1;

	public bool is_open_magicText_wordSpace = true;

	public bool is_change_aligment;

	public TextAnchor textAnchor = TextAnchor.MiddleCenter;

	public int moveX;

	public int moveY;

	private void Start()
	{
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			EnglishText();
		}
		if (CheckNeedSetSize())
		{
			TextMeshPro component = GetComponent<TextMeshPro>();
			if (component != null)
			{
				component.fontSize = GetLanguageFontSize();
				return;
			}
			Text component2 = GetComponent<Text>();
			component2.fontSize = GetLanguageFontSize();
		}
	}

	private bool CheckNeedSetSize()
	{
		switch (WMClientLanguage.CurrentLanguage)
		{
		case Language.cn:
		case Language.tw:
			return cn_fontsize != -1;
		case Language.jp:
			return jp_fontsize != -1;
		case Language.en:
			return en_fontsize != -1;
		default:
			return false;
		}
	}

	private int GetLanguageFontSize()
	{
		switch (WMClientLanguage.CurrentLanguage)
		{
		case Language.cn:
		case Language.tw:
			return cn_fontsize;
		case Language.jp:
			return jp_fontsize;
		case Language.en:
			return en_fontsize;
		default:
			return cn_fontsize;
		}
	}

	private void HideText()
	{
		gameObject.SetActive(value: false);
	}

	private void EnglishText()
	{
		if (moveX != 0 || moveY != 0)
		{
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.localPosition = new Vector2(component.localPosition.x + (float)moveX, component.localPosition.y + (float)moveY);
		}
		Text component2 = GetComponent<Text>();
		if (!(component2 == null))
		{
			if (en_hide)
			{
				HideText();
			}
			if (is_need_change_bestFit)
			{
				component2.resizeTextForBestFit = en_bestFit;
			}
			if (is_need_change_WrapMode)
			{
				component2.verticalOverflow = en_verticaloverflow;
				component2.horizontalOverflow = en_horizontalOverflow;
			}
			if (en_minfontsize != -1)
			{
				component2.resizeTextMinSize = en_minfontsize;
			}
			if (en_maxfontsize != -1)
			{
				component2.resizeTextMaxSize = en_maxfontsize;
			}
			MagicText_WordSpace component3 = GetComponent<MagicText_WordSpace>();
			if (component3 != null)
			{
				component3.enabled = is_open_magicText_wordSpace;
			}
			if (is_change_aligment)
			{
				component2.alignment = textAnchor;
			}
		}
	}
}
