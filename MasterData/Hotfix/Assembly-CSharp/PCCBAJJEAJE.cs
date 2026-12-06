using System.Collections.Generic;
using CommonFrameWork;

public class PCCBAJJEAJE : DMGCIIOCOKF
{
	public void NHEKPBLPFAF(JMMDAPJDKHB PEEGOPNOPKC)
	{
		JMMDAPJDKHB.JFIHFKOCMFJ.IMAJILMEPKJ iMAJILMEPKJ = PEEGOPNOPKC.EMDPBBFDOMA;
		AAMDONBFPEO aAMDONBFPEO = Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(iMAJILMEPKJ.OMLLHNECHED).PBHFMDPNICM<AAMDONBFPEO>();
		if (aAMDONBFPEO != null)
		{
			aAMDONBFPEO.PJKGDLOAMNL();
			aAMDONBFPEO.KGIIDCJKIFH(iMAJILMEPKJ);
		}
		Singleton<EJNANJKMKOA>.Instance.MCKHHCCDILN(iMAJILMEPKJ.GCFHIBAFOEN, iMAJILMEPKJ.BHIIBCPEPKG);
		for (int i = 0; i < iMAJILMEPKJ.EIPHNADLMNH.Count; i++)
		{
			uint num = iMAJILMEPKJ.EIPHNADLMNH[i].KJFMCPPHGKL;
			if (num != 0)
			{
				Singleton<EJNANJKMKOA>.Instance.CCLFGJINMIA(num, 1u);
			}
		}
	}

	public PCCBAJJEAJE()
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

	public NHBONKELLDN MFNGNLCPNOP(JMMDAPJDKHB PEEGOPNOPKC)
	{
		JMMDAPJDKHB.JFIHFKOCMFJ.IMAJILMEPKJ iMAJILMEPKJ = PEEGOPNOPKC.EMDPBBFDOMA;
		NHOCDLPLBOI nHOCDLPLBOI = new NHOCDLPLBOI();
		nHOCDLPLBOI.KLAFBIODJCO = new List<IJHEDAONNFJ>(iMAJILMEPKJ.EIPHNADLMNH.Count);
		for (int i = 0; i < iMAJILMEPKJ.EIPHNADLMNH.Count; i++)
		{
			LBAGHINDFLB lBAGHINDFLB = iMAJILMEPKJ.EIPHNADLMNH[i];
			nHOCDLPLBOI.KLAFBIODJCO.Add(new IJHEDAONNFJ
			{
				EBIKBKEKOHI = lBAGHINDFLB.EGMMPPMFOHG,
				ABPJPIICEOF = lBAGHINDFLB.CBJOFFMMNJP,
				DFDGINAKJLM = lBAGHINDFLB.KJFMCPPHGKL
			});
		}
		nHOCDLPLBOI.MAPBNAFHLBB = iMAJILMEPKJ.OMLLHNECHED;
		return nHOCDLPLBOI;
	}
}
