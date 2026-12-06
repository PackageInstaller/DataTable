using System;
using System.Collections.Generic;
using System.Linq;
using GF2.FixedMath;
using UnityEngine;

public static class BADMHDJFNBB
{
	public static FCIFDACEPBE NJDAHKKCOKB => DMAIBPDOCDD.BPPADJBBEHI?.GFNAAIIAOCK;

	public static bool ENGPKGPNDKN(this BDMBBEEBBJP LHNLBNABPBD, ref List<int> AFGENGNGGDF)
	{
		if (AFGENGNGGDF == null)
		{
			return false;
		}
		AFGENGNGGDF.Clear();
		try
		{
			switch (LHNLBNABPBD.EOOGFICNNAN)
			{
			case CCPAMCMKACC.Monster:
			{
				DDFBCBCFPEC eHOCJDMHENJ = LHNLBNABPBD.BEFNDFPBKPC.EHOCJDMHENJ;
				uint num = eHOCJDMHENJ.ENDIAEJLCGL.First();
				if (LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(num, ignoreEmpty: true) != null)
				{
					int cBLHHMLLKCE = (int)LHNLBNABPBD.BEFNDFPBKPC.CBLHHMLLKCE;
					uint AIGHFDINNGE = eHOCJDMHENJ.DEGIHLKPONG;
					ICHEICDKADB(eHOCJDMHENJ, ref AIGHFDINNGE);
					int PHKIHNGFFMD = 0;
					int DKEAKCEHBDF = 0;
					string LGLIMEGBHON = string.Empty;
					DGAGCDIJHME.AOLHCJJKHBA(new DGAGCDIJHME.ONJMADNODMM
					{
						CBLHHMLLKCE = cBLHHMLLKCE,
						MPNPDDJICHI = (int)num,
						DEGIHLKPONG = (int)AIGHFDINNGE
					}, ref PHKIHNGFFMD, ref DKEAKCEHBDF, out LGLIMEGBHON);
					List<int> collection = DGAGCDIJHME.EOKLMPJCMEM(DKEAKCEHBDF);
					AFGENGNGGDF.AddRange(collection);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("listEnemyDatas 配置有问题找不到{0}", num);
				}
				break;
			}
			case CCPAMCMKACC.Character:
				if (LHNLBNABPBD.BINOPALHLCI)
				{
					PCODPEIDJAH pCODPEIDJAH = FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.DLIOGPHHGBC;
					AFGENGNGGDF.AddRange(FKMFKJHEBJL.BPFEGBLBAOL(pCODPEIDJAH.FCMPFBFIEEH));
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
		return true;
	}

	public static bool EOKDACMJCHI(this BDMBBEEBBJP LHNLBNABPBD, ref List<int> AFGENGNGGDF)
	{
		if (AFGENGNGGDF == null)
		{
			return false;
		}
		AFGENGNGGDF.Clear();
		try
		{
			switch (LHNLBNABPBD.EOOGFICNNAN)
			{
			case CCPAMCMKACC.Monster:
			{
				DDFBCBCFPEC eHOCJDMHENJ = LHNLBNABPBD.BEFNDFPBKPC.EHOCJDMHENJ;
				uint num = eHOCJDMHENJ.ENDIAEJLCGL.First();
				if (LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(num, ignoreEmpty: true) != null)
				{
					uint AIGHFDINNGE = eHOCJDMHENJ.DEGIHLKPONG;
					ICHEICDKADB(eHOCJDMHENJ, ref AIGHFDINNGE);
					int cBLHHMLLKCE = (int)LHNLBNABPBD.BEFNDFPBKPC.CBLHHMLLKCE;
					int PHKIHNGFFMD = 0;
					int DKEAKCEHBDF = 0;
					string LGLIMEGBHON = string.Empty;
					DGAGCDIJHME.AOLHCJJKHBA(new DGAGCDIJHME.ONJMADNODMM
					{
						CBLHHMLLKCE = cBLHHMLLKCE,
						MPNPDDJICHI = (int)num,
						DEGIHLKPONG = (int)AIGHFDINNGE
					}, ref PHKIHNGFFMD, ref DKEAKCEHBDF, out LGLIMEGBHON);
					List<int> collection = FKMFKJHEBJL.IPPGDILDPGC(PHKIHNGFFMD);
					AFGENGNGGDF.AddRange(collection);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("listEnemyDatas 配置有问题找不到{0}", num);
				}
				break;
			}
			case CCPAMCMKACC.Character:
				if (LHNLBNABPBD.BINOPALHLCI)
				{
					PCODPEIDJAH pCODPEIDJAH = FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.DLIOGPHHGBC;
					AFGENGNGGDF.AddRange(FKMFKJHEBJL.IPPGDILDPGC(pCODPEIDJAH.PEMGFIPJFAB));
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
		return true;
	}

	public static bool IOCBFKLHFKH(BDMBBEEBBJP NDAJIJLLPDN, BDMBBEEBBJP IEELGIJIDAL)
	{
		if (NDAJIJLLPDN == null || IEELGIJIDAL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"attacker  = {NDAJIJLLPDN}  target = {IEELGIJIDAL}");
			return false;
		}
		if (GJGPDDAFGEK.JKLDDACAEPH())
		{
			try
			{
				DzMonoDebugBase<DebugDzGridTools>.IMEHFOJFKKB.DzAttackLine.GPLDGPCNDPJ(NDAJIJLLPDN, IEELGIJIDAL);
				DzMonoDebugBase<DebugDzGridTools>.IMEHFOJFKKB.DzLockAimingLine.EKGGPBPPPPH(NDAJIJLLPDN, IEELGIJIDAL);
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		int nLHDMGLBEKL = NDAJIJLLPDN.COAJIAIFHLN.FINOKJAEFKI;
		int aENBBFKLAPH = IEELGIJIDAL.COAJIAIFHLN.FINOKJAEFKI;
		fixV3 fixV4 = IPDOOONLBFL.IILDIJMPOJF(NDAJIJLLPDN.COAJIAIFHLN.OPADFCOKLIM);
		fixV3 fixV5 = IPDOOONLBFL.IILDIJMPOJF(IEELGIJIDAL.COAJIAIFHLN.OPADFCOKLIM);
		if (DKJAJHIHMBN.FGJNBACNLCJ(fixV5.x.MOKLNBFLMFP(), fixV5.z.MOKLNBFLMFP(), fixV4.x.MOKLNBFLMFP(), fixV4.z.MOKLNBFLMFP(), aENBBFKLAPH, nLHDMGLBEKL, out var CLJAGNNBCDP))
		{
			return false;
		}
		if (CLJAGNNBCDP <= LKPKEOCIFAI.FNDKCHDODEH.LHKEMAEGNBF)
		{
			return CLJAGNNBCDP >= 0;
		}
		return false;
	}

	public static bool HKIKDMDEPNM(this BDMBBEEBBJP LHNLBNABPBD)
	{
		return LHNLBNABPBD.EOOGFICNNAN == CCPAMCMKACC.InteractObj;
	}

	public static bool EBJCFCICKLL(this HBNAENDIDKG FMMAKAFCODO, HGMCBKNLAEM BIHKLBCJIJH)
	{
		if (FMMAKAFCODO == null)
		{
			return false;
		}
		if (FMMAKAFCODO.JLDINKFOIDK != 2)
		{
			return false;
		}
		if (BIHKLBCJIJH == null)
		{
			return false;
		}
		return true;
	}

	public static StageSide NGNJMLIIABL(this BDMBBEEBBJP LHNLBNABPBD)
	{
		switch (LHNLBNABPBD.EOOGFICNNAN)
		{
		case CCPAMCMKACC.Car:
			return StageSide.Player1;
		case CCPAMCMKACC.Character:
			if (!LHNLBNABPBD.BINOPALHLCI)
			{
				return StageSide.Player2;
			}
			return StageSide.Player1;
		case CCPAMCMKACC.Monster:
			return StageSide.Player2;
		case CCPAMCMKACC.InteractObj:
			return StageSide.Player2;
		default:
			return StageSide.NAN;
		}
	}

	public static float EAPLGEOICCM(Vector3 KJHBGFCCFCE)
	{
		//IL_0008: Invalid comparison between Unknown and I8
		if ((nint)6 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_000a: Stack underflow*/ > (long)checked((ulong)/*Error near IL_0008: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Invalid branch target*/;
	}

	public static bool BBHHJIBBKEH(this BDMBBEEBBJP LHNLBNABPBD)
	{
		CCPAMCMKACC cCPAMCMKACC = LHNLBNABPBD.EOOGFICNNAN;
		if ((uint)(cCPAMCMKACC - 1) <= 2u)
		{
			return true;
		}
		return false;
	}

	public static bool CJBMJJNCALG(BDMBBEEBBJP NDAJIJLLPDN, BDMBBEEBBJP IEELGIJIDAL)
	{
		if (NDAJIJLLPDN == null || IEELGIJIDAL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"attacker  = {NDAJIJLLPDN}  target = {IEELGIJIDAL}");
			return false;
		}
		int aENBBFKLAPH = IEELGIJIDAL.COAJIAIFHLN.FINOKJAEFKI;
		int nLHDMGLBEKL = NDAJIJLLPDN.COAJIAIFHLN.FINOKJAEFKI;
		fixV3 fixV4 = IPDOOONLBFL.IILDIJMPOJF(NDAJIJLLPDN.COAJIAIFHLN.OPADFCOKLIM);
		fixV3 fixV5 = IPDOOONLBFL.IILDIJMPOJF(IEELGIJIDAL.COAJIAIFHLN.OPADFCOKLIM);
		if (DKJAJHIHMBN.FEHIBCHLMFN(fixV5.x.MOKLNBFLMFP(), fixV5.z.MOKLNBFLMFP(), fixV4.x.MOKLNBFLMFP(), fixV4.z.MOKLNBFLMFP(), aENBBFKLAPH, nLHDMGLBEKL))
		{
			return false;
		}
		return true;
	}

	public static KLFLCLAAAAC OLGJBGFCDGK(this BDMBBEEBBJP LHNLBNABPBD)
	{
		return LHNLBNABPBD.EOOGFICNNAN switch
		{
			CCPAMCMKACC.Character => KLFLCLAAAAC.eGun, 
			CCPAMCMKACC.Monster => KLFLCLAAAAC.eEnemy, 
			CCPAMCMKACC.InteractObj => KLFLCLAAAAC.eInteraction, 
			_ => KLFLCLAAAAC.eInteraction, 
		};
	}

	private static void ICHEICDKADB(DDFBCBCFPEC DJNJNOJJDFF, ref uint AIGHFDINNGE)
	{
		HJLKILHKHLP hJLKILHKHLP = DMAIBPDOCDD.BNNAOFANOEO;
		if (hJLKILHKHLP != null && hJLKILHKHLP.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic)
		{
			uint num = DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO;
			KILFIHGDDBN dataById = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(num);
			if (dataById != null)
			{
				AIGHFDINNGE = OEDHFKOHAFO.DELGOMJCOHO.ICHEICDKADB(DJNJNOJJDFF, dataById);
			}
		}
	}

	public static bool EBJCFCICKLL(this BDMBBEEBBJP LHNLBNABPBD, HGMCBKNLAEM BIHKLBCJIJH)
	{
		return LHNLBNABPBD.KDNGOJBGBPC.CINJEKNFILK.EBJCFCICKLL(BIHKLBCJIJH);
	}

	public static bool AIPDJMCNPCP(this BDMBBEEBBJP LHNLBNABPBD, bool LALJFCMIAOO = true)
	{
		if (NJDAHKKCOKB.AGKLHECLKBL == null)
		{
			return false;
		}
		if (NJDAHKKCOKB.AGKLHECLKBL.KGEIICEKNJL == null)
		{
			return false;
		}
		return NJDAHKKCOKB.AGKLHECLKBL.KGEIICEKNJL.AIPDJMCNPCP(LHNLBNABPBD.IICBBKPDMIA, LALJFCMIAOO);
	}

	public static bool PDCEKHJIOLE(this BDMBBEEBBJP LHNLBNABPBD)
	{
		CCPAMCMKACC cCPAMCMKACC = LHNLBNABPBD.EOOGFICNNAN;
		if ((uint)(cCPAMCMKACC - 1) <= 2u)
		{
			return true;
		}
		return false;
	}

	public static string IJEFPPKCEFG(this BDMBBEEBBJP LHNLBNABPBD)
	{
		return LHNLBNABPBD.EOOGFICNNAN switch
		{
			CCPAMCMKACC.Character => JPKBLHJDOAI.MEKONCAOKFG(FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.DLIOGPHHGBC.LOFOELMBDBM), 
			CCPAMCMKACC.Monster => LHNLBNABPBD.BEFNDFPBKPC.EEAABNAGLBH, 
			CCPAMCMKACC.Car => "运载车", 
			CCPAMCMKACC.InteractObj => JPKBLHJDOAI.MEKONCAOKFG(LHNLBNABPBD.EECLMFDFDOC.NMDDKOLKCLD.LOFOELMBDBM), 
			_ => "", 
		};
	}

	public static bool DJLGJDDECME(this BDMBBEEBBJP LHNLBNABPBD)
	{
		CCPAMCMKACC cCPAMCMKACC = LHNLBNABPBD.EOOGFICNNAN;
		if ((uint)(cCPAMCMKACC - 1) <= 2u)
		{
			return true;
		}
		return false;
	}
}
