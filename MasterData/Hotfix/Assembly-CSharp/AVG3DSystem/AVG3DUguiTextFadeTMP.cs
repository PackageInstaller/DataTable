using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace AVG3DSystem;

[RequireComponent(typeof(TMP_Text))]
public class AVG3DUguiTextFadeTMP : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MCBDHHOADGP
	{
		public Action onOutputEnd;

		internal void HHCIMELIHCE(JGDCDGIONKE t)
		{
			onOutputEnd?.Invoke();
		}

		public MCBDHHOADGP()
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
	}

	[CompilerGenerated]
	private sealed class JDPGKMLDCHC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DUguiTextFadeTMP _003C_003E4__this;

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
				/*Error near IL_0002: Unknown opcode: 0xBE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBE*/;
			}
		}

		[DebuggerHidden]
		public JDPGKMLDCHC(int _003C_003E1__state)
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
			AVG3DUguiTextFadeTMP aVG3DUguiTextFadeTMP = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				aVG3DUguiTextFadeTMP.BFNMHCFDELN = JGDCDGIONKE.Outputting;
				aVG3DUguiTextFadeTMP.EJLIJMILALO.maxVisibleCharacters = (skipFirstCharacter ? 1 : 0);
				aVG3DUguiTextFadeTMP.EJLIJMILALO.ForceMeshUpdate();
				_003Ctimer_003E5__2 = 0f;
				_003Cinterval_003E5__3 = 1f / aVG3DUguiTextFadeTMP.DMCJEMINDPK;
				_003CtextInfo_003E5__4 = aVG3DUguiTextFadeTMP.EJLIJMILALO.textInfo;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (aVG3DUguiTextFadeTMP.EJLIJMILALO.maxVisibleCharacters < _003CtextInfo_003E5__4.characterCount)
			{
				_003Ctimer_003E5__2 += Time.deltaTime;
				if (_003Ctimer_003E5__2 >= _003Cinterval_003E5__3)
				{
					_003Ctimer_003E5__2 = 0f;
					aVG3DUguiTextFadeTMP.EJLIJMILALO.maxVisibleCharacters++;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			aVG3DUguiTextFadeTMP.BFNMHCFDELN = JGDCDGIONKE.Completed;
			aVG3DUguiTextFadeTMP.BNHOAMDLDNH(IFEEJOGFCDI: false);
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
	private sealed class KHAKPDNFHPM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DUguiTextFadeTMP _003C_003E4__this;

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
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public KHAKPDNFHPM(int _003C_003E1__state)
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
			AVG3DUguiTextFadeTMP aVG3DUguiTextFadeTMP = _003C_003E4__this;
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
				aVG3DUguiTextFadeTMP.EJLIJMILALO.maxVisibleCharacters = textInfo.characterCount;
				aVG3DUguiTextFadeTMP.EJLIJMILALO.ForceMeshUpdate();
				if (aVG3DUguiTextFadeTMP.scrollRect != null && aVG3DUguiTextFadeTMP.scrollRect.viewport != null)
				{
					aVG3DUguiTextFadeTMP.targetLine = (int)(aVG3DUguiTextFadeTMP.scrollRect.viewport.rect.height / aVG3DUguiTextFadeTMP.content.rect.height * (float)textInfo.lineCount);
				}
				if (aVG3DUguiTextFadeTMP.scrollRect != null)
				{
					aVG3DUguiTextFadeTMP.scrollRect.normalizedPosition = new Vector2(0f, 1f);
					aVG3DUguiTextFadeTMP.scrollRect.enabled = textInfo.lineCount > aVG3DUguiTextFadeTMP.targetLine;
				}
				if (aVG3DUguiTextFadeTMP.canvasGroup != null)
				{
					aVG3DUguiTextFadeTMP.canvasGroup.blocksRaycasts = aVG3DUguiTextFadeTMP.scrollRect != null && textInfo.lineCount > aVG3DUguiTextFadeTMP.targetLine;
				}
				if (textInfo.characterCount == 0)
				{
					aVG3DUguiTextFadeTMP.BFNMHCFDELN = JGDCDGIONKE.Completed;
					aVG3DUguiTextFadeTMP.BNHOAMDLDNH(IFEEJOGFCDI: false);
					return false;
				}
				_003CallTime_003E5__2 = 0f;
				_003Cinterval_003E5__3 = 1f / aVG3DUguiTextFadeTMP.DMCJEMINDPK;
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
			if (aVG3DUguiTextFadeTMP.BFNMHCFDELN == JGDCDGIONKE.Outputting)
			{
				if (aVG3DUguiTextFadeTMP.FANBMNGPLKC)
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
					if (aVG3DUguiTextFadeTMP.scrollRect != null && _003ClastLineNum_003E5__5 != tMP_CharacterInfo.lineNumber && tMP_CharacterInfo.lineNumber > aVG3DUguiTextFadeTMP.targetLine && b > 0)
					{
						_003CendPosition_003E5__6 = aVG3DUguiTextFadeTMP.content.anchoredPosition;
						aVG3DUguiTextFadeTMP.KBMIOPOODDH = _003CendPosition_003E5__6;
						float y = aVG3DUguiTextFadeTMP.content.sizeDelta.y;
						_003CendPosition_003E5__6.y = Mathf.Clamp(y - aVG3DUguiTextFadeTMP.EJLIJMILALO.preferredHeight / (float)textInfo.lineCount * (float)(textInfo.lineCount - tMP_CharacterInfo.lineNumber - 1), 0f, y) + aVG3DUguiTextFadeTMP.MDGHKJOABHF.y;
						_003CstartTime_003E5__7 = Time.time;
						_003CstartLerp_003E5__8 = true;
						UnityEngine.Debug.Log($"endPosition:{_003CendPosition_003E5__6}");
						if (aVG3DUguiTextFadeTMP.scrollRect != null)
						{
							aVG3DUguiTextFadeTMP.scrollRect.EnableDrag = false;
							aVG3DUguiTextFadeTMP.scrollRect.StopMovement();
						}
						_003ClastLineNum_003E5__5 = tMP_CharacterInfo.lineNumber;
					}
					if (_003CstartLerp_003E5__8)
					{
						float num2 = Time.time - _003CstartTime_003E5__7;
						aVG3DUguiTextFadeTMP.content.anchoredPosition = Vector3.Lerp(aVG3DUguiTextFadeTMP.KBMIOPOODDH, _003CendPosition_003E5__6, num2 / aVG3DUguiTextFadeTMP.nextLineTime);
						if (num2 > aVG3DUguiTextFadeTMP.nextLineTime)
						{
							_003CstartLerp_003E5__8 = false;
							aVG3DUguiTextFadeTMP.scrollRect.EnableDrag = true;
						}
					}
					flag &= b == byte.MaxValue;
					aVG3DUguiTextFadeTMP.HHNBGJJKIPE(textInfo, i, b);
					if (i == _003CheadCharacterIndex_003E5__4 && b == byte.MaxValue)
					{
						_003CheadCharacterIndex_003E5__4++;
					}
					else if (b == 0)
					{
						break;
					}
				}
				aVG3DUguiTextFadeTMP.EJLIJMILALO.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
				if (flag)
				{
					aVG3DUguiTextFadeTMP.BFNMHCFDELN = JGDCDGIONKE.Completed;
					aVG3DUguiTextFadeTMP.BNHOAMDLDNH(IFEEJOGFCDI: false);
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
	private JGDCDGIONKE FFOFOBKPMKD__BackingField;

	[Tooltip("字符输出速度（字数/秒）。")]
	[SerializeField]
	[Range(1f, 255f)]
	private float _outputSpeed = 10f;

	private float GBPKDLLPMBI;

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

	private Action<JGDCDGIONKE> NBAIJJEKFEF;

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

	public float DMCJEMINDPK
	{
		get
		{
			if (GBPKDLLPMBI == 0f)
			{
				return _outputSpeed;
			}
			return GBPKDLLPMBI;
		}
		set
		{
			_outputSpeed = value;
			HBBBCLOIDPP();
		}
	}

	public JGDCDGIONKE BFNMHCFDELN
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

	public float OMPKOFAEFDO
	{
		get
		{
			return GBPKDLLPMBI;
		}
		set
		{
			GBPKDLLPMBI = 1f / value;
		}
	}

	public TMP_Text EJLIJMILALO
	{
		get
		{
			if (EEMJBEDPPFE == null)
			{
				EEMJBEDPPFE = GetComponent<TextMeshProUGUI>();
				EEMJBEDPPFE.OnPreRenderText += JLILHIDKGMD;
			}
			return EEMJBEDPPFE;
		}
	}

	private void BNHOAMDLDNH(bool IFEEJOGFCDI)
	{
		if (DFMKEOPDJFB != null)
		{
			StopCoroutine(DFMKEOPDJFB);
			DFMKEOPDJFB = null;
		}
		if (IFEEJOGFCDI)
		{
			TMP_TextInfo textInfo = EJLIJMILALO.textInfo;
			for (int i = 0; i < textInfo.characterCount; i++)
			{
				HHNBGJJKIPE(textInfo, i, byte.MaxValue);
			}
			EJLIJMILALO.maxVisibleCharacters = textInfo.characterCount;
			EJLIJMILALO.ForceMeshUpdate();
		}
		if (scrollRect != null)
		{
			scrollRect.EnableDrag = true;
		}
		if (NBAIJJEKFEF != null)
		{
			Action<JGDCDGIONKE> nBAIJJEKFEF = NBAIJJEKFEF;
			NBAIJJEKFEF = null;
			nBAIJJEKFEF(BFNMHCFDELN);
		}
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

	[IteratorStateMachine(typeof(JDPGKMLDCHC))]
	private IEnumerator HCPEDEGOBDD(bool IMDEAPPDEBF = true)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JDPGKMLDCHC(0)
		{
			_003C_003E4__this = this,
			skipFirstCharacter = IMDEAPPDEBF
		};
	}

	private void JLILHIDKGMD(TMP_TextInfo KDACCEAFDON)
	{
		if (BFNMHCFDELN == JGDCDGIONKE.Outputting)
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

	private void OnDestroy()
	{
		EJLIJMILALO.OnPreRenderText -= JLILHIDKGMD;
	}

	[GFFHCFGPBIM]
	public void GOPNKEHHEGD(string EFAOABPGIJN, Action LJBOJECHLMC = null)
	{
		MCBDHHOADGP mCBDHHOADGP = new MCBDHHOADGP();
		mCBDHHOADGP.onOutputEnd = LJBOJECHLMC;
		Action<JGDCDGIONKE> lJBOJECHLMC = (JGDCDGIONKE t) =>
		{
			mCBDHHOADGP.onOutputEnd?.Invoke();
		};
		ACFNDJNNABB(EFAOABPGIJN, lJBOJECHLMC);
	}

	private void Awake()
	{
	}

	private void OnValidate()
	{
		if (BFNMHCFDELN == JGDCDGIONKE.Outputting)
		{
			ACFNDJNNABB(EJLIJMILALO.text);
		}
	}

	public void HBBBCLOIDPP()
	{
		if (BFNMHCFDELN == JGDCDGIONKE.Outputting)
		{
			BFNMHCFDELN = JGDCDGIONKE.Completed;
			if (DFMKEOPDJFB != null)
			{
				StopCoroutine(DFMKEOPDJFB);
				DFMKEOPDJFB = null;
			}
			BNHOAMDLDNH(IFEEJOGFCDI: true);
		}
	}

	private void OnDisable()
	{
		if (BFNMHCFDELN == JGDCDGIONKE.Outputting)
		{
			BFNMHCFDELN = JGDCDGIONKE.Interrupted;
			if (DFMKEOPDJFB != null)
			{
				StopCoroutine(DFMKEOPDJFB);
				DFMKEOPDJFB = null;
			}
			BNHOAMDLDNH(IFEEJOGFCDI: true);
		}
	}

	[IteratorStateMachine(typeof(KHAKPDNFHPM))]
	private IEnumerator JEKKIPKPLEP(TMP_TextInfo KDACCEAFDON)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KHAKPDNFHPM(0)
		{
			_003C_003E4__this = this,
			textInfo = KDACCEAFDON
		};
	}

	public void ACFNDJNNABB(string EFAOABPGIJN, Action<JGDCDGIONKE> LJBOJECHLMC = null)
	{
		if (BFNMHCFDELN == JGDCDGIONKE.Outputting)
		{
			if (DFMKEOPDJFB != null)
			{
				StopCoroutine(DFMKEOPDJFB);
				DFMKEOPDJFB = null;
			}
			BFNMHCFDELN = JGDCDGIONKE.Interrupted;
			BNHOAMDLDNH(IFEEJOGFCDI: false);
		}
		BFNMHCFDELN = JGDCDGIONKE.Outputting;
		TMP_TextInfo textInfo = EJLIJMILALO.GetTextInfo(EFAOABPGIJN);
		NBAIJJEKFEF = LJBOJECHLMC;
		if (!isActiveAndEnabled)
		{
			BFNMHCFDELN = JGDCDGIONKE.Completed;
			BNHOAMDLDNH(IFEEJOGFCDI: true);
		}
		else
		{
			DFMKEOPDJFB = StartCoroutine(JEKKIPKPLEP(textInfo));
		}
	}
}
