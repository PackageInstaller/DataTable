using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HPACEHOOHCC : global::OPNHILNJIEI<KPJNGDFNOIF>
{
	[CompilerGenerated]
	private sealed class JGFJGIJHILJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HPACEHOOHCC _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xCD*/;
				}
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
				checked
				{
					_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xCD*/;
				}
			}
		}

		[DebuggerHidden]
		public JGFJGIJHILJ(int _003C_003E1__state)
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
			HPACEHOOHCC hPACEHOOHCC = _003C_003E4__this;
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
			if (hPACEHOOHCC.NGICJILIONC < hPACEHOOHCC.PDLPDDFLCII)
			{
				hPACEHOOHCC.NGICJILIONC += Time.deltaTime;
				float iMBDBDFDNLH = hPACEHOOHCC.NGICJILIONC / hPACEHOOHCC.PDLPDDFLCII;
				hPACEHOOHCC.JOPHHGNACBO.ACPDBHOHOEF?.FMIFFBLGHPL(iMBDBDFDNLH);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			hPACEHOOHCC.MHIOJJOMPLN();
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

	private float NGICJILIONC;

	private float PDLPDDFLCII;

	private float EEKENHMIMIO;

	protected override void HEDCNIKFCDC()
	{
		NGICJILIONC = 0f;
		EEKENHMIMIO = ((JOPHHGNACBO.ACPDBHOHOEF == null) ? 0f : JOPHHGNACBO.ACPDBHOHOEF.PKELDFLBJKL);
		PDLPDDFLCII = JOPHHGNACBO.KHEOJPKDDPJ.IKWeightTransitionDuration;
		if (EEKENHMIMIO >= 1f)
		{
			MHIOJJOMPLN();
		}
		else
		{
			IKHAPCFFJFC(BOHBHCCDGHF());
		}
	}

	protected override void CPBMNOHGBKN()
	{
	}

	[IteratorStateMachine(typeof(JGFJGIJHILJ))]
	protected IEnumerator BOHBHCCDGHF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JGFJGIJHILJ(0)
		{
			_003C_003E4__this = this
		};
	}
}
