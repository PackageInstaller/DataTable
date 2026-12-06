using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class OEPHLKDPFKK : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class BBKIDHPHEMG
	{
		public bool isPlayingAnimation;

		public BBKIDHPHEMG()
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
			isPlayingAnimation = false;
		}
	}

	[CompilerGenerated]
	private sealed class PNDPMIIHHMB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OEPHLKDPFKK _003C_003E4__this;

		private BBKIDHPHEMG _003C_003E8__1;

		private BCBCGBMKDHJ _003CplayerItem_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ >= (long)(ulong)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/))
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ >= (long)(ulong)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PNDPMIIHHMB(int _003C_003E1__state)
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
			OEPHLKDPFKK oEPHLKDPFKK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new BBKIDHPHEMG();
				MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(oEPHLKDPFKK.OMHKNCEOJCI.PIIFNEGIGBD);
				_003CplayerItem_003E5__2 = oEPHLKDPFKK.DOOKDDOEPED.MGGFPGCCHNP(oEPHLKDPFKK.OMHKNCEOJCI.PIIFNEGIGBD);
				if (mIJGPIOECCC == null || _003CplayerItem_003E5__2 == null)
				{
					return false;
				}
				oEPHLKDPFKK.DOOKDDOEPED.GBCHPHCJGMO(_003CplayerItem_003E5__2);
				KANCDGPDJMG kANCDGPDJMG = oEPHLKDPFKK.DOOKDDOEPED.IBHEAHNHIII(mIJGPIOECCC.AEDEGIPMMPG.OMLLHNECHED);
				_003CplayerItem_003E5__2.IKFEKJOELCN(kANCDGPDJMG.LNCCMOBJHJA());
				kANCDGPDJMG.GIMDGOFHIDO();
				_003C_003E8__1.isPlayingAnimation = true;
				_003CplayerItem_003E5__2.EOLGDPLKNEC(() =>
				{
					_003C_003E8__1.isPlayingAnimation = false;
				});
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003C_003E8__1.isPlayingAnimation)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_003CplayerItem_003E5__2.BJCLKELGDIL();
			oEPHLKDPFKK.DOOKDDOEPED.MIBOEHGFMNO(_003CplayerItem_003E5__2);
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

	private FOJCHIFPBHE OMHKNCEOJCI;

	private IEnumerator CALAGKJPPDG;

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	[IteratorStateMachine(typeof(PNDPMIIHHMB))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PNDPMIIHHMB(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as FOJCHIFPBHE;
	}

	public override void MHEEICBDOEE()
	{
	}
}
