using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public static class TimeUtil
{
	[CompilerGenerated]
	private sealed class _003CWaitForSeconds_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool unscaled;

		public float time;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBF*/;
			}
		}

		[DebuggerHidden]
		public _003CWaitForSeconds_003Ed__2(int _003C_003E1__state)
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
				if (unscaled)
				{
					_003C_003E2__current = new WaitForSecondsRealtime(time);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = new WaitForSeconds(time);
				_003C_003E1__state = 2;
				return true;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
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

	public static float GetTime(bool unscaled)
	{
		if (!unscaled)
		{
			return Time.time;
		}
		return Time.unscaledTime;
	}

	public static float GetDeltaTime(bool unscaled)
	{
		if (!unscaled)
		{
			return Time.deltaTime;
		}
		return Time.unscaledDeltaTime;
	}

	[IteratorStateMachine(typeof(_003CWaitForSeconds_003Ed__2))]
	public static IEnumerator WaitForSeconds(bool unscaled, float time)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CWaitForSeconds_003Ed__2(0)
		{
			unscaled = unscaled,
			time = time
		};
	}
}
