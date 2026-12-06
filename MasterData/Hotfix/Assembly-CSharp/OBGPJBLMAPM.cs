using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class OBGPJBLMAPM : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class LGPJEGNAJJI
	{
		public bool waitAnimation;

		public LGPJEGNAJJI()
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
			waitAnimation = false;
		}
	}

	[CompilerGenerated]
	private sealed class ALLJHCOGNIC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OBGPJBLMAPM _003C_003E4__this;

		private LGPJEGNAJJI _003C_003E8__1;

		private MIJGPIOECCC _003CplayerGroupData_003E5__2;

		private BCBCGBMKDHJ _003CplayerItem_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE2*/;
			}
		}

		[DebuggerHidden]
		public ALLJHCOGNIC(int _003C_003E1__state)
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
			OBGPJBLMAPM oBGPJBLMAPM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CplayerGroupData_003E5__2 = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(oBGPJBLMAPM.OMHKNCEOJCI.CHMPLFFAEPM);
				_003CplayerItem_003E5__3 = oBGPJBLMAPM.DOOKDDOEPED.MGGFPGCCHNP(oBGPJBLMAPM.OMHKNCEOJCI.CHMPLFFAEPM);
				if (_003CplayerGroupData_003E5__2 == null || _003CplayerItem_003E5__3 == null)
				{
					return false;
				}
				oBGPJBLMAPM.DOOKDDOEPED.NIKEHAHKJJF(_003CplayerItem_003E5__3.DIGBPALPCIE());
				goto IL_00a1;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00a1;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0107;
				}
				IL_0107:
				if (_003C_003E8__1.waitAnimation)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E8__1 = null;
				break;
				IL_00a1:
				if (oBGPJBLMAPM.DOOKDDOEPED.AEJBGOHKEGK)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (!_003CplayerGroupData_003E5__2.IGIGMFBACPM)
				{
					break;
				}
				_003C_003E8__1 = new LGPJEGNAJJI();
				_003C_003E8__1.waitAnimation = true;
				_003CplayerItem_003E5__3.MEOBMMEDMFO(() =>
				{
					_003C_003E8__1.waitAnimation = false;
				});
				goto IL_0107;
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

	private BNDKOAKLNND OMHKNCEOJCI;

	private IEnumerator CALAGKJPPDG;

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as BNDKOAKLNND;
	}

	public override void MHEEICBDOEE()
	{
		CALAGKJPPDG = null;
	}

	[IteratorStateMachine(typeof(ALLJHCOGNIC))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ALLJHCOGNIC(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}
}
