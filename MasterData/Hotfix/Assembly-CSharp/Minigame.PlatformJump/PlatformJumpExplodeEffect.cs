using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Minigame.PlatformJump;

public class PlatformJumpExplodeEffect : MonoBehaviour
{
	public enum KJNCCLGLEKA
	{
		crush = 2,
		explode = 4,
		stretch = 5,
		thorn = 6,
		enemyAttack = 7
	}

	[CompilerGenerated]
	private sealed class CMEDAFDBLPM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformJumpExplodeEffect _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0004: Stack underflow*/ != checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0004: Stack underflow*/ != checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CMEDAFDBLPM(int _003C_003E1__state)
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
			PlatformJumpExplodeEffect platformJumpExplodeEffect = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(1.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				platformJumpExplodeEffect.JEDOMPMNKKH();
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

	private const float ACFGDDDIENK = 1.5f;

	public GameObject explodeEffect;

	public GameObject crushEffect;

	public GameObject enemyAttackedEffect;

	private void JEDOMPMNKKH()
	{
		StopAllCoroutines();
		gameObject.transform.parent = MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.transform;
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.SetActive(value: false);
		MonoSingleton<PlatformJumpGenerator>.IMEHFOJFKKB.BCBFIPBDBGO("explode", gameObject);
	}

	public PlatformJumpExplodeEffect()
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

	[IteratorStateMachine(typeof(CMEDAFDBLPM))]
	private IEnumerator CMCKGPGLDCG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CMEDAFDBLPM(0)
		{
			_003C_003E4__this = this
		};
	}

	public void LPGHBBNLIFA(int PAPJDGEPNMB)
	{
		gameObject.SetActive(value: true);
		explodeEffect.SetActive(value: false);
		crushEffect.SetActive(value: false);
		enemyAttackedEffect.SetActive(value: false);
		switch (PAPJDGEPNMB)
		{
		case 4:
			explodeEffect.SetActive(PAPJDGEPNMB == 4);
			StartCoroutine(CMCKGPGLDCG());
			break;
		case 2:
			crushEffect.SetActive(PAPJDGEPNMB == 2);
			StartCoroutine(CMCKGPGLDCG());
			break;
		case 7:
			enemyAttackedEffect.SetActive(value: true);
			StartCoroutine(CMCKGPGLDCG());
			break;
		}
	}
}
