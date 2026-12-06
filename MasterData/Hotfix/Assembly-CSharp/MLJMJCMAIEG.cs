using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.Model;
using UnityEngine;

public class MLJMJCMAIEG : global::OPNHILNJIEI<AKGLGCLLEEL>
{
	[CompilerGenerated]
	private sealed class PMDJFOGMOLK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MLJMJCMAIEG _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
			}
		}

		[DebuggerHidden]
		public PMDJFOGMOLK(int _003C_003E1__state)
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
			MLJMJCMAIEG mLJMJCMAIEG = _003C_003E4__this;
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
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (mLJMJCMAIEG.NGICJILIONC < mLJMJCMAIEG.PDLPDDFLCII)
			{
				mLJMJCMAIEG.NGICJILIONC += Time.deltaTime;
				float num2 = mLJMJCMAIEG.NGICJILIONC / mLJMJCMAIEG.PDLPDDFLCII;
				mLJMJCMAIEG.AIOBJJCGPHA?.FMIFFBLGHPL(num2);
				mLJMJCMAIEG.GFKBKBMMPCO.KIEPBCEDBIC.ACPDBHOHOEF?.FMIFFBLGHPL(num2);
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			mLJMJCMAIEG.MHIOJJOMPLN();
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

	private AxisRotateIK AIOBJJCGPHA;

	protected override void CPBMNOHGBKN()
	{
		AIOBJJCGPHA?.FMIFFBLGHPL(1f);
		GFKBKBMMPCO.KIEPBCEDBIC.ACPDBHOHOEF?.FMIFFBLGHPL(1f);
	}

	protected override void HEDCNIKFCDC()
	{
		NGICJILIONC = 0f;
		PDLPDDFLCII = GFKBKBMMPCO.KIEPBCEDBIC.KHEOJPKDDPJ.IKWeightTransitionDuration;
		AIOBJJCGPHA = ((GameObject)GFKBKBMMPCO.KIEPBCEDBIC.JLJJLHALGAD).GetComponentInChildren<AxisRotateIK>();
		IKHAPCFFJFC(BOHBHCCDGHF());
	}

	[IteratorStateMachine(typeof(PMDJFOGMOLK))]
	protected IEnumerator BOHBHCCDGHF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PMDJFOGMOLK(0)
		{
			_003C_003E4__this = this
		};
	}
}
