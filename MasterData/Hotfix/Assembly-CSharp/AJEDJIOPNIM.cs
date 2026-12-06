using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class AJEDJIOPNIM : global::OPNHILNJIEI<JDJJBCNHKLG>
{
	[CompilerGenerated]
	private sealed class FFMEEMOJMCK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AJEDJIOPNIM _003C_003E4__this;

		public int safeCount;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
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
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
			}
		}

		[DebuggerHidden]
		public FFMEEMOJMCK(int _003C_003E1__state)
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
			AJEDJIOPNIM aJEDJIOPNIM = _003C_003E4__this;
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
			if (!aJEDJIOPNIM.ELKPEBNJNJE() && safeCount > 0 && !aJEDJIOPNIM.LFPPIPOANDF.OIGOFJGGCIM())
			{
				safeCount--;
				if (safeCount % aJEDJIOPNIM.GCGOKJONGPA == 0)
				{
					aJEDJIOPNIM.HHCBPAOEGBH();
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_ = safeCount;
			_ = 0;
			aJEDJIOPNIM.MHIOJJOMPLN();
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

	private int CNIFMIEAJAD = 30;

	private int GCGOKJONGPA = 5;

	protected override void CPBMNOHGBKN()
	{
	}

	private void HHCBPAOEGBH()
	{
		LFPPIPOANDF.EHMDJBPDNHP("Reset");
		LFPPIPOANDF.CIAEDPEJOJI("Reset");
	}

	private bool ELKPEBNJNJE()
	{
		if (!LFPPIPOANDF.KANFNBPGIFB().IsName("Idle"))
		{
			return false;
		}
		return true;
	}

	protected override void HEDCNIKFCDC()
	{
		OGAHJJLDFAI.NHPOFICHDFB(null);
		HHCBPAOEGBH();
		IKHAPCFFJFC(IALKJNDKOHK(CNIFMIEAJAD), ABNJEPNAJDH: true);
	}

	[IteratorStateMachine(typeof(FFMEEMOJMCK))]
	protected IEnumerator IALKJNDKOHK(int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FFMEEMOJMCK(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}
}
