using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;

public class HFNNGFKHENH : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class CONBDHEEKJH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HFNNGFKHENH _003C_003E4__this;

		private GCDFNCDKMCI _003CenemyGroupItem_003E5__2;

		private int _003Ci_003E5__3;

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
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(byte*)(nint)/*Error near IL_0004: Stack underflow*/))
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
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(byte*)(nint)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CONBDHEEKJH(int _003C_003E1__state)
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
			HFNNGFKHENH hFNNGFKHENH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CenemyGroupItem_003E5__2 = hFNNGFKHENH.DOOKDDOEPED.DIAGAOKBDGE(hFNNGFKHENH.OMHKNCEOJCI.AOOILNFMBNF);
				if (_003CenemyGroupItem_003E5__2 == null)
				{
					LoggerHelper.Error($"[GuildWar]没有创建敌方队伍({hFNNGFKHENH.OMHKNCEOJCI.AOOILNFMBNF})实体，无法播放小队移动过程");
					return false;
				}
				hFNNGFKHENH.GKELIDMKPDO.Clear();
				for (int i = 0; i < hFNNGFKHENH.OMHKNCEOJCI.AFJJCIPLENL.Count - 1; i++)
				{
					OIHIEBNKGOL oIHIEBNKGOL = hFNNGFKHENH.DOOKDDOEPED.ADNGOCHMMCL(JLHAODNNICJ.LineEnemy);
					oIHIEBNKGOL.PKBKGFGNFBL(hFNNGFKHENH.DOOKDDOEPED, hFNNGFKHENH.OMHKNCEOJCI.AFJJCIPLENL.get_Item(i), hFNNGFKHENH.OMHKNCEOJCI.AFJJCIPLENL.get_Item(i + 1), EOLEMADNBFN: false);
					hFNNGFKHENH.GKELIDMKPDO.Add(oIHIEBNKGOL);
				}
				hFNNGFKHENH.DOOKDDOEPED.HHENKMBDAJB(_003CenemyGroupItem_003E5__2.PJAAFIACCHN());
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
			if (_003Ci_003E5__3 < hFNNGFKHENH.OMHKNCEOJCI.AFJJCIPLENL.Count - 1)
			{
				KANCDGPDJMG kANCDGPDJMG = hFNNGFKHENH.DOOKDDOEPED.IBHEAHNHIII(hFNNGFKHENH.OMHKNCEOJCI.AFJJCIPLENL.get_Item(_003Ci_003E5__3));
				KANCDGPDJMG kANCDGPDJMG2 = hFNNGFKHENH.DOOKDDOEPED.IBHEAHNHIII(hFNNGFKHENH.OMHKNCEOJCI.AFJJCIPLENL.get_Item(_003Ci_003E5__3 + 1));
				hFNNGFKHENH.KIOIBELLMGP(new LBOKLDJCLPD
				{
					LHNLBNABPBD = _003CenemyGroupItem_003E5__2,
					KBMIOPOODDH = kANCDGPDJMG.LNCCMOBJHJA(),
					FMNEIAPBPMC = kANCDGPDJMG2.LNCCMOBJHJA(),
					MKLGCENPBKL = hFNNGFKHENH.MKLGCENPBKL,
					EMEFGIGNGPI = hFNNGFKHENH.GKELIDMKPDO.get_Item(_003Ci_003E5__3)
				});
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			hFNNGFKHENH.DOOKDDOEPED.DOLDLFIEAKI();
			_003CenemyGroupItem_003E5__2.MAOHDNBAEIH(GFGKMHNLLOF.Idle);
			_003CenemyGroupItem_003E5__2.JGEMELOJJOJ();
			for (int j = 0; j < hFNNGFKHENH.GKELIDMKPDO.Count; j++)
			{
				hFNNGFKHENH.DOOKDDOEPED.JBKHGNOHEOA(hFNNGFKHENH.GKELIDMKPDO.get_Item(j));
			}
			hFNNGFKHENH.GKELIDMKPDO.Clear();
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

	private DJNLPLDFNIC OMHKNCEOJCI;

	private float MKLGCENPBKL = 1f;

	private IEnumerator CALAGKJPPDG;

	private List<OIHIEBNKGOL> GKELIDMKPDO = new List<OIHIEBNKGOL>();

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	[IteratorStateMachine(typeof(CONBDHEEKJH))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CONBDHEEKJH(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as DJNLPLDFNIC;
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}

	public override void MHEEICBDOEE()
	{
		GKELIDMKPDO.Clear();
	}
}
