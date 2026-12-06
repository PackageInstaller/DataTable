using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class UguiTextFadeTMP : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CGHHIHKGMEL
	{
		public Action onOutputEnd;

		public CGHHIHKGMEL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void HHCIMELIHCE(BOBGKELDCPO t)
		{
			onOutputEnd?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class JCKBNAJDFFE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiTextFadeTMP _003C_003E4__this;

		public bool skipFirstCharacter;

		private float _003Ctimer_003E5__2;

		private float _003Cinterval_003E5__3;

		private TMP_TextInfo _003CtextInfo_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
		}

		[DebuggerHidden]
		public JCKBNAJDFFE(int _003C_003E1__state)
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
			UguiTextFadeTMP uguiTextFadeTMP = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				uguiTextFadeTMP.BFNMHCFDELN = BOBGKELDCPO.Outputting;
				uguiTextFadeTMP.EEMJBEDPPFE.maxVisibleCharacters = (skipFirstCharacter ? 1 : 0);
				uguiTextFadeTMP.EEMJBEDPPFE.ForceMeshUpdate();
				_003Ctimer_003E5__2 = 0f;
				_003Cinterval_003E5__3 = 1f / (float)(int)uguiTextFadeTMP.DMCJEMINDPK;
				_003CtextInfo_003E5__4 = uguiTextFadeTMP.EEMJBEDPPFE.textInfo;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (uguiTextFadeTMP.EEMJBEDPPFE.maxVisibleCharacters < _003CtextInfo_003E5__4.characterCount)
			{
				_003Ctimer_003E5__2 += Time.deltaTime;
				if (_003Ctimer_003E5__2 >= _003Cinterval_003E5__3)
				{
					_003Ctimer_003E5__2 = 0f;
					uguiTextFadeTMP.EEMJBEDPPFE.maxVisibleCharacters++;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			uguiTextFadeTMP.BFNMHCFDELN = BOBGKELDCPO.Completed;
			uguiTextFadeTMP.BNHOAMDLDNH(IFEEJOGFCDI: false);
			return false;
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

	[CompilerGenerated]
	private sealed class CKBGBJIHHPE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiTextFadeTMP _003C_003E4__this;

		public TMP_TextInfo textInfo;

		private float _003CallTime_003E5__2;

		private float _003Cinterval_003E5__3;

		private int _003CheadCharacterIndex_003E5__4;

		private int _003ClastLineNum_003E5__5;

		private Vector3 _003CendPosition_003E5__6;

		private float _003CstartTime_003E5__7;

		private bool _003CstartLerp_003E5__8;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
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
				throw /*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public CKBGBJIHHPE(int _003C_003E1__state)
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
			UguiTextFadeTMP uguiTextFadeTMP = _003C_003E4__this;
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
				uguiTextFadeTMP.EEMJBEDPPFE.maxVisibleCharacters = textInfo.characterCount;
				uguiTextFadeTMP.EEMJBEDPPFE.ForceMeshUpdate();
				if (uguiTextFadeTMP.scrollRect != null && uguiTextFadeTMP.scrollRect.viewport != null)
				{
					uguiTextFadeTMP.targetLine = (int)(uguiTextFadeTMP.scrollRect.viewport.rect.height / uguiTextFadeTMP.content.rect.height * (float)textInfo.lineCount);
				}
				if (uguiTextFadeTMP.scrollRect != null)
				{
					uguiTextFadeTMP.scrollRect.normalizedPosition = new Vector2(0f, 1f);
					uguiTextFadeTMP.scrollRect.enabled = textInfo.lineCount > uguiTextFadeTMP.targetLine + 1;
				}
				if (uguiTextFadeTMP.canvasGroup != null)
				{
					uguiTextFadeTMP.canvasGroup.blocksRaycasts = uguiTextFadeTMP.scrollRect != null && textInfo.lineCount > uguiTextFadeTMP.targetLine + 1;
				}
				if (textInfo.characterCount == 0)
				{
					uguiTextFadeTMP.BFNMHCFDELN = BOBGKELDCPO.Completed;
					uguiTextFadeTMP.BNHOAMDLDNH(IFEEJOGFCDI: false);
					return false;
				}
				_003CallTime_003E5__2 = 0f;
				_003Cinterval_003E5__3 = 1f / (float)(int)uguiTextFadeTMP.DMCJEMINDPK;
				_003CheadCharacterIndex_003E5__4 = 0;
				_003ClastLineNum_003E5__5 = 0;
				_003CendPosition_003E5__6 = Vector3.zero;
				_003CstartTime_003E5__7 = 0f;
				_003CstartLerp_003E5__8 = false;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
			}
			if (uguiTextFadeTMP.BFNMHCFDELN == BOBGKELDCPO.Outputting)
			{
				if (uguiTextFadeTMP.FANBMNGPLKC)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003CallTime_003E5__2 += Time.deltaTime;
				bool flag = true;
				for (int i = _003CheadCharacterIndex_003E5__4; i < textInfo.characterCount; i++)
				{
					TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
					if (!tMP_CharacterInfo.isVisible)
					{
						continue;
					}
					byte b = (byte)Mathf.Clamp((_003CallTime_003E5__2 - _003Cinterval_003E5__3 * (float)i - 0.1f) / 0.2f * 255f, 0f, 255f);
					if (uguiTextFadeTMP.scrollRect != null && _003ClastLineNum_003E5__5 != tMP_CharacterInfo.lineNumber && tMP_CharacterInfo.lineNumber > uguiTextFadeTMP.targetLine && b > 0)
					{
						_003CendPosition_003E5__6 = uguiTextFadeTMP.content.anchoredPosition;
						uguiTextFadeTMP.KBMIOPOODDH = _003CendPosition_003E5__6;
						float y = uguiTextFadeTMP.content.sizeDelta.y;
						_003CendPosition_003E5__6.y = Mathf.Clamp(y - uguiTextFadeTMP.EEMJBEDPPFE.preferredHeight / (float)textInfo.lineCount * (float)(textInfo.lineCount - tMP_CharacterInfo.lineNumber - 1), 0f, y) + uguiTextFadeTMP.MDGHKJOABHF.y;
						_003CstartTime_003E5__7 = Time.time;
						_003CstartLerp_003E5__8 = true;
						UnityEngine.Debug.Log($"endPosition:{_003CendPosition_003E5__6}");
						if (uguiTextFadeTMP.scrollRect != null)
						{
							uguiTextFadeTMP.scrollRect.EnableDrag = false;
							uguiTextFadeTMP.scrollRect.StopMovement();
						}
						_003ClastLineNum_003E5__5 = tMP_CharacterInfo.lineNumber;
					}
					if (_003CstartLerp_003E5__8)
					{
						float num2 = Time.time - _003CstartTime_003E5__7;
						uguiTextFadeTMP.content.anchoredPosition = Vector3.Lerp(uguiTextFadeTMP.KBMIOPOODDH, _003CendPosition_003E5__6, num2 / uguiTextFadeTMP.nextLineTime);
						if (num2 > uguiTextFadeTMP.nextLineTime)
						{
							_003CstartLerp_003E5__8 = false;
							uguiTextFadeTMP.scrollRect.EnableDrag = true;
						}
					}
					flag &= b == byte.MaxValue;
					uguiTextFadeTMP.HHNBGJJKIPE(textInfo, i, b);
					if (i == _003CheadCharacterIndex_003E5__4 && b == byte.MaxValue)
					{
						_003CheadCharacterIndex_003E5__4++;
					}
					else if (b == 0)
					{
						break;
					}
				}
				uguiTextFadeTMP.EEMJBEDPPFE.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
				if (flag)
				{
					uguiTextFadeTMP.BFNMHCFDELN = BOBGKELDCPO.Completed;
					uguiTextFadeTMP.BNHOAMDLDNH(IFEEJOGFCDI: false);
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
			return false;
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

	[CompilerGenerated]
	private bool CHKCEADKNMM__BackingField;

	[CompilerGenerated]
	private BOBGKELDCPO FFOFOBKPMKD__BackingField;

	[Tooltip("字符输出速度（字数/秒）。")]
	[Range(1f, 255f)]
	[SerializeField]
	private byte _outputSpeed = 10;

	[SerializeField]
	private float nextLineTime = 0.1f;

	[Range(0f, 999f)]
	[SerializeField]
	private int targetLine = 3;

	private Vector3 KBMIOPOODDH;

	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private ScrollRectWithDragFlag scrollRect;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private TMP_Text EEMJBEDPPFE;

	private Coroutine DFMKEOPDJFB;

	private Action<BOBGKELDCPO> NBAIJJEKFEF;

	private Vector3 MDGHKJOABHF;

	public bool FANBMNGPLKC
	{
		[CompilerGenerated]
		get
		{
			return CHKCEADKNMM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CHKCEADKNMM__BackingField = value;
		}
	}

	public byte DMCJEMINDPK
	{
		get
		{
			return _outputSpeed;
		}
		set
		{
			_outputSpeed = value;
			HBBBCLOIDPP();
		}
	}

	public BOBGKELDCPO BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	private void BNHOAMDLDNH(bool IFEEJOGFCDI)
	{
		DFMKEOPDJFB = null;
		if (IFEEJOGFCDI)
		{
			TMP_TextInfo textInfo = EEMJBEDPPFE.textInfo;
			for (int i = 0; i < textInfo.characterCount; i++)
			{
				HHNBGJJKIPE(textInfo, i, byte.MaxValue);
			}
			EEMJBEDPPFE.maxVisibleCharacters = textInfo.characterCount;
			EEMJBEDPPFE.ForceMeshUpdate();
		}
		if (scrollRect != null)
		{
			scrollRect.EnableDrag = true;
		}
		if (NBAIJJEKFEF != null)
		{
			Action<BOBGKELDCPO> nBAIJJEKFEF = NBAIJJEKFEF;
			NBAIJJEKFEF = null;
			nBAIJJEKFEF(BFNMHCFDELN);
		}
	}

	public void HBBBCLOIDPP()
	{
		if (BFNMHCFDELN == BOBGKELDCPO.Outputting)
		{
			BFNMHCFDELN = BOBGKELDCPO.Completed;
			StopCoroutine(DFMKEOPDJFB);
			BNHOAMDLDNH(IFEEJOGFCDI: true);
		}
	}

	private void Awake()
	{
		EEMJBEDPPFE = GetComponent<TextMeshProUGUI>();
		EEMJBEDPPFE.OnPreRenderText += JLILHIDKGMD;
		if (GameRoot.Instance == null)
		{
			_outputSpeed = 30;
			return;
		}
		try
		{
			_outputSpeed = (byte)Mathf.Clamp(NEHJGGJBEDO.OBMOBGIMDIG(), 1, 255);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning("字幕速度读取失败，使用默认值 30: " + ex.Message);
			_outputSpeed = 30;
		}
	}

	private void OnDisable()
	{
		if (BFNMHCFDELN == BOBGKELDCPO.Outputting)
		{
			BFNMHCFDELN = BOBGKELDCPO.Interrupted;
			StopCoroutine(DFMKEOPDJFB);
			BNHOAMDLDNH(IFEEJOGFCDI: true);
		}
	}

	[IteratorStateMachine(typeof(CKBGBJIHHPE))]
	private IEnumerator JEKKIPKPLEP(TMP_TextInfo KDACCEAFDON)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CKBGBJIHHPE(0)
		{
			_003C_003E4__this = this,
			textInfo = KDACCEAFDON
		};
	}

	private void OnValidate()
	{
		if (BFNMHCFDELN == BOBGKELDCPO.Outputting)
		{
			ACFNDJNNABB(EEMJBEDPPFE.text);
		}
	}

	[IteratorStateMachine(typeof(JCKBNAJDFFE))]
	private IEnumerator HCPEDEGOBDD(bool IMDEAPPDEBF = true)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JCKBNAJDFFE(0)
		{
			_003C_003E4__this = this,
			skipFirstCharacter = IMDEAPPDEBF
		};
	}

	public void JOEICHINGLP(ScrollRectWithDragFlag FAMMJKHFNME, CanvasGroup KLNKAGAFLPA)
	{
		scrollRect = FAMMJKHFNME;
		content = ((FAMMJKHFNME != null) ? FAMMJKHFNME.content : null);
		canvasGroup = KLNKAGAFLPA;
		MDGHKJOABHF = ((content != null) ? content.anchoredPosition3D : Vector3.zero);
	}

	private unsafe void HHNBGJJKIPE(TMP_TextInfo KDACCEAFDON, int JFDBEBMJNEE, byte NCAKKBGLALN)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xBD*/;
		}
		if ((nint)/*Error near IL_0056: Stack underflow*/ <= (nint)(*(IntPtr*)(int)checked((ushort)(/*Error near IL_0052: Stack underflow*/ | /*Error near IL_0052: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0058: Stack underflow*/ > /*Error near IL_0058: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0059: Stack underflow*/;
		/*Error near IL_0059: ldloc 3 (out-of-bounds)*/;
		/*Error near IL_005a: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void ACFNDJNNABB(string EFAOABPGIJN, Action<BOBGKELDCPO> LJBOJECHLMC = null)
	{
		if (BFNMHCFDELN == BOBGKELDCPO.Outputting)
		{
			StopCoroutine(DFMKEOPDJFB);
			BFNMHCFDELN = BOBGKELDCPO.Interrupted;
			BNHOAMDLDNH(IFEEJOGFCDI: false);
		}
		BFNMHCFDELN = BOBGKELDCPO.Outputting;
		TMP_TextInfo textInfo = EEMJBEDPPFE.GetTextInfo(EFAOABPGIJN);
		NBAIJJEKFEF = LJBOJECHLMC;
		if (!isActiveAndEnabled)
		{
			BFNMHCFDELN = BOBGKELDCPO.Completed;
			BNHOAMDLDNH(IFEEJOGFCDI: true);
		}
		else
		{
			DFMKEOPDJFB = StartCoroutine(JEKKIPKPLEP(textInfo));
		}
	}

	private void OnDestroy()
	{
		EEMJBEDPPFE.OnPreRenderText -= JLILHIDKGMD;
	}

	private void JLILHIDKGMD(TMP_TextInfo KDACCEAFDON)
	{
		if (BFNMHCFDELN == BOBGKELDCPO.Outputting)
		{
			for (int i = 0; i < KDACCEAFDON.characterCount; i++)
			{
				HHNBGJJKIPE(KDACCEAFDON, i, 0);
			}
		}
		else
		{
			for (int j = 0; j < KDACCEAFDON.characterCount; j++)
			{
				HHNBGJJKIPE(KDACCEAFDON, j, byte.MaxValue);
			}
		}
	}

	[GFFHCFGPBIM]
	public void GOPNKEHHEGD(string EFAOABPGIJN, Action LJBOJECHLMC = null)
	{
		CGHHIHKGMEL cGHHIHKGMEL = new CGHHIHKGMEL();
		cGHHIHKGMEL.onOutputEnd = LJBOJECHLMC;
		Action<BOBGKELDCPO> lJBOJECHLMC = (BOBGKELDCPO t) =>
		{
			cGHHIHKGMEL.onOutputEnd?.Invoke();
		};
		ACFNDJNNABB(EFAOABPGIJN, lJBOJECHLMC);
	}
}
