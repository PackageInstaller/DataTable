using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UIFadeOutHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LCJECKBGKCI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float dt;

		public Action onFinished;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF9*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF9*/;
			}
		}

		[DebuggerHidden]
		public LCJECKBGKCI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(dt);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				onFinished?.Invoke();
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

	public static readonly int FadeOut = Animator.StringToHash("FadeOut");

	private const string CLDOFOIGOBJ = "FadeOut";

	public static readonly int FadeIn = Animator.StringToHash("FadeIn");

	private const string OBJJDJNGMNF = "FadeIn";

	public static readonly int ComDialogFadeOut = Animator.StringToHash("ComDialog_FadeOut");

	private const string LDEKHLGMIOP = "ComDialog_FadeOut";

	private Animator OKFLJFIDGIM;

	[SerializeField]
	private float m_FadeOutTime = 0.33f;

	[IteratorStateMachine(typeof(LCJECKBGKCI))]
	private IEnumerator FCJDEAAHIDN(float PBJNMIALFIJ, Action FDMJBOPBBKA)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LCJECKBGKCI(0)
		{
			dt = PBJNMIALFIJ,
			onFinished = FDMJBOPBBKA
		};
	}

	private void Awake()
	{
		OKFLJFIDGIM = GetComponent<Animator>();
	}

	public void NLDOADIGHNG(Action FDMJBOPBBKA)
	{
		OKFLJFIDGIM?.SetTrigger(ComDialogFadeOut);
		StartCoroutine(FCJDEAAHIDN(m_FadeOutTime, FDMJBOPBBKA));
	}

	public void NLDOADIGHNG(int BPOPHCGMIPA, Action FDMJBOPBBKA)
	{
		OKFLJFIDGIM?.SetTrigger(BPOPHCGMIPA);
		StartCoroutine(FCJDEAAHIDN(m_FadeOutTime, FDMJBOPBBKA));
	}
}
