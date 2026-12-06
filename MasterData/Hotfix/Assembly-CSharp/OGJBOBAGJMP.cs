using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class OGJBOBAGJMP : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class LIEAJEKPMLA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OGJBOBAGJMP _003C_003E4__this;

		private BCBCGBMKDHJ _003CplayerGroupItem_003E5__2;

		private int _003Ci_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public LIEAJEKPMLA(int _003C_003E1__state)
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
			OGJBOBAGJMP oGJBOBAGJMP = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				oGJBOBAGJMP.DOOKDDOEPED.FHLGHAJPPBH(BBBHHFHPGEK: false);
				oGJBOBAGJMP.DOOKDDOEPED.ALBEMEBGCDE();
				_003CplayerGroupItem_003E5__2 = oGJBOBAGJMP.DOOKDDOEPED.MGGFPGCCHNP(oGJBOBAGJMP.OMHKNCEOJCI.FIIAINAMKLD);
				oGJBOBAGJMP.DOOKDDOEPED.GBCHPHCJGMO(_003CplayerGroupItem_003E5__2);
				for (int i = 0; i < oGJBOBAGJMP.OMHKNCEOJCI.MBCHHLFAJGL.Count - 1; i++)
				{
					OIHIEBNKGOL oIHIEBNKGOL = oGJBOBAGJMP.DOOKDDOEPED.ADNGOCHMMCL(JLHAODNNICJ.LinePlayer);
					oIHIEBNKGOL.PKBKGFGNFBL(oGJBOBAGJMP.DOOKDDOEPED, oGJBOBAGJMP.OMHKNCEOJCI.MBCHHLFAJGL.get_Item(i), oGJBOBAGJMP.OMHKNCEOJCI.MBCHHLFAJGL.get_Item(i + 1), EOLEMADNBFN: false);
					oGJBOBAGJMP.CDGCFFAJGCL.Add(oIHIEBNKGOL);
				}
				oGJBOBAGJMP.DOOKDDOEPED.JBCIDGDHNMO(-oGJBOBAGJMP.OMHKNCEOJCI.PIFKEJJIOEL);
				oGJBOBAGJMP.DOOKDDOEPED.HHENKMBDAJB(_003CplayerGroupItem_003E5__2.PJAAFIACCHN());
				_003Ci_003E5__3 = 0;
				break;
			}
			case 1:
			{
				_003C_003E1__state = -1;
				int num2 = _003Ci_003E5__3 + 1;
				_003Ci_003E5__3 = num2;
				break;
			}
			}
			if (_003Ci_003E5__3 < oGJBOBAGJMP.OMHKNCEOJCI.MBCHHLFAJGL.Count - 1)
			{
				uint num3 = oGJBOBAGJMP.OMHKNCEOJCI.MBCHHLFAJGL.get_Item(_003Ci_003E5__3);
				uint num4 = oGJBOBAGJMP.OMHKNCEOJCI.MBCHHLFAJGL.get_Item(_003Ci_003E5__3 + 1);
				KANCDGPDJMG kANCDGPDJMG = oGJBOBAGJMP.DOOKDDOEPED.IBHEAHNHIII(num3);
				KANCDGPDJMG kANCDGPDJMG2 = oGJBOBAGJMP.DOOKDDOEPED.IBHEAHNHIII(num4);
				oGJBOBAGJMP.KIOIBELLMGP(new JNDBJEENMPJ
				{
					PIIFNEGIGBD = oGJBOBAGJMP.OMHKNCEOJCI.FIIAINAMKLD,
					GELMCFMIECO = num3
				});
				oGJBOBAGJMP.KIOIBELLMGP(new LBOKLDJCLPD
				{
					LHNLBNABPBD = _003CplayerGroupItem_003E5__2,
					KBMIOPOODDH = kANCDGPDJMG.LNCCMOBJHJA(),
					FMNEIAPBPMC = kANCDGPDJMG2.LNCCMOBJHJA(),
					MKLGCENPBKL = EFBEMALADAI.OFJMLEEPPBI(),
					EMEFGIGNGPI = oGJBOBAGJMP.CDGCFFAJGCL.get_Item(_003Ci_003E5__3)
				});
				oGJBOBAGJMP.KIOIBELLMGP(new MFAFOODLDJI
				{
					PIIFNEGIGBD = oGJBOBAGJMP.OMHKNCEOJCI.FIIAINAMKLD,
					KPIIPFJPEGP = num4
				});
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			_003CplayerGroupItem_003E5__2.BJCLKELGDIL();
			_003CplayerGroupItem_003E5__2.JGEMELOJJOJ();
			oGJBOBAGJMP.DOOKDDOEPED.MIBOEHGFMNO(_003CplayerGroupItem_003E5__2);
			oGJBOBAGJMP.DOOKDDOEPED.DOLDLFIEAKI();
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

	private DOLDNHICGNH OMHKNCEOJCI;

	private List<OIHIEBNKGOL> CDGCFFAJGCL = new List<OIHIEBNKGOL>();

	private int AKKJNIJIOID;

	private IEnumerator CALAGKJPPDG;

	private void FKMHBMIDJDK()
	{
		DOOKDDOEPED.FLFMIIOBBNP();
		for (int i = 0; i < CDGCFFAJGCL.Count; i++)
		{
			DOOKDDOEPED.JBKHGNOHEOA(CDGCFFAJGCL.get_Item(i));
		}
		CDGCFFAJGCL.Clear();
		HHJFKIFEALP();
	}

	public override void MHEEICBDOEE()
	{
		OMHKNCEOJCI = null;
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			FKMHBMIDJDK();
		}
	}

	[IteratorStateMachine(typeof(LIEAJEKPMLA))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LIEAJEKPMLA(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as DOLDNHICGNH;
	}
}
