using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public sealed class UGUIVietnameseInputBridge : MonoBehaviour, PMKGNKLJMND, IPointerDownHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
{
	[SerializeField]
	private VietnameseIMEHotfixManager manager;

	private InputField BIEBJGHFDJP;

	private bool LLMJEHNCBIA;

	private string EOFLEJBNNNO;

	private int JCIBNFHLJOG;

	private int CIOHFJPEOBD;

	public bool AFFJPPPMDLD
	{
		get
		{
			if (this != null && BIEBJGHFDJP != null)
			{
				return gameObject != null;
			}
			return false;
		}
	}

	public bool JOCCKNHMDJA
	{
		get
		{
			if (AFFJPPPMDLD)
			{
				return BIEBJGHFDJP.isFocused;
			}
			return false;
		}
	}

	public bool EDGDNELDKML
	{
		get
		{
			if (AFFJPPPMDLD)
			{
				return BIEBJGHFDJP.readOnly;
			}
			return true;
		}
	}

	private string CFPBCFDOAJM(string IMBDBDFDNLH, int JCHELGAMBEJ)
	{
		int characterLimit = BIEBJGHFDJP.characterLimit;
		if (characterLimit <= 0)
		{
			return IMBDBDFDNLH;
		}
		int num = characterLimit - JCHELGAMBEJ;
		if (num <= 0)
		{
			return string.Empty;
		}
		if (IMBDBDFDNLH.Length <= num)
		{
			return IMBDBDFDNLH;
		}
		return IMBDBDFDNLH.Substring(0, num);
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void Awake()
	{
		if (manager == null)
		{
			manager = VietnameseIMEHotfixManager.IMEHFOJFKKB;
		}
		BIEBJGHFDJP = GetComponent<InputField>();
	}

	public void LEEGBAHHIMG()
	{
		if (!AFFJPPPMDLD || BIEBJGHFDJP.readOnly)
		{
			return;
		}
		if (LLMJEHNCBIA)
		{
			string text = EOFLEJBNNNO ?? string.Empty;
			if (text.Length == 0)
			{
				return;
			}
			int a = Mathf.Clamp(JCIBNFHLJOG, 0, text.Length);
			int b = Mathf.Clamp(CIOHFJPEOBD, 0, text.Length);
			int num = Mathf.Min(a, b);
			int num2 = Mathf.Max(a, b);
			int num3;
			if (num2 > num)
			{
				EOFLEJBNNNO = text.Remove(num, num2 - num);
				num3 = num;
			}
			else
			{
				if (num <= 0)
				{
					return;
				}
				EOFLEJBNNNO = text.Remove(num - 1, 1);
				num3 = num - 1;
			}
			JCIBNFHLJOG = num3;
			CIOHFJPEOBD = num3;
			return;
		}
		string text2 = BIEBJGHFDJP.text ?? string.Empty;
		if (text2.Length == 0)
		{
			return;
		}
		int a2 = Mathf.Clamp(BIEBJGHFDJP.selectionAnchorPosition, 0, text2.Length);
		int b2 = Mathf.Clamp(BIEBJGHFDJP.selectionFocusPosition, 0, text2.Length);
		int num4 = Mathf.Min(a2, b2);
		int num5 = Mathf.Max(a2, b2);
		int num6;
		if (num5 > num4)
		{
			BIEBJGHFDJP.text = text2.Remove(num4, num5 - num4);
			num6 = num4;
		}
		else
		{
			if (num4 <= 0)
			{
				return;
			}
			BIEBJGHFDJP.text = text2.Remove(num4 - 1, 1);
			num6 = num4 - 1;
		}
		BIEBJGHFDJP.caretPosition = num6;
		BIEBJGHFDJP.selectionAnchorPosition = num6;
		BIEBJGHFDJP.selectionFocusPosition = num6;
		BIEBJGHFDJP.ForceLabelUpdate();
	}

	public void OnSelect(BaseEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void OnDestroy()
	{
		if (manager != null)
		{
			manager.BPLNKOPIPML(this);
		}
	}

	public void GLNNPFCLAPD(string IMBDBDFDNLH)
	{
		if (!AFFJPPPMDLD || BIEBJGHFDJP.readOnly || string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return;
		}
		if (LLMJEHNCBIA)
		{
			string text = EOFLEJBNNNO ?? string.Empty;
			int a = Mathf.Clamp(JCIBNFHLJOG, 0, text.Length);
			int b = Mathf.Clamp(CIOHFJPEOBD, 0, text.Length);
			int num = Mathf.Min(a, b);
			int num2 = Mathf.Max(a, b);
			string text2 = CFPBCFDOAJM(IMBDBDFDNLH, text.Length - (num2 - num));
			if (text2.Length != 0)
			{
				string text3 = text.Remove(num, num2 - num).Insert(num, text2);
				int length = num + text2.Length;
				EOFLEJBNNNO = text3.Normalize(NormalizationForm.FormC);
				CIOHFJPEOBD = (JCIBNFHLJOG = text3.Substring(0, length).Normalize(NormalizationForm.FormC).Length);
				VietnameseIMEHotfixManager.DGDDJGGCIBF("[IME] Ins [" + IMBDBDFDNLH + "] sel=[" + num + "," + num2 + "] -> [" + EOFLEJBNNNO + "]");
			}
		}
		else
		{
			string text4 = BIEBJGHFDJP.text ?? string.Empty;
			int a2 = Mathf.Clamp(BIEBJGHFDJP.selectionAnchorPosition, 0, text4.Length);
			int b2 = Mathf.Clamp(BIEBJGHFDJP.selectionFocusPosition, 0, text4.Length);
			int num3 = Mathf.Min(a2, b2);
			int num4 = Mathf.Max(a2, b2) - num3;
			string text5 = CFPBCFDOAJM(IMBDBDFDNLH, text4.Length - num4);
			if (text5.Length != 0)
			{
				string text6 = text4.Remove(num3, num4).Insert(num3, text5);
				int length2 = num3 + text5.Length;
				string text7 = text6.Normalize(NormalizationForm.FormC);
				int length3 = text6.Substring(0, length2).Normalize(NormalizationForm.FormC).Length;
				BIEBJGHFDJP.text = text7;
				BIEBJGHFDJP.ForceLabelUpdate();
				length3 = Mathf.Clamp(length3, 0, BIEBJGHFDJP.text.Length);
				BIEBJGHFDJP.caretPosition = length3;
				BIEBJGHFDJP.selectionAnchorPosition = length3;
				BIEBJGHFDJP.selectionFocusPosition = length3;
				BIEBJGHFDJP.ForceLabelUpdate();
			}
		}
	}

	public void GFAPNMMEGOO()
	{
		if (LLMJEHNCBIA)
		{
			LLMJEHNCBIA = false;
			if (AFFJPPPMDLD && !BIEBJGHFDJP.readOnly)
			{
				int length = (EOFLEJBNNNO ?? string.Empty).Length;
				CIOHFJPEOBD = Mathf.Clamp(CIOHFJPEOBD, 0, length);
				JCIBNFHLJOG = Mathf.Clamp(JCIBNFHLJOG, 0, length);
				BIEBJGHFDJP.text = EOFLEJBNNNO;
				BIEBJGHFDJP.caretPosition = CIOHFJPEOBD;
				BIEBJGHFDJP.selectionAnchorPosition = JCIBNFHLJOG;
				BIEBJGHFDJP.selectionFocusPosition = CIOHFJPEOBD;
				BIEBJGHFDJP.ForceLabelUpdate();
				VietnameseIMEHotfixManager.DGDDJGGCIBF("[IME] Commit [" + EOFLEJBNNNO + "]");
			}
		}
	}

	private void OnDisable()
	{
		if (manager != null)
		{
			manager.BPLNKOPIPML(this);
		}
	}

	public UGUIVietnameseInputBridge()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OnDeselect(BaseEventData IKDKPBFGCLO)
	{
		if (manager != null)
		{
			manager.BPLNKOPIPML(this);
		}
	}

	public void PALNCDFIDBH()
	{
		if (AFFJPPPMDLD)
		{
			LLMJEHNCBIA = true;
			EOFLEJBNNNO = BIEBJGHFDJP.text ?? string.Empty;
			JCIBNFHLJOG = Mathf.Clamp(BIEBJGHFDJP.selectionAnchorPosition, 0, EOFLEJBNNNO.Length);
			CIOHFJPEOBD = Mathf.Clamp(BIEBJGHFDJP.selectionFocusPosition, 0, EOFLEJBNNNO.Length);
			if (JCIBNFHLJOG != CIOHFJPEOBD)
			{
				VietnameseIMEHotfixManager.DGDDJGGCIBF("[IME] Snap len=" + EOFLEJBNNNO.Length + " anchor=" + JCIBNFHLJOG + " focus=" + CIOHFJPEOBD + " comp=" + Input.compositionString.Length + " text=[" + EOFLEJBNNNO + "]");
			}
		}
	}
}
