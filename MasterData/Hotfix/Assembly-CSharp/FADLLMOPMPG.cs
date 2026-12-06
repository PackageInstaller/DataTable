using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class FADLLMOPMPG : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class KGDHFNNLONI
	{
		public bool waitTipAnimation;

		internal void MLECCNJAGHB()
		{
			waitTipAnimation = false;
		}

		public KGDHFNNLONI()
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
	}

	[CompilerGenerated]
	private sealed class ECDGPBDKFKK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FADLLMOPMPG _003C_003E4__this;

		private KGDHFNNLONI _003C_003E8__1;

		private Vector3 _003CmapPosition_003E5__2;

		private float _003CmapOriginScale_003E5__3;

		private bool _003ChasReinforcePoint_003E5__4;

		private float _003Ctime_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC1*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC1*/;
			}
		}

		[DebuggerHidden]
		public ECDGPBDKFKK(int _003C_003E1__state)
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
			FADLLMOPMPG fADLLMOPMPG = _003C_003E4__this;
			bool flag;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				fADLLMOPMPG.DOOKDDOEPED.ALBEMEBGCDE();
				_003CmapPosition_003E5__2 = fADLLMOPMPG.DOOKDDOEPED.AKCIBFHMNGD();
				_003CmapOriginScale_003E5__3 = fADLLMOPMPG.DOOKDDOEPED.BABFAAKKGIE();
				fADLLMOPMPG.DOOKDDOEPED.NBCFAMHFJIK();
				fADLLMOPMPG.DOOKDDOEPED.GDPPCLOPLCN();
				fADLLMOPMPG.DOOKDDOEPED.AJNOOMNCAGE();
				fADLLMOPMPG.DOOKDDOEPED.OODCMEIJEHB((float)LKPKEOCIFAI.KBFJJEPNPOD.PKIDDGMGFAI);
				goto IL_00b2;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00b2;
			case 2:
				_003C_003E1__state = -1;
				if (PDOCNHDPILG.IJCIIPILIOE(fADLLMOPMPG.BKFHINHOBGO))
				{
					goto IL_01c1;
				}
				goto IL_01e5;
			case 3:
				_003C_003E1__state = -1;
				_003Ctime_003E5__5 -= fADLLMOPMPG.PHLIBECGKMO;
				goto IL_021c;
			case 4:
				_003C_003E1__state = -1;
				goto IL_0264;
			case 5:
				{
					_003C_003E1__state = -1;
					goto IL_02ea;
				}
				IL_00b2:
				if (fADLLMOPMPG.DOOKDDOEPED.NJKGHPNJJAP)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				flag = false;
				_003ChasReinforcePoint_003E5__4 = false;
				for (int i = 0; i < fADLLMOPMPG.OMHKNCEOJCI.MMPNLDJMCOJ.Count; i++)
				{
					NJJIFINPNME nJJIFINPNME = Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(fADLLMOPMPG.OMHKNCEOJCI.MMPNLDJMCOJ.get_Item(i));
					if (nJJIFINPNME.IHAAMANEKNM == 30 || nJJIFINPNME.IHAAMANEKNM == 31 || nJJIFINPNME.IHAAMANEKNM == 32)
					{
						flag = true;
					}
					if (nJJIFINPNME.DCAKPEBFNCN == FNMJHICJPND.Reinforce)
					{
						_003ChasReinforcePoint_003E5__4 = true;
					}
					fADLLMOPMPG.DOOKDDOEPED.IBHEAHNHIII(fADLLMOPMPG.OMHKNCEOJCI.MMPNLDJMCOJ.get_Item(i)).BFGDLCJNHGK();
					List<NJJIFINPNME> list = nJJIFINPNME.PHEDMMFMNBP();
					for (int j = 0; j < list.Count; j++)
					{
						fADLLMOPMPG.DOOKDDOEPED.IBHEAHNHIII(list.get_Item(j).OMLLHNECHED).BFGDLCJNHGK();
					}
				}
				fADLLMOPMPG.DOOKDDOEPED.BJFMANJLLFO();
				if ((fADLLMOPMPG.OMHKNCEOJCI.KEMOACLHFLA == POCDCOEICMC.PlayerSide) & flag)
				{
					PDOCNHDPILG.OEPPPBJHJBN(fADLLMOPMPG.BKFHINHOBGO);
					goto IL_01c1;
				}
				goto IL_01e5;
				IL_021c:
				if (_003Ctime_003E5__5 > 0f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				fADLLMOPMPG.DOOKDDOEPED.OODCMEIJEHB(_003CmapOriginScale_003E5__3);
				fADLLMOPMPG.DOOKDDOEPED.NIKEHAHKJJF(_003CmapPosition_003E5__2);
				goto IL_0264;
				IL_0264:
				if (fADLLMOPMPG.DOOKDDOEPED.NJKGHPNJJAP)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				fADLLMOPMPG.DOOKDDOEPED.BNBIBMPHCKD();
				fADLLMOPMPG.DOOKDDOEPED.KDHNHOOKOKL();
				if (!((fADLLMOPMPG.OMHKNCEOJCI.KEMOACLHFLA == POCDCOEICMC.PlayerSide) & _003ChasReinforcePoint_003E5__4))
				{
					break;
				}
				_003C_003E8__1 = new KGDHFNNLONI();
				_003C_003E8__1.waitTipAnimation = true;
				fADLLMOPMPG.DOOKDDOEPED.LLOCBGCMJHC(() =>
				{
					_003C_003E8__1.waitTipAnimation = false;
				});
				goto IL_02ea;
				IL_02ea:
				if (_003C_003E8__1.waitTipAnimation)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 5;
					return true;
				}
				_003C_003E8__1 = null;
				break;
				IL_01c1:
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
				IL_01e5:
				_003Ctime_003E5__5 = 1f;
				goto IL_021c;
			}
			fADLLMOPMPG.DOOKDDOEPED.ONAGDBAFIAL();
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

	private DMBMBIFDKAC OMHKNCEOJCI;

	private KGMAHEHMOFI BKFHINHOBGO;

	private IEnumerator CALAGKJPPDG;

	private float PHLIBECGKMO;

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as DMBMBIFDKAC;
	}

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	public override void Update(float PHLIBECGKMO)
	{
		this.PHLIBECGKMO = PHLIBECGKMO;
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	public override void MHEEICBDOEE()
	{
	}

	[IteratorStateMachine(typeof(ECDGPBDKFKK))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ECDGPBDKFKK(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void FAGHHFMMNLH()
	{
		BKFHINHOBGO = new KGMAHEHMOFI();
		BKFHINHOBGO.KPHMIKPDGJC = KGMAHEHMOFI.GNPJCJBONKL.GuildWarOccupiedTip;
		BKFHINHOBGO.JPCDKDEOKMG = new IMPPAIPJKPA
		{
			OFHOMFCGFON = BKFHINHOBGO
		};
	}
}
