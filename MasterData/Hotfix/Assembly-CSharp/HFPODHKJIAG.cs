using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class HFPODHKJIAG : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class OPPFNCOGEHA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HFPODHKJIAG _003C_003E4__this;

		private INPHGBFBBLC _003CenemyGroup_003E5__2;

		private OGKMALGAPJJ _003CenemyGroupItem_003E5__3;

		private KANCDGPDJMG _003CmapNodeItem_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
			}
		}

		[DebuggerHidden]
		public OPPFNCOGEHA(int _003C_003E1__state)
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
			HFPODHKJIAG hFPODHKJIAG = _003C_003E4__this;
			List<uint> list;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CenemyGroup_003E5__2 = Singleton<EJNANJKMKOA>.Instance.FKNMCKGCBDP(hFPODHKJIAG.OMHKNCEOJCI.AOOILNFMBNF);
				_003CenemyGroupItem_003E5__3 = hFPODHKJIAG.DOOKDDOEPED.DIAGAOKBDGE(hFPODHKJIAG.OMHKNCEOJCI.AOOILNFMBNF);
				_003CmapNodeItem_003E5__4 = hFPODHKJIAG.DOOKDDOEPED.IBHEAHNHIII(_003CenemyGroup_003E5__2.AEDEGIPMMPG.OMLLHNECHED);
				hFPODHKJIAG.DOOKDDOEPED.MEOKELBDCLP(_003CmapNodeItem_003E5__4.MAPBNAFHLBB);
				goto IL_00b0;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00b0;
			case 2:
				{
					_003C_003E1__state = -1;
					_003CenemyGroupItem_003E5__3.JGEMELOJJOJ();
					return false;
				}
				IL_00b0:
				if (hFPODHKJIAG.DOOKDDOEPED.AEJBGOHKEGK)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				list = Singleton<EJNANJKMKOA>.Instance.PHGLFCDOIFN(_003CenemyGroup_003E5__2.AEDEGIPMMPG.OMLLHNECHED);
				for (int i = 0; i < list.Count; i++)
				{
					MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(list.get_Item(i));
					if (mIJGPIOECCC != null && mIJGPIOECCC.EEKPIJAHOFK != hFPODHKJIAG.OMHKNCEOJCI.PIIFNEGIGBD)
					{
						hFPODHKJIAG.DOOKDDOEPED.MGGFPGCCHNP(mIJGPIOECCC.EEKPIJAHOFK)?.FNLEINHLBFP();
					}
				}
				hFPODHKJIAG.DOOKDDOEPED.MGGFPGCCHNP(hFPODHKJIAG.OMHKNCEOJCI.PIIFNEGIGBD).ENIHHPLPMDL.BAOGKKJALKL();
				hFPODHKJIAG.DOOKDDOEPED.HNKKJMDJKNG();
				hFPODHKJIAG.KIOIBELLMGP(new LBOKLDJCLPD
				{
					LHNLBNABPBD = _003CenemyGroupItem_003E5__3,
					KBMIOPOODDH = _003CenemyGroupItem_003E5__3.DIGBPALPCIE(),
					FMNEIAPBPMC = _003CmapNodeItem_003E5__4.LNCCMOBJHJA(),
					MKLGCENPBKL = hFPODHKJIAG.AKBKFBAKANH
				});
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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

	private JADAGHJHCNA OMHKNCEOJCI;

	private IEnumerator CALAGKJPPDG;

	private float AKBKFBAKANH = 0.2f;

	public override void DGFCIHCNDKP()
	{
		CALAGKJPPDG = FFNMEJFGEAJ();
	}

	[IteratorStateMachine(typeof(OPPFNCOGEHA))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OPPFNCOGEHA(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void MHEEICBDOEE()
	{
		CALAGKJPPDG = null;
	}

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as JADAGHJHCNA;
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
	}
}
