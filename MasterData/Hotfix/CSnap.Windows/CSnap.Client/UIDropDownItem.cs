using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIDropDownItem : MonoBehaviour
{
	public enum eSelectableType
	{
		None,
		ColorTint
	}

	[SerializeField]
	private TMP_Text m_Text;

	[SerializeField]
	private eSelectableType m_TextTransition;

	[SerializeField]
	private Color32 m_ColorNormal;

	[SerializeField]
	private Color32 m_ColorSelect;

	[SerializeField]
	private Image m_Image;

	[SerializeField]
	private RectTransform m_RectTransform;

	[SerializeField]
	private UIToggle m_Toggle;

	public TMP_Text text
	{
		get
		{
			return m_Text;
		}
		set
		{
			m_Text = value;
		}
	}

	public Image image
	{
		get
		{
			return m_Image;
		}
		set
		{
			m_Image = value;
		}
	}

	public RectTransform rectTransform
	{
		get
		{
			return m_RectTransform;
		}
		set
		{
			m_RectTransform = value;
		}
	}

	public UIToggle toggle
	{
		get
		{
			return m_Toggle;
		}
		set
		{
			m_Toggle = value;
		}
	}

	public void SetText(string txt, bool isSelect)
	{
		if (text != null)
		{
			text.text = txt;
			if (m_TextTransition == eSelectableType.ColorTint)
			{
				text.color = (isSelect ? m_ColorSelect : m_ColorNormal);
			}
		}
	}
}
