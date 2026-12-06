public sealed class IMKICDLGCKI : OGCPIJPJHII
{
	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (!(FJOHFBDLKDH is OEPNKNHIHAI oEPNKNHIHAI))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		BBIDFHMKJJI bBIDFHMKJJI = DMAIBPDOCDD.MHLBKMBMMJI?.OPFIBFMBKAB;
		if (bBIDFHMKJJI == null || !bBIDFHMKJJI.LJGEGGLEGPB)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} stage end op unavailable win={1}(结束关卡请求没发出去,本步照常放行)", "[DarKovGuide]", oEPNKNHIHAI.FKHKJLLHDAL));
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		if (oEPNKNHIHAI.CGLCKFFFLNE)
		{
			JAMOCAFPCMF jAMOCAFPCMF = DMAIBPDOCDD.GAHKHDMPEMM?.FMJCAMCFCAI;
			if (jAMOCAFPCMF != null)
			{
				jAMOCAFPCMF.IDMFHJFJAGE();
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} silent stage end has no level flow runner win={1}(关卡编排不在,结算面板照常弹)", "[DarKovGuide]", oEPNKNHIHAI.FKHKJLLHDAL));
			}
		}
		ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} finish stage from guide win={1} silent={2}", "[DarKovGuide]", oEPNKNHIHAI.FKHKJLLHDAL, oEPNKNHIHAI.CGLCKFFFLNE));
		bBIDFHMKJJI.LOICCCNFFCA(oEPNKNHIHAI.FKHKJLLHDAL, "guide");
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	public void BNMIMODLHDJ()
	{
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public IMKICDLGCKI()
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

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}
}
