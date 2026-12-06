using System;
using System.Collections.Generic;
using GF2.Battle.Meta;

internal class MLMACKCHDNJ : AGJJAJMOEEO, ADBLGNPIBCJ
{
	[Flags]
	private enum IJMFANPNIPD
	{
		None = 0,
		BattleRole = 1,
		Summoned = 4,
		Interaction = 8
	}

	private INNEPKDCCGK PEIMNEINELE;

	private LAEBHMIKPNN ICMHLHAMOJC;

	private JHIPCCLDIPC MLIILGAIONG;

	private HAGJPJOODBL KDAGBFDAKDA;

	private StageSide PMPEMCDFAAC;

	private StageSide JGNOOIFMHJE;

	private List<KPMGCBPIFBH> KNALGLFCMBF = new List<KPMGCBPIFBH>();

	private List<Unique> JPDAOBGIPEC = new List<Unique>();

	private IBCGBHJGJNA MMPFNDMDJFN => ICMHLHAMOJC.OAFGKAMJDGN.LLFPMFNNBDF as IBCGBHJGJNA;

	public int T_26(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.ActionCount, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public int T_1()
	{
		return KDAGBFDAKDA.EJJHKBHIGPH;
	}

	public int T_13(int mode, int stageSideFlag)
	{
		int num = 0;
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(mode, stageSideFlag);
		KNALGLFCMBF.Clear();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(eCPLMNIMDGH, KNALGLFCMBF);
		foreach (KPMGCBPIFBH item in KNALGLFCMBF)
		{
			if (item.LADOMFNPHAO)
			{
				num++;
			}
		}
		return num;
	}

	public bool T_12(int id)
	{
		KNALGLFCMBF.Clear();
		foreach (JHPMCBGCEDG item in MLIILGAIONG.IDHPIPJFOED.DEOEEOELGGA<JHPMCBGCEDG>())
		{
			if (item.CIABAKDFDMN == id && !MLIILGAIONG.CMLPDFGKBBN.FJFFHAJDAIM(item.MCJPFDOOONA))
			{
				return true;
			}
		}
		return false;
	}

	public int T_24(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.SkillMissCount, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public int T_10(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(mode, stageSideFlag);
		KNALGLFCMBF.Clear();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(eCPLMNIMDGH, KNALGLFCMBF);
		long num = 0L;
		foreach (KPMGCBPIFBH item in KNALGLFCMBF)
		{
			if (MFDCADIIDJD(tableMode, tableID, item) != null)
			{
				num = Math.Max(num, MMPFNDMDJFN.HIOBLJLFFFG(item).KHIALNAMONH(PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.ActionCount, PDIAHJLFMOL.DNFFHOECNDK.None));
			}
		}
		return (int)num;
	}

	public int T_21(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Token);
	}

	public int T_22(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.KillCount, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public int T_29(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentAction, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Done);
	}

	public int T_2()
	{
		int num = 0;
		foreach (long item in MMPFNDMDJFN.OMLDLEADFNK)
		{
			if (MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(item)).HPMLIOLJFFH == PMPEMCDFAAC)
			{
				num++;
			}
		}
		return num;
	}

	public int T_25(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(mode, stageSideFlag);
		JPDAOBGIPEC.Clear();
		MLIILGAIONG.BLPGGOBBDBB.CLHKBHLEOFG(eCPLMNIMDGH, JPDAOBGIPEC);
		long num = 0L;
		foreach (Unique item in JPDAOBGIPEC)
		{
			if (MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(item).CIDMEPDFGNC(out OPAAJIKMEMM AAKDAINNPBB) && (tableMode == 0 || AAKDAINNPBB.FOHGDAFDCAA.IHCHOJFOAAJ == tableID) && AAKDAINNPBB.EFNHPKGFDGL)
			{
				LLIBOMKLPMN lLIBOMKLPMN = MMPFNDMDJFN.EDPAJHBCDLP((IHMEHLBBLIH)MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(item));
				num += lLIBOMKLPMN.KHIALNAMONH(PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.InteractionCount, PDIAHJLFMOL.DNFFHOECNDK.NoRepeat);
			}
		}
		return (int)num;
	}

