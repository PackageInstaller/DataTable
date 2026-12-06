using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OGCBAGJHLBD : NNADPDJJFJG
{
	[CompilerGenerated]
	private sealed class IJHLEGBDIGC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OGCBAGJHLBD _003C_003E4__this;

		public float time;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/<< (int)/*Error near IL_0002: ldarg 1 (out-of-bounds)*/)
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/<< (int)/*Error near IL_0002: ldarg 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public IJHLEGBDIGC(int _003C_003E1__state)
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
			OGCBAGJHLBD oGCBAGJHLBD = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = KICNOLLDEAA.JDIJHMKFGJH(oGCBAGJHLBD.JEBDHBBOHPO, time);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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

	private bool JEBDHBBOHPO;

	public bool DAGJLIDCJAE
	{
		get
		{
			return JEBDHBBOHPO;
		}
		set
		{
			JEBDHBBOHPO = value;
		}
	}

	public float FJGEBJEBPJG
	{
		get
		{
			if (!DAGJLIDCJAE)
			{
				return Time.time;
			}
			return Time.unscaledTime;
		}
	}

	public float NOINMHMPKMJ => KICNOLLDEAA.IMMHABCMKEK(JEBDHBBOHPO);

	public OGCBAGJHLBD()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (0 - /*Error near IL_0003: Stack underflow*/>= /*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[IteratorStateMachine(typeof(IJHLEGBDIGC))]
	public IEnumerator JDIJHMKFGJH(float LMPKNNDBFFF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IJHLEGBDIGC(0)
		{
			_003C_003E4__this = this,
			time = LMPKNNDBFFF
		};
	}
}
