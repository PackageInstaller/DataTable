using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public sealed class InputFieldCaretDebugger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CJFFPCEFGFL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int requestId;

		public InputFieldCaretDebugger _003C_003E4__this;

		public string reason;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public CJFFPCEFGFL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			InputFieldCaretDebugger inputFieldCaretDebugger = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				if (requestId != inputFieldCaretDebugger.PEFOPDHDLCJ)
				{
					return false;
				}
				inputFieldCaretDebugger.DBACIKCGNHB(reason + " / delayed");
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private InputField inputField;

	[SerializeField]
	[Header("Debug")]
	private KeyCode dumpKey = KeyCode.F8;

	[SerializeField]
	private bool logEveryTextChange;

	[SerializeField]
	private bool dumpUnicode;

	private int IHOPGBPKNFK;

	private int PEFOPDHDLCJ;

	private RectTransform JNCIGCIHKAP()
	{
		RectTransform[] componentsInChildren = inputField.GetComponentsInChildren<RectTransform>(includeInactive: true);
		foreach (RectTransform rectTransform in componentsInChildren)
		{
			if (!(rectTransform == null) && rectTransform.name.IndexOf("Input Caret", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return rectTransform;
			}
		}
		return null;
	}

	private void JMKFLBPPBNB(string IMBDBDFDNLH)
	{
		int num = IMBDBDFDNLH?.Length ?? 0;
		int num2 = Mathf.Abs(num - IHOPGBPKNFK);
		if (logEveryTextChange || num2 > 1)
		{
			JPHNIPAMAML("onValueChanged");
		}
		IHOPGBPKNFK = num;
	}

	private void DBACIKCGNHB(string MOCNOCHBIGD)
	{
		if (inputField == null)
		{
			UnityEngine.Debug.LogError("InputField is null.", this);
			return;
		}
		string text = inputField.text ?? string.Empty;
		Text textComponent = inputField.textComponent;
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.AppendLine("========== InputField Caret Debug ==========");
		stringBuilder.AppendLine("Reason: " + MOCNOCHBIGD);
		stringBuilder.AppendLine("Object: " + POHAJMEOFHL(transform));
		stringBuilder.AppendLine("Frame: " + Time.frameCount);
		stringBuilder.AppendLine("Focused=" + inputField.isFocused + ", Interactable=" + inputField.interactable + ", ReadOnly=" + inputField.readOnly);
		stringBuilder.AppendLine("TextLength=" + text.Length + ", Caret=" + inputField.caretPosition + ", Anchor=" + inputField.selectionAnchorPosition + ", Focus=" + inputField.selectionFocusPosition);
		bool flag = inputField.caretPosition == text.Length;
		bool flag2 = inputField.selectionAnchorPosition == text.Length && inputField.selectionFocusPosition == text.Length;
		stringBuilder.AppendLine("CaretAtEnd=" + flag + ", SelectionAtEnd=" + flag2);
		if (flag & flag2)
		{
			stringBuilder.AppendLine("判断：逻辑光标位于末尾。如果画面不是末尾，属于 Text/Caret 布局或字体渲染错位。");
		}
		else
		{
			stringBuilder.AppendLine("判断：逻辑光标不在末尾。可能有脚本、回调或 InputField 内部状态修改了位置。");
		}
		stringBuilder.AppendLine(string.Concat("ContentType=", inputField.contentType, ", LineType=", inputField.lineType, ", CharacterLimit=", inputField.characterLimit));
		GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
		stringBuilder.AppendLine("EventSystem selected=" + ((gameObject != null) ? gameObject.name : "<null>"));
		stringBuilder.AppendLine("Text tail: \"" + PBHDFEKOHJH(text, 50) + "\"");
		MPGNNNJMCHJ(stringBuilder, "InputField", inputField.transform);
		if (textComponent != null)
		{
			BPHBPJFHIGN(stringBuilder, textComponent);
			OKIMNLIDFMH(stringBuilder, textComponent);
		}
		else
		{
			stringBuilder.AppendLine("TextComponent=<null>");
		}
		RectTransform rectTransform = JNCIGCIHKAP();
		if (rectTransform != null)
		{
			ODPJPPKHEPD(stringBuilder, "Generated Caret", rectTransform);
			stringBuilder.AppendLine("Caret parent=" + POHAJMEOFHL(rectTransform.parent));
		}
		else
		{
			stringBuilder.AppendLine("Generated Caret not found. InputField 必须处于聚焦状态时才会创建 Caret。");
		}
		Canvas componentInParent = inputField.GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			stringBuilder.AppendLine(string.Concat("Canvas=", POHAJMEOFHL(componentInParent.transform), ", RenderMode=", componentInParent.renderMode, ", ScaleFactor=", componentInParent.scaleFactor, ", PixelPerfect=", componentInParent.pixelPerfect.ToString()));
			MPGNNNJMCHJ(stringBuilder, "Canvas", componentInParent.transform);
		}
		if (dumpUnicode)
		{
			KAJNMMILFFE(stringBuilder, text);
		}
		stringBuilder.AppendLine("============================================");
		string text2 = inputField.text ?? string.Empty;
		string text3 = ((inputField.textComponent != null) ? (inputField.textComponent.text ?? string.Empty) : string.Empty);
		string text4 = Input.compositionString ?? string.Empty;
		stringBuilder.AppendLine($"ModelLength={text2.Length}, " + $"DisplayLength={text3.Length}, " + $"CompositionLength={text4.Length}, " + $"ImeMode={Input.imeCompositionMode}");
		stringBuilder.AppendLine("Composition=[" + text4 + "]");
		stringBuilder.AppendLine("Display=[" + text3 + "]");
		UnityEngine.Debug.Log(stringBuilder.ToString(), inputField);
	}

	private static string PBHDFEKOHJH(string EFAOABPGIJN, int CCFNJIAIHMB)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return string.Empty;
		}
		int startIndex = Mathf.Max(0, EFAOABPGIJN.Length - CCFNJIAIHMB);
		return EFAOABPGIJN.Substring(startIndex);
	}

	private static string POHAJMEOFHL(Transform IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return "<null>";
		}
		string text = IEELGIJIDAL.name;
		Transform parent = IEELGIJIDAL.parent;
		while (parent != null)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		return text;
	}

	private static void BPHBPJFHIGN(StringBuilder PLDNADKNAIA, Text IJNCLFCLNCI)
	{
		PLDNADKNAIA.AppendLine("--- Text Component ---");
		PLDNADKNAIA.AppendLine("Path=" + POHAJMEOFHL(IJNCLFCLNCI.transform));
		PLDNADKNAIA.AppendLine("Font=" + ((IJNCLFCLNCI.font != null) ? IJNCLFCLNCI.font.name : "<null>") + ", Dynamic=" + (IJNCLFCLNCI.font != null && IJNCLFCLNCI.font.dynamic));
		PLDNADKNAIA.AppendLine(string.Concat("FontSize=", IJNCLFCLNCI.fontSize, ", FontStyle=", IJNCLFCLNCI.fontStyle, ", Alignment=", IJNCLFCLNCI.alignment));
		PLDNADKNAIA.AppendLine(string.Concat("BestFit=", IJNCLFCLNCI.resizeTextForBestFit.ToString(), ", RichText=", IJNCLFCLNCI.supportRichText.ToString(), ", HorizontalOverflow=", IJNCLFCLNCI.horizontalOverflow, ", VerticalOverflow=", IJNCLFCLNCI.verticalOverflow));
		ODPJPPKHEPD(PLDNADKNAIA, "Text RectTransform", IJNCLFCLNCI.rectTransform);
	}

	private void JPHNIPAMAML(string MOCNOCHBIGD)
	{
		StartCoroutine(LLIICEMBIIK(++PEFOPDHDLCJ, MOCNOCHBIGD));
	}

	[IteratorStateMachine(typeof(CJFFPCEFGFL))]
	private IEnumerator LLIICEMBIIK(int ICKCKMBDHJO, string MOCNOCHBIGD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CJFFPCEFGFL(0)
		{
			_003C_003E4__this = this,
			requestId = ICKCKMBDHJO,
			reason = MOCNOCHBIGD
		};
	}

	private static void OKIMNLIDFMH(StringBuilder PLDNADKNAIA, Text IJNCLFCLNCI)
	{
		TextGenerator cachedTextGenerator = IJNCLFCLNCI.cachedTextGenerator;
		if (cachedTextGenerator == null)
		{
			PLDNADKNAIA.AppendLine("TextGenerator=<null>");
			return;
		}
		PLDNADKNAIA.AppendLine("--- TextGenerator ---");
		PLDNADKNAIA.AppendLine("CharacterCount=" + cachedTextGenerator.characterCount + ", Visible=" + cachedTextGenerator.characterCountVisible + ", LineCount=" + cachedTextGenerator.lineCount + ", VertexCount=" + cachedTextGenerator.vertexCount);
		IList<UICharInfo> characters = cachedTextGenerator.characters;
		if (characters == null || characters.Count == 0)
		{
			PLDNADKNAIA.AppendLine("UICharInfo count=0");
			return;
		}
		PLDNADKNAIA.AppendLine("UICharInfo count=" + characters.Count);
		for (int i = Mathf.Max(0, characters.Count - 8); i < characters.Count; i++)
		{
			UICharInfo uICharInfo = characters.get_Item(i);
			PLDNADKNAIA.AppendLine(string.Concat("CharInfo[", i, "] cursorPos=", uICharInfo.cursorPos, ", charWidth=", uICharInfo.charWidth));
		}
	}

	private static void MPGNNNJMCHJ(StringBuilder PLDNADKNAIA, string NKBLLIDEIHL, Transform IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			PLDNADKNAIA.AppendLine(NKBLLIDEIHL + "=<null>");
			return;
		}
		PLDNADKNAIA.AppendLine("--- " + NKBLLIDEIHL + " Transform ---");
		PLDNADKNAIA.AppendLine("Path=" + POHAJMEOFHL(IEELGIJIDAL));
		PLDNADKNAIA.AppendLine(string.Concat("LocalPosition=", IEELGIJIDAL.localPosition, ", LocalScale=", IEELGIJIDAL.localScale, ", LossyScale=", IEELGIJIDAL.lossyScale, ", Rotation=", IEELGIJIDAL.localEulerAngles));
		RectTransform rectTransform = IEELGIJIDAL as RectTransform;
		if (rectTransform != null)
		{
			ODPJPPKHEPD(PLDNADKNAIA, NKBLLIDEIHL, rectTransform);
		}
	}

	private void OnEnable()
	{
		if (!(inputField == null))
		{
			IHOPGBPKNFK = (inputField.text ?? string.Empty).Length;
			inputField.onValueChanged.AddListener(JMKFLBPPBNB);
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(dumpKey))
		{
			JPHNIPAMAML("Manual " + dumpKey);
		}
	}

	private static void KAJNMMILFFE(StringBuilder PLDNADKNAIA, string EFAOABPGIJN)
	{
		PLDNADKNAIA.AppendLine("--- Unicode ---");
		for (int i = 0; i < EFAOABPGIJN.Length; i++)
		{
			char c = EFAOABPGIJN.get_Chars(i);
			string text = c switch
			{
				' ' => "<space>", 
				'\n' => "<LF>", 
				'\r' => "<CR>", 
				'\t' => "<TAB>", 
				_ => c.ToString(), 
			};
			object[] array = new object[6] { "[", i, "] ", text, " U+", null };
			int num = c;
			array[5] = num.ToString("X4");
			PLDNADKNAIA.AppendLine(string.Concat(array));
		}
	}

	private void OnDisable()
	{
		if (inputField != null)
		{
			inputField.onValueChanged.RemoveListener(JMKFLBPPBNB);
		}
	}

	private void Awake()
	{
		if (inputField == null)
		{
			inputField = GetComponent<InputField>();
		}
	}

	private static void ODPJPPKHEPD(StringBuilder PLDNADKNAIA, string NKBLLIDEIHL, RectTransform ODKMBEEDKME)
	{
		if (!(ODKMBEEDKME == null))
		{
			PLDNADKNAIA.AppendLine("--- " + NKBLLIDEIHL + " Rect ---");
			PLDNADKNAIA.AppendLine(string.Concat("Rect=", ODKMBEEDKME.rect, ", AnchoredPosition=", ODKMBEEDKME.anchoredPosition, ", SizeDelta=", ODKMBEEDKME.sizeDelta));
			PLDNADKNAIA.AppendLine(string.Concat("AnchorMin=", ODKMBEEDKME.anchorMin, ", AnchorMax=", ODKMBEEDKME.anchorMax, ", Pivot=", ODKMBEEDKME.pivot));
			PLDNADKNAIA.AppendLine(string.Concat("LocalScale=", ODKMBEEDKME.localScale, ", LossyScale=", ODKMBEEDKME.lossyScale, ", LocalRotation=", ODKMBEEDKME.localEulerAngles));
		}
	}

	public void GICGKBCDOIO()
	{
		DBACIKCGNHB("Immediate");
	}
}
