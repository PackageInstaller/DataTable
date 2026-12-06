using System;
using Google.Protobuf.Collections;

public class DPFCPNHACLB
{
	public DPFCPNHACLB()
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

	public static void OFAJOHJBBHM(RepeatedField<MKHECBNKFHP> JPNKHDOIHPA)
	{
		FMLHEMPKNAF fMLHEMPKNAF = DMAIBPDOCDD.FCFADJCFOJB;
		FMLHEMPKNAF.NABIIGALPPO nABIIGALPPO = new FMLHEMPKNAF.NABIIGALPPO(fMLHEMPKNAF.BLPHMPLFDJN());
		uint num = nABIIGALPPO.OMAIKMJICLN;
		try
		{
			nABIIGALPPO.FLPOOIMFOIA(num);
			foreach (MKHECBNKFHP item in JPNKHDOIHPA)
			{
				foreach (EFGBCNGCECE item2 in item.GJPPMAPDKKF)
				{
					if (item2.AEHNFHLMEGG != 0)
					{
						LJEPINBBIBB lJEPINBBIBB = new LJEPINBBIBB(item2, nABIIGALPPO);
						nABIIGALPPO.CMECAHJGCKI(lJEPINBBIBB, num);
						nABIIGALPPO.FLPOOIMFOIA(lJEPINBBIBB.BJHIGAPDGBP);
						num = lJEPINBBIBB.BJHIGAPDGBP;
					}
					else
					{
						if (item2.FDAHKFEJPBI == null)
						{
							continue;
						}
						foreach (EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN item3 in item2.FDAHKFEJPBI)
						{
							if (item3 == null)
							{
								continue;
							}
							EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN.MFMHEBGPMBN mFMHEBGPMBN = item3.OCBKOKIHDOB;
							if (mFMHEBGPMBN != EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN.MFMHEBGPMBN.InteractUps)
							{
								continue;
							}
							foreach (DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD item4 in item3.GLNFGFPLICC.PAJKLPOFLFO)
							{
								if (item4.HBFAEFCEEGG != null)
								{
									IOFFLCICJDM iOFFLCICJDM = new IOFFLCICJDM(item4, nABIIGALPPO);
									nABIIGALPPO.CMECAHJGCKI(iOFFLCICJDM, num);
									nABIIGALPPO.FLPOOIMFOIA(iOFFLCICJDM.BJHIGAPDGBP);
									num = iOFFLCICJDM.BJHIGAPDGBP;
								}
								else if (item4.FEEJPOONKEC != null)
								{
									NBKHADAHCLO nBKHADAHCLO = new NBKHADAHCLO(item4, nABIIGALPPO);
									nABIIGALPPO.CMECAHJGCKI(nBKHADAHCLO, num);
									nABIIGALPPO.FLPOOIMFOIA(nBKHADAHCLO.BJHIGAPDGBP);
									num = nBKHADAHCLO.BJHIGAPDGBP;
								}
							}
						}
					}
				}
			}
		}
		catch (Exception)
		{
			ICGIBJMKKJL.HCACLDKOOCC("ResponseInteractionPerform 数据错误");
			return;
		}
		foreach (BDMBBEEBBJP item5 in nABIIGALPPO.PEFEKEGHKIN)
		{
			if (item5.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
			{
				if (item5.EECLMFDFDOC.JKHMLMIAGKA != PMGDNBGNODK.Putter && item5.EECLMFDFDOC.JKHMLMIAGKA != PMGDNBGNODK.Door)
				{
					continue;
				}
			}
			else if (item5.EOOGFICNNAN != CCPAMCMKACC.Character)
			{
				continue;
			}
			uint num2 = nABIIGALPPO.JICBBPKPFFC<BHNOALIIEFJ>();
			num = ((num2 == 0) ? nABIIGALPPO.OMAIKMJICLN : num2);
			PKHIECAIAHC lPIFLLLNFCA = new PKHIECAIAHC(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.InteractTo, nABIIGALPPO);
			nABIIGALPPO.CMECAHJGCKI(lPIFLLLNFCA, num);
			new LHNCMKGAFDN(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.InteractTo, nABIIGALPPO).BCAPDAOGDPO();
			break;
		}
		fMLHEMPKNAF.GAFCCNFELEA(nABIIGALPPO);
	}

	public static void EHGKBNJPPHF(BPDMJCEPANF BOPHBKDDLNI, IHFBLBCKPEO PEBIEFNMIGM)
	{
		FMLHEMPKNAF fMLHEMPKNAF = DMAIBPDOCDD.FCFADJCFOJB;
		FMLHEMPKNAF.NABIIGALPPO nABIIGALPPO = new FMLHEMPKNAF.NABIIGALPPO(fMLHEMPKNAF.BLPHMPLFDJN());
		KKJFFMOKOPB lPIFLLLNFCA = new KKJFFMOKOPB(BOPHBKDDLNI, PEBIEFNMIGM, nABIIGALPPO);
		nABIIGALPPO.CMECAHJGCKI(lPIFLLLNFCA);
		fMLHEMPKNAF.GAFCCNFELEA(nABIIGALPPO);
	}

	public static void ACFEBEILPNN(RepeatedField<MKHECBNKFHP> JPNKHDOIHPA)
	{
		FMLHEMPKNAF fMLHEMPKNAF = DMAIBPDOCDD.FCFADJCFOJB;
		FMLHEMPKNAF.NABIIGALPPO nABIIGALPPO = new FMLHEMPKNAF.NABIIGALPPO(fMLHEMPKNAF.BLPHMPLFDJN());
		try
		{
			uint num = nABIIGALPPO.OMAIKMJICLN;
			nABIIGALPPO.FLPOOIMFOIA(num);
			foreach (MKHECBNKFHP item in JPNKHDOIHPA)
			{
				foreach (EFGBCNGCECE item2 in item.GJPPMAPDKKF)
				{
					if (item2.AEHNFHLMEGG != 0)
					{
						LJEPINBBIBB lJEPINBBIBB = new LJEPINBBIBB(item2, nABIIGALPPO);
						nABIIGALPPO.CMECAHJGCKI(lJEPINBBIBB, num);
						nABIIGALPPO.FLPOOIMFOIA(lJEPINBBIBB.BJHIGAPDGBP);
						num = lJEPINBBIBB.BJHIGAPDGBP;
					}
				}
			}
			uint num2 = nABIIGALPPO.JICBBPKPFFC<BHNOALIIEFJ>();
			num = ((num2 == 0) ? 1u : num2);
			PKHIECAIAHC lPIFLLLNFCA = new PKHIECAIAHC(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Perform, nABIIGALPPO);
			nABIIGALPPO.CMECAHJGCKI(lPIFLLLNFCA, num);
		}
		catch (Exception)
		{
			ICGIBJMKKJL.HCACLDKOOCC("ResponseFirePerform 数据错误");
			return;
		}
		new LHNCMKGAFDN(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Perform, nABIIGALPPO).BCAPDAOGDPO();
		fMLHEMPKNAF.GAFCCNFELEA(nABIIGALPPO);
		BADMHDJFNBB.NJDAHKKCOKB.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.RefreshAllTarget));
	}
}
