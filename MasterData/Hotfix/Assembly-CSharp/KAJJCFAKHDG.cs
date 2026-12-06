using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class KAJJCFAKHDG : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class LKKCPEIOADB
	{
		public bool isPlayingSpawnAnimation;

		public LKKCPEIOADB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void MLECCNJAGHB()
		{
			isPlayingSpawnAnimation = false;
		}
	}

	[CompilerGenerated]
	private sealed class LCBHPPGBKBN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KAJJCFAKHDG _003C_003E4__this;

		private LKKCPEIOADB _003C_003E8__1;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(sbyte*)(long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(sbyte*)(long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LCBHPPGBKBN(int _003C_003E1__state)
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
			KAJJCFAKHDG kAJJCFAKHDG = _003C_003E4__this;
			KANCDGPDJMG kANCDGPDJMG;
			GCDFNCDKMCI gCDFNCDKMCI;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E8__1 = new LKKCPEIOADB();
				kAJJCFAKHDG.DOOKDDOEPED.MEOKELBDCLP(kAJJCFAKHDG.OMHKNCEOJCI.AJPABMNHDIN);
				goto IL_0063;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0063;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0063:
				if (kAJJCFAKHDG.DOOKDDOEPED.AEJBGOHKEGK)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				kANCDGPDJMG = kAJJCFAKHDG.DOOKDDOEPED.IBHEAHNHIII(kAJJCFAKHDG.OMHKNCEOJCI.AJPABMNHDIN);
				kANCDGPDJMG.BFGDLCJNHGK();
				kAJJCFAKHDG.DOOKDDOEPED.DILOODLPCGD(kAJJCFAKHDG.OMHKNCEOJCI.AOOILNFMBNF);
				gCDFNCDKMCI = kAJJCFAKHDG.DOOKDDOEPED.DIAGAOKBDGE(kAJJCFAKHDG.OMHKNCEOJCI.AOOILNFMBNF);
				kANCDGPDJMG.ODEIELAJFBJ();
				_003C_003E8__1.isPlayingSpawnAnimation = true;
				gCDFNCDKMCI.EOLGDPLKNEC(() =>
				{
					_003C_003E8__1.isPlayingSpawnAnimation = false;
				});
				break;
			}
			if (_003C_003E8__1.isPlayingSpawnAnimation)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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

	private DBGPPAPOINN OMHKNCEOJCI;

	private IEnumerator CALAGKJPPDG;

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	public override void MHEEICBDOEE()
	{
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	[IteratorStateMachine(typeof(LCBHPPGBKBN))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LCBHPPGBKBN(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as DBGPPAPOINN;
	}
}
