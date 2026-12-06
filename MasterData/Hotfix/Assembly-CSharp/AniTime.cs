using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AniTime : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CFLPDCFHDCP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float dt;

		public AniTime _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			}
		}

		[DebuggerHidden]
		public CFLPDCFHDCP(int _003C_003E1__state)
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
			AniTime aniTime = _003C_003E4__this;
			switch (num)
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
				if (aniTime.NCBMFHNDPMM != null)
				{
					aniTime.NCBMFHNDPMM();
				}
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

	[CompilerGenerated]
	private float JNLAPJMLAIG__BackingField;

	public float m_FadeOutTime = 0.33f;

	private Animator OKFLJFIDGIM;

	private Action NCBMFHNDPMM;

	public float BOCJELACBBO
	{
		[CompilerGenerated]
		get
		{
			return JNLAPJMLAIG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JNLAPJMLAIG__BackingField = value;
		}
	}

	public Animator HOBEMOAPPDO
	{
		get
		{
			if (null == OKFLJFIDGIM)
			{
				OKFLJFIDGIM = GetComponent<Animator>();
			}
			return OKFLJFIDGIM;
		}
	}

	private float KPJLCNCOBCO()
	{
		if (OKFLJFIDGIM == null)
		{
			return 0f;
		}
		RuntimeAnimatorController runtimeAnimatorController = OKFLJFIDGIM.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			return 0f;
		}
		AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
		if (animationClips == null)
		{
			return 0f;
		}
		float num = 0f;
		AnimationClip[] array = animationClips;
		foreach (AnimationClip animationClip in array)
		{
			if (animationClip.name.EndsWith("FadeIn") && animationClip.length > num)
			{
				num = animationClip.length;
			}
		}
		return num;
	}

	public void DCOBOHPHFFB(string ADFAFGDMBLM, ref float GCEFHJOMBFC)
	{
		OKFLJFIDGIM.SetTrigger(ADFAFGDMBLM);
		NCBMFHNDPMM = null;
		GCEFHJOMBFC = m_FadeOutTime;
		StartCoroutine(FCJDEAAHIDN(m_FadeOutTime));
	}

	public void NLDOADIGHNG(string ADFAFGDMBLM, Action FDMJBOPBBKA)
	{
		OKFLJFIDGIM.SetTrigger(ADFAFGDMBLM);
		NCBMFHNDPMM = FDMJBOPBBKA;
		StartCoroutine(FCJDEAAHIDN(m_FadeOutTime));
	}

	[IteratorStateMachine(typeof(CFLPDCFHDCP))]
	private IEnumerator FCJDEAAHIDN(float PBJNMIALFIJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CFLPDCFHDCP(0)
		{
			_003C_003E4__this = this,
			dt = PBJNMIALFIJ
		};
	}

	private void Awake()
	{
		OKFLJFIDGIM = GetComponent<Animator>();
		BOCJELACBBO = KPJLCNCOBCO();
	}
}
