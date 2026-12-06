using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ONGOOAJJPDD : FCLKCDJPPHF
{
	[CompilerGenerated]
	private sealed class HENJPIPGENH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ONGOOAJJPDD _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public HENJPIPGENH(int _003C_003E1__state)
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
			ONGOOAJJPDD oNGOOAJJPDD = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			KANCDGPDJMG kANCDGPDJMG = oNGOOAJJPDD.DOOKDDOEPED.IBHEAHNHIII(oNGOOAJJPDD.OMHKNCEOJCI.KPIIPFJPEGP);
			if (kANCDGPDJMG == null)
			{
				return false;
			}
			OPMNBKMCBHA oPMNBKMCBHA = kANCDGPDJMG.HPJOBPOEPMB.PBHFMDPNICM<OPMNBKMCBHA>();
			List<NAPFNNDCNOA> list = new List<NAPFNNDCNOA>();
			oPMNBKMCBHA.ACOBOBPKIPN(list);
			for (int i = 0; i < list.Count; i++)
			{
				switch (list.get_Item(i))
				{
				case NAPFNNDCNOA.Defend:
					if (Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(oNGOOAJJPDD.OMHKNCEOJCI.KPIIPFJPEGP).JCMDCMCCMAA == POCDCOEICMC.PlayerSide)
					{
						oNGOOAJJPDD.LDILMFCJKFP.LEFDDGLBGBL(HFOHLMGDDJO: true);
					}
					break;
				case NAPFNNDCNOA.Enhance:
					if (Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(oNGOOAJJPDD.OMHKNCEOJCI.KPIIPFJPEGP).JCMDCMCCMAA == POCDCOEICMC.PlayerSide)
					{
						oNGOOAJJPDD.LDILMFCJKFP.LEFDDGLBGBL(HFOHLMGDDJO: true);
						oNGOOAJJPDD.LDILMFCJKFP.BJCLKELGDIL();
					}
					break;
				case NAPFNNDCNOA.FastSupply:
					if (Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(oNGOOAJJPDD.OMHKNCEOJCI.KPIIPFJPEGP).JCMDCMCCMAA == POCDCOEICMC.PlayerSide)
					{
						oNGOOAJJPDD.LDILMFCJKFP.DFBFJCBHAJE.HHLCIDJMEBG(oNGOOAJJPDD.LDILMFCJKFP.DFBFJCBHAJE.LJHELKJOAOD);
						oNGOOAJJPDD.LDILMFCJKFP.BJCLKELGDIL();
						oNGOOAJJPDD.LDILMFCJKFP.MEOBMMEDMFO();
					}
					break;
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

	private MFAFOODLDJI OMHKNCEOJCI;

	private BCBCGBMKDHJ LDILMFCJKFP;

	private IEnumerator CALAGKJPPDG;

	protected override void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL as MFAFOODLDJI;
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!CALAGKJPPDG.MoveNext())
		{
			HHJFKIFEALP();
		}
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

	[IteratorStateMachine(typeof(HENJPIPGENH))]
	private IEnumerator FFNMEJFGEAJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HENJPIPGENH(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void MHEEICBDOEE()
	{
		OMHKNCEOJCI = null;
		LDILMFCJKFP = null;
	}
}
