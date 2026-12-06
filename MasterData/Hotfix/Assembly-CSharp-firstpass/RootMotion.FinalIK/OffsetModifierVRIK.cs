using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public abstract class OffsetModifierVRIK : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JMGHDLFAAHL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OffsetModifierVRIK _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}
		}

		[DebuggerHidden]
		public JMGHDLFAAHL(int _003C_003E1__state)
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
			OffsetModifierVRIK offsetModifierVRIK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (offsetModifierVRIK.ik == null)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			IKSolverVR solver = offsetModifierVRIK.ik.solver;
			solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(offsetModifierVRIK.COIGKNDCLCC));
			offsetModifierVRIK.BILAIJGNGMJ = Time.time;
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
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Tooltip("The master weight")]
	public float weight = 1f;

	[Tooltip("Reference to the VRIK component")]
	public VRIK ik;

	private float BILAIJGNGMJ;

	protected float PHLIBECGKMO => Time.time - BILAIJGNGMJ;

	[IteratorStateMachine(typeof(JMGHDLFAAHL))]
	private IEnumerator DIJEBFFMCGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JMGHDLFAAHL(0)
		{
			_003C_003E4__this = this
		};
	}

	protected abstract void KHGICOIJGPG();

	protected virtual void Start()
	{
		StartCoroutine(DIJEBFFMCGA());
	}

	protected virtual void OnDestroy()
	{
		if (ik != null)
		{
			IKSolverVR solver = ik.solver;
			solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(COIGKNDCLCC));
		}
	}

	private void COIGKNDCLCC()
	{
		if (enabled && !(weight <= 0f) && !(PHLIBECGKMO <= 0f) && !(ik == null))
		{
			weight = Mathf.Clamp(weight, 0f, 1f);
			KHGICOIJGPG();
			BILAIJGNGMJ = Time.time;
		}
	}
}
