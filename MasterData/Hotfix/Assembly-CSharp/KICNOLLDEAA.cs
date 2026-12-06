using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class KICNOLLDEAA
{
	[CompilerGenerated]
	private sealed class OLBOBBHFMPG : IEnumerator<object>, IEnumerator, IDisposable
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((sbyte)unchecked((nuint)(nint)/*Error near IL_0003: Stack underflow*/)))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((sbyte)unchecked((nuint)(nint)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OLBOBBHFMPG(int _003C_003E1__state)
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

	[IteratorStateMachine(typeof(OLBOBBHFMPG))]
	public static IEnumerator JDIJHMKFGJH(bool JEBDHBBOHPO, float LMPKNNDBFFF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OLBOBBHFMPG(0)
		{
			unscaled = JEBDHBBOHPO,
			time = LMPKNNDBFFF
		};
	}

	public static float IMMHABCMKEK(bool JEBDHBBOHPO)
	{
		if (!JEBDHBBOHPO)
		{
			return Time.deltaTime;
		}
		return Time.unscaledDeltaTime;
	}

	public static float LHBHOPPFPMG(bool JEBDHBBOHPO)
	{
		if (!JEBDHBBOHPO)
		{
			return Time.time;
		}
		return Time.unscaledTime;
	}
}
