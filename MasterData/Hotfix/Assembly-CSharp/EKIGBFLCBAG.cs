using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class EKIGBFLCBAG : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class EJMIKADCMDK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EKIGBFLCBAG _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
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
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EJMIKADCMDK(int _003C_003E1__state)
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
			EKIGBFLCBAG eKIGBFLCBAG = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			KANCDGPDJMG kANCDGPDJMG = eKIGBFLCBAG.DOOKDDOEPED.IBHEAHNHIII(eKIGBFLCBAG.OMHKNCEOJCI.GELMCFMIECO);
			if (kANCDGPDJMG == null)
			{
				return false;
			}
			OPMNBKMCBHA oPMNBKMCBHA = kANCDGPDJMG.HPJOBPOEPMB.PBHFMDPNICM<OPMNBKMCBHA>();
			List<NAPFNNDCNOA> list = new List<NAPFNNDCNOA>();
			oPMNBKMCBHA.ACOBOBPKIPN(list);
			for (int i = 0; i < list.Count; i++)
			{
				NAPFNNDCNOA nAPFNNDCNOA = list.get_Item(i);
				if (nAPFNNDCNOA == NAPFNNDCNOA.Defend && Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(eKIGBFLCBAG.OMHKNCEOJCI.GELMCFMIECO).JCMDCMCCMAA == POCDCOEICMC.PlayerSide && eKIGBFLCBAG.LDILMFCJKFP.DFBFJCBHAJE.EJDJCCBLGBO == 0)
				{
					eKIGBFLCBAG.LDILMFCJKFP.LEFDDGLBGBL(HFOHLMGDDJO: false);
					eKIGBFLCBAG.LDILMFCJKFP.ENIHHPLPMDL.BAOGKKJALKL();
				}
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

	private JNDBJEENMPJ OMHKNCEOJCI;

	private BCBCGBMKDHJ LDILMFCJKFP;

	private IEnumerator CALAGKJPPDG;

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as JNDBJEENMPJ;
	}

	public override void DGFCIHCNDKP()
	{
		if (OMHKNCEOJCI == null)
		{
			HHJFKIFEALP();
			return;
		}
		LDILMFCJKFP = DOOKDDOEPED.MGGFPGCCHNP(OMHKNCEOJCI.PIIFNEGIGBD);
		if (LDILMFCJKFP == null)
		{
			HHJFKIFEALP();
		}
		else
		{
			CALAGKJPPDG = FFNMEJFGEAJ();
		}
	}

	public override void MHEEICBDOEE()
	{
		OMHKNCEOJCI = null;
		LDILMFCJKFP = null;
	}

	[IteratorStateMachine(typeof(EJMIKADCMDK))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EJMIKADCMDK(0)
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
}
