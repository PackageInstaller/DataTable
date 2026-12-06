using Cinemachine;

public class DCLHJBIKAJB : GIFLMGDMGBC
{
	private float OIIJLPLMMIO;

	public override string GDFKCANJPHO
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public override NGNLMMBMMLF.CHNCPNGBJIK NEEEBMNANPD
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private void KAMNPBPLNEE(float MEEPBPJJGMN)
	{
		CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
		if (cinemachineFramingTransposer != null)
		{
			PMNDGJJMIOH pMNDGJJMIOH = PHLALMOHEID.NJDAHKKCOKB;
			float? num;
			if (pMNDGJJMIOH == null)
			{
				num = null;
			}
			else
			{
				NOIBENINIII nOIBENINIII = pMNDGJJMIOH.AGKLHECLKBL;
				num = ((nOIBENINIII != null) ? new float?(nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.CameraZoomRatio)) : ((float?)null));
			}
			float num2 = num ?? 0f;
			cinemachineFramingTransposer.m_CameraDistance = MEEPBPJJGMN * (1f + num2);
		}
	}

	protected override void FFCKIDCPOGO()
	{
		POKNMPLHGLK(1101003u, APOJJPILAAK);
		POKNMPLHGLK(1110004u, EFBEGBEHEHM);
		POKNMPLHGLK(1000062u, FOILFIGDNKA);
		POKNMPLHGLK(1110031u, OGDDHHMMNPI);
	}

	private bool APOJJPILAAK(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<NCNPKIGJEIO>(KLEKEKBHFIK);
		return true;
	}

	protected override void DLDPMBPPJFA(float LPEDLCHNPJK)
	{
		DKDKJPGENOA();
	}

	private bool FOILFIGDNKA(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		MBLPKENIAKM(BJGCNJKPAGC);
		return true;
	}

	private bool OGDDHHMMNPI(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (KLEKEKBHFIK is float oIIJLPLMMIO)
		{
			OIIJLPLMMIO = oIIJLPLMMIO;
			CBKKMGEBFPF("CameraDistance", OIIJLPLMMIO);
			DKDKJPGENOA();
			return true;
		}
		return false;
	}

	private void DKDKJPGENOA()
	{
		float mEEPBPJJGMN = OIIJLPLMMIO * ((1f + (((float?)PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL?.GOOJKACKHMK.NBMIGHOOAMB?.JJJGGHICLLA.AGKOBENANLK) ?? 0f) / 1000f * PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL?.ENGDCHEGLNE?.DBKAGANIMBE) ?? (0f * (1f + PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.EMNDFIBKDBE(KPNIDJECOML.AdsCameraZoom))));
		KAMNPBPLNEE(mEEPBPJJGMN);
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		MBLPKENIAKM(BJGCNJKPAGC);
		if (DHEEFIAKEGC<EANDAENIPDI>("CameraEffectConfig", out var DMLAAAJAFLL))
		{
			AKFBPHIKGDJ = DMLAAAJAFLL;
		}
		if (!DHEEFIAKEGC<float>("CameraDistance", out OIIJLPLMMIO))
		{
			OIIJLPLMMIO = PPAGDOHCAHF().m_CameraDistance;
			CBKKMGEBFPF("CameraDistance", OIIJLPLMMIO);
		}
		DKDKJPGENOA();
	}

	protected override void BACOJANLEIE()
	{
		NIMAJCCANDJ(1101003u, APOJJPILAAK);
		NIMAJCCANDJ(1110004u, EFBEGBEHEHM);
		NIMAJCCANDJ(1000062u, FOILFIGDNKA);
		NIMAJCCANDJ(1110031u, OGDDHHMMNPI);
	}

	private bool EFBEGBEHEHM(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 108)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
