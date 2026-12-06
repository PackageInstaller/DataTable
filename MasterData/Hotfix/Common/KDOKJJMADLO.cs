using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Battle.Meta;
using GF2.FixedMath;

internal class KDOKJJMADLO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FBMHCHNKCOI
	{
		public int abilityId;

		public KPMGCBPIFBH maker;

		public int[] checkElement;
	}

	public static bool KOJHGFHPFPB(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK EOPHHHPAFNO, int MEEPBPJJGMN, HBOPLFDHFOB IOINIALOHPK)
	{
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK.HOPCCPICEGI(CFGCCPGLHAP.CPPCOEEDEJH(fix64.EADCAHOAADH(fix64.MEKONCAOKFG(NCNLJOAEJGK.LIPKFHHPDOF(IMJEPJKHLDA, EOPHHHPAFNO)), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(MEEPBPJJGMN), fix64.EN2)), MEEPBPJJGMN), default, default, OGIKBKDOLDH: false, 0L);
		}
		if (MEEPBPJJGMN == -1)
		{
			return true;
		}
		return fix64.EADCAHOAADH(fix64.MEKONCAOKFG(NCNLJOAEJGK.LIPKFHHPDOF(IMJEPJKHLDA, EOPHHHPAFNO)), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(MEEPBPJJGMN), fix64.EN2));
	}

	public static bool FEOOLCFNAIE(GPHJIJCPCJP JDFHLANLIOJ, GPHJIJCPCJP PAPJDGEPNMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: stloc 58 (out-of-bounds)*/;
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool ADEMBAHIFGH(int[] KDGILEPLEGG, int JDIOPLGDMBD, HBOPLFDHFOB IOINIALOHPK)
	{
		bool flag = KDGILEPLEGG.Length == 0 || Array.IndexOf(KDGILEPLEGG, JDIOPLGDMBD) >= 0;
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK.HOPCCPICEGI(CFGCCPGLHAP.MIAKEDHJJBI(flag, KDGILEPLEGG, JDIOPLGDMBD), default, default, OGIKBKDOLDH: false, 0L);
		}
		return flag;
	}

	public static bool EJDCIOMHJDG(ulong NCOLMEDOOPD, ulong ECHDFDEMOHA, bool GADHCOLICFC)
	{
		if (NCOLMEDOOPD == 0L)
		{
			return true;
		}
		if (GADHCOLICFC)
		{
			return (ECHDFDEMOHA & NCOLMEDOOPD) != 0;
		}
		return (ECHDFDEMOHA & NCOLMEDOOPD) == NCOLMEDOOPD;
	}

	public static bool LNAPMMLMFLO(ulong NCOLMEDOOPD, ulong NGEMBDAELLJ, ulong COMOPPJNCBP, HBOPLFDHFOB IOINIALOHPK)
	{
		bool flag = NGEMBDAELLJ != 0L && (COMOPPJNCBP & NGEMBDAELLJ) != 0;
		bool flag2 = NCOLMEDOOPD == 0L || (NCOLMEDOOPD & COMOPPJNCBP) == NCOLMEDOOPD;
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK?.HOPCCPICEGI(CFGCCPGLHAP.NEJAGDBHALI(!flag & flag2, NCOLMEDOOPD, NGEMBDAELLJ, COMOPPJNCBP, !flag, flag2), default, default, OGIKBKDOLDH: false, 0L);
		}
		return !flag & flag2;
	}

	public static bool HEABBGJHAGF(int JIGIOFHBNGD, int KNIAOCPGAIF)
	{
		if (JIGIOFHBNGD == 0)
		{
			return true;
		}
		if (KNIAOCPGAIF == 0)
		{
			return false;
		}
		return (KNIAOCPGAIF & JIGIOFHBNGD) == 0;
	}

	[CompilerGenerated]
	internal static bool ELLONHMJOPP(bool GKAGPDMMCAO, int FEEFMPNHIOM, uint? DMIAHMIMDLD, ref FBMHCHNKCOI P_3)
	{
		uint gHOANJEJADK = (uint)(((int?)DMIAHMIMDLD) ?? P_3.abilityId);
		int num = P_3.maker.MDPENPANJOF(gHOANJEJADK, FEEFMPNHIOM, HMHJGGHPKBG: false, NMEFCOJNBKG: false);
		if (num == 31)
		{
			if (GKAGPDMMCAO)
			{
				return false;
			}
			return true;
		}
		return P_3.checkElement.IFJABGMAMOB(num);
	}

	public static bool OBEFKIMJDJH(INNEPKDCCGK LBAGFFMFJLC, KPMGCBPIFBH PLKKMOJMPPO, int CPGODOAFLFF, int[] KNCEFAMLKCG, int EDGMAOHCCPL = 0, uint? PPGLFNFBBNG = null, IReadOnlyList<uint> HFKDHIMHPMC = null)
	{
		FBMHCHNKCOI fBMHCHNKCOI = default;
		fBMHCHNKCOI.abilityId = CPGODOAFLFF;
		fBMHCHNKCOI.maker = PLKKMOJMPPO;
		fBMHCHNKCOI.checkElement = KNCEFAMLKCG;
		if (fBMHCHNKCOI.checkElement.Length == 0 || fBMHCHNKCOI.checkElement.IFJABGMAMOB(-1))
		{
			return true;
		}
		bool gKAGPDMMCAO = true;
		int[] array = fBMHCHNKCOI.checkElement;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != 0)
			{
				gKAGPDMMCAO = false;
				break;
			}
		}
		if (HFKDHIMHPMC != null)
		{
			if (!PPGLFNFBBNG.HasValue && ELLONHMJOPP(gKAGPDMMCAO, -1, null, ref fBMHCHNKCOI))
			{
				return true;
			}
			foreach (uint item in HFKDHIMHPMC)
			{
				if (ELLONHMJOPP(gKAGPDMMCAO, -1, item, ref fBMHCHNKCOI))
				{
					return true;
				}
			}
			return false;
		}
		if (EDGMAOHCCPL == 0)
		{
			return ELLONHMJOPP(gKAGPDMMCAO, -1, null, ref fBMHCHNKCOI);
		}
		if (PPGLFNFBBNG.HasValue)
		{
			int fEEFMPNHIOM = LKPKEOCIFAI.FHDAGNCLMFK(PPGLFNFBBNG.Value).JMPIFFCAGBG;
			return ELLONHMJOPP(gKAGPDMMCAO, fEEFMPNHIOM, null, ref fBMHCHNKCOI);
		}
		PHFDIKEIGAG pHFDIKEIGAG = ((JHIPCCLDIPC)LBAGFFMFJLC.EDAKGPGPHHA)?.AGPDMHOLDNP.NMMAGBEGGEE(EDGMAOHCCPL);
		int fEEFMPNHIOM2 = ((pHFDIKEIGAG != null && pHFDIKEIGAG.AMINFGHOFIJ != 0) ? LKPKEOCIFAI.FHDAGNCLMFK(pHFDIKEIGAG.AMINFGHOFIJ).JMPIFFCAGBG : (-1));
		return ELLONHMJOPP(gKAGPDMMCAO, fEEFMPNHIOM2, null, ref fBMHCHNKCOI);
	}

	public static bool OBEFKIMJDJH(INNEPKDCCGK LBAGFFMFJLC, KPMGCBPIFBH PLKKMOJMPPO, int CPGODOAFLFF, int KNCEFAMLKCG, int EDGMAOHCCPL = 0)
	{
		if (KNCEFAMLKCG == -1)
		{
			return true;
		}
		if (EDGMAOHCCPL == 0)
		{
			return PLKKMOJMPPO.MDPENPANJOF((uint)CPGODOAFLFF, -1, HMHJGGHPKBG: false, NMEFCOJNBKG: false) == KNCEFAMLKCG;
		}
		PHFDIKEIGAG pHFDIKEIGAG = ((JHIPCCLDIPC)LBAGFFMFJLC.EDAKGPGPHHA)?.AGPDMHOLDNP.NMMAGBEGGEE(EDGMAOHCCPL);
		int fFEPINLCAOM = ((pHFDIKEIGAG != null && pHFDIKEIGAG.AMINFGHOFIJ != 0) ? LKPKEOCIFAI.FHDAGNCLMFK(pHFDIKEIGAG.AMINFGHOFIJ).JMPIFFCAGBG : (-1));
		return PLKKMOJMPPO.MDPENPANJOF((uint)CPGODOAFLFF, fFEPINLCAOM, HMHJGGHPKBG: false, NMEFCOJNBKG: false) == KNCEFAMLKCG;
	}

	public static bool EJDCIOMHJDG(ulong NCOLMEDOOPD, bool GOMDKPABACK, ulong GMFFBDCOGMB, bool ONBJPAFHHFI, ulong ECHDFDEMOHA, HBOPLFDHFOB IOINIALOHPK)
	{
		bool flag = NAMCFLJOLBG(GMFFBDCOGMB, ECHDFDEMOHA, ONBJPAFHHFI);
		bool flag2 = EJDCIOMHJDG(NCOLMEDOOPD, ECHDFDEMOHA, GOMDKPABACK);
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK.HOPCCPICEGI(CFGCCPGLHAP.BFFIMIKJCIG(!flag & flag2, !flag, flag2, GMFFBDCOGMB, NCOLMEDOOPD, ECHDFDEMOHA), default, default, OGIKBKDOLDH: false, 0L);
		}
		return !flag & flag2;
	}

	public static bool HLKJBGGBBEJ(int JIGIOFHBNGD, int KNIAOCPGAIF)
	{
		switch (JIGIOFHBNGD)
		{
		case -1:
			return KNIAOCPGAIF == 0;
		case 0:
			return true;
		default:
			if (KNIAOCPGAIF == 0)
			{
				return false;
			}
			return (KNIAOCPGAIF & JIGIOFHBNGD) == KNIAOCPGAIF;
		}
	}

	public static bool PMAPAFDEJGA(IList<int> JEFINDNIMDD, int KHGACEFCKDF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public static bool DPBFNGGBJEE(INNEPKDCCGK LBAGFFMFJLC, Unique BMIODOCHPJF, Unique EINHMLNLKGM, BEEDDMEKHHE LOPEIHIGCJM, int HNMGCEBPIAK)
	{
		if (LOPEIHIGCJM == BEEDDMEKHHE.Pass)
		{
			return true;
		}
		JHIPCCLDIPC jHIPCCLDIPC = ((MHDJPFEIAKO)LBAGFFMFJLC).JEMNLBHCIAK;
		KPMGCBPIFBH kPMGCBPIFBH = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(BMIODOCHPJF);
		KPMGCBPIFBH kPMGCBPIFBH2 = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(EINHMLNLKGM);
		HBOPLFDHFOB hBOPLFDHFOB = LBAGFFMFJLC.NKGFNBPBCGI<HBOPLFDHFOB>();
		if (!KGPIBIMPGLE(LBAGFFMFJLC, kPMGCBPIFBH2, kPMGCBPIFBH, LOPEIHIGCJM, HNMGCEBPIAK, HIGPAJFOCOB.Receiver))
		{
			return false;
		}
		bool flag = JJLFGJNEKKG(LBAGFFMFJLC, LOPEIHIGCJM, kPMGCBPIFBH, EINHMLNLKGM, null, kPMGCBPIFBH.HPMLIOLJFFH, kPMGCBPIFBH2.HPMLIOLJFFH);
		bool flag2 = NHJBCGPOGEC(kPMGCBPIFBH2, kPMGCBPIFBH, HNMGCEBPIAK);
		if (hBOPLFDHFOB != null && hBOPLFDHFOB.JEKKLONAJKK)
		{
			hBOPLFDHFOB.HOPCCPICEGI(CFGCCPGLHAP.JJBOHJKFLOF(flag & flag2, flag2, flag, BMIODOCHPJF, EINHMLNLKGM, "承受者", HNMGCEBPIAK, (long)kPMGCBPIFBH.HPMLIOLJFFH), default, default, OGIKBKDOLDH: false, 0L);
		}
		return flag & flag2;
	}

	public static bool JENFJMOMDJO(EBHEIOBDAML CKCJLGOJDAM, EBHEIOBDAML NDBBLKBJIHP, HBOPLFDHFOB EDEGAHEJLAF)
	{
		bool flag = false;
		if (CKCJLGOJDAM != EBHEIOBDAML.None)
		{
			flag = (CKCJLGOJDAM & NDBBLKBJIHP) != NDBBLKBJIHP;
			if (EDEGAHEJLAF.JEKKLONAJKK)
			{
				EDEGAHEJLAF.HOPCCPICEGI($"[忽略伤害类型检测] 结果:{!flag} 忽略类型:{CNCNIMPHOAM.HEFIFNGIAHC(CKCJLGOJDAM)} 检测类型:{NDBBLKBJIHP.AOGICOKKCMM()}", default, default, OGIKBKDOLDH: false, 0L);
			}
		}
		return flag;
	}

	public static bool EHFJKCBMCHC(IList<int> PCPDHBHGDJD, int FIJKBPEJJIO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public static bool NAMCFLJOLBG(ulong NCOLMEDOOPD, ulong ECHDFDEMOHA, bool GADHCOLICFC)
	{
		if (NCOLMEDOOPD == 0L)
		{
			return false;
		}
		if (GADHCOLICFC)
		{
			return (ECHDFDEMOHA & NCOLMEDOOPD) != 0;
		}
		return (ECHDFDEMOHA & NCOLMEDOOPD) == NCOLMEDOOPD;
	}

	public static bool PAKBBLCLEGK(int HIIBMOPEOBI, int JDIOPLGDMBD, HBOPLFDHFOB IOINIALOHPK)
	{
		if (HIIBMOPEOBI == 0)
		{
			return true;
		}
		NBIJMFMOKDC dataById = LKPKEOCIFAI.EHCEKFPMFGO.GetDataById(HIIBMOPEOBI);
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK?.HOPCCPICEGI(CFGCCPGLHAP.LCLGPFAICMI(dataById.MFDKMONHEBG.Contains((uint)JDIOPLGDMBD), JDIOPLGDMBD, HIIBMOPEOBI), default, default, OGIKBKDOLDH: false, 0L);
		}
		if (dataById == null || dataById.MFDKMONHEBG.Contains((uint)JDIOPLGDMBD))
		{
			return true;
		}
		return false;
	}

	public static bool DEHMLGONCKC(string IGEGCDMAOOP, int IONBJICFPDJ, int DDEPHOMPICB)
	{
		bool flag = false;
		if (IGEGCDMAOOP == "")
		{
			return true;
		}
		if (DDEPHOMPICB > 0)
		{
			return IONBJICFPDJ >= DDEPHOMPICB;
		}
		if (DDEPHOMPICB < 0)
		{
			return IONBJICFPDJ <= Math.Abs(DDEPHOMPICB);
		}
		return IONBJICFPDJ == 0;
	}

	internal static bool NHJBCGPOGEC(KPMGCBPIFBH AGFOOEIJDHF, KPMGCBPIFBH JILDMOAHKOH, int NOAFIFBGIOI, int MMNMDBMPGAN = 0)
	{
		return CNCNIMPHOAM.NHJBCGPOGEC(AGFOOEIJDHF.EDAKGPGPHHA.BMEPLLHOOAJ, AGFOOEIJDHF, JILDMOAHKOH, NOAFIFBGIOI, MMNMDBMPGAN);
	}

	public static bool KEBEHIJIKPM(int CNAFPCELDLN, int MEEPBPJJGMN, int ENPNIEMFOMP)
	{
		if (CNAFPCELDLN == 0)
		{
			return true;
		}
		return ENPNIEMFOMP switch
		{
			0 => MEEPBPJJGMN < CNAFPCELDLN, 
			1 => MEEPBPJJGMN <= CNAFPCELDLN, 
			2 => MEEPBPJJGMN == CNAFPCELDLN, 
			3 => MEEPBPJJGMN >= CNAFPCELDLN, 
			4 => MEEPBPJJGMN > CNAFPCELDLN, 
			_ => true, 
		};
	}

	public static bool JJLFGJNEKKG(INNEPKDCCGK LBAGFFMFJLC, BEEDDMEKHHE GJGAFAIKJLF, KPMGCBPIFBH CIJIPMLGPGM, Unique EINHMLNLKGM, List<Unique> CBKHIFCFKFF, StageSide IEBHPHLGAOB, StageSide GONFGIAADPJ)
	{
		if (GJGAFAIKJLF == BEEDDMEKHHE.Pass || GJGAFAIKJLF == BEEDDMEKHHE.Any)
		{
			return true;
		}
		Unique nEBKGLLPBPC = CIJIPMLGPGM.LHDLJFHBFHA;
		switch (GJGAFAIKJLF)
		{
		case BEEDDMEKHHE.Self:
			return Unique.DPCKPIFHMEG(nEBKGLLPBPC, EINHMLNLKGM);
		case BEEDDMEKHHE.SelfAndSummons:
			if (Unique.DPCKPIFHMEG(nEBKGLLPBPC, EINHMLNLKGM))
			{
				return true;
			}
			if (CBKHIFCFKFF.Count == 0)
			{
				return false;
			}
			foreach (Unique item in CBKHIFCFKFF)
			{
				if (Unique.DPCKPIFHMEG(nEBKGLLPBPC, item))
				{
					return true;
				}
			}
			return false;
		case BEEDDMEKHHE.Ally:
			if (FEIGEFKHBMM.KNHLHBEEDKK(IEBHPHLGAOB, GONFGIAADPJ))
			{
				return Unique.IBNIKKECHNI(nEBKGLLPBPC, EINHMLNLKGM);
			}
			return false;
		case BEEDDMEKHHE.Enemy:
			if (FEIGEFKHBMM.OOGGGLJHJKG(IEBHPHLGAOB, GONFGIAADPJ))
			{
				return !CIJIPMLGPGM.OCKGAKBIJOF<KJCEHJEJOJI>();
			}
			return false;
		case BEEDDMEKHHE.Trap:
			return CIJIPMLGPGM.OCKGAKBIJOF<KJCEHJEJOJI>();
		case BEEDDMEKHHE.Cover:
			return CIJIPMLGPGM.OCKGAKBIJOF<BJCONBOLNOE>();
		default:
			return true;
		}
	}

	public static bool BHEIAGJLFAG(int DBIMMPGALOB, int EEACDFOAMLI)
	{
		return EEACDFOAMLI switch
		{
			0 => true, 
			1 => DBIMMPGALOB != 3, 
			2 => DBIMMPGALOB == 3, 
			_ => false, 
		};
	}

	public static bool KNFCIJBJMFL(INNEPKDCCGK LBAGFFMFJLC, Unique NCALDPEMNAK, Unique EINHMLNLKGM, BEEDDMEKHHE NMIHGKNHOFD, int AFPOHCGKEED, long OGBCMHDKJJH = 0L)
	{
		JHIPCCLDIPC jHIPCCLDIPC = ((MHDJPFEIAKO)LBAGFFMFJLC).JEMNLBHCIAK;
		KPMGCBPIFBH kPMGCBPIFBH = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(NCALDPEMNAK);
		KPMGCBPIFBH kPMGCBPIFBH2 = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(EINHMLNLKGM);
		HBOPLFDHFOB hBOPLFDHFOB = LBAGFFMFJLC.NKGFNBPBCGI<HBOPLFDHFOB>();
		if (hBOPLFDHFOB != null && hBOPLFDHFOB.JEKKLONAJKK)
		{
			bool flag = JJLFGJNEKKG(LBAGFFMFJLC, NMIHGKNHOFD, kPMGCBPIFBH, EINHMLNLKGM, null, kPMGCBPIFBH.HPMLIOLJFFH, kPMGCBPIFBH2.HPMLIOLJFFH);
			bool flag2 = NHJBCGPOGEC(kPMGCBPIFBH2, kPMGCBPIFBH, AFPOHCGKEED);
			hBOPLFDHFOB.HOPCCPICEGI(CFGCCPGLHAP.JJBOHJKFLOF(flag & flag2, flag2, flag, NCALDPEMNAK, EINHMLNLKGM, "触发者", AFPOHCGKEED, (long)kPMGCBPIFBH.HPMLIOLJFFH), default, default, OGIKBKDOLDH: false, 0L);
			if (!flag || !flag2)
			{
				return false;
			}
		}
		else
		{
			if (!JJLFGJNEKKG(LBAGFFMFJLC, NMIHGKNHOFD, kPMGCBPIFBH, EINHMLNLKGM, null, kPMGCBPIFBH.HPMLIOLJFFH, kPMGCBPIFBH2.HPMLIOLJFFH))
			{
				return false;
			}
			if (!NHJBCGPOGEC(kPMGCBPIFBH2, kPMGCBPIFBH, AFPOHCGKEED))
			{
				return false;
			}
		}
		bool flag3 = false;
		if (kPMGCBPIFBH.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB) && AAKDAINNPBB.LCJGEJKPIFD.FHMCEHHFFJF)
		{
			HOOKCBGHHLC hOOKCBGHHLC = ((OGBCMHDKJJH == 0L) ? null : LKPKEOCIFAI.LIHJCAMGELB.GetDataById(OGBCMHDKJJH, ignoreEmpty: true));
			if (hOOKCBGHHLC == null || hOOKCBGHHLC.IEDAMFHPGFC == 0)
			{
				flag3 = FEIGEFKHBMM.PGLIHOCDCLO(kPMGCBPIFBH2, kPMGCBPIFBH);
			}
		}
		return !flag3;
	}

	public static bool EJDCIOMHJDG(ulong NCOLMEDOOPD, ulong GMFFBDCOGMB, ulong ECHDFDEMOHA, HBOPLFDHFOB IOINIALOHPK)
	{
		bool flag = GMFFBDCOGMB != 0L && (ECHDFDEMOHA & GMFFBDCOGMB) == GMFFBDCOGMB;
		bool flag2 = NCOLMEDOOPD == 0L || (ECHDFDEMOHA & NCOLMEDOOPD) == NCOLMEDOOPD;
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK.HOPCCPICEGI(CFGCCPGLHAP.BFFIMIKJCIG(!flag & flag2, !flag, flag2, GMFFBDCOGMB, NCOLMEDOOPD, ECHDFDEMOHA), default, default, OGIKBKDOLDH: false, 0L);
		}
		return !flag & flag2;
	}

	public static bool ADEMBAHIFGH(int[] KDGILEPLEGG, int[] OOLLNFJKLBJ, int JDIOPLGDMBD, HBOPLFDHFOB IOINIALOHPK)
	{
		bool flag = KDGILEPLEGG.Length == 0 || Array.IndexOf(KDGILEPLEGG, JDIOPLGDMBD) >= 0;
		bool flag2 = OOLLNFJKLBJ.Length != 0 && Array.IndexOf(OOLLNFJKLBJ, JDIOPLGDMBD) >= 0;
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK.HOPCCPICEGI(CFGCCPGLHAP.MIAKEDHJJBI(flag, KDGILEPLEGG, JDIOPLGDMBD), default, default, OGIKBKDOLDH: false, 0L);
		}
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	public static bool EFDNLLIBEHM(int BNEGHJJGKKJ, int IHCHOJFOAAJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: stloc 58 (out-of-bounds)*/;
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool EILONLODIKM(int[] KDGILEPLEGG, int FIJKBPEJJIO, HBOPLFDHFOB IOINIALOHPK)
	{
		if (IOINIALOHPK != null && IOINIALOHPK.JEKKLONAJKK)
		{
			IOINIALOHPK?.HOPCCPICEGI(CFGCCPGLHAP.BBKFDHKMAMF(KDGILEPLEGG.Length == 0 || KDGILEPLEGG.IFJABGMAMOB(FIJKBPEJJIO), KDGILEPLEGG, FIJKBPEJJIO), default, default, OGIKBKDOLDH: false, 0L);
		}
		if (KDGILEPLEGG.Length != 0)
		{
			return KDGILEPLEGG.IFJABGMAMOB(FIJKBPEJJIO);
		}
		return true;
	}

	public static bool AJPBHAAJINO(int[] OLHGJFCIIMJ, int FEEFMPNHIOM)
	{
		if (OLHGJFCIIMJ.Length == 0)
		{
			return true;
		}
		bool flag = true;
		int[] array = OLHGJFCIIMJ;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != 0)
			{
				flag = false;
				break;
			}
		}
		if (FEEFMPNHIOM == 31)
		{
			if (flag)
			{
				return false;
			}
			return true;
		}
		array = OLHGJFCIIMJ;
		foreach (int num in array)
		{
			if (num == -1 || num == FEEFMPNHIOM)
			{
				return true;
			}
		}
		return false;
	}

	private static bool KGPIBIMPGLE(INNEPKDCCGK LBAGFFMFJLC, KPMGCBPIFBH AGFOOEIJDHF, KPMGCBPIFBH IEELGIJIDAL, BEEDDMEKHHE EIGDNKPHKAF, int MEEPBPJJGMN, HIGPAJFOCOB EPDAEJCAIEM)
	{
		switch (EIGDNKPHKAF)
		{
		case BEEDDMEKHHE.Pass:
		case BEEDDMEKHHE.Self:
		case BEEDDMEKHHE.Ally:
		case BEEDDMEKHHE.Enemy:
		case BEEDDMEKHHE.Any:
		case BEEDDMEKHHE.Cover:
			return true;
		case BEEDDMEKHHE.SelfAndSummons:
			return LMDLALHKIJH(LBAGFFMFJLC, AGFOOEIJDHF, IEELGIJIDAL, EIGDNKPHKAF, MEEPBPJJGMN, EPDAEJCAIEM);
		default:
			return true;
		}
	}

	private static bool LMDLALHKIJH(INNEPKDCCGK LBAGFFMFJLC, KPMGCBPIFBH AGFOOEIJDHF, KPMGCBPIFBH IEELGIJIDAL, BEEDDMEKHHE GJGAFAIKJLF, int HNMGCEBPIAK, HIGPAJFOCOB EPDAEJCAIEM)
	{
		List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		JHIPCCLDIPC jHIPCCLDIPC = ((MHDJPFEIAKO)LBAGFFMFJLC).JEMNLBHCIAK;
		List<KPMGCBPIFBH> list2 = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		jHIPCCLDIPC.IDHPIPJFOED.HAGEEBNENHA(Unique.MEKONCAOKFG(AGFOOEIJDHF.GPNEDNDNELJ), list2);
		foreach (KPMGCBPIFBH item in list2)
		{
			list.Add(item.LHDLJFHBFHA);
		}
		global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list2);
		bool flag = JJLFGJNEKKG(LBAGFFMFJLC, GJGAFAIKJLF, IEELGIJIDAL, Unique.MEKONCAOKFG(AGFOOEIJDHF.GPNEDNDNELJ), list, IEELGIJIDAL.HPMLIOLJFFH, AGFOOEIJDHF.HPMLIOLJFFH);
		bool flag2 = NHJBCGPOGEC(AGFOOEIJDHF, IEELGIJIDAL, HNMGCEBPIAK);
		HBOPLFDHFOB hBOPLFDHFOB = LBAGFFMFJLC.NKGFNBPBCGI<HBOPLFDHFOB>();
		if (hBOPLFDHFOB != null && hBOPLFDHFOB.JEKKLONAJKK)
		{
			string gNNNDOEBKNB = string.Empty;
			switch (EPDAEJCAIEM)
			{
			case HIGPAJFOCOB.Releaser:
				gNNNDOEBKNB = "施法者";
				break;
			case HIGPAJFOCOB.Receiver:
				gNNNDOEBKNB = "承受者";
				break;
			}
			hBOPLFDHFOB.HOPCCPICEGI(CFGCCPGLHAP.KJEHNNNEBGC(flag & flag2, flag2, flag, IEELGIJIDAL.GPNEDNDNELJ, AGFOOEIJDHF.GPNEDNDNELJ, gNNNDOEBKNB, list, HNMGCEBPIAK, (long)IEELGIJIDAL.HPMLIOLJFFH), default, default, OGIKBKDOLDH: false, 0L);
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<Unique>>.ReleaseGlobal(list);
		return flag & flag2;
	}

	public static int NCDNNFCDGKM(INNEPKDCCGK LBAGFFMFJLC, BEEDDMEKHHE GJGAFAIKJLF, Unique EINHMLNLKGM, List<AKMOPIFGKBB> FCCLKAPJDNH, StageSide GONFGIAADPJ)
	{
		int num = 0;
		JHIPCCLDIPC jHIPCCLDIPC = ((MHDJPFEIAKO)LBAGFFMFJLC).JEMNLBHCIAK;
		foreach (AKMOPIFGKBB item in FCCLKAPJDNH)
		{
			if (item.PMNBAHFIOLA())
			{
				KPMGCBPIFBH kPMGCBPIFBH = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(item.BJHIGAPDGBP));
				if (JJLFGJNEKKG(LBAGFFMFJLC, GJGAFAIKJLF, kPMGCBPIFBH, EINHMLNLKGM, null, kPMGCBPIFBH.HPMLIOLJFFH, GONFGIAADPJ))
				{
					num++;
				}
			}
		}
		return num;
	}

	public KDOKJJMADLO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static bool BICFMACDLFH(int NBKFLAIELLL, int EOFDGMDOIBF, List<FIAGOEOCIMH> PGPIOCMCHEL, HBOPLFDHFOB IOINIALOHPK)
	{
		_ = IOINIALOHPK?.JEKKLONAJKK;
		if (NBKFLAIELLL == 0 && EOFDGMDOIBF == 0)
		{
			return true;
		}
		foreach (FIAGOEOCIMH item in PGPIOCMCHEL)
		{
			LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(item.HCLBCJJABAJ);
			if (NBKFLAIELLL == item.HCLBCJJABAJ || (dataById != null && dataById.FODFFADPLDA == EOFDGMDOIBF))
			{
				return true;
			}
		}
		return false;
	}
}
