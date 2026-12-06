using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Battle.Meta;

internal class MDLBDIEDHPB : AGJJAJMOEEO, ADBLGNPIBCJ
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LOABFEKHOPH
	{
		public JHIPCCLDIPC directField;

		public NNIKMFOMKFC team;

		public MDLBDIEDHPB _003C_003E4__this;

		public KPMGCBPIFBH casterObj;

		public HOOKCBGHHLC skillData;
	}

	private JHIPCCLDIPC MLIILGAIONG;

	private LAEBHMIKPNN ICMHLHAMOJC => MLIILGAIONG.APKALADMIMI;

	public KBLFOGPEFLC BDNCCGOIHMP(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new KBLFOGPEFLC
		{
			MLIILGAIONG = MLJAAIOBKGA.DCNPFJFDNCK(MLIILGAIONG)
		};
	}

	public void LPGHBBNLIFA(JHIPCCLDIPC JGKAHBPHPFO)
	{
		MLIILGAIONG = JGKAHBPHPFO;
	}

	private bool NPCKAGKEOAE(EGIAOLOPOLM JDACDOLJDBL, CPIIJIOFBAD FJIJPJEHALB)
	{
		if (!(FJIJPJEHALB is FBIMBJDBHBO { JOOHDGDGHLM: var pHFDIKEIGAG } fBIMBJDBHBO))
		{
			return false;
		}
		Unique hDNOFLPMLOE = pHFDIKEIGAG.HDNOFLPMLOE;
		if (hDNOFLPMLOE.Type != 23)
		{
			return false;
		}
		if (!DFPFNAFCLJD(JDACDOLJDBL, fBIMBJDBHBO, out var AGNAEJFMOGM, out var NAEMNHBEEAM))
		{
			return false;
		}
		if (AGNAEJFMOGM != null && NAEMNHBEEAM != null)
		{
			PHFDIKEIGAG pHFDIKEIGAG2 = fBIMBJDBHBO.JOOHDGDGHLM;
			pHFDIKEIGAG2.LIFDJHMDDOM = new AKMOPIFGKBB(NAEMNHBEEAM);
			pHFDIKEIGAG2.HJPHKMOCNFH = pHFDIKEIGAG2.LIFDJHMDDOM.KBNJAIBEBMC(MLIILGAIONG);
			if (fBIMBJDBHBO is NHMKJLGGIOL nHMKJLGGIOL)
			{
				nHMKJLGGIOL.LPGHBBNLIFA(AGNAEJFMOGM.EMLACPILNKI(), pHFDIKEIGAG2);
			}
			if (AGNAEJFMOGM != MLIILGAIONG)
			{
				GIFMHDJCJCJ gIFMHDJCJCJ = global::CBJBMMNFNCJ<GIFMHDJCJCJ>.BPNNBLKPKGL();
				gIFMHDJCJCJ.LPGHBBNLIFA(MLIILGAIONG.EMLACPILNKI());
				MLIILGAIONG.PFKJGHBJFAP.OLGAANGGCMK(gIFMHDJCJCJ);
			}
			AGNAEJFMOGM.PFKJGHBJFAP.OLGAANGGCMK(fBIMBJDBHBO);
		}
		else
		{
			MLIILGAIONG.FDEDCICJEHF.AIBANLGPMHI(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.Log_Msg_Buff_Cast_Skill_Failed), JDACDOLJDBL, pHFDIKEIGAG.NKFBKHOICID, GBJOKLPDHPE.SupportUnFoundTargetField);
		}
		return true;
	}

	[CompilerGenerated]
	private bool NDBDMIEFNKI(JHIPCCLDIPC GEEBFGDCDCK, out KPMGCBPIFBH LFLCEFPOIIO, bool EBJAHEAEODG, ref LOABFEKHOPH P_3)
	{
		LFLCEFPOIIO = null;
		if (GEEBFGDCDCK == P_3.directField && !EBJAHEAEODG)
		{
			return false;
		}
		if (GEEBFGDCDCK.OKDJILPKGKL > P_3.team.KJPJCLPDAMB)
		{
			return false;
		}
		LFLCEFPOIIO = JNEIKJDCHDA(GEEBFGDCDCK, P_3.casterObj, P_3.skillData);
		return LFLCEFPOIIO != null;
	}

	public MDLBDIEDHPB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BDNCCGOIHMP(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected void KDDHKNKGMEJ(in KBLFOGPEFLC DJHAHDLDIBL, EEOOCJKKFLF MLJAAIOBKGA)
	{
		MLIILGAIONG = MLJAAIOBKGA.DIIELFEDCEA<JHIPCCLDIPC>(DJHAHDLDIBL.MLIILGAIONG);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.OHBIFCKAMBO(MLIILGAIONG);
		MLIILGAIONG = null;
	}

	private KPMGCBPIFBH JNEIKJDCHDA(JHIPCCLDIPC JGKAHBPHPFO, KPMGCBPIFBH PJNLBGCELOM, HOOKCBGHHLC LKALAAJENMF)
	{
		StageSide eCPLMNIMDGH = PJNLBGCELOM.HPMLIOLJFFH;
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		HLPFMODOINK hLPFMODOINK = (HLPFMODOINK)LKALAAJENMF.IGPFKLFJLLB;
		if ((hLPFMODOINK & HLPFMODOINK.Self) != 0)
		{
			list.Add(PJNLBGCELOM);
		}
		else if ((hLPFMODOINK & HLPFMODOINK.Enemy) != 0)
		{
			StageSide jHFANBOIACB = FEIGEFKHBMM.GIDOKNDIBFL(eCPLMNIMDGH);
			JGKAHBPHPFO.IDHPIPJFOED.AFMOPCJIFLJ(jHFANBOIACB, list, (KPMGCBPIFBH obj) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
			});
		}
		else if ((hLPFMODOINK & HLPFMODOINK.Teammate) != 0)
		{
			StageSide jHFANBOIACB2 = FEIGEFKHBMM.HJFNNPONCIM(eCPLMNIMDGH);
			JGKAHBPHPFO.IDHPIPJFOED.AFMOPCJIFLJ(jHFANBOIACB2, list, (KPMGCBPIFBH obj) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
			});
		}
		bool flag = list.Count > 0;
		KPMGCBPIFBH result = null;
		if (flag)
		{
			result = ((list.Count != 1) ? list.get_Item(MLIILGAIONG.HPDKHEDKEFP.MCHDLFOLIFB(0, list.Count - 1)) : list.get_Item(0));
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return result;
	}

	public void AHOKLBOFDMO(EGIAOLOPOLM JDACDOLJDBL, CPIIJIOFBAD FJIJPJEHALB)
	{
		if (!NPCKAGKEOAE(JDACDOLJDBL, FJIJPJEHALB))
		{
			MLIILGAIONG.PFKJGHBJFAP.OLGAANGGCMK(FJIJPJEHALB);
		}
	}

	public bool EGLEMNBOMHO(EGIAOLOPOLM JDACDOLJDBL, CGDNCFOLPIG DEKFPGKMALC)
	{
		if (JDACDOLJDBL.AHAEDOHAKAD.Type != 23)
		{
			return false;
		}
		JDACDOLJDBL.GIHKAGKCKEL.CIDMEPDFGNC(out KLAMDHJEEBM AAKDAINNPBB);
		NNIKMFOMKFC nNIKMFOMKFC = AAKDAINNPBB?.AJDFAJCNBBD(DEKFPGKMALC.IMMLAELBCLA);
		if (nNIKMFOMKFC == null)
		{
			return false;
		}
		return true;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<KBLFOGPEFLC>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	private bool DFPFNAFCLJD(EGIAOLOPOLM JDACDOLJDBL, FBIMBJDBHBO KBKNOMFHCDL, out JHIPCCLDIPC AGNAEJFMOGM, out KPMGCBPIFBH NAEMNHBEEAM)
	{
		LOABFEKHOPH lOABFEKHOPH = default;
		lOABFEKHOPH._003C_003E4__this = this;
		AGNAEJFMOGM = null;
		NAEMNHBEEAM = null;
		PHFDIKEIGAG pHFDIKEIGAG = KBKNOMFHCDL.JOOHDGDGHLM;
		uint nKFBKHOICID = pHFDIKEIGAG.NKFBKHOICID;
		Unique hDNOFLPMLOE = pHFDIKEIGAG.HDNOFLPMLOE;
		lOABFEKHOPH.casterObj = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(hDNOFLPMLOE);
		lOABFEKHOPH.casterObj.CIDMEPDFGNC(out KLAMDHJEEBM AAKDAINNPBB);
		lOABFEKHOPH.team = AAKDAINNPBB?.AJDFAJCNBBD(nKFBKHOICID);
		if (lOABFEKHOPH.team == null)
		{
			return false;
		}
		EAEGOBPPEJE eAEGOBPPEJE = JDACDOLJDBL.OOFNHKBPKHK;
		lOABFEKHOPH.skillData = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(nKFBKHOICID);
		int num = eAEGOBPPEJE.EBNLEIIKBHO;
		if (num < 0 && eAEGOBPPEJE.MGFFJLLEFKK <= 1)
		{
			return false;
		}
		lOABFEKHOPH.directField = ((num < 0) ? MLIILGAIONG : ICMHLHAMOJC.NGLLJECHJBJ(num));
		if (lOABFEKHOPH.directField == null)
		{
			return false;
		}
		if (NDBDMIEFNKI(lOABFEKHOPH.directField, out NAEMNHBEEAM, true, ref lOABFEKHOPH))
		{
			AGNAEJFMOGM = lOABFEKHOPH.directField;
			return true;
		}
		List<JHIPCCLDIPC> dIJNEGNMDGF = ICMHLHAMOJC.DIJNEGNMDGF;
		switch (eAEGOBPPEJE.MGFFJLLEFKK)
		{
		case 2:
		{
			for (int j = 1; j < dIJNEGNMDGF.Count; j++)
			{
				if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(j), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
				{
					AGNAEJFMOGM = dIJNEGNMDGF.get_Item(j);
					return true;
				}
			}
			if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(0), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
			{
				AGNAEJFMOGM = dIJNEGNMDGF.get_Item(0);
				return true;
			}
			break;
		}
		case 3:
		{
			for (int num3 = dIJNEGNMDGF.Count - 1; num3 >= 1; num3--)
			{
				if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(num3), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
				{
					AGNAEJFMOGM = dIJNEGNMDGF.get_Item(num3);
					return true;
				}
			}
			if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(0), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
			{
				AGNAEJFMOGM = dIJNEGNMDGF.get_Item(0);
				return true;
			}
			break;
		}
		case 4:
		{
			for (int i = 0; i < dIJNEGNMDGF.Count; i++)
			{
				if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(i), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
				{
					AGNAEJFMOGM = dIJNEGNMDGF.get_Item(i);
					return true;
				}
			}
			break;
		}
		case 5:
		{
			if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(0), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
			{
				AGNAEJFMOGM = dIJNEGNMDGF.get_Item(0);
				return true;
			}
			for (int num2 = dIJNEGNMDGF.Count - 1; num2 >= 1; num2--)
			{
				if (NDBDMIEFNKI(dIJNEGNMDGF.get_Item(num2), out NAEMNHBEEAM, false, ref lOABFEKHOPH))
				{
					AGNAEJFMOGM = dIJNEGNMDGF.get_Item(num2);
					return true;
				}
			}
			break;
		}
		default:
			return true;
		}
		return true;
	}
}
