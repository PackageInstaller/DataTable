using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class EKOMBCCMNLC : global::OPNHILNJIEI<JMDKBDCOFKP>
{
	[CompilerGenerated]
	private sealed class OHAHPPJOGMC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EKOMBCCMNLC _003C_003E4__this;

		private ENCNFDNCNNN _003Cmodel_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[(ushort)/*Error near IL_0003: Stack underflow*/])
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[(ushort)/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OHAHPPJOGMC(int _003C_003E1__state)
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
			EKOMBCCMNLC eKOMBCCMNLC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cmodel_003E5__2 = eKOMBCCMNLC.GCADOAEMJMO;
				_003Cmodel_003E5__2.BNGCAIEBDAE(PIPHKFIFNID);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003Cmodel_003E5__2?.BAAPGCDOJJP();
				return false;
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

	private int HCOJGPBLJKH;

	private static Color PIPHKFIFNID = new Color(0.4157f, 0.0004f, 0.0288f);

	private ENCNFDNCNNN GCADOAEMJMO;

	private void PFMPCNKNECJ(int ECJNJLJMJJD)
	{
		Vector3 vector = GFKBKBMMPCO.OGIHELKIAKN - GCADOAEMJMO.BMPKMJAHGJB;
		Vector3 vector2 = GCADOAEMJMO.KEDKDBNFCJF;
		JOPHHGNACBO.PPLFOJFOEFD.MGHDDJJGMBG("_Direction", (vector.x * vector2.x + vector.z * vector2.z > 0f) ? 1 : (-1));
		JOPHHGNACBO.PPLFOJFOEFD.MGHDDJJGMBG("_Random", HAOBKFPHLIJ.IOGPPMLPBDE(0, ECJNJLJMJJD));
		JOPHHGNACBO.PPLFOJFOEFD.CIAEDPEJOJI("SpecialHurt");
	}

	[IteratorStateMachine(typeof(OHAHPPJOGMC))]
	private IEnumerator HAIALPBDMFG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OHAHPPJOGMC(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void CPBMNOHGBKN()
	{
	}

	private void KCJHGLEEPIG()
	{
		switch ((DDBCMADFLGA)GCADOAEMJMO.CIENNEBFEHB.DDBCMADFLGA)
		{
		case DDBCMADFLGA.kNormal:
			BLOGGIBFEEL();
			break;
		case DDBCMADFLGA.kFlash:
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(HAIALPBDMFG(), PNIGEEBGDNO: true);
			break;
		}
	}

	protected override void HEDCNIKFCDC()
	{
		HCOJGPBLJKH = 0;
		if (GFKBKBMMPCO.EKOGLCCPAPK == 0L || OGAHJJLDFAI.LJLHJLABMOC(GFKBKBMMPCO.EKOGLCCPAPK) == null)
		{
			GCADOAEMJMO = OGAHJJLDFAI.JILALONNJLE;
		}
		else
		{
			GCADOAEMJMO = OGAHJJLDFAI.LJLHJLABMOC(GFKBKBMMPCO.EKOGLCCPAPK).KANGBKKPBOB();
		}
		if (GCADOAEMJMO.CIENNEBFEHB.KDDDNBBJCIF != null)
		{
			LPOEDEGNELO lPOEDEGNELO = GCADOAEMJMO.CIENNEBFEHB.KDDDNBBJCIF;
			if (lPOEDEGNELO == null || !(lPOEDEGNELO is MJFNCGPAOPM mJFNCGPAOPM))
			{
				throw new NotImplementedException($"未实现的特殊受击表演{GCADOAEMJMO.CIENNEBFEHB.KDDDNBBJCIF.GetType()}");
			}
			MJFNCGPAOPM mJFNCGPAOPM2 = mJFNCGPAOPM;
			if (GFKBKBMMPCO.LCGJNNIJAIP && OGAHJJLDFAI.GBBEGEEJPOA(mJFNCGPAOPM2.LPIJPJPCADO))
			{
				PFMPCNKNECJ(mJFNCGPAOPM2.MHJPBIFCCNE);
			}
			else
			{
				KCJHGLEEPIG();
			}
		}
		else
		{
			KCJHGLEEPIG();
		}
		MHIOJJOMPLN();
	}

	private void GAHHMKFKLKM()
	{
		if (OGAHJJLDFAI.NBPJGNPJDCK)
		{
			return;
		}
		Vector3 vector = GFKBKBMMPCO.OGIHELKIAKN - GCADOAEMJMO.BMPKMJAHGJB;
		if (GFKBKBMMPCO.GHLHMEDANLJ.FGHIOHCPJCF.HCNPPNMBPCP == HHICNJACKJF.kStand)
		{
			BPIMPMBMEOF(GFKBKBMMPCO.OGIHELKIAKN, GFKBKBMMPCO.HBADPLHJJAG);
		}
		else if (GCADOAEMJMO.JLJJLHALGAD is GameObject gameObject)
		{
			BoneShakeCtrl componentInChildren = gameObject.GetComponentInChildren<BoneShakeCtrl>();
			if (componentInChildren != null)
			{
				componentInChildren.GGOGFFIJDCF(-vector);
			}
		}
	}

	private void BLOGGIBFEEL()
	{
		int num = LKPKEOCIFAI.NFHGNKKDPII.IBICHFLDKAA;
		if (EINLJKCLLCC.BHFOIHJMCIC - HCOJGPBLJKH > num)
		{
			HCOJGPBLJKH = EINLJKCLLCC.BHFOIHJMCIC;
			JOPHHGNACBO.PPLFOJFOEFD.CIAEDPEJOJI("Hurt");
		}
		GAHHMKFKLKM();
	}
}