	public int T_18(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Done);
	}

	public int T_30(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentAction, PDIAHJLFMOL.LHGJAIICEEH.IsDead, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public MLMACKCHDNJ(ACILFANAAFI CNNNCCIGCLD)
	{
		ICMHLHAMOJC = CNNNCCIGCLD.APKALADMIMI;
		MLIILGAIONG = CNNNCCIGCLD;
		KDAGBFDAKDA = MLIILGAIONG.MFHPALHOEEK;
		PMPEMCDFAAC = ICMHLHAMOJC.PLPMIMIMGCB;
		JGNOOIFMHJE = CNNNCCIGCLD.PEMKBPECDED;
	}

	public int T_5(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.IsDead, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public int T_19(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Done);
	}

	public int T_20(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Token);
	}

	public int T_17(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Done);
	}

	public int T_14(int mode, int stageSideFlag)
	{
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(mode, stageSideFlag);
		KNALGLFCMBF.Clear();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(eCPLMNIMDGH, KNALGLFCMBF);
		int num = KDAGBFDAKDA.PNMJLDNDKMG;
		_ = KDAGBFDAKDA.PFLIGICDMCP;
		int num2 = 0;
		foreach (KPMGCBPIFBH item in KNALGLFCMBF)
		{
			if (item.LADOMFNPHAO && MMPFNDMDJFN.HIOBLJLFFFG(item).HDMMNGBHCON().FPKACBLONGB == num)
			{
				num2++;
			}
		}
		return num2;
	}

	public int T_4(int objectType = 0)
	{
		int num = 0;
		foreach (long item in MMPFNDMDJFN.OMLDLEADFNK)
		{
			KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(item));
			if (kPMGCBPIFBH.HPMLIOLJFFH == PMPEMCDFAAC && kPMGCBPIFBH.LADOMFNPHAO && !kPMGCBPIFBH.GGHOMCKIIKB)
			{
				int num2 = 1 << (int)kPMGCBPIFBH.NLCEOGLCJCH;
				if (objectType == 0 || (objectType & num2) == num2)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int T_23(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.CurrentlyKilled, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		PEIMNEINELE = null;
		HNHBCCDGDDP.OHBIFCKAMBO(ICMHLHAMOJC);
		ICMHLHAMOJC = null;
		HNHBCCDGDDP.OHBIFCKAMBO(MLIILGAIONG);
		MLIILGAIONG = null;
		KDAGBFDAKDA = null;
		PMPEMCDFAAC = StageSide.NAN;
		JGNOOIFMHJE = StageSide.NAN;
		HNHBCCDGDDP.CNCPCIANMPM<List<KPMGCBPIFBH>, KPMGCBPIFBH>(KNALGLFCMBF);
		KNALGLFCMBF = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<Unique>, Unique>(JPDAOBGIPEC);
		JPDAOBGIPEC = null;
	}

	public int T_28(int mode, int stageSideFlag)
	{
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(mode, stageSideFlag);
		KNALGLFCMBF.Clear();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(eCPLMNIMDGH, KNALGLFCMBF);
		int num = 0;
		foreach (KPMGCBPIFBH item in KNALGLFCMBF)
		{
			long num2 = MMPFNDMDJFN.HIOBLJLFFFG(item).KHIALNAMONH(PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.KillCount, PDIAHJLFMOL.DNFFHOECNDK.None);
			num = Math.Max(num, (int)num2);
		}
		return num;
	}

	private StageSide ODIOOOJPJLB(int GDOKHMHOCKH, int LCHEMOGCEDF)
	{
		StageSide stageSide = StageSide.NAN;
		if (GDOKHMHOCKH == 0)
		{
			return (StageSide)LCHEMOGCEDF;
		}
		return (LCHEMOGCEDF == 0) ? PMPEMCDFAAC : JGNOOIFMHJE;
	}

	public void GCOIBHGFMOC()
	{
		PEIMNEINELE = null;
		KDAGBFDAKDA = null;
		ICMHLHAMOJC = null;
		MLIILGAIONG = null;
	}

	public bool T_31(int mode, int stageSideFlag, int finishType)
	{
		StageSide stageSide = ODIOOOJPJLB(mode, stageSideFlag);
		JMMDJNPBBBM jMMDJNPBBBM = PEIMNEINELE.EEJDOMEICDN.AKKIOHAPEMJ;
		if (jMMDJNPBBBM != null)
		{
			EDJAKPLCBOF eDJAKPLCBOF = (EDJAKPLCBOF)jMMDJNPBBBM.ILFMDHCHEIA;
			StageSide stageSide2 = (StageSide)jMMDJNPBBBM.HPMLIOLJFFH;
			int num = 0;
			switch (eDJAKPLCBOF)
			{
			case EDJAKPLCBOF.StageWin:
				num = ((stageSide == stageSide2) ? 1 : 2);
				break;
			case EDJAKPLCBOF.StageFailed:
				num = ((stageSide != stageSide2) ? 1 : 2);
				break;
			case EDJAKPLCBOF.StageOver:
				num = 4;
				break;
			default:
				return false;
			}
			return (finishType & num) == num;
		}
		return false;
	}

	public int T_6(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Token);
	}

	private long AGMJKCOOIHP(int NMEAEDPODFM, int BEPPOPHGNEA, int GDOKHMHOCKH, int LCHEMOGCEDF, PDIAHJLFMOL.LOKHMHAGMOC AMMODNCBIGI, PDIAHJLFMOL.LHGJAIICEEH DPGPDCIMDHA, PDIAHJLFMOL.DNFFHOECNDK JJAGPBBAPOD)
	{
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(GDOKHMHOCKH, LCHEMOGCEDF);
		KNALGLFCMBF.Clear();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(eCPLMNIMDGH, KNALGLFCMBF);
		long num = 0L;
		foreach (KPMGCBPIFBH item in KNALGLFCMBF)
		{
			KPMGCBPIFBH kPMGCBPIFBH = MFDCADIIDJD(NMEAEDPODFM, BEPPOPHGNEA, item);
			if (kPMGCBPIFBH != null && kPMGCBPIFBH.ABNKINHJJGO)
			{
				num += MMPFNDMDJFN.HIOBLJLFFFG(item).KHIALNAMONH(AMMODNCBIGI, DPGPDCIMDHA, JJAGPBBAPOD);
			}
		}
		return num;
	}

	public int T_3(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.UplandCount, PDIAHJLFMOL.DNFFHOECNDK.None);
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<EABMILDELCC>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, OFCNDGIFDIC(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public int T_16(int mode, int stageSideFlag)
	{
		StageSide key = ODIOOOJPJLB(mode, stageSideFlag);
		int num = 0;
		int key2 = KDAGBFDAKDA.EJJHKBHIGPH;
		if (MMPFNDMDJFN.MEKBBNEOAFC.TryGetValue(key, out var value) && value.TryGetValue(key2, out var value2))
		{
			foreach (IBCGBHJGJNA.CIILNJJIAJJ item in value2)
			{
				num += item.DJKJIMBEKJJ;
			}
		}
		return num;
	}

	protected void KDDHKNKGMEJ(in EABMILDELCC HMIODPMJGFF, EEOOCJKKFLF MLJAAIOBKGA)
	{
		PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(HMIODPMJGFF.PEIMNEINELE);
		ICMHLHAMOJC = MLJAAIOBKGA.DIIELFEDCEA<LAEBHMIKPNN>(HMIODPMJGFF.ICMHLHAMOJC);
		MLIILGAIONG = MLJAAIOBKGA.DIIELFEDCEA<JHIPCCLDIPC>(HMIODPMJGFF.MLIILGAIONG);
		KDAGBFDAKDA = MLJAAIOBKGA.DIIELFEDCEA<HAGJPJOODBL>(HMIODPMJGFF.KDAGBFDAKDA);
		PMPEMCDFAAC = (StageSide)HMIODPMJGFF.PMPEMCDFAAC;
		JGNOOIFMHJE = (StageSide)HMIODPMJGFF.JGNOOIFMHJE;
		List<KPMGCBPIFBH> kNALGLFCMBF = MLJAAIOBKGA.HMAHCAJJIFG<List<KPMGCBPIFBH>, KPMGCBPIFBH>(HMIODPMJGFF.KNALGLFCMBF);
		KNALGLFCMBF = kNALGLFCMBF;
		List<Unique> jPDAOBGIPEC = MLJAAIOBKGA.HMAHCAJJIFG<List<Unique>, Unique>(HMIODPMJGFF.JPDAOBGIPEC);
		JPDAOBGIPEC = jPDAOBGIPEC;
	}

	public int T_7(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Token);
	}

	private unsafe static KPMGCBPIFBH MFDCADIIDJD(int NMEAEDPODFM, int BEPPOPHGNEA, KPMGCBPIFBH MJCGECFOFLP)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0014: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				if ((int)/*Error near IL_000a: Stack underflow*/ == checked((short)unchecked(/*Error near IL_0007: Stack underflow*/ - 51)))
				{
					if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_003F val = /*Error near IL_000d: Stack underflow*/% /*Error near IL_000d: Stack underflow*/;
					_ = 53;
					if ((int)val <= 6)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0016: Stack underflow*/ > 3)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0018: Stack underflow*/ > /*Error near IL_0018: Stack underflow*/)
					{
						if (/*Error near IL_001a: Stack underflow*/ == /*Error near IL_001a: Stack underflow*/)
						{
							if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							goto IL_001c;
						}
						_ = *(long*)(nint)/*Error near IL_0033: Stack underflow*/;
						/*Error near IL_0033: Unknown opcode: 0xC0*/;
					}
					if ((int)/*Error near IL_0033: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0033: Unknown opcode: 0xC0*/;
				}
			}
			else
			{
				if (/*Error near IL_0038: Stack underflow*/ > /*Error near IL_0038: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if (/*Error near IL_0040: Stack underflow*/ <= /*Error near IL_0040: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}
		goto IL_001c;
		IL_001c:
		return (KPMGCBPIFBH)/*Error near IL_001d: Stack underflow*/;
	}

	public bool T_8(int triggerEnventID)
	{
		foreach (GHBECAPJLOA item in MMPFNDMDJFN.FDBOMKNKBBL)
		{
			if (item.EGMMPPMFOHG == triggerEnventID)
			{
				return true;
			}
		}
		return false;
	}

	public bool T_11(int enemyID, int mode, int stageSideFlag, int killStageSideMode, int killStageSideFlag)
	{
		StageSide eCPLMNIMDGH = ODIOOOJPJLB(mode, stageSideFlag);
		KNALGLFCMBF.Clear();
		MLIILGAIONG.IDHPIPJFOED.PMINAKDMNBP(eCPLMNIMDGH, KNALGLFCMBF);
		foreach (KPMGCBPIFBH item in KNALGLFCMBF)
		{
			if (item is LCNDMDNAKNK lCNDMDNAKNK && item.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB) && AAKDAINNPBB.AMOHKOIDJPF == enemyID && lCNDMDNAKNK.LADOMFNPHAO)
			{
				CIMBKNEIJFD cIMBKNEIJFD = MMPFNDMDJFN.HIOBLJLFFFG(lCNDMDNAKNK).HDMMNGBHCON();
				KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(cIMBKNEIJFD.FFJDCDBGPOF);
				if (kPMGCBPIFBH != null)
				{
					StageSide stageSide = ODIOOOJPJLB(killStageSideMode, killStageSideFlag);
					return kPMGCBPIFBH.GKIBOEFGHHH == stageSide;
				}
			}
		}
		return false;
	}

	public int T_27(int mode, int stageSideFlag)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool C_2(int stageMode, int stageSideFlag, int currentTime, int checkTime)
	{
		StageSide stageSide = ODIOOOJPJLB(stageMode, stageSideFlag);
		if ((currentTime & checkTime) == currentTime)
		{
			return stageSide == KDAGBFDAKDA.PFLIGICDMCP;
		}
		return false;
	}

	public bool C_1(int currentTime, int checkTime)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public bool T_9(int type)
	{
		foreach (long item in MMPFNDMDJFN.OMLDLEADFNK)
		{
			if (MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(item)) is IECAIHPBDFF iECAIHPBDFF && iECAIHPBDFF.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB) && AAKDAINNPBB.CIABAKDFDMN == type)
			{
				return true;
			}
		}
		return false;
	}

	public MLMACKCHDNJ()
	{
	}

	public int T_15(int tableMode, int tableID, int mode, int stageSideFlag)
	{
		return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Done);
	}

	public EABMILDELCC OFCNDGIFDIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new EABMILDELCC
		{
			PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
			ICMHLHAMOJC = OGLGGHCHOLG.GFCEJIIKLAD,
			MLIILGAIONG = MLJAAIOBKGA.DCNPFJFDNCK(MLIILGAIONG),
			KDAGBFDAKDA = MLJAAIOBKGA.DCNPFJFDNCK(KDAGBFDAKDA),
			PMPEMCDFAAC = (int)PMPEMCDFAAC,
			JGNOOIFMHJE = (int)JGNOOIFMHJE,
			KNALGLFCMBF = MLJAAIOBKGA.JFMHLCOKBOA(KNALGLFCMBF),
			JPDAOBGIPEC = MLJAAIOBKGA.JFMHLCOKBOA(JPDAOBGIPEC)
		};
	}
}
