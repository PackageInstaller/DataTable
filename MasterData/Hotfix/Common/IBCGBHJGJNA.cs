using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using GF2.Battle.Meta;
using GF2.BattleRecorder;
using GF2.Data;
using GF2.FixedMath;
using Google.Protobuf.Collections;
using ProtoObject;
using UnityEngine;

internal class IBCGBHJGJNA : ICKMNCJKPAF, JJDDFACEDFC, GBGKODMIKAO, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public class CDGFHJGMBCM : global::PCBOGNALNGF<IBCGBHJGJNA>, PIBAKNMPGIO, AGJJAJMOEEO, ADBLGNPIBCJ
	{
		public class PLJELMFFMNC : AGJJAJMOEEO, ADBLGNPIBCJ
		{
			[Flags]
			private enum CIEICFDLMBE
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

			private CDGFHJGMBCM KODDKFCIPLK;

			private IBCGBHJGJNA MMPFNDMDJFN;

			private LCFAEMGEOHF DJAHPHDJMFI;

			private List<FPOONIDOBJM> DFPOKGEONEI = new List<FPOONIDOBJM>();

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
				HNHBCCDGDDP.OHBIFCKAMBO(KODDKFCIPLK);
				KODDKFCIPLK = null;
				MMPFNDMDJFN = null;
				DJAHPHDJMFI = null;
				HNHBCCDGDDP.CNCPCIANMPM<List<FPOONIDOBJM>, FPOONIDOBJM>(DFPOKGEONEI);
				DFPOKGEONEI = null;
			}

			public int T_15(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Done);
			}

			public int T_1()
			{
				return KDAGBFDAKDA.EJJHKBHIGPH;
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

			public int T_16(int mode, int stageSideFlag)
			{
				StageSide key = ODIOOOJPJLB(mode, stageSideFlag);
				int num = 0;
				int key2 = KDAGBFDAKDA.EJJHKBHIGPH;
				if (MMPFNDMDJFN.OACPFJEKIFD.TryGetValue(key, out var value) && value.TryGetValue(key2, out var value2))
				{
					foreach (CIILNJJIAJJ item in value2)
					{
						num += item.DJKJIMBEKJJ;
					}
				}
				return num;
			}

			public int T_4(int objectType = 0)
			{
				int num = 0;
				foreach (long item in MMPFNDMDJFN.DPPLAIFILKH)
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

			public int T_20(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Token);
			}

			public int T_2()
			{
				int num = 0;
				foreach (long item in MMPFNDMDJFN.DPPLAIFILKH)
				{
					if (MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(item)).HPMLIOLJFFH == PMPEMCDFAAC)
					{
						num++;
					}
				}
				return num;
			}

			public int T_21(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Token);
			}

			public int T_18(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Done);
			}

			public KNMJEHCCDNL GJKJBONNPBI(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new KNMJEHCCDNL
				{
					PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
					ICMHLHAMOJC = OGLGGHCHOLG.GFCEJIIKLAD,
					MLIILGAIONG = MLJAAIOBKGA.DCNPFJFDNCK(MLIILGAIONG),
					KDAGBFDAKDA = MLJAAIOBKGA.DCNPFJFDNCK(KDAGBFDAKDA),
					PMPEMCDFAAC = (int)PMPEMCDFAAC,
					JGNOOIFMHJE = (int)JGNOOIFMHJE,
					KNALGLFCMBF = MLJAAIOBKGA.JFMHLCOKBOA(KNALGLFCMBF),
					JPDAOBGIPEC = MLJAAIOBKGA.JFMHLCOKBOA(JPDAOBGIPEC),
					KODDKFCIPLK = MLJAAIOBKGA.DCNPFJFDNCK(KODDKFCIPLK),
					MMPFNDMDJFN = MLJAAIOBKGA.DCNPFJFDNCK(MMPFNDMDJFN),
					DJAHPHDJMFI = MLJAAIOBKGA.DCNPFJFDNCK(DJAHPHDJMFI),
					DFPOKGEONEI = MLJAAIOBKGA.JFMHLCOKBOA(DFPOKGEONEI)
				};
			}

			public int T_24(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.SkillMissCount, PDIAHJLFMOL.DNFFHOECNDK.None);
			}

			public void GCOIBHGFMOC()
			{
				PEIMNEINELE = null;
				KDAGBFDAKDA = null;
				ICMHLHAMOJC = null;
				MLIILGAIONG = null;
			}

			public int T_7(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Token);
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

			public bool C_1(int currentTime, int checkTime)
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}

			public bool T_8(int triggerEnventID)
			{
				foreach (GHBECAPJLOA item in MMPFNDMDJFN.BKJPADEDCJI)
				{
					if (item.EGMMPPMFOHG == triggerEnventID)
					{
						return true;
					}
				}
				return false;
			}

			public int T_22(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.KillCount, PDIAHJLFMOL.DNFFHOECNDK.None);
			}

			public int T_6(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Token);
			}

			protected void KDDHKNKGMEJ(in KNMJEHCCDNL NLKLIANGFNO, EEOOCJKKFLF MLJAAIOBKGA)
			{
				PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(NLKLIANGFNO.PEIMNEINELE);
				ICMHLHAMOJC = MLJAAIOBKGA.DIIELFEDCEA<LAEBHMIKPNN>(NLKLIANGFNO.ICMHLHAMOJC);
				MLIILGAIONG = MLJAAIOBKGA.DIIELFEDCEA<JHIPCCLDIPC>(NLKLIANGFNO.MLIILGAIONG);
				KDAGBFDAKDA = MLJAAIOBKGA.DIIELFEDCEA<HAGJPJOODBL>(NLKLIANGFNO.KDAGBFDAKDA);
				PMPEMCDFAAC = (StageSide)NLKLIANGFNO.PMPEMCDFAAC;
				JGNOOIFMHJE = (StageSide)NLKLIANGFNO.JGNOOIFMHJE;
				List<KPMGCBPIFBH> kNALGLFCMBF = MLJAAIOBKGA.HMAHCAJJIFG<List<KPMGCBPIFBH>, KPMGCBPIFBH>(NLKLIANGFNO.KNALGLFCMBF);
				KNALGLFCMBF = kNALGLFCMBF;
				List<Unique> jPDAOBGIPEC = MLJAAIOBKGA.HMAHCAJJIFG<List<Unique>, Unique>(NLKLIANGFNO.JPDAOBGIPEC);
				JPDAOBGIPEC = jPDAOBGIPEC;
				KODDKFCIPLK = MLJAAIOBKGA.DIIELFEDCEA<CDGFHJGMBCM>(NLKLIANGFNO.KODDKFCIPLK);
				MMPFNDMDJFN = MLJAAIOBKGA.DIIELFEDCEA<IBCGBHJGJNA>(NLKLIANGFNO.MMPFNDMDJFN);
				DJAHPHDJMFI = MLJAAIOBKGA.DIIELFEDCEA<LCFAEMGEOHF>(NLKLIANGFNO.DJAHPHDJMFI);
				List<FPOONIDOBJM> dFPOKGEONEI = MLJAAIOBKGA.HMAHCAJJIFG<List<FPOONIDOBJM>, FPOONIDOBJM>(NLKLIANGFNO.DFPOKGEONEI);
				DFPOKGEONEI = dFPOKGEONEI;
			}

			public PLJELMFFMNC()
			{
			}

			public int T_23(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.CurrentlyKilled, PDIAHJLFMOL.DNFFHOECNDK.None);
			}

			public bool T_9(int type)
			{
				foreach (long item in MMPFNDMDJFN.DPPLAIFILKH)
				{
					if (MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(item)) is IECAIHPBDFF iECAIHPBDFF && iECAIHPBDFF.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB) && AAKDAINNPBB.CIABAKDFDMN == type)
					{
						return true;
					}
				}
				return false;
			}

			public int T_27(int mode, int stageSideFlag)
			{
				DFPOKGEONEI.Clear();
				StageSide stageSide = ODIOOOJPJLB(mode, stageSideFlag);
				DJAHPHDJMFI.FMBCMHKFOBP(ref DFPOKGEONEI);
				int num = 0;
				foreach (FPOONIDOBJM item in DFPOKGEONEI)
				{
					num += ((item.GBMIEDHBDOM == stageSide) ? 1 : 0);
				}
				return num;
			}

			public int T_3(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.UplandCount, PDIAHJLFMOL.DNFFHOECNDK.None);
			}

			public int T_26(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.ActionCount, PDIAHJLFMOL.DNFFHOECNDK.None);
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

			public int T_5(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.IsDead, PDIAHJLFMOL.DNFFHOECNDK.None);
			}

			public PLJELMFFMNC(CDGFHJGMBCM HLIPHBIPNJE)
			{
				KODDKFCIPLK = HLIPHBIPNJE;
				PEIMNEINELE = HLIPHBIPNJE.PEIMNEINELE;
				MMPFNDMDJFN = HLIPHBIPNJE.MMPFNDMDJFN;
				ICMHLHAMOJC = (LAEBHMIKPNN)PEIMNEINELE.LEADNIFHFPD;
				MLIILGAIONG = (JHIPCCLDIPC)PEIMNEINELE.EDAKGPGPHHA;
				KDAGBFDAKDA = MLIILGAIONG.MFHPALHOEEK;
				PMPEMCDFAAC = ICMHLHAMOJC.PLPMIMIMGCB;
				JGNOOIFMHJE = PEIMNEINELE.LEADNIFHFPD.PEMKBPECDED;
				DJAHPHDJMFI = MLIILGAIONG.IIDJNMIKFKM;
			}

			public int T_17(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.All, PDIAHJLFMOL.LHGJAIICEEH.Heal, PDIAHJLFMOL.DNFFHOECNDK.Done);
			}

			public bool HFJCDKGGHNE()
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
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

			public bool C_2(int stageMode, int stageSideFlag, int currentTime, int checkTime)
			{
				StageSide stageSide = ODIOOOJPJLB(stageMode, stageSideFlag);
				if ((currentTime & checkTime) == currentTime)
				{
					return stageSide == KDAGBFDAKDA.PFLIGICDMCP;
				}
				return false;
			}

			public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<KNMJEHCCDNL>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			public int T_19(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentRound, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Done);
			}

			public int T_30(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentAction, PDIAHJLFMOL.LHGJAIICEEH.IsDead, PDIAHJLFMOL.DNFFHOECNDK.None);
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

			public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GJKJBONNPBI(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public int T_29(int tableMode, int tableID, int mode, int stageSideFlag)
			{
				return (int)AGMJKCOOIHP(tableMode, tableID, mode, stageSideFlag, PDIAHJLFMOL.LOKHMHAGMOC.CurrentAction, PDIAHJLFMOL.LHGJAIICEEH.Damage, PDIAHJLFMOL.DNFFHOECNDK.Done);
			}
		}

		public class ONGKHLICBJG : GKLBBJDPOCG, PIBAKNMPGIO, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			[AKKEFECJKHH]
			private Func<object[], object> IIPEOEDFAIK;

			[AKKEFECJKHH]
			private Func<object[], object> KIHDLOBHMGJ;

			[AKKEFECJKHH]
			private Func<object[], object> LBCDGGGBKBB;

			[AKKEFECJKHH]
			private Func<object[], object> KJNDGKKAOCB;

			[AKKEFECJKHH]
			private object[] PGDBJCFMLML;

			[AKKEFECJKHH]
			private object[] BMCIKIHHDNF;

			private CDGFHJGMBCM EGDCBHKLKEL;

			private DDHFNMNJJGP HGBIPPBEBAO;

			private long DHPJGJHPAEF;

			public LHKFBABNPMG IACDBJHPKJD;

			public uint JOACIBHMNGO => HGBIPPBEBAO.BJHIGAPDGBP;

			private void JHDJLCKFCHP(DDHFNMNJJGP ENLGEOBCHGM, CDGFHJGMBCM HLIPHBIPNJE)
			{
				CNPFPMPDOAM dataById = LKPKEOCIFAI.PDDAFNFGDFP.GetDataById(ENLGEOBCHGM.PAPJDGEPNMB);
				if (dataById != null)
				{
					string ePKAPFGDHLC = string.Format("(" + dataById.FJPEDDJOIPP + ")", FMIFCLOBCFF(ENLGEOBCHGM.JJJJFNFNCAI)).Replace("T_", "c.T_");
					PGDBJCFMLML = new object[1] { HLIPHBIPNJE.PMBEBIEAHFM };
					BMCIKIHHDNF = new object[2] { HLIPHBIPNJE.PMBEBIEAHFM, 0 };
					List<ParameterExpression> list = new List<ParameterExpression>();
					list.Add(Expression.Parameter(typeof(PLJELMFFMNC), "c"));
					NLEFMEJGHOJ(ePKAPFGDHLC, list, "ConditionLambda", out IIPEOEDFAIK);
					if (dataById.BKIJNPPAFJI != null)
					{
						string ePKAPFGDHLC2 = string.Format("(" + dataById.BKIJNPPAFJI + ")", FMIFCLOBCFF(ENLGEOBCHGM.DEMAMHKHAHJ)).Replace("T_", "c.T_");
						list.Clear();
						list.Add(Expression.Parameter(typeof(PLJELMFFMNC), "c"));
						NLEFMEJGHOJ(ePKAPFGDHLC2, list, "FailedConditionLambda", out KIHDLOBHMGJ);
					}
					string ePKAPFGDHLC3 = string.Format("(" + dataById.PJEELIDHJJM + ")", FMIFCLOBCFF(dataById.JHPDKJJONBK)).Replace("C_", "c.C_");
					list.Clear();
					list.Add(Expression.Parameter(typeof(PLJELMFFMNC), "c"));
					list.Add(Expression.Parameter(typeof(int), "time"));
					NLEFMEJGHOJ(ePKAPFGDHLC3, list, "CheckConditionLambda", out LBCDGGGBKBB);
					if (dataById.NGJHKKNDJKO != null)
					{
						string ePKAPFGDHLC4 = string.Format("(" + dataById.NGJHKKNDJKO + ")", FMIFCLOBCFF(dataById.FNGFFCAAIPC)).Replace("C_", "c.C_");
						list.Clear();
						list.Add(Expression.Parameter(typeof(PLJELMFFMNC), "c"));
						list.Add(Expression.Parameter(typeof(int), "time"));
						NLEFMEJGHOJ(ePKAPFGDHLC4, list, "FailedConditionLambda", out KJNDGKKAOCB);
					}
				}
			}

			public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<PMECDDGACJK>(ICHKEFEMKFB), MLJAAIOBKGA);
				NABDBLKPDDI();
			}

			public void NABDBLKPDDI()
			{
				JHDJLCKFCHP(HGBIPPBEBAO, EGDCBHKLKEL);
			}

			private static object[] FMIFCLOBCFF(IReadOnlyList<string> FJOHFBDLKDH)
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBB*/;
			}

			public PMECDDGACJK CAPDMMOPIMA(EEOOCJKKFLF MLJAAIOBKGA)
			{
				PMECDDGACJK result = new PMECDDGACJK
				{
					EGDCBHKLKEL = MLJAAIOBKGA.DCNPFJFDNCK(EGDCBHKLKEL)
				};
				if (HGBIPPBEBAO != null)
				{
					result.HGBIPPBEBAO = new OGLGGHCHOLG(OGLGGHCHOLG.JMDCJDPOLLM.TABLE_DATA, HGBIPPBEBAO.GetID(), 0);
				}
				result.DHPJGJHPAEF = DHPJGJHPAEF;
				result.IACDBJHPKJD = (int)IACDBJHPKJD;
				return result;
			}

			public ONGKHLICBJG()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}

			private bool IEMPIGODEPI(Func<object[], object> GLOMABFJPLO, DANIDBDNDKB DCNCKLOKFJM)
			{
				BMCIKIHHDNF[1] = (int)DCNCKLOKFJM;
				bool result = false;
				if (GLOMABFJPLO != null)
				{
					result = (bool)GLOMABFJPLO(BMCIKIHHDNF);
				}
				return result;
			}

			public ONGKHLICBJG(long IHCHOJFOAAJ, CDGFHJGMBCM HLIPHBIPNJE, DDHFNMNJJGP ENLGEOBCHGM)
			{
				DHPJGJHPAEF = IHCHOJFOAAJ;
				EGDCBHKLKEL = HLIPHBIPNJE;
				HGBIPPBEBAO = ENLGEOBCHGM;
				JHDJLCKFCHP(HGBIPPBEBAO, EGDCBHKLKEL);
			}

			public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				HNHBCCDGDDP.OHBIFCKAMBO(EGDCBHKLKEL);
				EGDCBHKLKEL = null;
				HGBIPPBEBAO = null;
				DHPJGJHPAEF = 0L;
				IACDBJHPKJD = LHKFBABNPMG.State_None;
			}

			public long IKGLCCPIDLH()
			{
				return DHPJGJHPAEF;
			}

			internal void IIIMPDJCLFC(DANIDBDNDKB DCNCKLOKFJM)
			{
				if (IACDBJHPKJD == LHKFBABNPMG.State_None)
				{
					if (KIHDLOBHMGJ != null && IEMPIGODEPI(KJNDGKKAOCB, DCNCKLOKFJM))
					{
						IACDBJHPKJD = (((bool)KIHDLOBHMGJ(PGDBJCFMLML)) ? LHKFBABNPMG.State_Failed : IACDBJHPKJD);
					}
					if (IACDBJHPKJD == LHKFBABNPMG.State_None && IEMPIGODEPI(LBCDGGGBKBB, DCNCKLOKFJM))
					{
						IACDBJHPKJD = (((bool)IIPEOEDFAIK(PGDBJCFMLML)) ? LHKFBABNPMG.State_Success : IACDBJHPKJD);
					}
					if (IACDBJHPKJD != LHKFBABNPMG.State_None)
					{
						NKPCJIMOOLG.CKHGCCLDHFA("钱包专用:" + ToString());
						NPOMEHBMLJF.JAGHCIFKCKB(EGDCBHKLKEL.MLIILGAIONG.NGKGFIJBBBO, HGBIPPBEBAO.IHCHOJFOAAJ, IACDBJHPKJD);
						EGDCBHKLKEL.MLIILGAIONG.FGCKOIFMBFB.ONCJHLJFDFO(HGBIPPBEBAO.IHCHOJFOAAJ, IACDBJHPKJD);
					}
				}
			}

			public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, CAPDMMOPIMA(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public override string ToString()
			{
				CNPFPMPDOAM dataById = LKPKEOCIFAI.PDDAFNFGDFP.GetDataById(HGBIPPBEBAO.PAPJDGEPNMB);
				return $"{HGBIPPBEBAO.IHCHOJFOAAJ} State:{IACDBJHPKJD} Des: {HGBIPPBEBAO.CBKAMNBKFLA.EFBNCCHMFCE} ConditionData: {dataById}";
			}

			private void NLEFMEJGHOJ(string EPKAPFGDHLC, List<ParameterExpression> CLLDLIIOOMJ, string OBEHNOOLDJK, out Func<object[], object> GIANBBJADPH)
			{
				GIANBBJADPH = null;
				try
				{
					GIANBBJADPH = EPLFJBBIAMI.KIEJAKPPPOK(EPKAPFGDHLC, CLLDLIIOOMJ);
				}
				catch (Exception arg)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"{OBEHNOOLDJK}解析失败:{EPKAPFGDHLC},{arg}");
				}
			}

			protected void KDDHKNKGMEJ(in PMECDDGACJK NCJLGPKFGKP, EEOOCJKKFLF MLJAAIOBKGA)
			{
				EGDCBHKLKEL = MLJAAIOBKGA.DIIELFEDCEA<CDGFHJGMBCM>(NCJLGPKFGKP.EGDCBHKLKEL);
				if (NCJLGPKFGKP.HGBIPPBEBAO.OBNIGNBCFLG != 0)
				{
					HGBIPPBEBAO = LKPKEOCIFAI.IBILICICALL.GetDataById(NCJLGPKFGKP.HGBIPPBEBAO.OBNIGNBCFLG);
				}
				else
				{
					HGBIPPBEBAO = null;
				}
				DHPJGJHPAEF = NCJLGPKFGKP.DHPJGJHPAEF;
				IACDBJHPKJD = (LHKFBABNPMG)NCJLGPKFGKP.IACDBJHPKJD;
			}
		}

		[Flags]
		internal enum DANIDBDNDKB
		{
			None = 0,
			BattleStart = 1,
			BattleEnd = 2,
			RoundStart = 4,
			RoundEnd = 8,
			CampRoundStart = 0x10,
			CampRoundEnd = 0x20,
			OnDead = 0x40,
			PostRoleRoundOver = 0x80
		}

		public struct KNMJEHCCDNL
		{
			public OGLGGHCHOLG PEIMNEINELE;

			public OGLGGHCHOLG ICMHLHAMOJC;

			public OGLGGHCHOLG MLIILGAIONG;

			public OGLGGHCHOLG KDAGBFDAKDA;

			public int PMPEMCDFAAC;

			public int JGNOOIFMHJE;

			public OGLGGHCHOLG KNALGLFCMBF;

			public OGLGGHCHOLG JPDAOBGIPEC;

			public OGLGGHCHOLG KODDKFCIPLK;

			public OGLGGHCHOLG MMPFNDMDJFN;

			public OGLGGHCHOLG DJAHPHDJMFI;

			public OGLGGHCHOLG DFPOKGEONEI;
		}

		public struct PMECDDGACJK
		{
			public OGLGGHCHOLG EGDCBHKLKEL;

			public OGLGGHCHOLG HGBIPPBEBAO;

			public long DHPJGJHPAEF;

			public int IACDBJHPKJD;
		}

		private PLJELMFFMNC PMBEBIEAHFM;

		private Dictionary<long, ONGKHLICBJG> CEAIHOFKPCB = new Dictionary<long, ONGKHLICBJG>();

		private long CHLELADDGLB;

		private INNEPKDCCGK PEIMNEINELE;

		private IBCGBHJGJNA MMPFNDMDJFN;

		public PLJELMFFMNC NJDAJFIOLKD => PMBEBIEAHFM;

		public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<HPCDNCOKCJD>(ICHKEFEMKFB), MLJAAIOBKGA);
			NABDBLKPDDI();
		}

		public void ELPMAGOGPMH()
		{
			NFEKOHPJLAA(DANIDBDNDKB.PostRoleRoundOver);
		}

		public void ELDHBIMEFON()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public override void GGMBBFPLMHH()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public void KDPHBIDEFIL()
		{
			NFEKOHPJLAA(DANIDBDNDKB.CampRoundStart);
		}

		public void LDEIPHDAFAJ()
		{
			NFEKOHPJLAA(DANIDBDNDKB.CampRoundEnd);
		}

		public HPCDNCOKCJD BOBLPJGKIBA(EEOOCJKKFLF MLJAAIOBKGA)
		{
			return new HPCDNCOKCJD
			{
				NDLNINNCHLP = MAGHFKEKPDM(MLJAAIOBKGA),
				PMBEBIEAHFM = MLJAAIOBKGA.DCNPFJFDNCK(PMBEBIEAHFM),
				CEAIHOFKPCB = MLJAAIOBKGA.LCFLIKEAFNJ(CEAIHOFKPCB),
				CHLELADDGLB = CHLELADDGLB,
				PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
				MMPFNDMDJFN = MLJAAIOBKGA.DCNPFJFDNCK(MMPFNDMDJFN)
			};
		}

		public void GEOPOEHIAEO()
		{
			NFEKOHPJLAA(DANIDBDNDKB.RoundStart);
		}

		public void NABDBLKPDDI()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public void JIMNDAMMBHJ()
		{
			NFEKOHPJLAA(DANIDBDNDKB.OnDead);
		}

		public override void GCOIBHGFMOC()
		{
			CEAIHOFKPCB.Clear();
			PMBEBIEAHFM?.GCOIBHGFMOC();
			PMBEBIEAHFM = null;
		}

		private void JEKAPBCHDAD(GKLBBJDPOCG FMMNJDJKPCI)
		{
			CEAIHOFKPCB.Add(FMMNJDJKPCI.IKGLCCPIDLH(), FMMNJDJKPCI as ONGKHLICBJG);
		}

		public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
		{
			OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
			if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
			{
				MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
				MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BOBLPJGKIBA(MLJAAIOBKGA));
				MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
			}
		}

		public void BBCOKJFPJJI(RepeatedField<uint> FCMINEBCFCB)
		{
			foreach (KeyValuePair<long, ONGKHLICBJG> item in CEAIHOFKPCB)
			{
				if (item.Value.IACDBJHPKJD == LHKFBABNPMG.State_Success)
				{
					FCMINEBCFCB.Add(item.Value.JOACIBHMNGO);
				}
			}
		}

		public void OKJMCMBCJAJ()
		{
			NFEKOHPJLAA(DANIDBDNDKB.BattleStart);
		}

		public void LGCANBGEFAK()
		{
			NFEKOHPJLAA(DANIDBDNDKB.RoundEnd);
		}

		public override void IMPKHLNDLBK()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public override void GAPOBKFFBGF()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private void NFEKOHPJLAA(DANIDBDNDKB DCNCKLOKFJM)
		{
			foreach (KeyValuePair<long, ONGKHLICBJG> item in CEAIHOFKPCB)
			{
				item.Value?.IIIMPDJCLFC(DCNCKLOKFJM);
			}
		}

		protected void KDDHKNKGMEJ(in HPCDNCOKCJD LCKLJELDLNJ, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(in LCKLJELDLNJ.NDLNINNCHLP, MLJAAIOBKGA);
			PMBEBIEAHFM = MLJAAIOBKGA.DIIELFEDCEA<PLJELMFFMNC>(LCKLJELDLNJ.PMBEBIEAHFM);
			Dictionary<long, ONGKHLICBJG> cEAIHOFKPCB = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<long, ONGKHLICBJG>, long, ONGKHLICBJG>(LCKLJELDLNJ.CEAIHOFKPCB);
			CEAIHOFKPCB = cEAIHOFKPCB;
			CHLELADDGLB = LCKLJELDLNJ.CHLELADDGLB;
			PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(LCKLJELDLNJ.PEIMNEINELE);
			MMPFNDMDJFN = MLJAAIOBKGA.DIIELFEDCEA<IBCGBHJGJNA>(LCKLJELDLNJ.MMPFNDMDJFN);
		}

		public CDGFHJGMBCM()
		{
		}

		public CDGFHJGMBCM(IBCGBHJGJNA PCKACOLBKAE, JHIPCCLDIPC JGKAHBPHPFO)
			: base(PCKACOLBKAE, JGKAHBPHPFO)
		{
			PEIMNEINELE = JGKAHBPHPFO.EMLACPILNKI();
			MMPFNDMDJFN = PCKACOLBKAE;
			PMBEBIEAHFM = new PLJELMFFMNC(this);
			if (PEIMNEINELE.LEADNIFHFPD.EDJONGGPIBN == LAGDGBCOLJP.Estimate || !JGKAHBPHPFO.OIIFGLAEPKJ)
			{
				return;
			}
			foreach (uint item in JGKAHBPHPFO.POKFBKMBPEH.IIHDGNAOLPM)
			{
				DDHFNMNJJGP dataById = LKPKEOCIFAI.IBILICICALL.GetDataById(item);
				JEKAPBCHDAD(new ONGKHLICBJG(CHLELADDGLB++, this, dataById));
			}
		}

		public void HJDIOOGMHAB()
		{
			NFEKOHPJLAA(DANIDBDNDKB.BattleEnd);
			NKPCJIMOOLG.CKHGCCLDHFA("钱包专用 ----------");
			foreach (KeyValuePair<long, ONGKHLICBJG> item in CEAIHOFKPCB)
			{
				NKPCJIMOOLG.CKHGCCLDHFA($"钱包专用: {item.Value}");
			}
		}

		public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
		{
			HNHBCCDGDDP.OHBIFCKAMBO(PMBEBIEAHFM);
			PMBEBIEAHFM = null;
			HNHBCCDGDDP.POKFADCPIHE<Dictionary<long, ONGKHLICBJG>, long, ONGKHLICBJG>(CEAIHOFKPCB);
			CEAIHOFKPCB = null;
			CHLELADDGLB = 0L;
			PEIMNEINELE = null;
			MMPFNDMDJFN = null;
		}
	}

	public class BDPAHNAAMBG : global::PCBOGNALNGF<IBCGBHJGJNA>, AGJJAJMOEEO, ADBLGNPIBCJ
	{
		public class FECKHMJOGMK : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			private string BCFKKNBOGJM;

			private uint LMBBACCACKF;

			private NLDCFFJHPHN LCKDNOIKCMG;

			private EIOFKAHLGOG ODLGEJLOCLP;

			private MPLCJABDHMC FGNCDELJCNB;

			private HEBKOIGMBLH GCAFMIALGDO;

			private JNPJLIBAEHP CEDPDJFHHMI;

			private PEIEJIAFMNG AOCMFJCFDMH;

			private HNFNPPNICKM FLFDMFLHCLN;

			private HCFNONPJEBD OBIOPEGIIFD;

			private KGIJKHMHLKO IFPCPBMGOGG;

			private MBPDPDPBMEC CDMCHKDMFKL;

			private BMKKJNNPFAO OMNBDKNJAOF;

			private KAHFKCGLELP CFANKIPIPNK;

			private MBDADGIKOHP IDGGOFBNGNK;

			private IKGMKMLDLDI CELOHNFCFFO;

			private FAIKFOEMKIL NFFPEBLNPLC;

			private KJEABEPHCDA MJNLNOPPOIF;

			private FGDAMOFDLHP FODHICKOHPN;

			private NMLPDEHKHLC PODEPHLEJAA;

			private LLEMICOGABE NFFBFAHPBPN;

			private MBDFOBBKDPK NPFJJGHJEKI;

			private JOIFLHLJADF NDAFJGNDOHM;

			private KCNDFOCOGJL AOGNLKFCIMK;

			private DDIAHMIPHON FMLCHMCDLOK;

			private DJLENOJPMAE ICLEIALNJHL;

			private IDDFLPIPEFH JENMPPFLNPN;

			private ONNKALCLCDI PNMLPLCHCME;

			private OOKLJBCKLIG JJOEAOIKIPB;

			private BGDAGMLNKGB PBMKMONGDOO;

			private AEMOEMPJKFC IJMEOKONKMK;

			private ILEFELIGPIF COALEOLPIKN;

			public string MCIGDBDIPKC => BCFKKNBOGJM;

			public uint NLCEOGLCJCH => LMBBACCACKF;

			public NLDCFFJHPHN OAIOPKLLMDG
			{
				get
				{
					if (LCKDNOIKCMG == null)
					{
						LCKDNOIKCMG = new NLDCFFJHPHN(BCFKKNBOGJM);
					}
					return LCKDNOIKCMG;
				}
			}

			public EIOFKAHLGOG OMJIGGHDBNE
			{
				get
				{
					if (ODLGEJLOCLP == null)
					{
						ODLGEJLOCLP = new EIOFKAHLGOG(BCFKKNBOGJM);
					}
					return ODLGEJLOCLP;
				}
			}

			public MPLCJABDHMC BOPKJEAPOCD
			{
				get
				{
					if (FGNCDELJCNB == null)
					{
						FGNCDELJCNB = new MPLCJABDHMC(BCFKKNBOGJM);
					}
					return FGNCDELJCNB;
				}
			}

			public HEBKOIGMBLH DEFMOMAFFBC
			{
				get
				{
					if (GCAFMIALGDO == null)
					{
						GCAFMIALGDO = new HEBKOIGMBLH(BCFKKNBOGJM);
					}
					return GCAFMIALGDO;
				}
			}

			public JNPJLIBAEHP GIGBDENACFK
			{
				get
				{
					if (CEDPDJFHHMI == null)
					{
						CEDPDJFHHMI = new JNPJLIBAEHP(BCFKKNBOGJM);
					}
					return CEDPDJFHHMI;
				}
			}

			public PEIEJIAFMNG JGEKLFEBGLA
			{
				get
				{
					if (AOCMFJCFDMH == null)
					{
						AOCMFJCFDMH = new PEIEJIAFMNG(BCFKKNBOGJM);
					}
					return AOCMFJCFDMH;
				}
			}

			public HNFNPPNICKM EGPPKLNKOEA
			{
				get
				{
					if (FLFDMFLHCLN == null)
					{
						FLFDMFLHCLN = new HNFNPPNICKM(BCFKKNBOGJM);
					}
					return FLFDMFLHCLN;
				}
			}

			public HCFNONPJEBD INGEMEJLHII
			{
				get
				{
					if (OBIOPEGIIFD == null)
					{
						OBIOPEGIIFD = new HCFNONPJEBD(BCFKKNBOGJM);
					}
					return OBIOPEGIIFD;
				}
			}

			public KGIJKHMHLKO PBIHDPFMDFN
			{
				get
				{
					if (IFPCPBMGOGG == null)
					{
						IFPCPBMGOGG = new KGIJKHMHLKO(BCFKKNBOGJM);
					}
					return IFPCPBMGOGG;
				}
			}

			public MBPDPDPBMEC HBJCCGKFHGH
			{
				get
				{
					if (CDMCHKDMFKL == null)
					{
						CDMCHKDMFKL = new MBPDPDPBMEC(BCFKKNBOGJM);
					}
					return CDMCHKDMFKL;
				}
			}

			public BMKKJNNPFAO CHPAAPGNBJD
			{
				get
				{
					if (OMNBDKNJAOF == null)
					{
						OMNBDKNJAOF = new BMKKJNNPFAO(BCFKKNBOGJM);
					}
					return OMNBDKNJAOF;
				}
			}

			public KAHFKCGLELP NGAPGDLBAIP
			{
				get
				{
					if (CFANKIPIPNK == null)
					{
						CFANKIPIPNK = new KAHFKCGLELP(BCFKKNBOGJM);
					}
					return CFANKIPIPNK;
				}
			}

			public MBDADGIKOHP LLNAKGMEPKM
			{
				get
				{
					if (IDGGOFBNGNK == null)
					{
						IDGGOFBNGNK = new MBDADGIKOHP(BCFKKNBOGJM);
					}
					return IDGGOFBNGNK;
				}
			}

			public IKGMKMLDLDI HBBMAOBOOPC
			{
				get
				{
					if (CELOHNFCFFO == null)
					{
						CELOHNFCFFO = new IKGMKMLDLDI(BCFKKNBOGJM);
					}
					return CELOHNFCFFO;
				}
			}

			public FAIKFOEMKIL NDFEACHDIKA
			{
				get
				{
					if (NFFPEBLNPLC == null)
					{
						NFFPEBLNPLC = new FAIKFOEMKIL(BCFKKNBOGJM);
					}
					return NFFPEBLNPLC;
				}
			}

			public KJEABEPHCDA FPCEPLIAIMD
			{
				get
				{
					if (MJNLNOPPOIF == null)
					{
						MJNLNOPPOIF = new KJEABEPHCDA(BCFKKNBOGJM);
					}
					return MJNLNOPPOIF;
				}
			}

			public FGDAMOFDLHP FFDPEHIMMBK
			{
				get
				{
					if (FODHICKOHPN == null)
					{
						FODHICKOHPN = new FGDAMOFDLHP(BCFKKNBOGJM);
					}
					return FODHICKOHPN;
				}
			}

			public NMLPDEHKHLC FLPDBGJHIJI
			{
				get
				{
					if (PODEPHLEJAA == null)
					{
						PODEPHLEJAA = new NMLPDEHKHLC(BCFKKNBOGJM);
					}
					return PODEPHLEJAA;
				}
			}

			public LLEMICOGABE GPMKFPHBFGO
			{
				get
				{
					if (NFFBFAHPBPN == null)
					{
						NFFBFAHPBPN = new LLEMICOGABE(BCFKKNBOGJM);
					}
					return NFFBFAHPBPN;
				}
			}

			public MBDFOBBKDPK GJIBFGPDMKK
			{
				get
				{
					if (NPFJJGHJEKI == null)
					{
						NPFJJGHJEKI = new MBDFOBBKDPK(BCFKKNBOGJM);
					}
					return NPFJJGHJEKI;
				}
			}

			public JOIFLHLJADF MPIJALCLNMA
			{
				get
				{
					if (NDAFJGNDOHM == null)
					{
						NDAFJGNDOHM = new JOIFLHLJADF(BCFKKNBOGJM);
					}
					return NDAFJGNDOHM;
				}
			}

			public KCNDFOCOGJL NFJGECLPPJD
			{
				get
				{
					if (AOGNLKFCIMK == null)
					{
						AOGNLKFCIMK = new KCNDFOCOGJL(BCFKKNBOGJM);
					}
					return AOGNLKFCIMK;
				}
			}

			public DDIAHMIPHON AJOOBJFKBPK
			{
				get
				{
					if (FMLCHMCDLOK == null)
					{
						FMLCHMCDLOK = new DDIAHMIPHON(BCFKKNBOGJM);
					}
					return FMLCHMCDLOK;
				}
			}

			public DJLENOJPMAE FCJIOGDHFAC
			{
				get
				{
					if (ICLEIALNJHL == null)
					{
						ICLEIALNJHL = new DJLENOJPMAE(BCFKKNBOGJM);
					}
					return ICLEIALNJHL;
				}
			}

			public IDDFLPIPEFH LLKKFBBILAC
			{
				get
				{
					if (JENMPPFLNPN == null)
					{
						JENMPPFLNPN = new IDDFLPIPEFH(BCFKKNBOGJM);
					}
					return JENMPPFLNPN;
				}
			}

			public ONNKALCLCDI NPANGGKFECP
			{
				get
				{
					if (PNMLPLCHCME == null)
					{
						PNMLPLCHCME = new ONNKALCLCDI(BCFKKNBOGJM);
					}
					return PNMLPLCHCME;
				}
			}

			public OOKLJBCKLIG EJBHLFBEJEA
			{
				get
				{
					if (JJOEAOIKIPB == null)
					{
						JJOEAOIKIPB = new OOKLJBCKLIG(BCFKKNBOGJM);
					}
					return JJOEAOIKIPB;
				}
			}

			public BGDAGMLNKGB KEGLFMIHLDD
			{
				get
				{
					if (PBMKMONGDOO == null)
					{
						PBMKMONGDOO = new BGDAGMLNKGB(BCFKKNBOGJM);
					}
					return PBMKMONGDOO;
				}
			}

			public AEMOEMPJKFC JNPGLHOIIMM
			{
				get
				{
					if (IJMEOKONKMK == null)
					{
						IJMEOKONKMK = new AEMOEMPJKFC(BCFKKNBOGJM);
					}
					return IJMEOKONKMK;
				}
			}

			public ILEFELIGPIF EPMKDOGNILK
			{
				get
				{
					if (COALEOLPIKN == null)
					{
						COALEOLPIKN = new ILEFELIGPIF(BCFKKNBOGJM);
					}
					return COALEOLPIKN;
				}
			}

			public FECKHMJOGMK()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}

			public FABBLOJENJE DGJABHLDACN(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new FABBLOJENJE
				{
					BCFKKNBOGJM = MLJAAIOBKGA.APOMGADGAOA(BCFKKNBOGJM),
					LMBBACCACKF = LMBBACCACKF
				};
			}

			public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				LMBBACCACKF = 0u;
			}

			public void Clear()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public void PKBKGFGNFBL(uint PAPJDGEPNMB, string CHLOOJCBMLD)
			{
				LMBBACCACKF = PAPJDGEPNMB;
				BCFKKNBOGJM = CHLOOJCBMLD;
			}

			public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, DGJABHLDACN(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			protected void KDDHKNKGMEJ(in FABBLOJENJE NIHJCAHNODL, EEOOCJKKFLF MLJAAIOBKGA)
			{
				BCFKKNBOGJM = MLJAAIOBKGA.DIIELFEDCEA<string>(NIHJCAHNODL.BCFKKNBOGJM);
				LMBBACCACKF = NIHJCAHNODL.LMBBACCACKF;
			}

			public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<FABBLOJENJE>(ICHKEFEMKFB), MLJAAIOBKGA);
			}
		}

		[AKKEFECJKHH]
		public class NLDCFFJHPHN
		{
			public readonly List<uint> MBKDIPHKEFF;

			public NLDCFFJHPHN(string CHLOOJCBMLD)
			{
				MBKDIPHKEFF = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						MBKDIPHKEFF.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("SummonConditionParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class EIOFKAHLGOG
		{
			public readonly List<uint> BCDMMPBODDM;

			public EIOFKAHLGOG(string CHLOOJCBMLD)
			{
				BCDMMPBODDM = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						BCDMMPBODDM.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("SummonConditionParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class MPLCJABDHMC
		{
			public readonly bool BBFFJKCEMCM;

			public MPLCJABDHMC(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				uint result;
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("StageResultParam args error" + CHLOOJCBMLD);
					BBFFJKCEMCM = false;
				}
				else if (uint.TryParse(array[0], out result))
				{
					BBFFJKCEMCM = result == 1;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("StageResultParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class HEBKOIGMBLH
		{
			public readonly uint PKEHECLMGCE;

			public HEBKOIGMBLH(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				uint result;
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("StageLevelParam args error");
				}
				else if (uint.TryParse(array[0], out result))
				{
					PKEHECLMGCE = result;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("StageLevelParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class JNPJLIBAEHP
		{
			public readonly List<int> NKPBBPIIBHB;

			public JNPJLIBAEHP(string CHLOOJCBMLD)
			{
				NKPBBPIIBHB = new List<int>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						NKPBBPIIBHB.Add((int)result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("EnemyTypeParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class PEIEJIAFMNG
		{
			public readonly List<uint> JPPLBGJJGFP;

			public PEIEJIAFMNG(string CHLOOJCBMLD)
			{
				JPPLBGJJGFP = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						JPPLBGJJGFP.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("SkillIdParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class HNFNPPNICKM
		{
			public readonly List<uint> JBIKOJNGKIP;

			public HNFNPPNICKM(string CHLOOJCBMLD)
			{
				JBIKOJNGKIP = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						JBIKOJNGKIP.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("SkillTypeParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class HCFNONPJEBD
		{
			public readonly bool HJCBOOEOGNA;

			public HCFNONPJEBD(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				uint result;
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("CritParam args error" + CHLOOJCBMLD);
				}
				else if (uint.TryParse(array[0], out result))
				{
					HJCBOOEOGNA = result == 1;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("CritParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class KGIJKHMHLKO
		{
			public readonly uint DCJJLEGPEJJ;

			public KGIJKHMHLKO(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("RestraintParam args error" + CHLOOJCBMLD);
				}
				else if (!uint.TryParse(array[0], out DCJJLEGPEJJ))
				{
					NKPCJIMOOLG.HCACLDKOOCC("RestraintParam args error" + array[0]);
				}
			}
		}

		[AKKEFECJKHH]
		public class MBPDPDPBMEC
		{
			public readonly uint HPMLIOLJFFH;

			public readonly uint NFFKJPBFJEF;

			public readonly uint DMOIIKPODHD;

			public MBPDPDPBMEC(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array.Length != 3)
				{
					NKPCJIMOOLG.HCACLDKOOCC("BuffCountParam args error");
					return;
				}
				uint.TryParse(array[0], out HPMLIOLJFFH);
				uint.TryParse(array[1], out NFFKJPBFJEF);
				uint.TryParse(array[2], out DMOIIKPODHD);
			}
		}

		[AKKEFECJKHH]
		public class BMKKJNNPFAO
		{
			public readonly uint HPMLIOLJFFH;

			public readonly uint GPKFJNBHPEA;

			public readonly List<int> MNLOBDNHMLN;

			public readonly uint EMNKEDHCHKD;

			public BMKKJNNPFAO(string CHLOOJCBMLD)
			{
				MNLOBDNHMLN = new List<int>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array.Length != 4)
				{
					NKPCJIMOOLG.HCACLDKOOCC("BuffLayerParam args error" + CHLOOJCBMLD);
					return;
				}
				uint.TryParse(array[0], out HPMLIOLJFFH);
				uint.TryParse(array[1], out GPKFJNBHPEA);
				string[] array2 = array[2].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array2.Length; i++)
				{
					if (uint.TryParse(array2[i], out var result))
					{
						MNLOBDNHMLN.Add((int)result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("BuffLayerParam args error" + CHLOOJCBMLD);
					}
				}
				uint.TryParse(array[3], out EMNKEDHCHKD);
			}
		}

		[AKKEFECJKHH]
		public class KAHFKCGLELP
		{
			public readonly uint ANAMKMEMMFG;

			public KAHFKCGLELP(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("StageRoundParam args error" + CHLOOJCBMLD);
				}
				else
				{
					uint.TryParse(array[0], out ANAMKMEMMFG);
				}
			}
		}

		[AKKEFECJKHH]
		public class MBDADGIKOHP
		{
			public readonly List<uint> DHPANBCDGOD;

			public MBDADGIKOHP(string CHLOOJCBMLD)
			{
				DHPANBCDGOD = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						DHPANBCDGOD.Add(result);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class IKGMKMLDLDI
		{
			public readonly List<uint> IDNOGJLJMEM;

			public IKGMKMLDLDI(string CHLOOJCBMLD)
			{
				IDNOGJLJMEM = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						IDNOGJLJMEM.Add(result);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class FAIKFOEMKIL
		{
			public readonly uint ODEOPMDDEOP;

			public FAIKFOEMKIL(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("DamageTypeParam args error");
				}
				else
				{
					uint.TryParse(array[0], out ODEOPMDDEOP);
				}
			}
		}

		[AKKEFECJKHH]
		public class KJEABEPHCDA
		{
			public readonly uint GIKDHDCMPEI;

			public KJEABEPHCDA(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("TargetDisParam args error");
				}
				else
				{
					uint.TryParse(array[0], out GIKDHDCMPEI);
				}
			}
		}

		[AKKEFECJKHH]
		public class FGDAMOFDLHP
		{
			public readonly uint OPEILMDEOON;

			public FGDAMOFDLHP(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("UplineGunParam args error");
				}
				else
				{
					uint.TryParse(array[0], out OPEILMDEOON);
				}
			}
		}

		[AKKEFECJKHH]
		public class NMLPDEHKHLC
		{
			public readonly uint BJJFANNPFCL;

			public NMLPDEHKHLC(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("DeadCountParam args error");
				}
				else
				{
					uint.TryParse(array[0], out BJJFANNPFCL);
				}
			}
		}

		[AKKEFECJKHH]
		public class LLEMICOGABE
		{
			public readonly uint PNJBKICKDLH;

			public LLEMICOGABE(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("LimitDamageElementParam args error");
				}
				else
				{
					uint.TryParse(array[0], out PNJBKICKDLH);
				}
			}
		}

		[AKKEFECJKHH]
		public class MBDFOBBKDPK
		{
			public readonly uint ODEOPMDDEOP;

			public MBDFOBBKDPK(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("LimitDamageElementParam args error");
				}
				else
				{
					uint.TryParse(array[0], out ODEOPMDDEOP);
				}
			}
		}

		[AKKEFECJKHH]
		public class JOIFLHLJADF
		{
			public readonly List<uint> LEHCFPJJAOJ;

			public JOIFLHLJADF(string CHLOOJCBMLD)
			{
				LEHCFPJJAOJ = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						LEHCFPJJAOJ.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("KillLimitParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class KCNDFOCOGJL
		{
			public readonly List<uint> MBKDIPHKEFF;

			public KCNDFOCOGJL(string CHLOOJCBMLD)
			{
				MBKDIPHKEFF = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						MBKDIPHKEFF.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("LineUpGunIdParam args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class DDIAHMIPHON
		{
			public readonly uint BPOOIOBJPLL;

			public DDIAHMIPHON(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("LineUpGunCountParam args error");
				}
				else
				{
					uint.TryParse(array[0], out BPOOIOBJPLL);
				}
			}
		}

		[AKKEFECJKHH]
		public class DJLENOJPMAE
		{
			public readonly bool FLCOIOKOIEJ;

			public DJLENOJPMAE(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				uint result;
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("ActiveSkillCastParam args error" + CHLOOJCBMLD);
				}
				else if (uint.TryParse(array[0], out result))
				{
					FLCOIOKOIEJ = result == 1;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("ActiveSkillCastParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class IDDFLPIPEFH
		{
			public readonly bool HPMHJJIKKOL;

			public IDDFLPIPEFH(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				uint result;
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("NoneUnderAttackParam args error" + CHLOOJCBMLD);
				}
				else if (uint.TryParse(array[0], out result))
				{
					HPMHJJIKKOL = result == 1;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("NoneUnderAttackParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class ONNKALCLCDI
		{
			public readonly bool IDEFOBGPGIP;

			public ONNKALCLCDI(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				uint result;
				if (array.Length != 1)
				{
					NKPCJIMOOLG.HCACLDKOOCC("InOneTurnParam args error" + CHLOOJCBMLD);
				}
				else if (uint.TryParse(array[0], out result))
				{
					IDEFOBGPGIP = result == 1;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("InOneTurnParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class OOKLJBCKLIG
		{
			public readonly uint ACDLLHIDMIF;

			public readonly bool CMABBFKHGGD;

			public OOKLJBCKLIG(string CHLOOJCBMLD)
			{
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array.Length != 2)
				{
					NKPCJIMOOLG.HCACLDKOOCC("InKillAllParam args error" + CHLOOJCBMLD);
					return;
				}
				uint.TryParse(array[0], out ACDLLHIDMIF);
				if (uint.TryParse(array[1], out var _))
				{
					CMABBFKHGGD = uint.Parse(array[1]) == 1;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("InKillAllParam args error" + CHLOOJCBMLD);
				}
			}
		}

		[AKKEFECJKHH]
		public class BGDAGMLNKGB
		{
			public readonly List<uint> MEKILAIFELI;

			public BGDAGMLNKGB(string CHLOOJCBMLD)
			{
				MEKILAIFELI = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						MEKILAIFELI.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("StageIdParams args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class AEMOEMPJKFC
		{
			public readonly List<uint> IDCEOEHAJBC;

			public AEMOEMPJKFC(string CHLOOJCBMLD)
			{
				IDCEOEHAJBC = new List<uint>();
				string[] array = CHLOOJCBMLD.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						IDCEOEHAJBC.Add(result);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("MirageIdParams args error" + CHLOOJCBMLD);
					}
				}
			}
		}

		[AKKEFECJKHH]
		public class ILEFELIGPIF
		{
			public readonly uint ANAMKMEMMFG;

			public ILEFELIGPIF(string CHLOOJCBMLD)
			{
				if (uint.TryParse(CHLOOJCBMLD, out var result))
				{
					ANAMKMEMMFG = result;
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("RoundCountConditionParams args error" + CHLOOJCBMLD);
				}
			}
		}

		public enum GHKMBHHFNLN
		{
			eNone,
			eGunId,
			eSummonId,
			eStageResult,
			eStageLevel,
			eEnemyType,
			eUseSkill,
			eSkillType,
			eCrit,
			eRestraint,
			eBuffCount,
			eBuffLayer,
			eStageRound,
			eAttackType,
			eDamageElementType,
			eDamageType,
			eTargetDis,
			eUplineGun,
			eDeadCount,
			eLimitDamageElemnt,
			eLimitDamgeType,
			eKillLimit,
			eLineUpGunId,
			eLineUpGunCount,
			eActiveSkillCast,
			eNoneUnderAttack,
			eInOneTurn,
			eKillAll,
			eStageId,
			eMirageId,
			eRoundCount,
			eMax
		}

		public class LCMDAEHINKP
		{
			private static IReadOnlyDictionary<GHKMBHHFNLN, Func<JHPGLPJOJLF, bool>> NAAKAIHFNNJ = new Dictionary<GHKMBHHFNLN, Func<JHPGLPJOJLF, bool>>
			{
				{
					GHKMBHHFNLN.eGunId,
					BOAFIMLJOGF
				},
				{
					GHKMBHHFNLN.eSummonId,
					NMCHHDGEDEN
				},
				{
					GHKMBHHFNLN.eStageResult,
					PFEJHLFMFMJ
				},
				{
					GHKMBHHFNLN.eStageLevel,
					PPBBCLGNCKO
				},
				{
					GHKMBHHFNLN.eEnemyType,
					JPPJBIKPOLP
				},
				{
					GHKMBHHFNLN.eUseSkill,
					PHOBGFIJEIB
				},
				{
					GHKMBHHFNLN.eSkillType,
					GPLFELNHPJE
				},
				{
					GHKMBHHFNLN.eCrit,
					GFDIJEJMOHD
				},
				{
					GHKMBHHFNLN.eRestraint,
					NAAECJBFOCD
				},
				{
					GHKMBHHFNLN.eBuffCount,
					PBIELGEIMMN
				},
				{
					GHKMBHHFNLN.eBuffLayer,
					DCKENFBLHHL
				},
				{
					GHKMBHHFNLN.eStageRound,
					CEACHNPLOIJ
				},
				{
					GHKMBHHFNLN.eAttackType,
					KHEIFGLIKOI
				},
				{
					GHKMBHHFNLN.eDamageElementType,
					GLODMHJNEKO
				},
				{
					GHKMBHHFNLN.eDamageType,
					OENPGGKHJKE
				},
				{
					GHKMBHHFNLN.eTargetDis,
					DCJLJFHGIGK
				},
				{
					GHKMBHHFNLN.eUplineGun,
					GIJKEALOHEB
				},
				{
					GHKMBHHFNLN.eDeadCount,
					JOKMEOHBCPH
				},
				{
					GHKMBHHFNLN.eLimitDamageElemnt,
					JMKHGONAJPO
				},
				{
					GHKMBHHFNLN.eLimitDamgeType,
					MHDLIGKADBG
				},
				{
					GHKMBHHFNLN.eKillLimit,
					DJBMGDNBLEN
				},
				{
					GHKMBHHFNLN.eLineUpGunId,
					JOMNGCILOEJ
				},
				{
					GHKMBHHFNLN.eLineUpGunCount,
					HIICFGKOBHM
				},
				{
					GHKMBHHFNLN.eActiveSkillCast,
					EAAADINOIMN
				},
				{
					GHKMBHHFNLN.eNoneUnderAttack,
					DCPBKIEDBPM
				},
				{
					GHKMBHHFNLN.eInOneTurn,
					IHIAEEELILN
				},
				{
					GHKMBHHFNLN.eKillAll,
					AKKDAPNPAAJ
				},
				{
					GHKMBHHFNLN.eStageId,
					NJNJGPGLCDB
				},
				{
					GHKMBHHFNLN.eMirageId,
					HJNDAIECDPP
				},
				{
					GHKMBHHFNLN.eRoundCount,
					DDECLABDOHA
				}
			};

			private static bool GLODMHJNEKO(JHPGLPJOJLF BLBAOLKJKLI)
			{
				IKGMKMLDLDI iKGMKMLDLDI = BLBAOLKJKLI.AANLFOIKKFE.HBBMAOBOOPC;
				if (iKGMKMLDLDI.IDNOGJLJMEM.Count == 0)
				{
					return true;
				}
				foreach (uint item in iKGMKMLDLDI.IDNOGJLJMEM)
				{
					if (BLBAOLKJKLI.IFIDPHOHLCP.PNJBKICKDLH == item)
					{
						return true;
					}
				}
				return false;
			}

			private static bool MHDLIGKADBG(JHPGLPJOJLF BLBAOLKJKLI)
			{
				MBDFOBBKDPK mBDFOBBKDPK = BLBAOLKJKLI.AANLFOIKKFE.GJIBFGPDMKK;
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				foreach (KPMGCBPIFBH item in list)
				{
					if (!item.ABNKINHJJGO)
					{
						continue;
					}
					NIPANDMMDAJ.HANKHCGHOPB hANKHCGHOPB = BLBAOLKJKLI.IJFBFLMFPCN.GJMFPHBDIHK(item).KMGKAMPGNAK;
					if (hANKHCGHOPB == null)
					{
						continue;
					}
					foreach (MPMBGOIILHO item2 in hANKHCGHOPB.IOJBNBGPCAF)
					{
						if (item2.BOEJKPDMCBH != 0 && !item2.DADFPGEDGAK)
						{
							if (mBDFOBBKDPK.ODEOPMDDEOP == 1 && item2.ODEOPMDDEOP != 1)
							{
								return false;
							}
							if (mBDFOBBKDPK.ODEOPMDDEOP == 2 && item2.ODEOPMDDEOP != 2)
							{
								return false;
							}
							if (mBDFOBBKDPK.ODEOPMDDEOP == 3 && item2.MNJGHFIMECB != 1 && item2.MNJGHFIMECB != 2)
							{
								return false;
							}
							if (mBDFOBBKDPK.ODEOPMDDEOP == 4 && item2.JBIKOJNGKIP != 3)
							{
								return false;
							}
							if (mBDFOBBKDPK.ODEOPMDDEOP == 5 && item2.JBIKOJNGKIP != 1)
							{
								return false;
							}
						}
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return true;
			}

			private static bool GFDIJEJMOHD(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (!BLBAOLKJKLI.AANLFOIKKFE.INGEMEJLHII.HJCBOOEOGNA)
				{
					return true;
				}
				return BLBAOLKJKLI.IFIDPHOHLCP.FBNGPDLOGJI;
			}

			private static bool NJNJGPGLCDB(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (BLBAOLKJKLI.AANLFOIKKFE.KEGLFMIHLDD.MEKILAIFELI.Count == 0)
				{
					return true;
				}
				if (BLBAOLKJKLI.IMGJCKONECM == null || BLBAOLKJKLI.IMGJCKONECM.EEJDOMEICDN.GJPJLECLPHJ == null)
				{
					return false;
				}
				uint item = BLBAOLKJKLI.IMGJCKONECM.EEJDOMEICDN.GJPJLECLPHJ.BJHIGAPDGBP;
				return BLBAOLKJKLI.AANLFOIKKFE.KEGLFMIHLDD.MEKILAIFELI.Contains(item);
			}

			private static bool EAAADINOIMN(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (!BLBAOLKJKLI.AANLFOIKKFE.FCJIOGDHFAC.FLCOIOKOIEJ)
				{
					return true;
				}
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<NIPANDMMDAJ> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.BPNNBLKPKGL();
				PLDNADKNAIA.Clear();
				jHIPCCLDIPC.LLFPMFNNBDF.BAEJOMPABJD(ref PLDNADKNAIA);
				foreach (NIPANDMMDAJ item in PLDNADKNAIA)
				{
					if (!item.ILIOCOHKLHM())
					{
						continue;
					}
					foreach (IPKKJDNGJBA item2 in item.KMGKAMPGNAK.DAIOGJKELHJ)
					{
						if (item2.MNJGHFIMECB == 3)
						{
							return false;
						}
					}
				}
				global::CBJBMMNFNCJ<List<NIPANDMMDAJ>>.ReleaseGlobal(PLDNADKNAIA);
				return true;
			}

			private static bool DCJLJFHGIGK(JHPGLPJOJLF BLBAOLKJKLI)
			{
				KJEABEPHCDA kJEABEPHCDA = BLBAOLKJKLI.AANLFOIKKFE.FPCEPLIAIMD;
				if (BLBAOLKJKLI.KKGEHCPMFDC == null || BLBAOLKJKLI.CHOJAILHNIJ == null)
				{
					return false;
				}
				return CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OEOECJDKKGM.OHBEPEJDKND(BLBAOLKJKLI.KKGEHCPMFDC.BHHDFGNPJGE, BLBAOLKJKLI.CHOJAILHNIJ.BHHDFGNPJGE), fix64.MEKONCAOKFG(100))) >= kJEABEPHCDA.GIKDHDCMPEI;
			}

			private static bool NAAECJBFOCD(JHPGLPJOJLF BLBAOLKJKLI)
			{
				uint dCJJLEGPEJJ = BLBAOLKJKLI.AANLFOIKKFE.PBIHDPFMDFN.DCJJLEGPEJJ;
				switch (dCJJLEGPEJJ)
				{
				case 0u:
					return true;
				case 1u:
				case 2u:
					return BLBAOLKJKLI.IFIDPHOHLCP.DCJJLEGPEJJ == dCJJLEGPEJJ;
				case 3u:
					if (BLBAOLKJKLI.IFIDPHOHLCP.DCJJLEGPEJJ != 1)
					{
						return BLBAOLKJKLI.IFIDPHOHLCP.DCJJLEGPEJJ == 2;
					}
					return true;
				default:
					return false;
				}
			}

			private static bool NMCHHDGEDEN(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (BLBAOLKJKLI.AANLFOIKKFE.OMJIGGHDBNE.BCDMMPBODDM.Count == 0)
				{
					return true;
				}
				if (BLBAOLKJKLI.CHOJAILHNIJ == null || !BLBAOLKJKLI.CHOJAILHNIJ.OCKGAKBIJOF<PILEAFKLJDG>())
				{
					return false;
				}
				foreach (uint item in BLBAOLKJKLI.AANLFOIKKFE.OMJIGGHDBNE.BCDMMPBODDM)
				{
					if (BLBAOLKJKLI.CHOJAILHNIJ.MCGAGLHLLPG == item)
					{
						return true;
					}
				}
				return false;
			}

			private static bool GIJKEALOHEB(JHPGLPJOJLF BLBAOLKJKLI)
			{
				FGDAMOFDLHP fGDAMOFDLHP = BLBAOLKJKLI.AANLFOIKKFE.FFDPEHIMMBK;
				if (fGDAMOFDLHP.OPEILMDEOON == 0)
				{
					return true;
				}
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				int num = -1;
				foreach (KPMGCBPIFBH item in list)
				{
					if (item == null || !item.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG AAKDAINNPBB))
					{
						continue;
					}
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL);
					if (fGDAMOFDLHP.OPEILMDEOON == 1 && dataById != null && dataById.LLHOLOLDGHL != 4)
					{
						global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
						return false;
					}
					if (fGDAMOFDLHP.OPEILMDEOON == 2 && item.KBFDJBKDJDN != 1)
					{
						global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
						return false;
					}
					if (fGDAMOFDLHP.OPEILMDEOON == 3 && item.KBFDJBKDJDN != 3)
					{
						global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
						return false;
					}
					if (fGDAMOFDLHP.OPEILMDEOON == 4 && item.KBFDJBKDJDN != 2)
					{
						global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
						return false;
					}
					if (fGDAMOFDLHP.OPEILMDEOON == 5 && dataById != null)
					{
						if (num > 0 && num != dataById.AGOJPOMBPDK)
						{
							global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
							return false;
						}
						num = (int)dataById.AGOJPOMBPDK;
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return true;
			}

			private static bool CEACHNPLOIJ(JHPGLPJOJLF BLBAOLKJKLI)
			{
				KAHFKCGLELP kAHFKCGLELP = BLBAOLKJKLI.AANLFOIKKFE.NGAPGDLBAIP;
				return ((JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA).MFHPALHOEEK.EJJHKBHIGPH <= kAHFKCGLELP.ANAMKMEMMFG;
			}

			private static bool JOKMEOHBCPH(JHPGLPJOJLF BLBAOLKJKLI)
			{
				NMLPDEHKHLC nMLPDEHKHLC = BLBAOLKJKLI.AANLFOIKKFE.FLPDBGJHIJI;
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				int num = 0;
				foreach (KPMGCBPIFBH item in list)
				{
					if (item != null && item.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG _) && item.LADOMFNPHAO)
					{
						num++;
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return num <= nMLPDEHKHLC.BJJFANNPFCL;
			}

			private static bool DCPBKIEDBPM(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (!BLBAOLKJKLI.AANLFOIKKFE.LLKKFBBILAC.HPMHJJIKKOL)
				{
					return true;
				}
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				foreach (KPMGCBPIFBH item in list)
				{
					if (item != null && item.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG _))
					{
						int num = item.JMJGDAGECHD(DevelopProperty.MaxHp);
						if (item.FNLEFMLEHNK < num)
						{
							global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
							return false;
						}
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return true;
			}

			private static bool PBIELGEIMMN(JHPGLPJOJLF BLBAOLKJKLI)
			{
				MBPDPDPBMEC mBPDPDPBMEC = BLBAOLKJKLI.AANLFOIKKFE.HBJCCGKFHGH;
				KPMGCBPIFBH kPMGCBPIFBH = null;
				if (mBPDPDPBMEC.HPMLIOLJFFH == 1)
				{
					kPMGCBPIFBH = BLBAOLKJKLI.CHOJAILHNIJ;
				}
				else if (mBPDPDPBMEC.HPMLIOLJFFH == 2)
				{
					kPMGCBPIFBH = BLBAOLKJKLI.KKGEHCPMFDC;
				}
				uint num = 0u;
				if (kPMGCBPIFBH != null && kPMGCBPIFBH.CIDMEPDFGNC<PAHBFDAMEIH>(out PAHBFDAMEIH AAKDAINNPBB))
				{
					foreach (EGIAOLOPOLM item in AAKDAINNPBB.DIKIAIPKKEG)
					{
						if (!item.LADOMFNPHAO && mBPDPDPBMEC.NFFKJPBFJEF != 0 && (item.OOFNHKBPKHK.NFFKJPBFJEF & mBPDPDPBMEC.NFFKJPBFJEF) == mBPDPDPBMEC.NFFKJPBFJEF)
						{
							num++;
						}
					}
				}
				if (num >= mBPDPDPBMEC.DMOIIKPODHD)
				{
					return true;
				}
				return false;
			}

			private static bool KHEIFGLIKOI(JHPGLPJOJLF BLBAOLKJKLI)
			{
				foreach (uint item in BLBAOLKJKLI.AANLFOIKKFE.LLNAKGMEPKM.DHPANBCDGOD)
				{
					if (item == BLBAOLKJKLI.IFIDPHOHLCP.MNJGHFIMECB)
					{
						return true;
					}
				}
				return false;
			}

			private static bool JMKHGONAJPO(JHPGLPJOJLF BLBAOLKJKLI)
			{
				LLEMICOGABE lLEMICOGABE = BLBAOLKJKLI.AANLFOIKKFE.GPMKFPHBFGO;
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				foreach (KPMGCBPIFBH item in list)
				{
					if (!item.ABNKINHJJGO)
					{
						continue;
					}
					NIPANDMMDAJ.HANKHCGHOPB hANKHCGHOPB = BLBAOLKJKLI.IJFBFLMFPCN.GJMFPHBDIHK(item).KMGKAMPGNAK;
					if (hANKHCGHOPB == null)
					{
						continue;
					}
					foreach (MPMBGOIILHO item2 in hANKHCGHOPB.IOJBNBGPCAF)
					{
						if (item2.BOEJKPDMCBH != 0 && !item2.DADFPGEDGAK && item2.PNJBKICKDLH != lLEMICOGABE.PNJBKICKDLH)
						{
							return false;
						}
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return true;
			}

			private static bool HIICFGKOBHM(JHPGLPJOJLF BLBAOLKJKLI)
			{
				DDIAHMIPHON dDIAHMIPHON = BLBAOLKJKLI.AANLFOIKKFE.AJOOBJFKBPK;
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				int num = 0;
				foreach (KPMGCBPIFBH item in list)
				{
					if (item != null && item.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG _))
					{
						num++;
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return num <= dDIAHMIPHON.BPOOIOBJPLL;
			}

			private static bool PHOBGFIJEIB(JHPGLPJOJLF BLBAOLKJKLI)
			{
				List<uint> jPPLBGJJGFP = BLBAOLKJKLI.AANLFOIKKFE.JGEKLFEBGLA.JPPLBGJJGFP;
				if (jPPLBGJJGFP.Count == 0)
				{
					return true;
				}
				foreach (uint item in jPPLBGJJGFP)
				{
					if (item == BLBAOLKJKLI.IFIDPHOHLCP.BOEJKPDMCBH)
					{
						return true;
					}
				}
				return false;
			}

			public static bool GDBAHLOENOJ(GHKMBHHFNLN KMOEEMLKOPC, out Func<JHPGLPJOJLF, bool> GLOMABFJPLO)
			{
				if (NAAKAIHFNNJ.TryGetValue(KMOEEMLKOPC, out GLOMABFJPLO))
				{
					return true;
				}
				NKPCJIMOOLG.HCACLDKOOCC("ChallengeCondition 配置错误 " + KMOEEMLKOPC);
				return false;
			}

			private static bool JOMNGCILOEJ(JHPGLPJOJLF BLBAOLKJKLI)
			{
				KCNDFOCOGJL kCNDFOCOGJL = BLBAOLKJKLI.AANLFOIKKFE.NFJGECLPPJD;
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHIPCCLDIPC.PLPMIMIMGCB, list);
				foreach (KPMGCBPIFBH item in list)
				{
					if (item != null && item.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG AAKDAINNPBB) && kCNDFOCOGJL.MBKDIPHKEFF.Contains(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL))
					{
						global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
						return true;
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return false;
			}

			public LCMDAEHINKP()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}

			private static bool BOAFIMLJOGF(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (BLBAOLKJKLI.AANLFOIKKFE.OAIOPKLLMDG.MBKDIPHKEFF.Count == 0)
				{
					return true;
				}
				if (BLBAOLKJKLI.CHOJAILHNIJ == null || !BLBAOLKJKLI.CHOJAILHNIJ.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB))
				{
					return false;
				}
				foreach (uint item in BLBAOLKJKLI.AANLFOIKKFE.OAIOPKLLMDG.MBKDIPHKEFF)
				{
					if (AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL == item)
					{
						return true;
					}
				}
				return false;
			}

			private static bool OENPGGKHJKE(JHPGLPJOJLF BLBAOLKJKLI)
			{
				FAIKFOEMKIL fAIKFOEMKIL = BLBAOLKJKLI.AANLFOIKKFE.NDFEACHDIKA;
				if (fAIKFOEMKIL.ODEOPMDDEOP == 0)
				{
					return true;
				}
				return fAIKFOEMKIL.ODEOPMDDEOP == BLBAOLKJKLI.IFIDPHOHLCP.ODEOPMDDEOP;
			}

			private static bool AKKDAPNPAAJ(JHPGLPJOJLF BLBAOLKJKLI)
			{
				OOKLJBCKLIG oOKLJBCKLIG = BLBAOLKJKLI.AANLFOIKKFE.EJBHLFBEJEA;
				JHIPCCLDIPC jHIPCCLDIPC = (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA;
				StageSide jHFANBOIACB = jHIPCCLDIPC.PEMKBPECDED;
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				jHIPCCLDIPC.IDHPIPJFOED.AFMOPCJIFLJ(jHFANBOIACB, list);
				int num = -1;
				foreach (KPMGCBPIFBH item in list)
				{
					if (!item.ABNKINHJJGO)
					{
						continue;
					}
					if (!item.LADOMFNPHAO)
					{
						global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
						return false;
					}
					CIMBKNEIJFD cIMBKNEIJFD = BLBAOLKJKLI.IJFBFLMFPCN.GJMFPHBDIHK(item).HDMMNGBHCON();
					KPMGCBPIFBH kPMGCBPIFBH = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(cIMBKNEIJFD.NEBJAGIIOKC);
					if (oOKLJBCKLIG.ACDLLHIDMIF != 0)
					{
						uint num2 = 0u;
						if (kPMGCBPIFBH != null && kPMGCBPIFBH.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG AAKDAINNPBB))
						{
							num2 = AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL;
						}
						if (num2 != oOKLJBCKLIG.ACDLLHIDMIF)
						{
							global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
							return false;
						}
					}
					if (oOKLJBCKLIG.CMABBFKHGGD)
					{
						if (num >= 0 && num != cIMBKNEIJFD.BHPLLLDCHPB)
						{
							global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
							return false;
						}
						num = cIMBKNEIJFD.BHPLLLDCHPB;
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return true;
			}

			private static bool DJBMGDNBLEN(JHPGLPJOJLF BLBAOLKJKLI)
			{
				JOIFLHLJADF jOIFLHLJADF = BLBAOLKJKLI.AANLFOIKKFE.MPIJALCLNMA;
				if (jOIFLHLJADF.LEHCFPJJAOJ.Count == 0)
				{
					return true;
				}
				if (BLBAOLKJKLI.CHOJAILHNIJ != null && BLBAOLKJKLI.CHOJAILHNIJ.CIDMEPDFGNC<JHPMCBGCEDG>(out JHPMCBGCEDG AAKDAINNPBB) && jOIFLHLJADF.LEHCFPJJAOJ.Contains(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL))
				{
					return true;
				}
				return false;
			}

			private static bool DCKENFBLHHL(JHPGLPJOJLF BLBAOLKJKLI)
			{
				BMKKJNNPFAO bMKKJNNPFAO = BLBAOLKJKLI.AANLFOIKKFE.CHPAAPGNBJD;
				KPMGCBPIFBH kPMGCBPIFBH = null;
				if (bMKKJNNPFAO.HPMLIOLJFFH == 1)
				{
					kPMGCBPIFBH = BLBAOLKJKLI.CHOJAILHNIJ;
				}
				else if (bMKKJNNPFAO.HPMLIOLJFFH == 2)
				{
					kPMGCBPIFBH = BLBAOLKJKLI.KKGEHCPMFDC;
				}
				if (kPMGCBPIFBH == null)
				{
					return false;
				}
				List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
				list.Clear();
				if (bMKKJNNPFAO.GPKFJNBHPEA == 1)
				{
					list.Add(kPMGCBPIFBH);
				}
				else if (bMKKJNNPFAO.GPKFJNBHPEA == 2)
				{
					((JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA).IDHPIPJFOED.AFMOPCJIFLJ(kPMGCBPIFBH.HPMLIOLJFFH, list);
				}
				int num = 0;
				foreach (KPMGCBPIFBH item in list)
				{
					if (item == null || !item.CIDMEPDFGNC<PAHBFDAMEIH>(out PAHBFDAMEIH AAKDAINNPBB))
					{
						continue;
					}
					foreach (EGIAOLOPOLM item2 in AAKDAINNPBB.DIKIAIPKKEG)
					{
						if (!item2.LADOMFNPHAO && bMKKJNNPFAO.MNLOBDNHMLN.Contains(item2.MCECGOJNAPA))
						{
							num += item2.NGPABPFGPOL;
						}
					}
				}
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
				return num >= bMKKJNNPFAO.EMNKEDHCHKD;
			}

			private static bool PFEJHLFMFMJ(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (!BLBAOLKJKLI.AANLFOIKKFE.BOPKJEAPOCD.BBFFJKCEMCM)
				{
					return true;
				}
				if (BLBAOLKJKLI.IMGJCKONECM == null)
				{
					return false;
				}
				JMMDJNPBBBM jMMDJNPBBBM = BLBAOLKJKLI.IMGJCKONECM.EEJDOMEICDN?.AKKIOHAPEMJ;
				if (jMMDJNPBBBM != null && jMMDJNPBBBM.ILFMDHCHEIA == 3)
				{
					return true;
				}
				return false;
			}

			private static bool IHIAEEELILN(JHPGLPJOJLF BLBAOLKJKLI)
			{
				/*Error: Unknown opcode: 0x24*/;
			}

			private static bool JPPJBIKPOLP(JHPGLPJOJLF BLBAOLKJKLI)
			{
				List<int> nKPBBPIIBHB = BLBAOLKJKLI.AANLFOIKKFE.GIGBDENACFK.NKPBBPIIBHB;
				if (nKPBBPIIBHB.Count == 0)
				{
					return true;
				}
				if (BLBAOLKJKLI.KKGEHCPMFDC == null)
				{
					return false;
				}
				if (BLBAOLKJKLI.KKGEHCPMFDC.CIDMEPDFGNC<MMLFBPDHPKM>(out MMLFBPDHPKM AAKDAINNPBB) && AAKDAINNPBB.LCJGEJKPIFD != null && nKPBBPIIBHB.Contains(AAKDAINNPBB.LCJGEJKPIFD.LLHOLOLDGHL))
				{
					return true;
				}
				if (BLBAOLKJKLI.KKGEHCPMFDC.CIDMEPDFGNC<EFCPCOHNMBL>(out EFCPCOHNMBL AAKDAINNPBB2) && AAKDAINNPBB2.LAKPIFHEBAD != null && nKPBBPIIBHB.Contains(AAKDAINNPBB2.LAKPIFHEBAD.EHJGHLOHAAP()))
				{
					return true;
				}
				if (BLBAOLKJKLI.KKGEHCPMFDC.CIDMEPDFGNC<KLKCECHCDCL>(out KLKCECHCDCL AAKDAINNPBB3) && AAKDAINNPBB3.HLHFOFNDINC != null && nKPBBPIIBHB.Contains(AAKDAINNPBB3.HLHFOFNDINC.EHJGHLOHAAP()))
				{
					return true;
				}
				if (BLBAOLKJKLI.KKGEHCPMFDC.GGHOMCKIIKB && nKPBBPIIBHB.Contains(4))
				{
					return true;
				}
				return false;
			}

			private static bool PPBBCLGNCKO(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (BLBAOLKJKLI.AANLFOIKKFE.DEFMOMAFFBC.PKEHECLMGCE == 0)
				{
					return true;
				}
				if (BLBAOLKJKLI.IMGJCKONECM == null || BLBAOLKJKLI.IMGJCKONECM.EEJDOMEICDN.GJPJLECLPHJ == null)
				{
					return false;
				}
				uint num = BLBAOLKJKLI.IMGJCKONECM.EEJDOMEICDN.ONCPBMPOKDG;
				if (num == 0)
				{
					num = BLBAOLKJKLI.IMGJCKONECM.EEJDOMEICDN.GJPJLECLPHJ.BDJMJJMOJBK;
				}
				return num >= BLBAOLKJKLI.AANLFOIKKFE.DEFMOMAFFBC.PKEHECLMGCE;
			}

			private static bool GPLFELNHPJE(JHPGLPJOJLF BLBAOLKJKLI)
			{
				List<uint> jBIKOJNGKIP = BLBAOLKJKLI.AANLFOIKKFE.EGPPKLNKOEA.JBIKOJNGKIP;
				if (jBIKOJNGKIP == null || jBIKOJNGKIP.Count == 0)
				{
					return true;
				}
				return jBIKOJNGKIP.Contains(BLBAOLKJKLI.IFIDPHOHLCP.JBIKOJNGKIP);
			}
		}

		public class ADJCLNJPGIB : PIBAKNMPGIO, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			private INNEPKDCCGK PEIMNEINELE;

			private LAEBHMIKPNN ICMHLHAMOJC;

			private BDPAHNAAMBG NBKMBBGNFHN;

			private Func<JHPGLPJOJLF, bool> EIFOAPJMFJI;

			private FECKHMJOGMK GLHNBEBFIHD;

			private uint LOBAFADEJNL;

			public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BIHNCJIOJLJ>(ICHKEFEMKFB), MLJAAIOBKGA);
				NABDBLKPDDI();
			}

			public ADJCLNJPGIB()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}

			public uint IKGLCCPIDLH()
			{
				return LOBAFADEJNL;
			}

			public ADJCLNJPGIB(BDPAHNAAMBG HLIPHBIPNJE, uint KMOEEMLKOPC, string MIALEJJCMLJ)
			{
				NBKMBBGNFHN = HLIPHBIPNJE;
				if (KMOEEMLKOPC >= 31)
				{
					NKPCJIMOOLG.HCACLDKOOCC("ChallengeCondition 不存在 " + KMOEEMLKOPC);
					return;
				}
				LCMDAEHINKP.GDBAHLOENOJ((GHKMBHHFNLN)KMOEEMLKOPC, out EIFOAPJMFJI);
				GLHNBEBFIHD = global::CBJBMMNFNCJ<FECKHMJOGMK>.BPNNBLKPKGL();
				GLHNBEBFIHD.PKBKGFGNFBL(KMOEEMLKOPC, MIALEJJCMLJ);
				LOBAFADEJNL = KMOEEMLKOPC;
			}

			public bool JPGGJIDOMLD(JHPGLPJOJLF BLBAOLKJKLI)
			{
				if (EIFOAPJMFJI == null)
				{
					return false;
				}
				BLBAOLKJKLI.AANLFOIKKFE = GLHNBEBFIHD;
				return EIFOAPJMFJI(BLBAOLKJKLI);
			}

			public BIHNCJIOJLJ BBLNPNBJLAG(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new BIHNCJIOJLJ
				{
					PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
					ICMHLHAMOJC = OGLGGHCHOLG.GFCEJIIKLAD,
					NBKMBBGNFHN = MLJAAIOBKGA.DCNPFJFDNCK(NBKMBBGNFHN),
					GLHNBEBFIHD = MLJAAIOBKGA.DCNPFJFDNCK(GLHNBEBFIHD),
					LOBAFADEJNL = LOBAFADEJNL
				};
			}

			public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BBLNPNBJLAG(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			protected void KDDHKNKGMEJ(in BIHNCJIOJLJ PPLPPMNNCAD, EEOOCJKKFLF MLJAAIOBKGA)
			{
				PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(PPLPPMNNCAD.PEIMNEINELE);
				ICMHLHAMOJC = MLJAAIOBKGA.DIIELFEDCEA<LAEBHMIKPNN>(PPLPPMNNCAD.ICMHLHAMOJC);
				NBKMBBGNFHN = MLJAAIOBKGA.DIIELFEDCEA<BDPAHNAAMBG>(PPLPPMNNCAD.NBKMBBGNFHN);
				GLHNBEBFIHD = MLJAAIOBKGA.DIIELFEDCEA<FECKHMJOGMK>(PPLPPMNNCAD.GLHNBEBFIHD);
				LOBAFADEJNL = PPLPPMNNCAD.LOBAFADEJNL;
			}

			public void GCOIBHGFMOC()
			{
				PEIMNEINELE = null;
				ICMHLHAMOJC = null;
				EIFOAPJMFJI = null;
				if (GLHNBEBFIHD != null)
				{
					global::CBJBMMNFNCJ<FECKHMJOGMK>.ReleaseGlobal(GLHNBEBFIHD);
					GLHNBEBFIHD = null;
				}
			}

			public void NABDBLKPDDI()
			{
				LCMDAEHINKP.GDBAHLOENOJ((GHKMBHHFNLN)LOBAFADEJNL, out EIFOAPJMFJI);
			}

			public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				PEIMNEINELE = null;
				HNHBCCDGDDP.OHBIFCKAMBO(ICMHLHAMOJC);
				ICMHLHAMOJC = null;
				HNHBCCDGDDP.OHBIFCKAMBO(NBKMBBGNFHN);
				NBKMBBGNFHN = null;
				HNHBCCDGDDP.OHBIFCKAMBO(GLHNBEBFIHD);
				GLHNBEBFIHD = null;
				LOBAFADEJNL = 0u;
			}
		}

		internal enum OLBEHBBBKPD
		{
			None,
			AttackEnemy,
			ApplyBuff,
			KillCount,
			DispelBuff,
			ExAction,
			BreakCover,
			Complete,
			CastAbility,
			DamageWillValue,
			DamageValue
		}

		public interface OFMCNGGJIDM
		{
			HMBMJJCNIIJ IAELBMGFJPG { get; }

			bool FFLPOHGNOJL { get; }

			void OACDNKPJMLC();

			uint IKGLCCPIDLH();

			void GCOIBHGFMOC();

			void NGCOELIPMAK(FOJPKGOBKPG ELPAMAJNKNH);
		}

		public abstract class KJKJPMEMJFH<TINFO> : OFMCNGGJIDM, AGJJAJMOEEO, ADBLGNPIBCJ where TINFO : class, FOJPKGOBKPG
		{
			protected uint DHPJGJHPAEF;

			protected uint KPHBBJBENBF;

			protected BDPAHNAAMBG BKAPAIBCGOD;

			protected IBCGBHJGJNA MMPFNDMDJFN;

			protected List<ADJCLNJPGIB> KHPNAADEPBP = new List<ADJCLNJPGIB>();

			protected static readonly bool NOGPHLPJKDB;

			protected uint KMBHCHEMMHN;

			protected uint JKOPDFEECGM;

			protected bool PHKEJJPKELG;

			protected KBBGGHPPGPP DCAGNDNIMIN;

			[CompilerGenerated]
			private HMBMJJCNIIJ ENDLJJPKBLG__BackingField;

			private bool NHJBGIAIJKL;

			public bool FFLPOHGNOJL => PHKEJJPKELG;

			public HMBMJJCNIIJ IAELBMGFJPG
			{
				[CompilerGenerated]
				get
				{
					return ENDLJJPKBLG__BackingField;
				}
				[CompilerGenerated]
				protected set
				{
					ENDLJJPKBLG__BackingField = value;
				}
			}

			protected void CEAGONJCAGI(uint KCGEGMACEIA = 1u)
			{
				KMBHCHEMMHN += KCGEGMACEIA;
				if (NOGPHLPJKDB)
				{
					KOEMNMMJFCG($"计数器增加计数 = {this}  计数:{KCGEGMACEIA} 当前计数:{KMBHCHEMMHN}");
				}
				if (KMBHCHEMMHN >= JKOPDFEECGM)
				{
					if (NOGPHLPJKDB)
					{
						KOEMNMMJFCG($"计数器计数成功 = {this}  当前计数:{KMBHCHEMMHN} 所需计数:{JKOPDFEECGM}");
					}
					PHKEJJPKELG = true;
				}
			}

			public KJKJPMEMJFH(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
			{
				DCAGNDNIMIN = HFHIFOGHKIJ;
				KMBHCHEMMHN = 0u;
				DHPJGJHPAEF = HFHIFOGHKIJ.BJHIGAPDGBP;
				KPHBBJBENBF = HFHIFOGHKIJ.IIBBFIKLKGA;
				JKOPDFEECGM = HFHIFOGHKIJ.DFIOBBPEBIE;
				BKAPAIBCGOD = HLIPHBIPNJE;
				MMPFNDMDJFN = HLIPHBIPNJE.MMPFNDMDJFN;
				FABNOAHBNFP();
			}

			public void NGCOELIPMAK(FOJPKGOBKPG ELPAMAJNKNH)
			{
				if (!PHKEJJPKELG)
				{
					if (ELPAMAJNKNH is TINFO)
					{
						DFDGHGPJDDM((TINFO)ELPAMAJNKNH);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC($"成就条件类型错误:{DHPJGJHPAEF}");
					}
				}
			}

			public void OACDNKPJMLC()
			{
				if (NHJBGIAIJKL && !PHKEJJPKELG)
				{
					if (NOGPHLPJKDB)
					{
						KOEMNMMJFCG($"回合开始清空计数 = {this}");
					}
					KMBHCHEMMHN = 0u;
				}
			}

			private void KEEGOIHEOEA(uint KMOEEMLKOPC, string MIALEJJCMLJ)
			{
				if (KMOEEMLKOPC == 26)
				{
					NHJBGIAIJKL = true;
				}
				if (KMOEEMLKOPC != 0)
				{
					ADJCLNJPGIB item = new ADJCLNJPGIB(BKAPAIBCGOD, KMOEEMLKOPC, MIALEJJCMLJ);
					KHPNAADEPBP.Add(item);
				}
			}

			protected void KDDHKNKGMEJ(in FJHONELNGAM GCKKENCPHMK, EEOOCJKKFLF MLJAAIOBKGA)
			{
				DHPJGJHPAEF = GCKKENCPHMK.DHPJGJHPAEF;
				KPHBBJBENBF = GCKKENCPHMK.KPHBBJBENBF;
				BKAPAIBCGOD = MLJAAIOBKGA.DIIELFEDCEA<BDPAHNAAMBG>(GCKKENCPHMK.BKAPAIBCGOD);
				MMPFNDMDJFN = MLJAAIOBKGA.DIIELFEDCEA<IBCGBHJGJNA>(GCKKENCPHMK.MMPFNDMDJFN);
				List<ADJCLNJPGIB> kHPNAADEPBP = MLJAAIOBKGA.HMAHCAJJIFG<List<ADJCLNJPGIB>, ADJCLNJPGIB>(GCKKENCPHMK.KHPNAADEPBP);
				KHPNAADEPBP = kHPNAADEPBP;
				KMBHCHEMMHN = GCKKENCPHMK.KMBHCHEMMHN;
				JKOPDFEECGM = GCKKENCPHMK.JKOPDFEECGM;
				PHKEJJPKELG = GCKKENCPHMK.PHKEJJPKELG;
				if (GCKKENCPHMK.DCAGNDNIMIN.OBNIGNBCFLG != 0)
				{
					DCAGNDNIMIN = LKPKEOCIFAI.JMKMPCCKDOG.GetDataById(GCKKENCPHMK.DCAGNDNIMIN.OBNIGNBCFLG);
				}
				else
				{
					DCAGNDNIMIN = null;
				}
				IAELBMGFJPG = (HMBMJJCNIIJ)GCKKENCPHMK.IAELBMGFJPG;
				NHJBGIAIJKL = GCKKENCPHMK.NHJBGIAIJKL;
			}

			public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, DABEOGGIJMD(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			protected void KOEMNMMJFCG(string NHGBGIJMPBF)
			{
				NKPCJIMOOLG.CKHGCCLDHFA("[挑战成就]  " + NHGBGIJMPBF);
			}

			protected abstract void DFDGHGPJDDM(TINFO ELPAMAJNKNH);

			public void GCOIBHGFMOC()
			{
				foreach (ADJCLNJPGIB item in KHPNAADEPBP)
				{
					item?.GCOIBHGFMOC();
				}
				KHPNAADEPBP.Clear();
				KHPNAADEPBP = null;
			}

			public KJKJPMEMJFH()
			{
			}

			public FJHONELNGAM DABEOGGIJMD(EEOOCJKKFLF MLJAAIOBKGA)
			{
				FJHONELNGAM result = new FJHONELNGAM
				{
					DHPJGJHPAEF = DHPJGJHPAEF,
					KPHBBJBENBF = KPHBBJBENBF,
					BKAPAIBCGOD = MLJAAIOBKGA.DCNPFJFDNCK(BKAPAIBCGOD),
					MMPFNDMDJFN = MLJAAIOBKGA.DCNPFJFDNCK(MMPFNDMDJFN),
					KHPNAADEPBP = MLJAAIOBKGA.JFMHLCOKBOA(KHPNAADEPBP),
					KMBHCHEMMHN = KMBHCHEMMHN,
					JKOPDFEECGM = JKOPDFEECGM,
					PHKEJJPKELG = PHKEJJPKELG
				};
				if (DCAGNDNIMIN != null)
				{
					result.DCAGNDNIMIN = new OGLGGHCHOLG(OGLGGHCHOLG.JMDCJDPOLLM.TABLE_DATA, DCAGNDNIMIN.GetID(), 0);
				}
				result.IAELBMGFJPG = (int)IAELBMGFJPG;
				result.NHJBGIAIJKL = NHJBGIAIJKL;
				return result;
			}

			static KJKJPMEMJFH()
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public override string ToString()
			{
				return $" 计数器ID = ID:{DHPJGJHPAEF}  计数器类型:{KPHBBJBENBF} 计数器args:{DCAGNDNIMIN.DDIGFNPEALJ} ";
			}

			public uint IKGLCCPIDLH()
			{
				return DHPJGJHPAEF;
			}

			public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<FJHONELNGAM>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			protected bool IFKKFDGBFKH(JHPGLPJOJLF BLBAOLKJKLI)
			{
				BLBAOLKJKLI.IMGJCKONECM = BKAPAIBCGOD.PEIMNEINELE;
				BLBAOLKJKLI.IJFBFLMFPCN = BKAPAIBCGOD;
				foreach (ADJCLNJPGIB item in KHPNAADEPBP)
				{
					if (!item.JPGGJIDOMLD(BLBAOLKJKLI))
					{
						if (NOGPHLPJKDB)
						{
							KOEMNMMJFCG($"Condition检测失败 {this}  参数:{BLBAOLKJKLI}");
						}
						return false;
					}
					if (NOGPHLPJKDB)
					{
						KOEMNMMJFCG($"Condition检测成功 {this}  参数:{BLBAOLKJKLI}");
					}
				}
				if (NOGPHLPJKDB)
				{
					KOEMNMMJFCG($"所有Condition检测成功 = {this}");
				}
				return true;
			}

			private void FABNOAHBNFP()
			{
				if (NOGPHLPJKDB)
				{
					KOEMNMMJFCG($"添加计数器 = {this}");
				}
				KEEGOIHEOEA(DCAGNDNIMIN.OPCOCAAFCKD, DCAGNDNIMIN.KCPPDJDPNHJ);
				KEEGOIHEOEA(DCAGNDNIMIN.OAMOEBBEAFD, DCAGNDNIMIN.NMILCOEHABC);
				KEEGOIHEOEA(DCAGNDNIMIN.FNOKNNBMMAC, DCAGNDNIMIN.GGJKEBCKKLP);
				KEEGOIHEOEA(DCAGNDNIMIN.PEEFPIKIIHI, DCAGNDNIMIN.DOFMPDKOKCL);
				KEEGOIHEOEA(DCAGNDNIMIN.FFHAEPBCAKH, DCAGNDNIMIN.ILBPAIOELCG);
			}

			public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				DHPJGJHPAEF = 0u;
				KPHBBJBENBF = 0u;
				HNHBCCDGDDP.OHBIFCKAMBO(BKAPAIBCGOD);
				BKAPAIBCGOD = null;
				MMPFNDMDJFN = null;
				HNHBCCDGDDP.CNCPCIANMPM<List<ADJCLNJPGIB>, ADJCLNJPGIB>(KHPNAADEPBP);
				KHPNAADEPBP = null;
				KMBHCHEMMHN = 0u;
				JKOPDFEECGM = 0u;
				PHKEJJPKELG = false;
				DCAGNDNIMIN = null;
				IAELBMGFJPG = HMBMJJCNIIJ.None;
				NHJBGIAIJKL = false;
			}
		}

		public class IFHPFDBGDPE : KJKJPMEMJFH<MPMBGOIILHO>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			protected void KDDHKNKGMEJ(in PDLDGEBGGLK AKBEFLHNAGJ, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in AKBEFLHNAGJ.NDLNINNCHLP, MLJAAIOBKGA);
			}

			protected override void DFDGHGPJDDM(MPMBGOIILHO ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.IFIDPHOHLCP = new BPIGMLDCGEA
				{
					BOEJKPDMCBH = ELPAMAJNKNH.BOEJKPDMCBH,
					DADFPGEDGAK = ELPAMAJNKNH.DADFPGEDGAK,
					FBNGPDLOGJI = ELPAMAJNKNH.FBNGPDLOGJI,
					PNJBKICKDLH = ELPAMAJNKNH.PNJBKICKDLH,
					DCJJLEGPEJJ = ELPAMAJNKNH.DCJJLEGPEJJ,
					MNJGHFIMECB = ELPAMAJNKNH.MNJGHFIMECB,
					ODEOPMDDEOP = ELPAMAJNKNH.ODEOPMDDEOP,
					JBIKOJNGKIP = ELPAMAJNKNH.JBIKOJNGKIP
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, NCDPCJBCHMM(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public IFHPFDBGDPE()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (3u > 3u)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<PDLDGEBGGLK>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			public PDLDGEBGGLK NCDPCJBCHMM(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new PDLDGEBGGLK
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}

			public IFHPFDBGDPE(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnAttack;
			}
		}

		public class MFEKMLNMJIP : KJKJPMEMJFH<APDBLHDCDNG>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			private uint CFOOPLJPEDP;

			private List<uint> NPGFDPBMKCC = new List<uint>();

			private uint ECAAGBMEIIF;

			public IReadOnlyList<uint> PNOFHCOEBPP => NPGFDPBMKCC;

			public ENDOAFABBLI OFLNPEEICII(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new ENDOAFABBLI
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA),
					CFOOPLJPEDP = CFOOPLJPEDP,
					NPGFDPBMKCC = MLJAAIOBKGA.JFMHLCOKBOA(NPGFDPBMKCC),
					ECAAGBMEIIF = ECAAGBMEIIF
				};
			}

			public MFEKMLNMJIP(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnBuffBirth;
				GIACLDLDNPL();
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				CFOOPLJPEDP = 0u;
				HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(NPGFDPBMKCC);
				NPGFDPBMKCC = null;
				ECAAGBMEIIF = 0u;
			}

			protected override void DFDGHGPJDDM(APDBLHDCDNG ELPAMAJNKNH)
			{
				if (HOEJEPIDHOE(ELPAMAJNKNH))
				{
					JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
					jHPGLPJOJLF.Clear();
					NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
					jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
					jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
					DKELAABJOAP dKELAABJOAP = new DKELAABJOAP
					{
						MCECGOJNAPA = ELPAMAJNKNH.MCECGOJNAPA,
						NFFKJPBFJEF = ELPAMAJNKNH.NFFKJPBFJEF,
						NGPABPFGPOL = ELPAMAJNKNH.NGPABPFGPOL
					};
					jHPGLPJOJLF.IFIDPHOHLCP = new BPIGMLDCGEA
					{
						BOEJKPDMCBH = ELPAMAJNKNH.PHLCGOHMEBK
					};
					if (IFKKFDGBFKH(jHPGLPJOJLF))
					{
						CEAGONJCAGI(dKELAABJOAP.NGPABPFGPOL);
					}
					global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
				}
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<ENDOAFABBLI>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			private bool HOEJEPIDHOE(APDBLHDCDNG ELPAMAJNKNH)
			{
				if (CFOOPLJPEDP == 0)
				{
					for (int i = 0; i < NPGFDPBMKCC.Count; i++)
					{
						if (NPGFDPBMKCC.get_Item(i) == ELPAMAJNKNH.MCECGOJNAPA && (float)ELPAMAJNKNH.GGKKGFIGDFN >= CGEMHMDNGBH.ECFJNJHLJDG(ECAAGBMEIIF, 1f))
						{
							return true;
						}
					}
					return false;
				}
				return APDBLHDCDNG.FFELFKCPFLA((int)CFOOPLJPEDP, ELPAMAJNKNH.NFFKJPBFJEF);
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, OFLNPEEICII(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public MFEKMLNMJIP()
			{
			}

			protected void KDDHKNKGMEJ(in ENDOAFABBLI AKLOKAADMNJ, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in AKLOKAADMNJ.NDLNINNCHLP, MLJAAIOBKGA);
				CFOOPLJPEDP = AKLOKAADMNJ.CFOOPLJPEDP;
				List<uint> nPGFDPBMKCC = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(AKLOKAADMNJ.NPGFDPBMKCC);
				NPGFDPBMKCC = nPGFDPBMKCC;
				ECAAGBMEIIF = AKLOKAADMNJ.ECAAGBMEIIF;
			}

			private void GIACLDLDNPL()
			{
				string[] array = DCAGNDNIMIN.JNKJNEGCBJE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				uint result = 0u;
				if (array.Length != 0)
				{
					uint.TryParse(array[0], out result);
				}
				if (result != 0 && result < 3)
				{
					CFOOPLJPEDP = result;
					return;
				}
				if (array.Length >= 2)
				{
					string[] array2 = array[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
					foreach (string s in array2)
					{
						NPGFDPBMKCC.Add(uint.Parse(s));
					}
				}
				if (array.Length >= 3 && uint.TryParse(array[2], out var result2))
				{
					ECAAGBMEIIF = result2;
				}
			}
		}

		public class GPIKAFBGBFL : KJKJPMEMJFH<LDDGGCHEJOC>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			private List<uint> HAMLHOJLNAE = new List<uint>();

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, KBCBBPFIBIH(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public GPIKAFBGBFL()
			{
			}

			protected void KDDHKNKGMEJ(in BOLAICEKMAP OPDAMNGDEDL, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in OPDAMNGDEDL.NDLNINNCHLP, MLJAAIOBKGA);
				List<uint> hAMLHOJLNAE = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(OPDAMNGDEDL.HAMLHOJLNAE);
				HAMLHOJLNAE = hAMLHOJLNAE;
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BOLAICEKMAP>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			protected override void DFDGHGPJDDM(LDDGGCHEJOC ELPAMAJNKNH)
			{
				if (!HOEJEPIDHOE(ELPAMAJNKNH))
				{
					if (KJKJPMEMJFH<LDDGGCHEJOC>.NOGPHLPJKDB)
					{
						KOEMNMMJFCG($"计数参数检测失败 = {this} 参数:{ELPAMAJNKNH}");
					}
					return;
				}
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.MEIAMPMHGAB = new FDMHOHKCBND
				{
					BOEJKPDMCBH = ELPAMAJNKNH.OKFHNEGEFCN,
					NPEEJPDMGJA = ELPAMAJNKNH.BCAMDCFJBGC
				};
				BPIGMLDCGEA iMBDBDFDNLH = default;
				iMBDBDFDNLH.BOEJKPDMCBH = ELPAMAJNKNH.OKFHNEGEFCN;
				iMBDBDFDNLH.DCJJLEGPEJJ = ELPAMAJNKNH.DCJJLEGPEJJ;
				iMBDBDFDNLH.FBNGPDLOGJI = ELPAMAJNKNH.FBNGPDLOGJI;
				iMBDBDFDNLH.DCJJLEGPEJJ = ELPAMAJNKNH.DCJJLEGPEJJ;
				iMBDBDFDNLH.MNJGHFIMECB = ELPAMAJNKNH.MNJGHFIMECB;
				iMBDBDFDNLH.ODEOPMDDEOP = ELPAMAJNKNH.ODEOPMDDEOP;
				iMBDBDFDNLH.JBIKOJNGKIP = ELPAMAJNKNH.JBIKOJNGKIP;
				jHPGLPJOJLF.IFIDPHOHLCP = iMBDBDFDNLH;
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			private bool HOEJEPIDHOE(LDDGGCHEJOC ELPAMAJNKNH)
			{
				if (HAMLHOJLNAE.Count == 0)
				{
					return true;
				}
				foreach (uint item in HAMLHOJLNAE)
				{
					if (item == ELPAMAJNKNH.BCAMDCFJBGC)
					{
						return true;
					}
				}
				return false;
			}

			public BOLAICEKMAP KBCBBPFIBIH(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new BOLAICEKMAP
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA),
					HAMLHOJLNAE = MLJAAIOBKGA.JFMHLCOKBOA(HAMLHOJLNAE)
				};
			}

			public GPIKAFBGBFL(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnDead;
				GIACLDLDNPL();
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(HAMLHOJLNAE);
				HAMLHOJLNAE = null;
			}

			private void GIACLDLDNPL()
			{
				string[] array = DCAGNDNIMIN.JNKJNEGCBJE.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (uint.TryParse(array[i], out var result))
					{
						HAMLHOJLNAE.Add(result);
					}
				}
			}
		}

		public class AOOGPMMPDOF : KJKJPMEMJFH<APDBLHDCDNG>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			private bool ADMFPLJDBEL;

			private bool IBIMODAPAFB;

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GOIBIDIOLCD(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public ABHNEFDEDAK GOIBIDIOLCD(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new ABHNEFDEDAK
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA),
					ADMFPLJDBEL = ADMFPLJDBEL,
					IBIMODAPAFB = IBIMODAPAFB
				};
			}

			private void GIACLDLDNPL()
			{
				string[] array = DCAGNDNIMIN.JNKJNEGCBJE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				ADMFPLJDBEL = uint.Parse(array[0]) == 1;
				IBIMODAPAFB = uint.Parse(array[0]) == 2;
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				ADMFPLJDBEL = false;
				IBIMODAPAFB = false;
			}

			public AOOGPMMPDOF(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnDispelBuff;
				GIACLDLDNPL();
			}

			protected override void DFDGHGPJDDM(APDBLHDCDNG ELPAMAJNKNH)
			{
				if (!HOEJEPIDHOE(ELPAMAJNKNH))
				{
					if (KJKJPMEMJFH<APDBLHDCDNG>.NOGPHLPJKDB)
					{
						KOEMNMMJFCG($"计数参数检测失败 = {this} 参数:{ELPAMAJNKNH}");
					}
					return;
				}
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				DKELAABJOAP dKELAABJOAP = new DKELAABJOAP
				{
					MCECGOJNAPA = ELPAMAJNKNH.MCECGOJNAPA,
					NFFKJPBFJEF = ELPAMAJNKNH.NFFKJPBFJEF,
					NGPABPFGPOL = ELPAMAJNKNH.NGPABPFGPOL
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public AOOGPMMPDOF()
			{
			}

			protected void KDDHKNKGMEJ(in ABHNEFDEDAK JEIBDIAHOLB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in JEIBDIAHOLB.NDLNINNCHLP, MLJAAIOBKGA);
				ADMFPLJDBEL = JEIBDIAHOLB.ADMFPLJDBEL;
				IBIMODAPAFB = JEIBDIAHOLB.IBIMODAPAFB;
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<ABHNEFDEDAK>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			private bool HOEJEPIDHOE(APDBLHDCDNG ELPAMAJNKNH)
			{
				if (!ADMFPLJDBEL && !IBIMODAPAFB)
				{
					return true;
				}
				StageSide stageSide = MMPFNDMDJFN.MLIILGAIONG.PLPMIMIMGCB;
				KPMGCBPIFBH kPMGCBPIFBH = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				if (ADMFPLJDBEL)
				{
					if (kPMGCBPIFBH.JLDGECCJPBH(stageSide))
					{
						return APDBLHDCDNG.FFELFKCPFLA(1, ELPAMAJNKNH.NFFKJPBFJEF);
					}
					return false;
				}
				if (IBIMODAPAFB)
				{
					if (kPMGCBPIFBH.HPMLIOLJFFH == stageSide)
					{
						return APDBLHDCDNG.FFELFKCPFLA(2, ELPAMAJNKNH.NFFKJPBFJEF);
					}
					return false;
				}
				return true;
			}
		}

		public class FKNALJOGFKA : KJKJPMEMJFH<OLLEAIBDKLM>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, KPEFAGNGDMC(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			protected override void DFDGHGPJDDM(OLLEAIBDKLM ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.DJOPEAMJFPB = new JJGKHIDMPIO
				{
					IPKHEGNGJMB = ELPAMAJNKNH.IPKHEGNGJMB
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public FKNALJOGFKA()
			{
			}

			protected void KDDHKNKGMEJ(in DECLDHCFBJJ DHDJIMECGCF, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in DHDJIMECGCF.NDLNINNCHLP, MLJAAIOBKGA);
			}

			public FKNALJOGFKA(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnExaction;
			}

			public DECLDHCFBJJ KPEFAGNGDMC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new DECLDHCFBJJ
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<DECLDHCFBJJ>(ICHKEFEMKFB), MLJAAIOBKGA);
			}
		}

		public class DOKJGJLLCJE : KJKJPMEMJFH<JOFFENGCJGK>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public IEJDPKAGDPO OGKHBAMIMCJ(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new IEJDPKAGDPO
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<IEJDPKAGDPO>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			public DOKJGJLLCJE(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnBreakCover;
			}

			protected override void DFDGHGPJDDM(JOFFENGCJGK ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.DJOPEAMJFPB = new JJGKHIDMPIO
				{
					DNDHGPNKCCL = ELPAMAJNKNH.DNDHGPNKCCL
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, OGKHBAMIMCJ(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public DOKJGJLLCJE()
			{
			}

			protected void KDDHKNKGMEJ(in IEJDPKAGDPO JLFCEDDNGDB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in JLFCEDDNGDB.NDLNINNCHLP, MLJAAIOBKGA);
			}
		}

		public class PJFMANKBEJN : KJKJPMEMJFH<BCDEKHAELPB>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			public PJFMANKBEJN()
			{
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<COOKJHGMBNG>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, JNHLEBEMNCJ(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			protected void KDDHKNKGMEJ(in COOKJHGMBNG NDJFJEIJHJM, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in NDJFJEIJHJM.NDLNINNCHLP, MLJAAIOBKGA);
			}

			public PJFMANKBEJN(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG |= HMBMJJCNIIJ.OnComplete;
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			protected override void DFDGHGPJDDM(BCDEKHAELPB ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public COOKJHGMBNG JNHLEBEMNCJ(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new COOKJHGMBNG
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}
		}

		public class MMJFLBEHEND : KJKJPMEMJFH<IPKKJDNGJBA>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			public MMJFLBEHEND()
			{
			}

			public MMJFLBEHEND(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnCastAbility;
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, IJGOPFPEDKK(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			protected override void DFDGHGPJDDM(IPKKJDNGJBA ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.IFIDPHOHLCP = new BPIGMLDCGEA
				{
					BOEJKPDMCBH = ELPAMAJNKNH.BOEJKPDMCBH,
					MNJGHFIMECB = ELPAMAJNKNH.MNJGHFIMECB,
					JBIKOJNGKIP = ELPAMAJNKNH.JBIKOJNGKIP
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI();
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			protected void KDDHKNKGMEJ(in LDPGKPJEGJD MHJDJDLEKJM, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in MHJDJDLEKJM.NDLNINNCHLP, MLJAAIOBKGA);
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<LDPGKPJEGJD>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public LDPGKPJEGJD IJGOPFPEDKK(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new LDPGKPJEGJD
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}
		}

		public class NNABBODCDGF : KJKJPMEMJFH<GKAGFEAKNMD>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, PICHMJJBFJF(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public NNABBODCDGF()
			{
			}

			protected override void DFDGHGPJDDM(GKAGFEAKNMD ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.IFIDPHOHLCP = new BPIGMLDCGEA
				{
					BOEJKPDMCBH = ELPAMAJNKNH.BOEJKPDMCBH
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI((uint)ELPAMAJNKNH.BBNGKKGBKAG);
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			protected void KDDHKNKGMEJ(in CCBEFCFJCMK PFFHCPKKAGM, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in PFFHCPKKAGM.NDLNINNCHLP, MLJAAIOBKGA);
			}

			public NNABBODCDGF(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG |= HMBMJJCNIIJ.OnWillDamage;
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<CCBEFCFJCMK>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			public CCBEFCFJCMK PICHMJJBFJF(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new CCBEFCFJCMK
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}
		}

		public class JAAIOIHNJLJ : KJKJPMEMJFH<MPMBGOIILHO>, AGJJAJMOEEO, ADBLGNPIBCJ
		{
			public HIJBNIDHIOD KHJIPFPIOAJ(EEOOCJKKFLF MLJAAIOBKGA)
			{
				return new HIJBNIDHIOD
				{
					NDLNINNCHLP = DABEOGGIJMD(MLJAAIOBKGA)
				};
			}

			protected override void DFDGHGPJDDM(MPMBGOIILHO ELPAMAJNKNH)
			{
				JHPGLPJOJLF jHPGLPJOJLF = global::CBJBMMNFNCJ<JHPGLPJOJLF>.BPNNBLKPKGL();
				jHPGLPJOJLF.Clear();
				NMMLEKNMOPP nMMLEKNMOPP = MMPFNDMDJFN.MLIILGAIONG.IDHPIPJFOED;
				jHPGLPJOJLF.KKGEHCPMFDC = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.KKGEHCPMFDC);
				jHPGLPJOJLF.CHOJAILHNIJ = nMMLEKNMOPP.DNBBMBFIJIP(ELPAMAJNKNH.CHOJAILHNIJ);
				jHPGLPJOJLF.IFIDPHOHLCP = new BPIGMLDCGEA
				{
					BOEJKPDMCBH = ELPAMAJNKNH.BOEJKPDMCBH,
					DADFPGEDGAK = ELPAMAJNKNH.DADFPGEDGAK,
					FBNGPDLOGJI = ELPAMAJNKNH.FBNGPDLOGJI,
					PNJBKICKDLH = ELPAMAJNKNH.PNJBKICKDLH,
					DCJJLEGPEJJ = ELPAMAJNKNH.DCJJLEGPEJJ,
					MNJGHFIMECB = ELPAMAJNKNH.MNJGHFIMECB,
					ODEOPMDDEOP = ELPAMAJNKNH.ODEOPMDDEOP,
					JBIKOJNGKIP = ELPAMAJNKNH.JBIKOJNGKIP
				};
				if (IFKKFDGBFKH(jHPGLPJOJLF))
				{
					CEAGONJCAGI((uint)ELPAMAJNKNH.NBDLGELMEMF);
				}
				global::CBJBMMNFNCJ<JHPGLPJOJLF>.ReleaseGlobal(jHPGLPJOJLF);
			}

			public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
			{
				OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
				if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
				{
					MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
					MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, KHJIPFPIOAJ(MLJAAIOBKGA));
					MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
				}
			}

			public JAAIOIHNJLJ(KBBGGHPPGPP HFHIFOGHKIJ, BDPAHNAAMBG HLIPHBIPNJE)
				: base(HFHIFOGHKIJ, HLIPHBIPNJE)
			{
				IAELBMGFJPG = HMBMJJCNIIJ.OnDamage;
			}

			public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public JAAIOIHNJLJ()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (3u > 3u)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<HIJBNIDHIOD>(ICHKEFEMKFB), MLJAAIOBKGA);
			}

			protected void KDDHKNKGMEJ(in HIJBNIDHIOD PDCMDFAMLHN, EEOOCJKKFLF MLJAAIOBKGA)
			{
				KDDHKNKGMEJ(in PDCMDFAMLHN.NDLNINNCHLP, MLJAAIOBKGA);
			}
		}

		public struct BPIGMLDCGEA
		{
			[CompilerGenerated]
			private uint PNPDJPFILGN__BackingField;

			[CompilerGenerated]
			private bool GOAPLHMPDHN__BackingField;

			[CompilerGenerated]
			private uint GDKEJHHFOBK__BackingField;

			[CompilerGenerated]
			private uint HIJLDIHPFFF__BackingField;

			[CompilerGenerated]
			private uint MGHCNFPLKAN__BackingField;

			[CompilerGenerated]
			private uint ICLBNJNPDIM__BackingField;

			[CompilerGenerated]
			private uint BADKDCMOILG__BackingField;

			[CompilerGenerated]
			private bool MJGLGEGGGJM__BackingField;

			public uint BOEJKPDMCBH
			{
				[CompilerGenerated]
				get
				{
					return PNPDJPFILGN__BackingField;
				}
				[CompilerGenerated]
				set
				{
					PNPDJPFILGN__BackingField = value;
				}
			}

			public bool FBNGPDLOGJI
			{
				[CompilerGenerated]
				get
				{
					return GOAPLHMPDHN__BackingField;
				}
				[CompilerGenerated]
				set
				{
					GOAPLHMPDHN__BackingField = value;
				}
			}

			public uint DCJJLEGPEJJ
			{
				[CompilerGenerated]
				get
				{
					return GDKEJHHFOBK__BackingField;
				}
				[CompilerGenerated]
				set
				{
					GDKEJHHFOBK__BackingField = value;
				}
			}

			public uint PNJBKICKDLH
			{
				[CompilerGenerated]
				get
				{
					return HIJLDIHPFFF__BackingField;
				}
				[CompilerGenerated]
				set
				{
					HIJLDIHPFFF__BackingField = value;
				}
			}

			public uint JBIKOJNGKIP
			{
				[CompilerGenerated]
				get
				{
					return MGHCNFPLKAN__BackingField;
				}
				[CompilerGenerated]
				set
				{
					MGHCNFPLKAN__BackingField = value;
				}
			}

			public uint MNJGHFIMECB
			{
				[CompilerGenerated]
				get
				{
					return ICLBNJNPDIM__BackingField;
				}
				[CompilerGenerated]
				set
				{
					ICLBNJNPDIM__BackingField = value;
				}
			}

			public uint ODEOPMDDEOP
			{
				[CompilerGenerated]
				get
				{
					return BADKDCMOILG__BackingField;
				}
				[CompilerGenerated]
				set
				{
					BADKDCMOILG__BackingField = value;
				}
			}

			public bool DADFPGEDGAK
			{
				[CompilerGenerated]
				get
				{
					return MJGLGEGGGJM__BackingField;
				}
				[CompilerGenerated]
				set
				{
					MJGLGEGGGJM__BackingField = value;
				}
			}

			public override string ToString()
			{
				return $"技能ID:{BOEJKPDMCBH} 是否暴击:{FBNGPDLOGJI} 克制类型:{DCJJLEGPEJJ} 元素类型:{PNJBKICKDLH} 技能类型:{JBIKOJNGKIP} 攻击类型:{MNJGHFIMECB} 伤害类型 {ODEOPMDDEOP} 是否是真伤 {DADFPGEDGAK}";
			}
		}

		public struct DKELAABJOAP
		{
			[CompilerGenerated]
			private uint PDPMDLFAKGG__BackingField;

			[CompilerGenerated]
			private APDBLHDCDNG.MNDMBNFECCM ACDFGINKENL__BackingField;

			[CompilerGenerated]
			private uint OJDABNNJIEO__BackingField;

			public uint MCECGOJNAPA
			{
				[CompilerGenerated]
				get
				{
					return PDPMDLFAKGG__BackingField;
				}
				[CompilerGenerated]
				set
				{
					PDPMDLFAKGG__BackingField = value;
				}
			}

			public APDBLHDCDNG.MNDMBNFECCM NFFKJPBFJEF
			{
				[CompilerGenerated]
				get
				{
					return ACDFGINKENL__BackingField;
				}
				[CompilerGenerated]
				set
				{
					ACDFGINKENL__BackingField = value;
				}
			}

			public uint NGPABPFGPOL
			{
				[CompilerGenerated]
				get
				{
					return OJDABNNJIEO__BackingField;
				}
				[CompilerGenerated]
				set
				{
					OJDABNNJIEO__BackingField = value;
				}
			}

			public override string ToString()
			{
				return $"BuffID:{MCECGOJNAPA} Buff类型:{NFFKJPBFJEF} buff层数:{NGPABPFGPOL}";
			}
		}

		public struct JJGKHIDMPIO
		{
			[CompilerGenerated]
			private uint HFPOBOBNHGI__BackingField;

			[CompilerGenerated]
			private uint PDOJPJMCNHD__BackingField;

			public uint IPKHEGNGJMB
			{
				[CompilerGenerated]
				get
				{
					return HFPOBOBNHGI__BackingField;
				}
				[CompilerGenerated]
				set
				{
					HFPOBOBNHGI__BackingField = value;
				}
			}

			public uint DNDHGPNKCCL
			{
				[CompilerGenerated]
				get
				{
					return PDOJPJMCNHD__BackingField;
				}
				[CompilerGenerated]
				set
				{
					PDOJPJMCNHD__BackingField = value;
				}
			}

			public override string ToString()
			{
				return $"额外行动次数:{IPKHEGNGJMB} 破坏掩体次数:{DNDHGPNKCCL}";
			}
		}

		public struct FDMHOHKCBND
		{
			[CompilerGenerated]
			private uint PNPDJPFILGN__BackingField;

			[CompilerGenerated]
			private uint FAPGELDNMBI__BackingField;

			public uint BOEJKPDMCBH
			{
				[CompilerGenerated]
				get
				{
					return PNPDJPFILGN__BackingField;
				}
				[CompilerGenerated]
				set
				{
					PNPDJPFILGN__BackingField = value;
				}
			}

			public uint NPEEJPDMGJA
			{
				[CompilerGenerated]
				get
				{
					return FAPGELDNMBI__BackingField;
				}
				[CompilerGenerated]
				set
				{
					FAPGELDNMBI__BackingField = value;
				}
			}

			public override string ToString()
			{
				return $"技能ID:{BOEJKPDMCBH} 目标ID:{NPEEJPDMGJA}";
			}
		}

		public class JHPGLPJOJLF : MHENBDMLMAE
		{
			[CompilerGenerated]
			private INNEPKDCCGK HGMDICBGEGP__BackingField;

			[CompilerGenerated]
			private BDPAHNAAMBG GFPPGEDOEMH__BackingField;

			[CompilerGenerated]
			private KPMGCBPIFBH HJECIPAHCOM__BackingField;

			[CompilerGenerated]
			private KPMGCBPIFBH JDDILCMEMAJ__BackingField;

			[CompilerGenerated]
			private FECKHMJOGMK NKBDFDCOBBO__BackingField;

			[CompilerGenerated]
			private BPIGMLDCGEA FIOFJKIANNI__BackingField;

			[CompilerGenerated]
			private DKELAABJOAP PJBFBNIIAIF__BackingField;

			[CompilerGenerated]
			private JJGKHIDMPIO NOAIJDGBFIM__BackingField;

			[CompilerGenerated]
			private FDMHOHKCBND IHPCHONEJNA__BackingField;

			[CompilerGenerated]
			private uint BCFLMAMJAIH__BackingField;

			public INNEPKDCCGK IMGJCKONECM
			{
				[CompilerGenerated]
				get
				{
					return HGMDICBGEGP__BackingField;
				}
				[CompilerGenerated]
				set
				{
					HGMDICBGEGP__BackingField = value;
				}
			}

			public BDPAHNAAMBG IJFBFLMFPCN
			{
				[CompilerGenerated]
				get
				{
					return GFPPGEDOEMH__BackingField;
				}
				[CompilerGenerated]
				set
				{
					GFPPGEDOEMH__BackingField = value;
				}
			}

			public KPMGCBPIFBH KKGEHCPMFDC
			{
				[CompilerGenerated]
				get
				{
					return HJECIPAHCOM__BackingField;
				}
				[CompilerGenerated]
				set
				{
					HJECIPAHCOM__BackingField = value;
				}
			}

			public KPMGCBPIFBH CHOJAILHNIJ
			{
				[CompilerGenerated]
				get
				{
					return JDDILCMEMAJ__BackingField;
				}
				[CompilerGenerated]
				set
				{
					JDDILCMEMAJ__BackingField = value;
				}
			}

			public FECKHMJOGMK AANLFOIKKFE
			{
				[CompilerGenerated]
				get
				{
					return NKBDFDCOBBO__BackingField;
				}
				[CompilerGenerated]
				set
				{
					NKBDFDCOBBO__BackingField = value;
				}
			}

			public BPIGMLDCGEA IFIDPHOHLCP
			{
				[CompilerGenerated]
				get
				{
					return FIOFJKIANNI__BackingField;
				}
				[CompilerGenerated]
				set
				{
					FIOFJKIANNI__BackingField = value;
				}
			}

			public DKELAABJOAP DABCKGPKDIP
			{
				[CompilerGenerated]
				get
				{
					return PJBFBNIIAIF__BackingField;
				}
				[CompilerGenerated]
				set
				{
					PJBFBNIIAIF__BackingField = value;
				}
			}

			public JJGKHIDMPIO DJOPEAMJFPB
			{
				[CompilerGenerated]
				get
				{
					return NOAIJDGBFIM__BackingField;
				}
				[CompilerGenerated]
				set
				{
					NOAIJDGBFIM__BackingField = value;
				}
			}

			public FDMHOHKCBND MEIAMPMHGAB
			{
				[CompilerGenerated]
				get
				{
					return IHPCHONEJNA__BackingField;
				}
				[CompilerGenerated]
				set
				{
					IHPCHONEJNA__BackingField = value;
				}
			}

			public uint KJAMNHNJCMJ
			{
				[CompilerGenerated]
				get
				{
					return BCFLMAMJAIH__BackingField;
				}
				[CompilerGenerated]
				set
				{
					BCFLMAMJAIH__BackingField = value;
				}
			}

			public JHPGLPJOJLF()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}

			public void Clear()
			{
				KKGEHCPMFDC = null;
				CHOJAILHNIJ = null;
				AANLFOIKKFE = null;
				IFIDPHOHLCP = default;
				DJOPEAMJFPB = default;
				DABCKGPKDIP = default;
				MEIAMPMHGAB = default;
				KJAMNHNJCMJ = 0u;
			}

			public override string ToString()
			{
				StringBuilder stringBuilder = global::CBJBMMNFNCJ<StringBuilder>.BPNNBLKPKGL();
				stringBuilder.Clear();
				stringBuilder.Append($"maker:{CHOJAILHNIJ?.MCGAGLHLLPG ?? 0} target:{KKGEHCPMFDC?.MCGAGLHLLPG ?? 0}  ");
				if (AANLFOIKKFE != null)
				{
					stringBuilder.Append($"条件参数配置: 类型:{AANLFOIKKFE.NLCEOGLCJCH} args:{AANLFOIKKFE.MCIGDBDIPKC}");
				}
				if (!IFIDPHOHLCP.Equals(default(BPIGMLDCGEA)))
				{
					stringBuilder.Append($"技能数据 : {IFIDPHOHLCP}");
				}
				if (!DABCKGPKDIP.Equals(default(DKELAABJOAP)))
				{
					stringBuilder.Append($"Buff数据 : {DABCKGPKDIP}");
				}
				if (!DJOPEAMJFPB.Equals(default(JJGKHIDMPIO)))
				{
					stringBuilder.Append($"行动数据 : {DJOPEAMJFPB}");
				}
				if (!MEIAMPMHGAB.Equals(default(FDMHOHKCBND)))
				{
					stringBuilder.Append($"击杀数据 : {MEIAMPMHGAB}");
				}
				return stringBuilder.ToString();
			}
		}

		public struct ENDOAFABBLI
		{
			public FJHONELNGAM NDLNINNCHLP;

			public uint CFOOPLJPEDP;

			public OGLGGHCHOLG NPGFDPBMKCC;

			public uint ECAAGBMEIIF;
		}

		public struct PDLDGEBGGLK
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct BIHNCJIOJLJ
		{
			public OGLGGHCHOLG PEIMNEINELE;

			public OGLGGHCHOLG ICMHLHAMOJC;

			public OGLGGHCHOLG NBKMBBGNFHN;

			public OGLGGHCHOLG GLHNBEBFIHD;

			public uint LOBAFADEJNL;
		}

		public struct FABBLOJENJE
		{
			public OGLGGHCHOLG BCFKKNBOGJM;

			public uint LMBBACCACKF;
		}

		public struct FJHONELNGAM
		{
			public uint DHPJGJHPAEF;

			public uint KPHBBJBENBF;

			public OGLGGHCHOLG BKAPAIBCGOD;

			public OGLGGHCHOLG MMPFNDMDJFN;

			public OGLGGHCHOLG KHPNAADEPBP;

			public uint KMBHCHEMMHN;

			public uint JKOPDFEECGM;

			public bool PHKEJJPKELG;

			public OGLGGHCHOLG DCAGNDNIMIN;

			public int IAELBMGFJPG;

			public bool NHJBGIAIJKL;
		}

		public struct IEJDPKAGDPO
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct LDPGKPJEGJD
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct COOKJHGMBNG
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct HIJBNIDHIOD
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct CCBEFCFJCMK
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct ABHNEFDEDAK
		{
			public FJHONELNGAM NDLNINNCHLP;

			public bool ADMFPLJDBEL;

			public bool IBIMODAPAFB;
		}

		public struct DECLDHCFBJJ
		{
			public FJHONELNGAM NDLNINNCHLP;
		}

		public struct BOLAICEKMAP
		{
			public FJHONELNGAM NDLNINNCHLP;

			public OGLGGHCHOLG HAMLHOJLNAE;
		}

		private List<OFMCNGGJIDM> CNLPMMMGKDD = new List<OFMCNGGJIDM>();

		private Dictionary<HMBMJJCNIIJ, List<OFMCNGGJIDM>> INLIDPALCHC = new Dictionary<HMBMJJCNIIJ, List<OFMCNGGJIDM>>();

		private INNEPKDCCGK PEIMNEINELE;

		private IBCGBHJGJNA MMPFNDMDJFN;

		protected void KDDHKNKGMEJ(in CPFPNGPEIBN KDMKCLEINDD, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(in KDMKCLEINDD.NDLNINNCHLP, MLJAAIOBKGA);
			List<OFMCNGGJIDM> cNLPMMMGKDD = MLJAAIOBKGA.HMAHCAJJIFG<List<OFMCNGGJIDM>, OFMCNGGJIDM>(KDMKCLEINDD.CNLPMMMGKDD);
			CNLPMMMGKDD = cNLPMMMGKDD;
			Dictionary<HMBMJJCNIIJ, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<HMBMJJCNIIJ, OGLGGHCHOLG>, HMBMJJCNIIJ, OGLGGHCHOLG>(KDMKCLEINDD.INLIDPALCHC, DNHLBKCLKLM: true);
			Dictionary<HMBMJJCNIIJ, List<OFMCNGGJIDM>> dictionary2 = null;
			if (dictionary != null)
			{
				dictionary2 = new Dictionary<HMBMJJCNIIJ, List<OFMCNGGJIDM>>();
				foreach (KeyValuePair<HMBMJJCNIIJ, OGLGGHCHOLG> item in dictionary)
				{
					List<OFMCNGGJIDM> value = MLJAAIOBKGA.HMAHCAJJIFG<List<OFMCNGGJIDM>, OFMCNGGJIDM>(item.Value);
					dictionary2.Add(item.Key, value);
				}
			}
			INLIDPALCHC = dictionary2;
			PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(KDMKCLEINDD.PEIMNEINELE);
			MMPFNDMDJFN = MLJAAIOBKGA.DIIELFEDCEA<IBCGBHJGJNA>(KDMKCLEINDD.MMPFNDMDJFN);
		}

		public NIPANDMMDAJ GJMFPHBDIHK(KPMGCBPIFBH EKPJEDFPBNJ)
		{
			return MMPFNDMDJFN.HIOBLJLFFFG(EKPJEDFPBNJ);
		}

		public void BBCOKJFPJJI(RepeatedField<uint> FCMINEBCFCB)
		{
			foreach (OFMCNGGJIDM item in CNLPMMMGKDD)
			{
				if (item.FFLPOHGNOJL)
				{
					FCMINEBCFCB.Add(item.IKGLCCPIDLH());
				}
			}
		}

		public override void GCOIBHGFMOC()
		{
			if (CNLPMMMGKDD != null)
			{
				foreach (OFMCNGGJIDM item in CNLPMMMGKDD)
				{
					item.GCOIBHGFMOC();
				}
				CNLPMMMGKDD.Clear();
			}
			CNLPMMMGKDD = null;
			INLIDPALCHC.Clear();
			INLIDPALCHC = null;
		}

		public override void GAPOBKFFBGF()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<CPFPNGPEIBN>(ICHKEFEMKFB), MLJAAIOBKGA);
		}

		public BDPAHNAAMBG(IBCGBHJGJNA PCKACOLBKAE, JHIPCCLDIPC JGKAHBPHPFO)
			: base(PCKACOLBKAE, JGKAHBPHPFO)
		{
			PEIMNEINELE = JGKAHBPHPFO.EMLACPILNKI();
			MMPFNDMDJFN = PCKACOLBKAE;
			if (PEIMNEINELE.LEADNIFHFPD.EDJONGGPIBN == LAGDGBCOLJP.Estimate || !PJFLJMEHJLH((IPJEBGDPLAL)JGKAHBPHPFO.POKFBKMBPEH.NLCEOGLCJCH))
			{
				return;
			}
			LKPKEOCIFAI.JMKMPCCKDOG.ForcePreLoadAll();
			foreach (KBBGGHPPGPP item in LKPKEOCIFAI.JMKMPCCKDOG.GetList())
			{
				if (item.IIBBFIKLKGA != 0)
				{
					OFMCNGGJIDM oFMCNGGJIDM = DONHJONIJPB(item);
					CNLPMMMGKDD.Add(oFMCNGGJIDM);
					if (!INLIDPALCHC.TryGetValue(oFMCNGGJIDM.IAELBMGFJPG, out var value))
					{
						value = new List<OFMCNGGJIDM>();
						INLIDPALCHC.Add(oFMCNGGJIDM.IAELBMGFJPG, value);
					}
					value.Add(oFMCNGGJIDM);
				}
			}
		}

		public void OACDNKPJMLC()
		{
			foreach (OFMCNGGJIDM item in CNLPMMMGKDD)
			{
				item.OACDNKPJMLC();
			}
		}

		public override void GGMBBFPLMHH()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool PJFLJMEHJLH(IPJEBGDPLAL FHHHHHIMABG)
		{
			switch (FHHHHHIMABG)
			{
			case IPJEBGDPLAL.NrtpvpStage:
			case IPJEBGDPLAL.NrtpvpAdvanceStage:
			case IPJEBGDPLAL.DarkzoneStage:
			case IPJEBGDPLAL.RogueStage:
			case IPJEBGDPLAL.RougeStageV2:
				return false;
			default:
				return true;
			}
		}

		public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
		{
			OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
			if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
			{
				MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
				MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, LNPGOJCJODJ(MLJAAIOBKGA));
				MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
			}
		}

		public void AFAJKNONLJO(FOJPKGOBKPG ELPAMAJNKNH)
		{
			foreach (OFMCNGGJIDM item in CNLPMMMGKDD)
			{
				if ((ELPAMAJNKNH.IAELBMGFJPG & item.IAELBMGFJPG) != 0)
				{
					item.NGCOELIPMAK(ELPAMAJNKNH);
				}
			}
		}

		public new virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
		{
			HNHBCCDGDDP.CNCPCIANMPM<List<OFMCNGGJIDM>, OFMCNGGJIDM>(CNLPMMMGKDD);
			CNLPMMMGKDD = null;
			HNHBCCDGDDP.POKFADCPIHE<Dictionary<HMBMJJCNIIJ, List<OFMCNGGJIDM>>, HMBMJJCNIIJ, List<OFMCNGGJIDM>>(INLIDPALCHC);
			INLIDPALCHC = null;
			PEIMNEINELE = null;
			MMPFNDMDJFN = null;
		}

		public CPFPNGPEIBN LNPGOJCJODJ(EEOOCJKKFLF MLJAAIOBKGA)
		{
			CPFPNGPEIBN result = new CPFPNGPEIBN
			{
				NDLNINNCHLP = MAGHFKEKPDM(MLJAAIOBKGA),
				CNLPMMMGKDD = MLJAAIOBKGA.JFMHLCOKBOA(CNLPMMMGKDD),
				INLIDPALCHC = MLJAAIOBKGA.LCFLIKEAFNJ(INLIDPALCHC)
			};
			if (INLIDPALCHC != null)
			{
				foreach (KeyValuePair<HMBMJJCNIIJ, List<OFMCNGGJIDM>> item in INLIDPALCHC)
				{
					MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
				}
			}
			result.PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE);
			result.MMPFNDMDJFN = MLJAAIOBKGA.DCNPFJFDNCK(MMPFNDMDJFN);
			return result;
		}

		public void MALMEILGKJP()
		{
			BCDEKHAELPB bCDEKHAELPB = new BCDEKHAELPB();
			bCDEKHAELPB.JJPIHMHHCJJ(HMBMJJCNIIJ.OnComplete);
			foreach (OFMCNGGJIDM item in CNLPMMMGKDD)
			{
				if (item.IAELBMGFJPG == HMBMJJCNIIJ.OnComplete)
				{
					item.NGCOELIPMAK(bCDEKHAELPB);
				}
			}
		}

		private static bool HJNDAIECDPP(JHPGLPJOJLF BLBAOLKJKLI)
		{
			if (BLBAOLKJKLI.AANLFOIKKFE.JNPGLHOIIMM.IDCEOEHAJBC.Count == 0)
			{
				return true;
			}
			if (BLBAOLKJKLI.CHOJAILHNIJ == null || !BLBAOLKJKLI.CHOJAILHNIJ.CIDMEPDFGNC(out ILEFGMELCHO AAKDAINNPBB))
			{
				return false;
			}
			foreach (uint item in BLBAOLKJKLI.AANLFOIKKFE.JNPGLHOIIMM.IDCEOEHAJBC)
			{
				if (AAKDAINNPBB.OONFLCPAMIC == item)
				{
					return true;
				}
			}
			return false;
		}

		public override void IMPKHLNDLBK()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private OFMCNGGJIDM DONHJONIJPB(KBBGGHPPGPP EBOADFGCHAN)
		{
			OFMCNGGJIDM result = null;
			switch (EBOADFGCHAN.IIBBFIKLKGA)
			{
			case 1u:
				result = new IFHPFDBGDPE(EBOADFGCHAN, this);
				break;
			case 2u:
				result = new MFEKMLNMJIP(EBOADFGCHAN, this);
				break;
			case 3u:
				result = new GPIKAFBGBFL(EBOADFGCHAN, this);
				break;
			case 4u:
				result = new AOOGPMMPDOF(EBOADFGCHAN, this);
				break;
			case 5u:
				result = new FKNALJOGFKA(EBOADFGCHAN, this);
				break;
			case 6u:
				result = new DOKJGJLLCJE(EBOADFGCHAN, this);
				break;
			case 7u:
				result = new PJFMANKBEJN(EBOADFGCHAN, this);
				break;
			case 8u:
				result = new MMJFLBEHEND(EBOADFGCHAN, this);
				break;
			case 9u:
				result = new NNABBODCDGF(EBOADFGCHAN, this);
				break;
			case 10u:
				result = new JAAIOIHNJLJ(EBOADFGCHAN, this);
				break;
			default:
				NKPCJIMOOLG.HCACLDKOOCC("未定义挑战成就类型 " + EBOADFGCHAN.IHCHOJFOAAJ);
				break;
			}
			return result;
		}

		public BDPAHNAAMBG()
		{
		}

		private static bool DDECLABDOHA(JHPGLPJOJLF BLBAOLKJKLI)
		{
			if (BLBAOLKJKLI.IMGJCKONECM == null || (JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA == null)
			{
				return false;
			}
			return ((JHIPCCLDIPC)BLBAOLKJKLI.IMGJCKONECM.EDAKGPGPHHA).FGCKOIFMBFB?.EMJLFHOMIFE.PNMJLDNDKMG >= BLBAOLKJKLI.AANLFOIKKFE.EPMKDOGNILK.ANAMKMEMMFG;
		}
	}

	[Flags]
	internal enum HMBMJJCNIIJ
	{
		None = 0,
		OnAttack = 1,
		OnDamage = 2,
		OnBuffBirth = 4,
		OnDispelBuff = 8,
		OnDead = 0x10,
		OnExaction = 0x20,
		OnBreakCover = 0x40,
		OnCastAbility = 0x80,
		OnComplete = 0x100,
		OnWillDamage = 0x200
	}

	internal enum FDICPKDNLAG
	{
		None = 1000
	}

	internal struct CIILNJJIAJJ
	{
		public HLDIEEAPDDF MHCFFPLPAKG;

		public StageSide INBFFPKBLBK;

		public long CIABAKDFDMN;

		public int DJKJIMBEKJJ;
	}

	internal struct HLDIEEAPDDF
	{
		public int EJJHKBHIGPH;

		public StageSide MNBLCFJBNCH;

		public int MKCAPDOIPAF;
	}

	public struct HPCDNCOKCJD
	{
		public BDHFEHPBLCB NDLNINNCHLP;

		public OGLGGHCHOLG PMBEBIEAHFM;

		public OGLGGHCHOLG CEAIHOFKPCB;

		public long CHLELADDGLB;

		public OGLGGHCHOLG PEIMNEINELE;

		public OGLGGHCHOLG MMPFNDMDJFN;
	}

	public struct CPFPNGPEIBN
	{
		public BDHFEHPBLCB NDLNINNCHLP;

		public OGLGGHCHOLG CNLPMMMGKDD;

		public OGLGGHCHOLG INLIDPALCHC;

		public OGLGGHCHOLG PEIMNEINELE;

		public OGLGGHCHOLG MMPFNDMDJFN;
	}

	[CompilerGenerated]
	private sealed class NNFOBEHBCJD
	{
		public KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> kv;

		public NNFOBEHBCJD()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal bool JEDFAMFFHPP(KeyValuePair<long, LCNDMDNAKNK> s)
		{
			return s.Key == kv.Key.GPNEDNDNELJ;
		}
	}

	private List<BFNINMDGFLE> MJGLCHAODFP = new List<BFNINMDGFLE>();

	private List<GHBECAPJLOA> BKJPADEDCJI = new List<GHBECAPJLOA>();

	private Dictionary<long, HIAEGCDBENB> DDPGELMENNA = new Dictionary<long, HIAEGCDBENB>();

	private List<FPOONIDOBJM> DFPOKGEONEI = new List<FPOONIDOBJM>();

	private int BPAAHNFDBKG = -1;

	private Dictionary<StageSide, Dictionary<int, List<CIILNJJIAJJ>>> OACPFJEKIFD = new Dictionary<StageSide, Dictionary<int, List<CIILNJJIAJJ>>>();

	private Dictionary<long, Dictionary<int, List<CIILNJJIAJJ>>> BCHBPMGMBOA = new Dictionary<long, Dictionary<int, List<CIILNJJIAJJ>>>();

	private Dictionary<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> LJELIBLAMIM = new Dictionary<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>>();

	private Dictionary<IHMEHLBBLIH, LLIBOMKLPMN> OIJECDHCEHN = new Dictionary<IHMEHLBBLIH, LLIBOMKLPMN>();

	private Dictionary<long, CPPCDFBHJGJ> NEJEDHODKAA = new Dictionary<long, CPPCDFBHJGJ>();

	private Dictionary<long, MLFCNJABPEJ> OBNOPCMKMFB = new Dictionary<long, MLFCNJABPEJ>();

	private const int DBNKKJJCALB = 100;

	private const uint EKFMHEJBMJN = 0u;

	private List<EGIAOLOPOLM> PLCHALAEDJJ = new List<EGIAOLOPOLM>();

	private MICJOAPKCJA BDJPCEMIIJB;

	private Dictionary<ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB> GJAALHJGGJP = new Dictionary<ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB>();

	private HashSet<ulong> AECHGPBGOKN = new HashSet<ulong>();

	private int IFEPPEJFPEG;

	private Dictionary<StageSide, CJHEBIFPAIF> CDFDPNNCDIH = new Dictionary<StageSide, CJHEBIFPAIF>();

	private uint LLNENBPPBDG;

	private uint BBAODINDEPL;

	private List<ENJMNIGJNJA> DBAIBLJJIEO = new List<ENJMNIGJNJA>();

	private HashSet<long> DPPLAIFILKH = new HashSet<long>();

	private CDGFHJGMBCM KODDKFCIPLK;

	private BDPAHNAAMBG NBKMBBGNFHN;

	[CompilerGenerated]
	private uint CENKJLFCHFE__BackingField;

	public List<GHBECAPJLOA> FDBOMKNKBBL => BKJPADEDCJI;

	public Dictionary<StageSide, Dictionary<int, List<CIILNJJIAJJ>>> MEKBBNEOAFC => OACPFJEKIFD;

	public IReadOnlyDictionary<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> POGPMNAJIIK => LJELIBLAMIM;

	private HAGJPJOODBL KDAGBFDAKDA => MLIILGAIONG.MFHPALHOEEK;

	private PJMCJFAEDFP NFONACBDMKK
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			_ = 2032023370758569013L;
			/*Error: End of method reached without returning.*/;
		}
	}

	private ODEDDMJPECC IPIMLCNBLKH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			_ = 2032023368409758773L;
			/*Error: End of method reached without returning.*/;
		}
	}

	public HashSet<long> OMLDLEADFNK => DPPLAIFILKH;

	private NCBBBAPIJOB ICGLKGFKENI
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			_ = 2032023368996961333L;
			/*Error: End of method reached without returning.*/;
		}
	}

	private MLDEKLKGKEO ADGLKGBDGEP
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			_ = 2032023368493644853L;
			/*Error: End of method reached without returning.*/;
		}
	}

	private IIDJNMIKFKM DJAHPHDJMFI
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			_ = 2032023370037148725L;
			/*Error: End of method reached without returning.*/;
		}
	}

	private DGJGIHEMOLH EPLLGHKDMII => MLIILGAIONG.CLDJFIJHDJE;

	public uint EFFKJEBPFLI
	{
		[CompilerGenerated]
		get
		{
			return CENKJLFCHFE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CENKJLFCHFE__BackingField = value;
		}
	}

	private void JEIGAAFJPMM(FPOONIDOBJM MGECHKNIMJO)
	{
		long num = MGECHKNIMJO.LEKCJJJEAMP.BJHIGAPDGBP;
		if (!DDPGELMENNA.ContainsKey(num))
		{
			HIAEGCDBENB hIAEGCDBENB = new HIAEGCDBENB();
			DDPGELMENNA.Add(num, hIAEGCDBENB);
			hIAEGCDBENB.IFBEILFNIOC = (uint)num;
			hIAEGCDBENB.GJDCDKJBEGB = new CJHEBIFPAIF();
			hIAEGCDBENB.GJDCDKJBEGB.ABJMHMEFHOE = (int)MGECHKNIMJO.BEOLMIGFKID;
			hIAEGCDBENB.GJDCDKJBEGB.BEILDEGLDFI = KDAGBFDAKDA.PNMJLDNDKMG;
		}
		HIAEGCDBENB hIAEGCDBENB2 = DDPGELMENNA.get_Item(num);
		hIAEGCDBENB2.BEILDEGLDFI = new CJHEBIFPAIF();
		hIAEGCDBENB2.BEILDEGLDFI.ABJMHMEFHOE = (int)KDAGBFDAKDA.PFLIGICDMCP;
		hIAEGCDBENB2.BEILDEGLDFI.BEILDEGLDFI = KDAGBFDAKDA.PNMJLDNDKMG;
		if (MGECHKNIMJO.GBMIEDHBDOM == PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB && MGECHKNIMJO.BEOLMIGFKID != PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB)
		{
			hIAEGCDBENB2.KNOINHBBAAM = true;
		}
		if (MGECHKNIMJO.BEOLMIGFKID == PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB)
		{
			NALABNKLCGM();
		}
	}

	public override void CFLDFEOLDLE(EBCIIDAKHLK CNHMNFDOLHH)
	{
		base.CFLDFEOLDLE(CNHMNFDOLHH);
		CNHMNFDOLHH.GBHLBPMAFIM(MLIILGAIONG.IGANCIMPHNK, EFFKJEBPFLI, LJELIBLAMIM, JNBCEHCAACE(), CHGEEGHCJBM());
	}

	private void PHNDDDGOBED(MapField<uint, uint> BBOEICNMHML, ref LADHFFOBIHB MOCNOCHBIGD)
	{
		if (IPIMLCNBLKH != null && IPIMLCNBLKH.JDAFEPHGNNH(HPBHOCGIEOL.UseOxygen))
		{
			BBOEICNMHML.Add(1113u, (uint)IPIMLCNBLKH.JCAIGNJFKBG.IIIGGOLFMIK);
			if (IPIMLCNBLKH.FJPFEEJHOKM())
			{
				MOCNOCHBIGD = LADHFFOBIHB.OxygenDepletionEnd;
			}
		}
	}

	public void KEOOLIHEEEJ(long IHCHOJFOAAJ, int IMBDBDFDNLH)
	{
		if (KDAGBFDAKDA != null)
		{
			int num = KDAGBFDAKDA.EJJHKBHIGPH;
			StageSide mNBLCFJBNCH = KDAGBFDAKDA.PFLIGICDMCP;
			int key = KDAGBFDAKDA.PNMJLDNDKMG;
			CIILNJJIAJJ item = new CIILNJJIAJJ
			{
				DJKJIMBEKJJ = IMBDBDFDNLH,
				CIABAKDFDMN = IHCHOJFOAAJ,
				MHCFFPLPAKG = new HLDIEEAPDDF
				{
					MNBLCFJBNCH = mNBLCFJBNCH,
					MKCAPDOIPAF = num,
					EJJHKBHIGPH = num
				}
			};
			if (!BCHBPMGMBOA.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				value = new Dictionary<int, List<CIILNJJIAJJ>>();
				BCHBPMGMBOA.Add(IHCHOJFOAAJ, value);
			}
			if (!value.TryGetValue(key, out var value2))
			{
				value2 = new List<CIILNJJIAJJ>();
				value.Add(key, value2);
			}
			value2.Add(item);
		}
	}

	private ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG LNAGCFOBAIN(KPMGCBPIFBH HLODNDNBDAG, MLDEKLKGKEO MFEINLIKFBB)
	{
		if (HLODNDNBDAG == null || !(HLODNDNBDAG is IECAIHPBDFF iECAIHPBDFF))
		{
			return null;
		}
		ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = new ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG();
		fPDCHBKPFFG.JHOIKBGPPNG = ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Add;
		ABJEDIEEDJO.ADPAILIINPA.GPDIEBILOEA gPDIEBILOEA = (fPDCHBKPFFG.NEPGIDBICHN = new ABJEDIEEDJO.ADPAILIINPA.GPDIEBILOEA());
		gPDIEBILOEA.BJHIGAPDGBP = BDJPCEMIIJB.FJLPDJOIEAI;
		if (iECAIHPBDFF.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB) && HLODNDNBDAG.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB2))
		{
			gPDIEBILOEA.OMPKIALFHKL = AAKDAINNPBB.MIABCLNMFMN.IPCKBHDDPAK;
			GDGPBAMLDPO(gPDIEBILOEA.DIKIAIPKKEG, AAKDAINNPBB2, MFEINLIKFBB);
			if (gPDIEBILOEA.DIKIAIPKKEG.Count > 0)
			{
				return fPDCHBKPFFG;
			}
		}
		return null;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GBKIONJENEF(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG FJALCDEBNPK(KPMGCBPIFBH HLODNDNBDAG, MLDEKLKGKEO MFEINLIKFBB)
	{
		if (HLODNDNBDAG == null || !(HLODNDNBDAG is LCNDMDNAKNK))
		{
			return null;
		}
		ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = new ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG();
		fPDCHBKPFFG.JHOIKBGPPNG = ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Add;
		ABJEDIEEDJO.ADPAILIINPA.PNLHMHKLKKC pNLHMHKLKKC = (fPDCHBKPFFG.NENHHLCOHPF = new ABJEDIEEDJO.ADPAILIINPA.PNLHMHKLKKC());
		if (HLODNDNBDAG.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
		{
			pNLHMHKLKKC.BJHIGAPDGBP = (HLODNDNBDAG.CIDMEPDFGNC(out LEDCLBJMLDO AAKDAINNPBB2) ? AAKDAINNPBB2.EJNJEKKMDMC : 0);
			GDGPBAMLDPO(pNLHMHKLKKC.DIKIAIPKKEG, AAKDAINNPBB, MFEINLIKFBB);
			if (pNLHMHKLKKC.DIKIAIPKKEG.Count > 0)
			{
				return fPDCHBKPFFG;
			}
		}
		return null;
	}

	public void EIDMNFMLPAO(KPMGCBPIFBH PLKKMOJMPPO, KPMGCBPIFBH IEELGIJIDAL, long ODMNGJMNOBH)
	{
		HIOBLJLFFFG(PLKKMOJMPPO).DJFEFKKCPLM(IEELGIJIDAL, ODMNGJMNOBH);
		KHFGJJGDMFH();
	}

	public void DDGKMPJLGIC(KPMGCBPIFBH IOJPEFJHEJM, uint NBKFLAIELLL)
	{
		HIOBLJLFFFG(IOJPEFJHEJM).DDGKMPJLGIC(NBKFLAIELLL);
	}

	public void JCPFBGLPIPG(CPIIJIOFBAD CKIABKIPBBL)
	{
		ENJMNIGJNJA eNJMNIGJNJA = null;
		if (CKIABKIPBBL != null)
		{
			if (!(CKIABKIPBBL is JOKIPKOOFFO jOKIPKOOFFO))
			{
				if (!(CKIABKIPBBL is BBOEEOBKGIJ bBOEEOBKGIJ))
				{
					if (!(CKIABKIPBBL is ALMMOHCBPCK aLMMOHCBPCK))
					{
						if (!(CKIABKIPBBL is NHMKJLGGIOL nHMKJLGGIOL))
						{
							if (!(CKIABKIPBBL is ADOGHKCIJFF aDOGHKCIJFF))
							{
								if (!(CKIABKIPBBL is KHDDIINMHEE kHDDIINMHEE))
								{
									if (CKIABKIPBBL is KDOIEKOPFIK)
									{
										foreach (KeyValuePair<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> item in LJELIBLAMIM)
										{
											foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item2 in item.Value)
											{
												item2.Value.NNPJODLHJNH();
											}
										}
									}
								}
								else
								{
									KHDDIINMHEE kHDDIINMHEE2 = kHDDIINMHEE;
									EDPAJHBCDLP((IHMEHLBBLIH)MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(kHDDIINMHEE2.BDPECBOJKNO)).GCIBOKPNJPK();
									eNJMNIGJNJA = DIEBEDKPNNK(kHDDIINMHEE2);
								}
							}
							else
							{
								ADOGHKCIJFF aDOGHKCIJFF2 = aDOGHKCIJFF;
								KPMGCBPIFBH iOJPEFJHEJM = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(aDOGHKCIJFF2.LLKILCOEPNJ);
								HIOBLJLFFFG(iOJPEFJHEJM).AENPJIBDOED();
								KODDKFCIPLK.ELPMAGOGPMH();
							}
						}
						else
						{
							NHMKJLGGIOL nHMKJLGGIOL2 = nHMKJLGGIOL;
							eNJMNIGJNJA = BGMDLGOJLKO(nHMKJLGGIOL2);
							KPMGCBPIFBH iOJPEFJHEJM2 = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(nHMKJLGGIOL2.LLKILCOEPNJ);
							NIPANDMMDAJ nIPANDMMDAJ = HIOBLJLFFFG(iOJPEFJHEJM2);
							List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
							list.Clear();
							nIPANDMMDAJ.IPLCPOIBHJK(nHMKJLGGIOL2, list);
							foreach (FOJPKGOBKPG item3 in list)
							{
								NBKMBBGNFHN?.AFAJKNONLJO(item3);
							}
							global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
						}
					}
					else
					{
						ALMMOHCBPCK gANFNGLFGKK = aLMMOHCBPCK;
						eNJMNIGJNJA = IDNMDHIFGAL(null, gANFNGLFGKK);
					}
				}
				else
				{
					BBOEEOBKGIJ oJPBJEEFBBG = bBOEEOBKGIJ;
					eNJMNIGJNJA = IDNMDHIFGAL(oJPBJEEFBBG, null);
				}
			}
			else
			{
				JOKIPKOOFFO kKFAFCICAOP = jOKIPKOOFFO;
				eNJMNIGJNJA = FEKAOBBOPJA(kKFAFCICAOP);
			}
		}
		if (eNJMNIGJNJA != null)
		{
			eNJMNIGJNJA.BEILDEGLDFI = new CJHEBIFPAIF();
			eNJMNIGJNJA.BEILDEGLDFI.ABJMHMEFHOE = (int)KDAGBFDAKDA.PFLIGICDMCP;
			eNJMNIGJNJA.BEILDEGLDFI.BEILDEGLDFI = KDAGBFDAKDA.PNMJLDNDKMG;
			DBAIBLJJIEO.Add(eNJMNIGJNJA);
		}
	}

	public void HLAIEPNHHKN(KPMGCBPIFBH PLKKMOJMPPO, KPMGCBPIFBH IEELGIJIDAL, long ODMNGJMNOBH, bool DBNBOMGBNGH, bool MBOFKENALPO, HOOKCBGHHLC APADPFIPPMM)
	{
		HIOBLJLFFFG(PLKKMOJMPPO).AKMNMDNFHIH(ODMNGJMNOBH, IEELGIJIDAL, DBNBOMGBNGH, MBOFKENALPO, APADPFIPPMM);
		KHFGJJGDMFH();
	}

	protected override void IMPKHLNDLBK()
	{
		FDEDCICJEHF.HBADCEFODGB<long>(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.RoleBorn), KJJFOHNAFKG);
		FDEDCICJEHF.HBADCEFODGB(EGEACALNNBJ.MEKONCAOKFG(IAKPLOAHBEL.BattleCoreThreadStart), OKJMCMBCJAJ);
		FDEDCICJEHF.HBADCEFODGB(EGEACALNNBJ.MEKONCAOKFG(IAKPLOAHBEL.BattleCoreThreadStop), NOEDEJBLBBC);
	}

	public void HBKHHBLLFJK(KPMGCBPIFBH CDFCGNJLAGK)
	{
		KPMGCBPIFBH kPMGCBPIFBH = CDFCGNJLAGK;
		if (kPMGCBPIFBH != null)
		{
			kPMGCBPIFBH = kPMGCBPIFBH;
			KPMGCBPIFBH iOJPEFJHEJM = kPMGCBPIFBH;
			HIOBLJLFFFG(iOJPEFJHEJM);
		}
	}

	private void NEGCJLBOONJ(StageProgress BCEJHGALNMB)
	{
		List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
		MLIILGAIONG.IDHPIPJFOED.NNMAFAKBGFH(list);
		foreach (KPMGCBPIFBH item in list)
		{
			if (item.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB) && AAKDAINNPBB.LMPFLIDEMPK.JDAHIPLOJPH && item.LADOMFNPHAO)
			{
				BCEJHGALNMB.KillChestMonster = true;
			}
		}
	}

	private ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB NNFADBALEHG(uint IHCHOJFOAAJ, uint PNNMKIICJPD, int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB bBHAPGINJEB = new ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB();
		bBHAPGINJEB.BJHIGAPDGBP = IHCHOJFOAAJ;
		bBHAPGINJEB.CAPFJNDIMAF = PNNMKIICJPD;
		bBHAPGINJEB.FBEEBPBMAIC = 1u;
		bBHAPGINJEB.BEGGJMADLDC = new ABJEDIEEDJO.ADPAILIINPA.GJIDKIDDKMH();
		bBHAPGINJEB.BEGGJMADLDC.IKJFNPEOLAC = MDLJCPCEJCM;
		bBHAPGINJEB.BEGGJMADLDC.EBPAPNPPMIB = JNMGEKPDOCF;
		bBHAPGINJEB.BEGGJMADLDC.GDHJNDIODKJ = 0;
		return bBHAPGINJEB;
	}

	private void IJPACBBODJB(StageProgress BCEJHGALNMB)
	{
		if (MLIILGAIONG.POKFBKMBPEH.NLCEOGLCJCH != 71 && MLIILGAIONG.POKFBKMBPEH.NLCEOGLCJCH != 72)
		{
			return;
		}
		long num = 0L;
		long num2 = 0L;
		if (LJELIBLAMIM.TryGetValue(ICMHLHAMOJC.PEMKBPECDED, out var value))
		{
			foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
			{
				if (item.Key.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB) && AAKDAINNPBB.LCJGEJKPIFD.IILPPJKCLIO == 3)
				{
					num += item.Key.FNLEFMLEHNK;
					num2 += item.Key.JMJGDAGECHD(DevelopProperty.MaxHp);
				}
			}
		}
		if (num2 != 0L)
		{
			BCEJHGALNMB.EnemyHpPercent = (uint)Math.Max(0L, num * 100 / num2);
		}
	}

	public void FAGDDFNBIDF(KPMGCBPIFBH IOJPEFJHEJM, CIMBKNEIJFD HLKMHNICBFH)
	{
		List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
		list.Clear();
		HIOBLJLFFFG(IOJPEFJHEJM).GLGHJHCEDGF(HLKMHNICBFH, list);
		foreach (FOJPKGOBKPG item in list)
		{
			NBKMBBGNFHN?.AFAJKNONLJO(item);
		}
		global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
	}

	private void NPKFMBIANPE(StageSide BJCEJMIODHH, RepeatedField<HBDBFMFMAHC> ANIPBKAALLJ, bool OCFPBMHKNFO = false)
	{
		if (!LJELIBLAMIM.TryGetValue(BJCEJMIODHH, out var value))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			if (OCFPBMHKNFO)
			{
				ANIPBKAALLJ.Add(item.Value.DEFKAJBBFDJ());
			}
			else
			{
				ANIPBKAALLJ.Add(item.Value.FCGNIOIDLGI());
			}
		}
	}

	public void FFKGLEKKOLD()
	{
		StageSide stageSide = KDAGBFDAKDA.PFLIGICDMCP;
		if (!CDFDPNNCDIH.ContainsKey(stageSide))
		{
			CJHEBIFPAIF cJHEBIFPAIF = new CJHEBIFPAIF();
			CDFDPNNCDIH.Add(stageSide, cJHEBIFPAIF);
			cJHEBIFPAIF.ABJMHMEFHOE = (int)stageSide;
		}
		CDFDPNNCDIH.get_Item(stageSide).BEILDEGLDFI++;
		KODDKFCIPLK?.GEOPOEHIAEO();
		NBKMBBGNFHN?.OACDNKPJMLC();
	}

	private void DBNEDNHBDAA(StageProgress BCEJHGALNMB)
	{
		if (!MLIILGAIONG.HOLCCHGCBNG.HIBOGNABLPA.TryGetValue(MLIILGAIONG.PLPMIMIMGCB, out var value))
		{
			return;
		}
		foreach (KeyValuePair<uint, CPPCLMDFJJC> item in value.IJFGGGOCENE)
		{
			BCEJHGALNMB.EnergyValue.Add(item.Key, (uint)item.Value.MAHLCDNNBGM);
		}
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<ONJNEMHMIDH>(ICHKEFEMKFB), MLJAAIOBKGA);
		NABDBLKPDDI();
	}

	private uint PPDDMECMCCD(BJCONBOLNOE PDDNCBMGJHJ, bool BEPJFNGMGOM = true, int JFDBEBMJNEE = 0)
	{
		if (PDDNCBMGJHJ == null || PDDNCBMGJHJ.DMLAAAJAFLL == null)
		{
			return 0u;
		}
		uint num = PDDNCBMGJHJ.DMLAAAJAFLL.IHCHOJFOAAJ;
		if (LKPKEOCIFAI.FONHHLCPDJL.GetDataById(num) == null)
		{
			return 0u;
		}
		BFPINNFEEAE dataById = LKPKEOCIFAI.OKNBLAHOACB.GetDataById(num, ignoreEmpty: true);
		if (dataById == null || dataById.HLEOEABEIKF == null || dataById.HLEOEABEIKF.Count == 0)
		{
			return 0u;
		}
		if (BEPJFNGMGOM)
		{
			return dataById.HLEOEABEIKF[0];
		}
		if (JFDBEBMJNEE < dataById.HLEOEABEIKF.Length)
		{
			return dataById.HLEOEABEIKF[JFDBEBMJNEE];
		}
		return dataById.HLEOEABEIKF[0];
	}

	private void HDJNHJKPNMO(ref PCBMBKGOMAO FLHHMBCCNEJ)
	{
		FLHHMBCCNEJ.ABJMHMEFHOE = (int)KDAGBFDAKDA.PFLIGICDMCP;
		FLHHMBCCNEJ.JOHPHFFCBHP = (uint)KDAGBFDAKDA.EJJHKBHIGPH;
		FLHHMBCCNEJ.BEILDEGLDFI.Clear();
		FLHHMBCCNEJ.BLLGIOPEADJ = MLIILGAIONG.POKFBKMBPEH.BJHIGAPDGBP;
		foreach (KeyValuePair<StageSide, CJHEBIFPAIF> item in CDFDPNNCDIH)
		{
			FLHHMBCCNEJ.BEILDEGLDFI.Add(item.Value);
		}
	}

	public void HPIADAIDPCE(KPMGCBPIFBH IOJPEFJHEJM)
	{
		List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
		list.Clear();
		HIOBLJLFFFG(IOJPEFJHEJM).BEHPAPLAKJD(list);
		foreach (FOJPKGOBKPG item in list)
		{
			NBKMBBGNFHN?.AFAJKNONLJO(item);
		}
		global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
	}

	public void JNBNOLAMDKM(IHMEHLBBLIH EFBNOKPPDJB)
	{
		EDPAJHBCDLP(EFBNOKPPDJB);
	}

	private void KHFGJJGDMFH()
	{
		if (MLIILGAIONG.OIIFGLAEPKJ)
		{
			uint num = EPLLGHKDMII.ECLOJJGINOM(MLIILGAIONG.POKFBKMBPEH.BJHIGAPDGBP);
			if (num != EFFKJEBPFLI)
			{
				EFFKJEBPFLI = num;
				NPOMEHBMLJF.LLGGHEIKCCJ(MLIILGAIONG.NGKGFIJBBBO, EFFKJEBPFLI);
			}
		}
	}

	private LLCNGNOEMOF JJEOOJGCJBM(int JDIOPLGDMBD)
	{
		LLCNGNOEMOF dataById = LKPKEOCIFAI.ENNDNPCPOGN.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		return dataById;
	}

	private void NHLGNCLMGMB(IPEJKCOKOKD HBFNGHEAHEJ, StageProgress BCEJHGALNMB)
	{
		if (!HBFNGHEAHEJ.CIDMEPDFGNC(out ACIAKEBCABK AAKDAINNPBB) || AAKDAINNPBB.FNPEKDGCHHJ)
		{
			return;
		}
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		ICGLKGFKENI.IFLHIKANLHE(HBFNGHEAHEJ.LHDLJFHBFHA, list);
		ulong num = (HBFNGHEAHEJ.CIDMEPDFGNC(out LEDCLBJMLDO AAKDAINNPBB2) ? AAKDAINNPBB2.EJNJEKKMDMC : 0);
		if (num != 0L && list.Count == 1)
		{
			CMKMENPEIEE(num);
		}
		foreach (uint item in list)
		{
			NCNLJOAEJGK nCNLJOAEJGK = INNMIOOIENN(item);
			if (nCNLJOAEJGK != null)
			{
				ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = BBHCCOAPKFH(num, nCNLJOAEJGK.DNDDFBCEICN, AAKDAINNPBB.GNMPEMELNBJ, ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Add);
				if (fPDCHBKPFFG != null)
				{
					BCEJHGALNMB.TransferInfo.GAJFBCCFMKM.Add(fPDCHBKPFFG);
				}
			}
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	private void EALOMEDNPLH(MapField<uint, NJPCDBNMGCA> OHHPHBGFGFM)
	{
		foreach (KeyValuePair<IHMEHLBBLIH, LLIBOMKLPMN> item in OIJECDHCEHN)
		{
			OHHPHBGFGFM.Add((uint)item.Key.GPNEDNDNELJ, item.Value.APPOLIOGJOJ());
		}
	}

	private void CEIOBIHMFNN(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		if (!LJELIBLAMIM.TryGetValue(HBDENOOILBE.PLPMIMIMGCB, out var value))
		{
			return;
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"[B_LOG_SLG] SLG带出暗区. 回合情况:[{ADGLKGBDGEP.EMJLFHOMIFE.PNMJLDNDKMG}/{IFEPPEJFPEG}]");
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			KPMGCBPIFBH key = item.Key;
			ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = LNAGCFOBAIN(key, ADGLKGBDGEP);
			if (fPDCHBKPFFG != null)
			{
				BCEJHGALNMB.TransferInfo.GAJFBCCFMKM.Add(fPDCHBKPFFG);
			}
		}
	}

	public void MCFCHHNKADK(IFLNFHNDECO MGECHKNIMJO)
	{
		if (MGECHKNIMJO is FPOONIDOBJM mGECHKNIMJO)
		{
			JEIGAAFJPMM(mGECHKNIMJO);
		}
	}

	public int JNBCEHCAACE()
	{
		DFPOKGEONEI.Clear();
		DJAHPHDJMFI.FMBCMHKFOBP(ref DFPOKGEONEI);
		int num = 0;
		foreach (FPOONIDOBJM item in DFPOKGEONEI)
		{
			num += ((item.GBMIEDHBDOM == PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB && item.BEOLMIGFKID != PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB) ? 1 : 0);
		}
		return num;
	}

	private void BBCOKJFPJJI(RepeatedField<uint> FCMINEBCFCB)
	{
		KODDKFCIPLK.BBCOKJFPJJI(FCMINEBCFCB);
	}

	private bool DEDJDMDPIDA(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		if (HBDENOOILBE == null || BCEJHGALNMB == null)
		{
			return false;
		}
		if (!(NFONACBDMKK is EJDKIBBPBNF eJDKIBBPBNF))
		{
			return false;
		}
		BDJPCEMIIJB = eJDKIBBPBNF.AMEJABOPCEK;
		if (BDJPCEMIIJB == null)
		{
			return false;
		}
		return true;
	}

	public void LDEIPHDAFAJ()
	{
		KODDKFCIPLK?.LDEIPHDAFAJ();
	}

	protected void KDDHKNKGMEJ(in ONJNEMHMIDH HBGOLNDFBNM, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in HBGOLNDFBNM.NDLNINNCHLP, MLJAAIOBKGA);
		List<BFNINMDGFLE> mJGLCHAODFP = MLJAAIOBKGA.HMAHCAJJIFG<List<BFNINMDGFLE>, BFNINMDGFLE>(HBGOLNDFBNM.MJGLCHAODFP);
		MJGLCHAODFP = mJGLCHAODFP;
		List<GHBECAPJLOA> bKJPADEDCJI = MLJAAIOBKGA.HMAHCAJJIFG<List<GHBECAPJLOA>, GHBECAPJLOA>(HBGOLNDFBNM.BKJPADEDCJI);
		BKJPADEDCJI = bKJPADEDCJI;
		Dictionary<long, HIAEGCDBENB> dDPGELMENNA = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<long, HIAEGCDBENB>, long, HIAEGCDBENB>(HBGOLNDFBNM.DDPGELMENNA);
		DDPGELMENNA = dDPGELMENNA;
		List<FPOONIDOBJM> dFPOKGEONEI = MLJAAIOBKGA.HMAHCAJJIFG<List<FPOONIDOBJM>, FPOONIDOBJM>(HBGOLNDFBNM.DFPOKGEONEI);
		DFPOKGEONEI = dFPOKGEONEI;
		BPAAHNFDBKG = HBGOLNDFBNM.BPAAHNFDBKG;
		Dictionary<StageSide, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<StageSide, OGLGGHCHOLG>, StageSide, OGLGGHCHOLG>(HBGOLNDFBNM.OACPFJEKIFD, DNHLBKCLKLM: true);
		Dictionary<StageSide, Dictionary<int, List<CIILNJJIAJJ>>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<StageSide, Dictionary<int, List<CIILNJJIAJJ>>>();
			foreach (KeyValuePair<StageSide, OGLGGHCHOLG> item in dictionary)
			{
				Dictionary<int, OGLGGHCHOLG> dictionary3 = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<int, OGLGGHCHOLG>, int, OGLGGHCHOLG>(item.Value, DNHLBKCLKLM: true);
				Dictionary<int, List<CIILNJJIAJJ>> dictionary4 = new Dictionary<int, List<CIILNJJIAJJ>>();
				foreach (KeyValuePair<int, OGLGGHCHOLG> item2 in dictionary3)
				{
					List<CIILNJJIAJJ> value = MLJAAIOBKGA.HMAHCAJJIFG<List<CIILNJJIAJJ>, CIILNJJIAJJ>(item2.Value);
					dictionary4.Add(item2.Key, value);
				}
				dictionary2.Add(item.Key, dictionary4);
			}
		}
		OACPFJEKIFD = dictionary2;
		Dictionary<long, OGLGGHCHOLG> dictionary5 = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<long, OGLGGHCHOLG>, long, OGLGGHCHOLG>(HBGOLNDFBNM.BCHBPMGMBOA, DNHLBKCLKLM: true);
		Dictionary<long, Dictionary<int, List<CIILNJJIAJJ>>> dictionary6 = null;
		if (dictionary5 != null)
		{
			dictionary6 = new Dictionary<long, Dictionary<int, List<CIILNJJIAJJ>>>();
			foreach (KeyValuePair<long, OGLGGHCHOLG> item3 in dictionary5)
			{
				Dictionary<int, OGLGGHCHOLG> dictionary7 = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<int, OGLGGHCHOLG>, int, OGLGGHCHOLG>(item3.Value, DNHLBKCLKLM: true);
				Dictionary<int, List<CIILNJJIAJJ>> dictionary8 = new Dictionary<int, List<CIILNJJIAJJ>>();
				foreach (KeyValuePair<int, OGLGGHCHOLG> item4 in dictionary7)
				{
					List<CIILNJJIAJJ> value2 = MLJAAIOBKGA.HMAHCAJJIFG<List<CIILNJJIAJJ>, CIILNJJIAJJ>(item4.Value);
					dictionary8.Add(item4.Key, value2);
				}
				dictionary6.Add(item3.Key, dictionary8);
			}
		}
		BCHBPMGMBOA = dictionary6;
		Dictionary<StageSide, OGLGGHCHOLG> dictionary9 = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<StageSide, OGLGGHCHOLG>, StageSide, OGLGGHCHOLG>(HBGOLNDFBNM.LJELIBLAMIM, DNHLBKCLKLM: true);
		Dictionary<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> dictionary10 = null;
		if (dictionary9 != null)
		{
			dictionary10 = new Dictionary<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>>();
			foreach (KeyValuePair<StageSide, OGLGGHCHOLG> item5 in dictionary9)
			{
				Dictionary<KPMGCBPIFBH, NIPANDMMDAJ> value3 = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>, KPMGCBPIFBH, NIPANDMMDAJ>(item5.Value);
				dictionary10.Add(item5.Key, value3);
			}
		}
		LJELIBLAMIM = dictionary10;
		Dictionary<IHMEHLBBLIH, LLIBOMKLPMN> oIJECDHCEHN = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<IHMEHLBBLIH, LLIBOMKLPMN>, IHMEHLBBLIH, LLIBOMKLPMN>(HBGOLNDFBNM.OIJECDHCEHN);
		OIJECDHCEHN = oIJECDHCEHN;
		Dictionary<long, CPPCDFBHJGJ> nEJEDHODKAA = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<long, CPPCDFBHJGJ>, long, CPPCDFBHJGJ>(HBGOLNDFBNM.NEJEDHODKAA);
		NEJEDHODKAA = nEJEDHODKAA;
		Dictionary<long, MLFCNJABPEJ> oBNOPCMKMFB = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<long, MLFCNJABPEJ>, long, MLFCNJABPEJ>(HBGOLNDFBNM.OBNOPCMKMFB);
		OBNOPCMKMFB = oBNOPCMKMFB;
		List<EGIAOLOPOLM> pLCHALAEDJJ = MLJAAIOBKGA.HMAHCAJJIFG<List<EGIAOLOPOLM>, EGIAOLOPOLM>(HBGOLNDFBNM.PLCHALAEDJJ);
		PLCHALAEDJJ = pLCHALAEDJJ;
		BDJPCEMIIJB = MLJAAIOBKGA.DIIELFEDCEA<MICJOAPKCJA>(HBGOLNDFBNM.BDJPCEMIIJB);
		Dictionary<ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB> gJAALHJGGJP = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB>, ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB>(HBGOLNDFBNM.GJAALHJGGJP);
		GJAALHJGGJP = gJAALHJGGJP;
		HashSet<ulong> aECHGPBGOKN = MLJAAIOBKGA.HMAHCAJJIFG<HashSet<ulong>, ulong>(HBGOLNDFBNM.AECHGPBGOKN);
		AECHGPBGOKN = aECHGPBGOKN;
		IFEPPEJFPEG = HBGOLNDFBNM.IFEPPEJFPEG;
		Dictionary<StageSide, CJHEBIFPAIF> cDFDPNNCDIH = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<StageSide, CJHEBIFPAIF>, StageSide, CJHEBIFPAIF>(HBGOLNDFBNM.CDFDPNNCDIH);
		CDFDPNNCDIH = cDFDPNNCDIH;
		LLNENBPPBDG = HBGOLNDFBNM.LLNENBPPBDG;
		BBAODINDEPL = HBGOLNDFBNM.BBAODINDEPL;
		List<ENJMNIGJNJA> dBAIBLJJIEO = MLJAAIOBKGA.HMAHCAJJIFG<List<ENJMNIGJNJA>, ENJMNIGJNJA>(HBGOLNDFBNM.DBAIBLJJIEO);
		DBAIBLJJIEO = dBAIBLJJIEO;
		HashSet<long> dPPLAIFILKH = MLJAAIOBKGA.HMAHCAJJIFG<HashSet<long>, long>(HBGOLNDFBNM.DPPLAIFILKH);
		DPPLAIFILKH = dPPLAIFILKH;
		KODDKFCIPLK = MLJAAIOBKGA.DIIELFEDCEA<CDGFHJGMBCM>(HBGOLNDFBNM.KODDKFCIPLK);
		NBKMBBGNFHN = MLJAAIOBKGA.DIIELFEDCEA<BDPAHNAAMBG>(HBGOLNDFBNM.NBKMBBGNFHN);
		EFFKJEBPFLI = HBGOLNDFBNM.EFFKJEBPFLI;
	}

	public void ANOLDJPJLDG(StageProgress BCEJHGALNMB)
	{
		if (MLIILGAIONG.POKFBKMBPEH.NLCEOGLCJCH != 73)
		{
			return;
		}
		long PCEPFNKONMF = 0L;
		long LCGLCMFGKLD = 0L;
		foreach (JHIPCCLDIPC item in MLIILGAIONG.APKALADMIMI.DIJNEGNMDGF)
		{
			if (!(item.LLFPMFNNBDF is IBCGBHJGJNA iBCGBHJGJNA))
			{
				continue;
			}
			foreach (AKDHKEJHJKH item2 in item.EMLACPILNKI().NKGFNBPBCGI<PKFHAOLFDDE>().CEMKALPNLPH())
			{
				if (item.IGANCIMPHNK == 0)
				{
					LCGLCMFGKLD += item2.BOLNHJPCGLC;
				}
				BCEJHGALNMB.InheritEnemys.Add(item2.Clone());
			}
			if (!iBCGBHJGJNA.POGPMNAJIIK.TryGetValue(ICMHLHAMOJC.PEMKBPECDED, out var value))
			{
				continue;
			}
			foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item3 in value)
			{
				if (item3.Key.ABNKINHJJGO && item3.Key.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB) && AAKDAINNPBB.LMPFLIDEMPK.IEENJMIHFHN == item.IGANCIMPHNK)
				{
					AKDHKEJHJKH aKDHKEJHJKH = new AKDHKEJHJKH();
					EPKBLCJOLPC(aKDHKEJHJKH, item3.Key, AAKDAINNPBB, (uint)item.IGANCIMPHNK, ref PCEPFNKONMF, ref LCGLCMFGKLD);
					BCEJHGALNMB.InheritEnemys.Add(aKDHKEJHJKH);
				}
			}
		}
		if (LCGLCMFGKLD != 0L)
		{
			if (PCEPFNKONMF == 0L)
			{
				BCEJHGALNMB.EnemyHpPercent = 0u;
			}
			else
			{
				BCEJHGALNMB.EnemyHpPercent = (uint)Math.Max(1L, PCEPFNKONMF * 100 / LCGLCMFGKLD);
			}
		}
	}

	private void OJHFOCHBHDB(ref RepeatedField<HIAEGCDBENB> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, HIAEGCDBENB> item in DDPGELMENNA)
		{
			PLDNADKNAIA.Add(item.Value);
		}
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.CNCPCIANMPM<List<BFNINMDGFLE>, BFNINMDGFLE>(MJGLCHAODFP);
		MJGLCHAODFP = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<GHBECAPJLOA>, GHBECAPJLOA>(BKJPADEDCJI);
		BKJPADEDCJI = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<long, HIAEGCDBENB>, long, HIAEGCDBENB>(DDPGELMENNA);
		DDPGELMENNA = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<FPOONIDOBJM>, FPOONIDOBJM>(DFPOKGEONEI);
		DFPOKGEONEI = null;
		BPAAHNFDBKG = 0;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<StageSide, Dictionary<int, List<CIILNJJIAJJ>>>, StageSide, Dictionary<int, List<CIILNJJIAJJ>>>(OACPFJEKIFD);
		OACPFJEKIFD = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<long, Dictionary<int, List<CIILNJJIAJJ>>>, long, Dictionary<int, List<CIILNJJIAJJ>>>(BCHBPMGMBOA);
		BCHBPMGMBOA = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>>, StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>>(LJELIBLAMIM);
		LJELIBLAMIM = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<IHMEHLBBLIH, LLIBOMKLPMN>, IHMEHLBBLIH, LLIBOMKLPMN>(OIJECDHCEHN);
		OIJECDHCEHN = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<long, CPPCDFBHJGJ>, long, CPPCDFBHJGJ>(NEJEDHODKAA);
		NEJEDHODKAA = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<long, MLFCNJABPEJ>, long, MLFCNJABPEJ>(OBNOPCMKMFB);
		OBNOPCMKMFB = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<EGIAOLOPOLM>, EGIAOLOPOLM>(PLCHALAEDJJ);
		PLCHALAEDJJ = null;
		HNHBCCDGDDP.OHBIFCKAMBO(BDJPCEMIIJB);
		BDJPCEMIIJB = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB>, ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB>(GJAALHJGGJP);
		GJAALHJGGJP = null;
		HNHBCCDGDDP.CNCPCIANMPM<HashSet<ulong>, ulong>(AECHGPBGOKN);
		AECHGPBGOKN = null;
		IFEPPEJFPEG = 0;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<StageSide, CJHEBIFPAIF>, StageSide, CJHEBIFPAIF>(CDFDPNNCDIH);
		CDFDPNNCDIH = null;
		LLNENBPPBDG = 0u;
		BBAODINDEPL = 0u;
		HNHBCCDGDDP.CNCPCIANMPM<List<ENJMNIGJNJA>, ENJMNIGJNJA>(DBAIBLJJIEO);
		DBAIBLJJIEO = null;
		HNHBCCDGDDP.CNCPCIANMPM<HashSet<long>, long>(DPPLAIFILKH);
		DPPLAIFILKH = null;
		HNHBCCDGDDP.OHBIFCKAMBO(KODDKFCIPLK);
		KODDKFCIPLK = null;
		HNHBCCDGDDP.OHBIFCKAMBO(NBKMBBGNFHN);
		NBKMBBGNFHN = null;
		EFFKJEBPFLI = 0u;
	}

	public NIPANDMMDAJ GONMGHFDNCA(KPMGCBPIFBH IOJPEFJHEJM)
	{
		if (!LJELIBLAMIM.TryGetValue(IOJPEFJHEJM.HPMLIOLJFFH, out var value))
		{
			return null;
		}
		value.TryGetValue(IOJPEFJHEJM, out var value2);
		return value2;
	}

	private void HGOHDDAHFFB(MapField<uint, IAFLLAANEHK> LDMCBCEDBNL)
	{
		if (!LJELIBLAMIM.TryGetValue(ICMHLHAMOJC.PLPMIMIMGCB, out var value))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			KPMGCBPIFBH key = item.Key;
			if (key.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB) && key.KAHLKONKPNO() == 1)
			{
				uint oMPKIALFHKL = AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL;
				if (!LDMCBCEDBNL.TryGetValue(oMPKIALFHKL, out var value2))
				{
					value2 = new IAFLLAANEHK();
					LDMCBCEDBNL.Add(oMPKIALFHKL, value2);
				}
				item.Value.LBJCJDDCAHN(value2);
			}
		}
	}

	private ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG BBHCCOAPKFH(ulong MKCJOCBBDMM, Vector3 HIBJHKBGELE, LJDMKEIMDCM GFPHACEMKFM, ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN EKKHGACDHMG)
	{
		if (GFPHACEMKFM == null)
		{
			return null;
		}
		uint num = LCOMCJKBKPM(GFPHACEMKFM);
		if (num == 0)
		{
			return null;
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"[B_LOG_SLG] SLG带出暗区. 法术场交互物 服务器ID:[{MKCJOCBBDMM}] 转换后ID:[{num}] 操作:[{EKKHGACDHMG}]");
		return new ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG
		{
			JHOIKBGPPNG = EKKHGACDHMG,
			DAMCOCEBPJB = NNFADBALEHG((uint)MKCJOCBBDMM, num, (int)(HIBJHKBGELE.x * 100f), (int)(HIBJHKBGELE.z * 100f))
		};
	}

	public void PLCEBIHBFNM(StageSide ECPLMNIMDGH, int CCHKHABFNNM, ref List<NIPANDMMDAJ> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		if (!LJELIBLAMIM.TryGetValue(ECPLMNIMDGH, out var value))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			if (item.Key.MCGAGLHLLPG == CCHKHABFNNM || CCHKHABFNNM < 0)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void KJJFOHNAFKG(long JIHMGEHIJKP)
	{
		DPPLAIFILKH.Add(JIHMGEHIJKP);
	}

	private void JKBGDKLGIMG(StageSide LDBCFAPPKJG, RepeatedField<KBDGBJNMAJK> OHHPHBGFGFM)
	{
		if (!LJELIBLAMIM.TryGetValue(LDBCFAPPKJG, out var value))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			KBDGBJNMAJK kBDGBJNMAJK = item.Value.LJDHDMCJIFF();
			if (kBDGBJNMAJK != null)
			{
				OHHPHBGFGFM.Add(kBDGBJNMAJK);
			}
		}
	}

	public StageProgress NLLJGCGMMOE()
	{
		StageProgress stageProgress = new StageProgress();
		RepeatedField<HIAEGCDBENB> PLDNADKNAIA = stageProgress.Stronghold;
		OJHFOCHBHDB(ref PLDNADKNAIA);
		PCBMBKGOMAO FLHHMBCCNEJ = new PCBMBKGOMAO();
		HDJNHJKPNMO(ref FLHHMBCCNEJ);
		stageProgress.StageInfo = FLHHMBCCNEJ;
		NPKFMBIANPE(ICMHLHAMOJC.PLPMIMIMGCB, stageProgress.Guns);
		NPKFMBIANPE(PEIMNEINELE.LEADNIFHFPD.PEMKBPECDED, stageProgress.Guns, OCFPBMHKNFO: true);
		HGOHDDAHFFB(stageProgress.GunBladeInfo);
		EALOMEDNPLH(stageProgress.Objects);
		ILEPBGLIHKE(stageProgress.Objects);
		foreach (JHIPCCLDIPC item in MLIILGAIONG.APKALADMIMI.DIJNEGNMDGF)
		{
			if (item.IGANCIMPHNK != 0 && item.LLFPMFNNBDF is IBCGBHJGJNA iBCGBHJGJNA)
			{
				iBCGBHJGJNA.ILEPBGLIHKE(stageProgress.Objects);
			}
		}
		JKBGDKLGIMG(ICMHLHAMOJC.PEMKBPECDED, stageProgress.BattleBoss);
		OIOLLCIMOEB(ICMHLHAMOJC.PLPMIMIMGCB, stageProgress.GunActions);
		CCCOJFAHBBM(ICMHLHAMOJC.PLPMIMIMGCB, stageProgress.TacticSkills);
		BBCOKJFPJJI(stageProgress.Challenges);
		AABMDDMALAB(stageProgress.NonRepeatAchievements);
		BNHOCKBBPCK(ICMHLHAMOJC, stageProgress);
		LADHFFOBIHB MOCNOCHBIGD = stageProgress.FailedReason;
		PHNDDDGOBED(stageProgress.DzPropertyValue, ref MOCNOCHBIGD);
		MMEHEOJGCFG(stageProgress.Objects);
		JGPDAFBCEDC(stageProgress);
		HMKOIJMJFEO(stageProgress);
		PMGMLCGPDEI(stageProgress.SimweekSkillTriggerCount);
		stageProgress.FailedReason = MOCNOCHBIGD;
		stageProgress.OpenChest = PEIMNEINELE.EEJDOMEICDN.FHPPALEPHFO;
		NEGCJLBOONJ(stageProgress);
		DBNEDNHBDAA(stageProgress);
		IJPACBBODJB(stageProgress);
		ANOLDJPJLDG(stageProgress);
		return stageProgress;
	}

	public void OKJMCMBCJAJ()
	{
		KODDKFCIPLK?.OKJMCMBCJAJ();
	}

	private void BAEDKKDAJHO(KPMGCBPIFBH ENIPNLNMCMH, bool PGHGFEIFILG, NBHGBMOLMBH OGJOFFJOEAO, int HEBPGLGGFIH, int OIMIMODHADP, int ACGMPONEBFK, int FIFCOFJKABI)
	{
		PDIAHJLFMOL pDIAHJLFMOL = null;
		if (ENIPNLNMCMH is GLJCHMOIAJE)
		{
			return;
		}
		if (ENIPNLNMCMH.CIDMEPDFGNC<EFCPCOHNMBL>(out EFCPCOHNMBL AAKDAINNPBB))
		{
			KPMGCBPIFBH iOJPEFJHEJM = ENIPNLNMCMH.EDAKGPGPHHA.IDHPIPJFOED.DNBBMBFIJIP(AAKDAINNPBB.HHEACJPMMED);
			pDIAHJLFMOL = HIOBLJLFFFG(iOJPEFJHEJM);
		}
		else
		{
			pDIAHJLFMOL = HIOBLJLFFFG(ENIPNLNMCMH);
		}
		List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
		list.Clear();
		pDIAHJLFMOL?.HDFKJBOCBII(OGJOFFJOEAO, PGHGFEIFILG, HEBPGLGGFIH, OIMIMODHADP, ACGMPONEBFK, FIFCOFJKABI, list);
		foreach (FOJPKGOBKPG item in list)
		{
			NBKMBBGNFHN?.AFAJKNONLJO(item);
		}
		global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
		NPOMEHBMLJF.GFAHNMANBFH(MLIILGAIONG.NGKGFIJBBBO, ENIPNLNMCMH.GPNEDNDNELJ, pDIAHJLFMOL?.KPDGIPLHLJO);
		KHFGJJGDMFH();
	}

	private ENJMNIGJNJA BGMDLGOJLKO(JJPCFJABINL KFBNHLPKCGE)
	{
		ENJMNIGJNJA eNJMNIGJNJA = new ENJMNIGJNJA();
		if (KFBNHLPKCGE is FBIMBJDBHBO fBIMBJDBHBO)
		{
			eNJMNIGJNJA.BJHIGAPDGBP = (uint)fBIMBJDBHBO.LLKILCOEPNJ.ID;
			ENJMNIGJNJA.NDONJNACGIM.NKKKOIMGKFM nKKKOIMGKFM = new ENJMNIGJNJA.NDONJNACGIM.NKKKOIMGKFM();
			nKKKOIMGKFM.IBEPJOMFLOO = fBIMBJDBHBO.JOOHDGDGHLM?.NKFBKHOICID ?? 0;
			nKKKOIMGKFM.BOEJKPDMCBH = (uint)fBIMBJDBHBO.KPNMKGPNDEO;
			eNJMNIGJNJA.AMOOGBFOCCJ = nKKKOIMGKFM;
		}
		return eNJMNIGJNJA;
	}

	private void GDGPBAMLDPO(RepeatedField<ABJEDIEEDJO.ADPAILIINPA.JJPNHLJKHAH> PPCELHOACMF, PAHBFDAMEIH MCLBIEJLFNF, MLDEKLKGKEO MFEINLIKFBB)
	{
		if (MCLBIEJLFNF == null)
		{
			return;
		}
		PLCHALAEDJJ.Clear();
		MCLBIEJLFNF.NONJLMHBFPP(PLCHALAEDJJ);
		int count = PLCHALAEDJJ.Count;
		for (int i = 0; i < count; i++)
		{
			EGIAOLOPOLM eGIAOLOPOLM = PLCHALAEDJJ.get_Item(i);
			LLCNGNOEMOF lLCNGNOEMOF = JJEOOJGCJBM(eGIAOLOPOLM.MCECGOJNAPA);
			if (eGIAOLOPOLM == null || lLCNGNOEMOF == null)
			{
				continue;
			}
			ABJEDIEEDJO.ADPAILIINPA.JJPNHLJKHAH jJPNHLJKHAH = new ABJEDIEEDJO.ADPAILIINPA.JJPNHLJKHAH();
			jJPNHLJKHAH.HKENHOPNPKI = (uint)eGIAOLOPOLM.MCECGOJNAPA;
			jJPNHLJKHAH.ANAMKMEMMFG = PLCHALAEDJJ.get_Item(i).ECPHDCOPOIK;
			if (lLCNGNOEMOF.IDLMCPFMLDK == 2 && MFEINLIKFBB != null)
			{
				int num = IFEPPEJFPEG - MFEINLIKFBB.EMJLFHOMIFE.PNMJLDNDKMG;
				if (num <= 0)
				{
					continue;
				}
				jJPNHLJKHAH.ANAMKMEMMFG = OLCCKIFEKOG(jJPNHLJKHAH.ANAMKMEMMFG, num);
			}
			jJPNHLJKHAH.MAAHNFPPCKM = 3u;
			PPCELHOACMF.Add(jJPNHLJKHAH);
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"[B_LOG_SLG] SLG带出暗区. 拥有Buff数:[{count}] 转换出SLG的Buff数量:[{PPCELHOACMF.Count}]");
	}

	public NIPANDMMDAJ HIOBLJLFFFG(KPMGCBPIFBH IOJPEFJHEJM)
	{
		if (!LJELIBLAMIM.ContainsKey(IOJPEFJHEJM.HPMLIOLJFFH))
		{
			LJELIBLAMIM.Add(IOJPEFJHEJM.HPMLIOLJFFH, new Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>());
		}
		Dictionary<KPMGCBPIFBH, NIPANDMMDAJ> dictionary = LJELIBLAMIM.get_Item(IOJPEFJHEJM.HPMLIOLJFFH);
		if (!dictionary.ContainsKey(IOJPEFJHEJM))
		{
			dictionary.Add(IOJPEFJHEJM, new NIPANDMMDAJ(PEIMNEINELE, IOJPEFJHEJM));
		}
		return dictionary.get_Item(IOJPEFJHEJM);
	}

	public void NLGGPMLPKEK(uint DFOLEFDMAFK)
	{
		LLNENBPPBDG = DFOLEFDMAFK;
	}

	private void CMKMENPEIEE(ulong MKCJOCBBDMM)
	{
		AECHGPBGOKN.Add(MKCJOCBBDMM);
	}

	public void EPJIPCJCCHO(CKANNGAJHFO GFOEDMDCOFD)
	{
		if (GFOEDMDCOFD != null && GFOEDMDCOFD.DKEFDJHHEOM != null)
		{
			GHBECAPJLOA gHBECAPJLOA = new GHBECAPJLOA();
			gHBECAPJLOA.EGMMPPMFOHG = GFOEDMDCOFD.DKEFDJHHEOM.BJHIGAPDGBP;
			gHBECAPJLOA.BEILDEGLDFI = new CJHEBIFPAIF();
			gHBECAPJLOA.BEILDEGLDFI.ABJMHMEFHOE = (int)KDAGBFDAKDA.PFLIGICDMCP;
			gHBECAPJLOA.BEILDEGLDFI.BEILDEGLDFI = KDAGBFDAKDA.PNMJLDNDKMG;
			BKJPADEDCJI.Add(gHBECAPJLOA);
		}
	}

	private void KGCHCBHOPEB(ref RepeatedField<GHBECAPJLOA> BALABALAFMP)
	{
		BALABALAFMP.Clear();
		BALABALAFMP.AddRange(BKJPADEDCJI);
	}

	private void ALKDHNIPJAH(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		List<IPEJKCOKOKD> list = new List<IPEJKCOKOKD>();
		ICGLKGFKENI.GEBIKKCACKL(list);
		NKPCJIMOOLG.GNFCOGGNDKE($"[B_LOG_SLG] SLG带出暗区.SLG存在地格元素. 数量:[{list.Count}]");
		foreach (IPEJKCOKOKD item in list)
		{
			if (item.CIDMEPDFGNC(out ACIAKEBCABK AAKDAINNPBB) && !AAKDAINNPBB.FNPEKDGCHHJ)
			{
				NHLGNCLMGMB(item, BCEJHGALNMB);
			}
		}
	}

	public void IBPFHBFOJHI(KPMGCBPIFBH BCEIOAPBEGC)
	{
		if (BCEIOAPBEGC.OCKGAKBIJOF<ACIAKEBCABK>() && LJELIBLAMIM.TryGetValue(BCEIOAPBEGC.HPMLIOLJFFH, out var value))
		{
			value.Remove(BCEIOAPBEGC);
		}
	}

	public void NJMKLIFLNNJ(NBHGBMOLMBH OGJOFFJOEAO, KPMGCBPIFBH PLKKMOJMPPO, KPMGCBPIFBH IEELGIJIDAL)
	{
		if (OGJOFFJOEAO == null)
		{
			return;
		}
		if (PLKKMOJMPPO.CIDMEPDFGNC<ACIAKEBCABK>(out ACIAKEBCABK AAKDAINNPBB))
		{
			KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(AAKDAINNPBB.ACALEEPEELK);
			int num = 16;
			while (kPMGCBPIFBH != null && num-- > 0)
			{
				if (!kPMGCBPIFBH.CIDMEPDFGNC<ACIAKEBCABK>(out AAKDAINNPBB))
				{
					PLKKMOJMPPO = kPMGCBPIFBH;
					break;
				}
				kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(AAKDAINNPBB.ACALEEPEELK);
			}
		}
		if (PLKKMOJMPPO.CIDMEPDFGNC(out PILEAFKLJDG AAKDAINNPBB2))
		{
			KPMGCBPIFBH kPMGCBPIFBH2 = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(AAKDAINNPBB2.GGGEKMOAGAC);
			int num2 = 16;
			while (kPMGCBPIFBH2 != null && num2-- > 0)
			{
				if (!kPMGCBPIFBH2.CIDMEPDFGNC(out AAKDAINNPBB2))
				{
					PLKKMOJMPPO = kPMGCBPIFBH2;
					break;
				}
				kPMGCBPIFBH2 = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(AAKDAINNPBB2.GGGEKMOAGAC);
			}
		}
		if (PLKKMOJMPPO.CIDMEPDFGNC(out ILEFGMELCHO _) && PLKKMOJMPPO.CIDMEPDFGNC(out GFBLBBBEJAG AAKDAINNPBB4))
		{
			KPMGCBPIFBH kPMGCBPIFBH3 = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(AAKDAINNPBB4.MFIOLNEKLBA);
			if (kPMGCBPIFBH3 != null)
			{
				PLKKMOJMPPO = kPMGCBPIFBH3;
			}
		}
		BAEDKKDAJHO(PLKKMOJMPPO, PGHGFEIFILG: true, OGJOFFJOEAO, IEELGIJIDAL.FNLEFMLEHNK, IEELGIJIDAL.BDILEKECPDO, IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.MaxHp), IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.MaxWillValue));
		BAEDKKDAJHO(IEELGIJIDAL, PGHGFEIFILG: false, OGJOFFJOEAO, IEELGIJIDAL.FNLEFMLEHNK, IEELGIJIDAL.BDILEKECPDO, IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.MaxHp), IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.MaxWillValue));
		KHFGJJGDMFH();
	}

	private ENJMNIGJNJA IDNMDHIFGAL(BBOEEOBKGIJ OJPBJEEFBBG, ALMMOHCBPCK GANFNGLFGKK)
	{
		uint num = 0u;
		long num2 = 0L;
		if (OJPBJEEFBBG != null)
		{
			num2 = OJPBJEEFBBG.LLKILCOEPNJ.ID;
			num = OJPBJEEFBBG.KPOECCGKBNF;
		}
		else if (GANFNGLFGKK != null)
		{
			num2 = GANFNGLFGKK.LLKILCOEPNJ.ID;
			num = GANFNGLFGKK.KPOECCGKBNF;
		}
		return new ENJMNIGJNJA
		{
			BJHIGAPDGBP = (uint)num2,
			KOKDAPHLDLA = new ENJMNIGJNJA.NDONJNACGIM.JKJNKDODPMP
			{
				IJKEAFKNBND = { num, num },
				BOMMAKIIBMN = NFONACBDMKK.EFNOKNLJFLE(num).BEKHOLNEJPB
			}
		};
	}

	private void KPCFOKJIGBE(KPMGCBPIFBH IOJPEFJHEJM, in GIKNDMOJLAH OCHPJOOGPJG, int EKBAKPPKAOJ)
	{
		GJBLDAPGEEP(IOJPEFJHEJM, in OCHPJOOGPJG, EKBAKPPKAOJ);
	}

	void JJDDFACEDFC.GJBLDAPGEEP(KPMGCBPIFBH IOJPEFJHEJM, in GIKNDMOJLAH OCHPJOOGPJG, int EKBAKPPKAOJ)
	{
		//ILSpy generated this explicit interface implementation from .override directive in KPCFOKJIGBE
		this.KPCFOKJIGBE(IOJPEFJHEJM, in OCHPJOOGPJG, EKBAKPPKAOJ);
	}

	public void LOHMDBIMJBL()
	{
		BBAODINDEPL++;
	}

	private (int, int) NKIDJPDMHCD(KPMGCBPIFBH HLODNDNBDAG, bool LBHPAICIFBI = true, PHIKKEPADGA JHFANBOIACB = PHIKKEPADGA.eNum)
	{
		if (NFONACBDMKK == null || HLODNDNBDAG == null)
		{
			return (0, 0);
		}
		ushort num = HLODNDNBDAG.BHHDFGNPJGE.HMAFMFPMMAA;
		ushort num2 = HLODNDNBDAG.BHHDFGNPJGE.PDJKLHDPGMC;
		if (!LBHPAICIFBI)
		{
			switch (JHFANBOIACB)
			{
			case PHIKKEPADGA.eRight:
				num++;
				break;
			case PHIKKEPADGA.eUp:
				num2++;
				break;
			}
		}
		NCNLJOAEJGK nCNLJOAEJGK = NFONACBDMKK.KOABAJHAPNJ(num, num2);
		if (nCNLJOAEJGK != null)
		{
			return ((int)(nCNLJOAEJGK.DNDDFBCEICN.x * 100f), (int)(nCNLJOAEJGK.DNDDFBCEICN.z * 100f));
		}
		return ((int)(HLODNDNBDAG.BHHDFGNPJGE.DNDDFBCEICN.x * 100f), (int)(HLODNDNBDAG.BHHDFGNPJGE.DNDDFBCEICN.z * 100f));
	}

	private ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG MHANFMOINPK(BJCONBOLNOE PDDNCBMGJHJ, ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN EKKHGACDHMG)
	{
		if (PDDNCBMGJHJ == null)
		{
			return null;
		}
		bool flag = false;
		int jFDBEBMJNEE = 0;
		if (PDDNCBMGJHJ.MIEDEBMLGDC == PPDNHDBFLLD.EdgeCover)
		{
			flag = false;
			var (flag2, flag3) = MLIILGAIONG.GPOKKJPMEGB.OHIOAPBFKLL((uint)PDDNCBMGJHJ.GPNEDNDNELJ, NFONACBDMKK);
			if (flag2)
			{
				jFDBEBMJNEE = 0;
			}
			else if (flag3)
			{
				jFDBEBMJNEE = 1;
			}
		}
		else if (PDDNCBMGJHJ.MAOAIACCANA)
		{
			flag = true;
		}
		uint num = PPDDMECMCCD(PDDNCBMGJHJ, flag, jFDBEBMJNEE);
		if (EKKHGACDHMG != ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Del && num == 0)
		{
			return null;
		}
		NKPCJIMOOLG.GNFCOGGNDKE($"[B_LOG_SLG] SLG带出暗区. 掩体新增交互物 服务器ID:[{PDDNCBMGJHJ.EJNJEKKMDMC}] 转换后ID:[{num}]action:{EKKHGACDHMG}");
		ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = new ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG
		{
			JHOIKBGPPNG = EKKHGACDHMG
		};
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(PDDNCBMGJHJ.AHAEDOHAKAD));
		MLIILGAIONG.GPOKKJPMEGB.HLPMGOLFEBH(kPMGCBPIFBH.BHHDFGNPJGE, PDDNCBMGJHJ, out var JHFANBOIACB);
		(int, int) tuple2 = NKIDJPDMHCD(kPMGCBPIFBH, flag, JHFANBOIACB);
		fPDCHBKPFFG.DAMCOCEBPJB = NNFADBALEHG(MDLJCPCEJCM: tuple2.Item1, JNMGEKPDOCF: tuple2.Item2, IHCHOJFOAAJ: PDDNCBMGJHJ.EJNJEKKMDMC, PNNMKIICJPD: num);
		return fPDCHBKPFFG;
	}

	public void BGEIFPKJBJP(NBCRecorder BGJCLEHHLPN)
	{
		BGJCLEHHLPN.BVOPs.AddRange(MJGLCHAODFP);
	}

	private void MMEHEOJGCFG(MapField<uint, NJPCDBNMGCA> OHHPHBGFGFM)
	{
		if (IPIMLCNBLKH != null && IPIMLCNBLKH.JDAFEPHGNNH(HPBHOCGIEOL.UseDarkCar))
		{
			uint key = IPIMLCNBLKH.DCKPBPAGOLG.FMMHLGLPKKM;
			NJPCDBNMGCA nJPCDBNMGCA = new NJPCDBNMGCA();
			nJPCDBNMGCA.EEBDPKHMIID = new InheritProperty();
			nJPCDBNMGCA.EEBDPKHMIID.Hp = (int)IPIMLCNBLKH.DCKPBPAGOLG.OBELJBAFONM;
			if (!OHHPHBGFGFM.ContainsKey(key))
			{
				OHHPHBGFGFM.Add(key, nJPCDBNMGCA);
			}
		}
	}

	private void CCCOJFAHBBM(StageSide ECPLMNIMDGH, RepeatedField<uint> LGCGCPOMGLG)
	{
		foreach (ENJMNIGJNJA item in DBAIBLJJIEO)
		{
			if (item.NDMHHIMPBNJ != null)
			{
				LGCGCPOMGLG.Add(item.NDMHHIMPBNJ.DODKFAKBALF);
			}
		}
	}

	public void KDPHBIDEFIL()
	{
		KODDKFCIPLK?.KDPHBIDEFIL();
	}

	public void NOEDEJBLBBC()
	{
		KODDKFCIPLK?.HJDIOOGMHAB();
		NBKMBBGNFHN?.MALMEILGKJP();
	}

	private void OIOLLCIMOEB(StageSide ECPLMNIMDGH, RepeatedField<ENJMNIGJNJA> KKFIKCIJABG)
	{
		foreach (ENJMNIGJNJA item in DBAIBLJJIEO)
		{
			KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.ODJOKCPOPMC((int)item.BJHIGAPDGBP);
			if (kPMGCBPIFBH != null && kPMGCBPIFBH.HPMLIOLJFFH == ECPLMNIMDGH)
			{
				KKFIKCIJABG.Add(item);
			}
		}
	}

	public void GLKNIPMLGDK(StageSide ECPLMNIMDGH, ref List<KeyValuePair<long, LCNDMDNAKNK>> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		if (!LJELIBLAMIM.ContainsKey(ECPLMNIMDGH))
		{
			return;
		}
		using Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>.Enumerator enumerator = LJELIBLAMIM.get_Item(ECPLMNIMDGH).GetEnumerator();
		while (enumerator.MoveNext())
		{
			NNFOBEHBCJD CS_0024_003C_003E8__locals4 = new NNFOBEHBCJD();
			CS_0024_003C_003E8__locals4.kv = enumerator.Current;
			if (PLDNADKNAIA.Find((KeyValuePair<long, LCNDMDNAKNK> s) => s.Key == CS_0024_003C_003E8__locals4.kv.Key.GPNEDNDNELJ).Key != CS_0024_003C_003E8__locals4.kv.Key.GPNEDNDNELJ && CS_0024_003C_003E8__locals4.kv.Key is LCNDMDNAKNK { LADOMFNPHAO: not false } lCNDMDNAKNK)
			{
				PLDNADKNAIA.Add(new KeyValuePair<long, LCNDMDNAKNK>(lCNDMDNAKNK.GPNEDNDNELJ, lCNDMDNAKNK));
			}
		}
	}

	private void JGPDAFBCEDC(StageProgress BCEJHGALNMB)
	{
		BCEJHGALNMB.EnemyWave = LLNENBPPBDG;
	}

	private void EPKBLCJOLPC(AKDHKEJHJKH CCDBFOODLJA, KPMGCBPIFBH EKPJEDFPBNJ, MMLFBPDHPKM NHHCLCDCJAP, uint FNMOIFNDPAO, ref long PCEPFNKONMF, ref long LCGLCMFGKLD)
	{
		int num = Math.Max(0, EKPJEDFPBNJ.JMJGDAGECHD(DevelopProperty.MaxHp, GMBJCDEDILC: true));
		num = (int)MLIILGAIONG.PFHFHCMBHBP.NEHGBHPKPEC(num, EKPJEDFPBNJ);
		int num2 = Math.Max(0, EKPJEDFPBNJ.JMJGDAGECHD(DevelopProperty.MaxHp));
		CCDBFOODLJA.BOLNHJPCGLC = (uint)num;
		bool flag = MLIILGAIONG.PFHFHCMBHBP.DOMPAGEPNLD(EKPJEDFPBNJ);
		bool flag2 = flag && MLIILGAIONG.PFHFHCMBHBP.GIGKBCPEHEG(EKPJEDFPBNJ);
		bool flag3 = EKPJEDFPBNJ.LADOMFNPHAO || (flag && MLIILGAIONG.PFHFHCMBHBP.ADGOBOIJIEM(EKPJEDFPBNJ)) || (!flag && (EKPJEDFPBNJ.FNLEFMLEHNK <= 0 || num2 <= 0));
		if ((!flag2 & flag3) || EKPJEDFPBNJ.HPMLIOLJFFH != ICMHLHAMOJC.PEMKBPECDED)
		{
			NKPCJIMOOLG.GNFCOGGNDKE($"无限爬塔结算血量为0 是否死亡:{EKPJEDFPBNJ.LADOMFNPHAO} 阵营:{EKPJEDFPBNJ.HPMLIOLJFFH}");
			CCDBFOODLJA.FNLEFMLEHNK = 0u;
			CCDBFOODLJA.HJGGDGCBOKG = 0u;
		}
		else if (flag2)
		{
			CCDBFOODLJA.FNLEFMLEHNK = 0u;
			CCDBFOODLJA.HJGGDGCBOKG = 0u;
		}
		else
		{
			int num3 = num - num2;
			CCDBFOODLJA.FNLEFMLEHNK = (uint)Math.Max(1, EKPJEDFPBNJ.FNLEFMLEHNK + num3);
			uint iMBDBDFDNLH = (CCDBFOODLJA.FNLEFMLEHNK * 100 + CCDBFOODLJA.BOLNHJPCGLC - 1) / CCDBFOODLJA.BOLNHJPCGLC;
			CCDBFOODLJA.HJGGDGCBOKG = (uint)CGEMHMDNGBH.LACLIAFNBKE((int)iMBDBDFDNLH, 1, 100);
		}
		MLIILGAIONG.PFHFHCMBHBP.GFFGNFLFOCI(CCDBFOODLJA, EKPJEDFPBNJ);
		CCDBFOODLJA.PBHLHLOBMAD = (uint)NHHCLCDCJAP.LMPFLIDEMPK.LEFKCKIJGBE;
		CCDBFOODLJA.ODMAPFKNDAO = FNMOIFNDPAO;
		CCDBFOODLJA.NIGNAOPNOIE = (uint)NHHCLCDCJAP.LMPFLIDEMPK.NIGNAOPNOIE;
		CCDBFOODLJA.CJPAFMFODHK = NHHCLCDCJAP.LMPFLIDEMPK.NGBIKPJDDHO;
		CCDBFOODLJA.BIGKPIDLALL = NHHCLCDCJAP.LMPFLIDEMPK.JFMFBFPEKKN;
		if (FNMOIFNDPAO != 0)
		{
			CCDBFOODLJA.BMIIGAFHLBN = EKPJEDFPBNJ.BMIIGAFHLBN;
		}
		if (FNMOIFNDPAO == 0)
		{
			PCEPFNKONMF += CCDBFOODLJA.FNLEFMLEHNK;
			LCGLCMFGKLD += CCDBFOODLJA.BOLNHJPCGLC;
		}
	}

	public void NALABNKLCGM()
	{
		if (BPAAHNFDBKG <= 0)
		{
			BPAAHNFDBKG = KDAGBFDAKDA.EJJHKBHIGPH;
		}
	}

	public LLIBOMKLPMN EDPAJHBCDLP(IHMEHLBBLIH EFBNOKPPDJB)
	{
		if (!OIJECDHCEHN.ContainsKey(EFBNOKPPDJB))
		{
			OIJECDHCEHN.Add(EFBNOKPPDJB, new LLIBOMKLPMN(PEIMNEINELE, EFBNOKPPDJB));
		}
		return OIJECDHCEHN.get_Item(EFBNOKPPDJB);
	}

	private uint LCOMCJKBKPM(LJDMKEIMDCM GFPHACEMKFM)
	{
		if (GFPHACEMKFM == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.JGCPOKCBBLK.GetDataById(GFPHACEMKFM.IHCHOJFOAAJ, ignoreEmpty: true)?.IBNAPFKOLOK ?? 0;
	}

	private void OBLNJGKAPAO(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		StageSide key = StageSide.Player2;
		if (!LJELIBLAMIM.TryGetValue(key, out var value))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			KPMGCBPIFBH key2 = item.Key;
			ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = FJALCDEBNPK(key2, ADGLKGBDGEP);
			if (fPDCHBKPFFG != null)
			{
				BCEJHGALNMB.TransferInfo.GAJFBCCFMKM.Add(fPDCHBKPFFG);
			}
		}
	}

	private void OGJJDJAIHNJ(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		foreach (KeyValuePair<long, BJCONBOLNOE> item in MLIILGAIONG.GPOKKJPMEGB.PEIMGDIPCJB.IINLELPBAPI)
		{
			BJCONBOLNOE value = item.Value;
			ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = null;
			if (value.OMEOJEINFOL)
			{
				continue;
			}
			if (value.EJNJEKKMDMC == 0)
			{
				fPDCHBKPFFG = MHANFMOINPK(value, ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Add);
			}
			else
			{
				CMKMENPEIEE(value.EJNJEKKMDMC);
				if (value.LNJIBHAJNFB)
				{
					fPDCHBKPFFG = MHANFMOINPK(value, ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Del);
				}
			}
			if (fPDCHBKPFFG != null)
			{
				BCEJHGALNMB.TransferInfo.GAJFBCCFMKM.Add(fPDCHBKPFFG);
			}
		}
	}

	public void ELDHBIMEFON()
	{
		KODDKFCIPLK?.ELDHBIMEFON();
	}

	public ONJNEMHMIDH GBKIONJENEF(EEOOCJKKFLF MLJAAIOBKGA)
	{
		ONJNEMHMIDH result = new ONJNEMHMIDH
		{
			NDLNINNCHLP = EECHIOJHMKA(MLJAAIOBKGA),
			MJGLCHAODFP = MLJAAIOBKGA.JFMHLCOKBOA(MJGLCHAODFP),
			BKJPADEDCJI = MLJAAIOBKGA.JFMHLCOKBOA(BKJPADEDCJI),
			DDPGELMENNA = MLJAAIOBKGA.LCFLIKEAFNJ(DDPGELMENNA),
			DFPOKGEONEI = MLJAAIOBKGA.JFMHLCOKBOA(DFPOKGEONEI),
			BPAAHNFDBKG = BPAAHNFDBKG,
			OACPFJEKIFD = MLJAAIOBKGA.LCFLIKEAFNJ(OACPFJEKIFD)
		};
		if (OACPFJEKIFD != null)
		{
			foreach (KeyValuePair<StageSide, Dictionary<int, List<CIILNJJIAJJ>>> item in OACPFJEKIFD)
			{
				MLJAAIOBKGA.LCFLIKEAFNJ(item.Value);
				foreach (KeyValuePair<int, List<CIILNJJIAJJ>> item2 in item.Value)
				{
					MLJAAIOBKGA.JFMHLCOKBOA(item2.Value);
				}
			}
		}
		result.BCHBPMGMBOA = MLJAAIOBKGA.LCFLIKEAFNJ(BCHBPMGMBOA);
		if (BCHBPMGMBOA != null)
		{
			foreach (KeyValuePair<long, Dictionary<int, List<CIILNJJIAJJ>>> item3 in BCHBPMGMBOA)
			{
				MLJAAIOBKGA.LCFLIKEAFNJ(item3.Value);
				foreach (KeyValuePair<int, List<CIILNJJIAJJ>> item4 in item3.Value)
				{
					MLJAAIOBKGA.JFMHLCOKBOA(item4.Value);
				}
			}
		}
		result.LJELIBLAMIM = MLJAAIOBKGA.LCFLIKEAFNJ(LJELIBLAMIM);
		if (LJELIBLAMIM != null)
		{
			foreach (KeyValuePair<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> item5 in LJELIBLAMIM)
			{
				MLJAAIOBKGA.LCFLIKEAFNJ(item5.Value);
			}
		}
		result.OIJECDHCEHN = MLJAAIOBKGA.LCFLIKEAFNJ(OIJECDHCEHN);
		result.NEJEDHODKAA = MLJAAIOBKGA.LCFLIKEAFNJ(NEJEDHODKAA);
		result.OBNOPCMKMFB = MLJAAIOBKGA.LCFLIKEAFNJ(OBNOPCMKMFB);
		result.PLCHALAEDJJ = MLJAAIOBKGA.JFMHLCOKBOA(PLCHALAEDJJ);
		result.BDJPCEMIIJB = MLJAAIOBKGA.DCNPFJFDNCK(BDJPCEMIIJB);
		result.GJAALHJGGJP = MLJAAIOBKGA.LCFLIKEAFNJ(GJAALHJGGJP);
		result.AECHGPBGOKN = MLJAAIOBKGA.JFMHLCOKBOA(AECHGPBGOKN);
		result.IFEPPEJFPEG = IFEPPEJFPEG;
		result.CDFDPNNCDIH = MLJAAIOBKGA.LCFLIKEAFNJ(CDFDPNNCDIH);
		result.LLNENBPPBDG = LLNENBPPBDG;
		result.BBAODINDEPL = BBAODINDEPL;
		result.DBAIBLJJIEO = MLJAAIOBKGA.JFMHLCOKBOA(DBAIBLJJIEO);
		result.DPPLAIFILKH = MLJAAIOBKGA.JFMHLCOKBOA(DPPLAIFILKH);
		result.KODDKFCIPLK = MLJAAIOBKGA.DCNPFJFDNCK(KODDKFCIPLK);
		result.NBKMBBGNFHN = MLJAAIOBKGA.DCNPFJFDNCK(NBKMBBGNFHN);
		result.EFFKJEBPFLI = EFFKJEBPFLI;
		return result;
	}

	public void KEOOLIHEEEJ(StageSide ECPLMNIMDGH, int IMBDBDFDNLH)
	{
		if (KDAGBFDAKDA != null)
		{
			int num = KDAGBFDAKDA.EJJHKBHIGPH;
			StageSide mNBLCFJBNCH = KDAGBFDAKDA.PFLIGICDMCP;
			int key = KDAGBFDAKDA.PNMJLDNDKMG;
			CIILNJJIAJJ item = new CIILNJJIAJJ
			{
				INBFFPKBLBK = ECPLMNIMDGH,
				DJKJIMBEKJJ = IMBDBDFDNLH,
				MHCFFPLPAKG = new HLDIEEAPDDF
				{
					MNBLCFJBNCH = mNBLCFJBNCH,
					MKCAPDOIPAF = num,
					EJJHKBHIGPH = num
				}
			};
			if (!OACPFJEKIFD.TryGetValue(ECPLMNIMDGH, out var value))
			{
				value = new Dictionary<int, List<CIILNJJIAJJ>>();
				OACPFJEKIFD.Add(ECPLMNIMDGH, value);
			}
			if (!value.TryGetValue(key, out var value2))
			{
				value2 = new List<CIILNJJIAJJ>();
				value.Add(key, value2);
			}
			value2.Add(item);
		}
	}

	private void LHDLOKEKNJE(RepeatedField<GNFMFBEDFAF> DCHHLAKDGLL)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void NOJHELBPJOM(KPMGCBPIFBH IOJPEFJHEJM)
	{
		if (!OBNOPCMKMFB.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
		{
			OBNOPCMKMFB.Add(IOJPEFJHEJM.GPNEDNDNELJ, new MLFCNJABPEJ(IOJPEFJHEJM));
		}
	}

	private void AABMDDMALAB(RepeatedField<uint> FCMINEBCFCB)
	{
		NBKMBBGNFHN.BBCOKJFPJJI(FCMINEBCFCB);
	}

	public void BNHOCKBBPCK(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		if (PEIMNEINELE != null && ICGLKGFKENI != null)
		{
			IFEPPEJFPEG = PEIMNEINELE.EEJDOMEICDN.GFCHIFCNDHF;
			if (DEDJDMDPIDA(HBDENOOILBE, BCEJHGALNMB))
			{
				AECHGPBGOKN.Clear();
				BCEJHGALNMB.TransferInfo = new ABJEDIEEDJO();
				CEIOBIHMFNN(HBDENOOILBE, BCEJHGALNMB);
				OBLNJGKAPAO(HBDENOOILBE, BCEJHGALNMB);
				ALKDHNIPJAH(HBDENOOILBE, BCEJHGALNMB);
				OGJJDJAIHNJ(HBDENOOILBE, BCEJHGALNMB);
				JEFPNAIMCMH(HBDENOOILBE, BCEJHGALNMB);
				BDJPCEMIIJB = null;
			}
		}
	}

	public void LEDDEDAKPIA()
	{
		KODDKFCIPLK?.LGCANBGEFAK();
	}

	private NCNLJOAEJGK INNMIOOIENN(uint IHCHOJFOAAJ)
	{
		ushort fABHKIENPEK = OEOECJDKKGM.PNLPOAPCPPF(IHCHOJFOAAJ);
		ushort lMBGELDDLDF = OEOECJDKKGM.MGPCLHCKCHA(IHCHOJFOAAJ);
		return NFONACBDMKK.KOABAJHAPNJ(fABHKIENPEK, lMBGELDDLDF);
	}

	public int BBKKCCANDDI()
	{
		return KDAGBFDAKDA.EJJHKBHIGPH;
	}

	public void GLCOKGBFJKF(KPMGCBPIFBH IOJPEFJHEJM, int JDIOPLGDMBD, CEDEECGPBPA OCHPJOOGPJG)
	{
		List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
		list.Clear();
		HIOBLJLFFFG(IOJPEFJHEJM).OBFMNGPKLEG(JDIOPLGDMBD, in OCHPJOOGPJG, list);
		foreach (FOJPKGOBKPG item in list)
		{
			NBKMBBGNFHN?.AFAJKNONLJO(item);
		}
		global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
	}

	public void BAEJOMPABJD(ref List<NIPANDMMDAJ> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		if (!LJELIBLAMIM.TryGetValue(StageSide.Player1, out var value))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in value)
		{
			PLDNADKNAIA.Add(item.Value);
		}
	}

	private void HMKOIJMJFEO(StageProgress BCEJHGALNMB)
	{
		BCEJHGALNMB.AutoNum = BBAODINDEPL;
	}

	public int CHGEEGHCJBM()
	{
		return BPAAHNFDBKG;
	}

	public MLFCNJABPEJ FGOGNJANAFN(long IHCHOJFOAAJ)
	{
		if (!OBNOPCMKMFB.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return null;
		}
		return value;
	}

	public void GFFCNJHFDIE(NPPFGNCNFMM IOJPEFJHEJM, NCNLJOAEJGK FEJNILNCPEL, List<uint> FEDOJNMLEAJ, NCNLJOAEJGK BHPNAHLMIHE, List<uint> JCEIEHEGPOO)
	{
		if (!(IOJPEFJHEJM is KPMGCBPIFBH kPMGCBPIFBH))
		{
			return;
		}
		NIPANDMMDAJ nIPANDMMDAJ = HIOBLJLFFFG(kPMGCBPIFBH);
		nIPANDMMDAJ.GFFCNJHFDIE(FEJNILNCPEL, FEDOJNMLEAJ, BHPNAHLMIHE, JCEIEHEGPOO);
		nIPANDMMDAJ.ICKLONABNKD();
		DFPOKGEONEI.Clear();
		DJAHPHDJMFI.FMBCMHKFOBP(ref DFPOKGEONEI);
		foreach (FPOONIDOBJM item in DFPOKGEONEI)
		{
			uint[] lEEHDNDNNNK = item.LEEHDNDNNNK;
			foreach (uint num in lEEHDNDNNNK)
			{
				if (kPMGCBPIFBH.BMIIGAFHLBN == num && kPMGCBPIFBH.CIDMEPDFGNC<MMLFBPDHPKM>(out MMLFBPDHPKM _))
				{
					nIPANDMMDAJ.MOPOICFOPGJ();
				}
			}
		}
	}

	private ENJMNIGJNJA FEKAOBBOPJA(JOKIPKOOFFO KKFAFCICAOP)
	{
		return new ENJMNIGJNJA
		{
			BJHIGAPDGBP = (uint)KKFAFCICAOP.LLKILCOEPNJ.ID,
			FEEJPOONKEC = new ENJMNIGJNJA.NDONJNACGIM.NNOEMJAGEAD
			{
				IJKEAFKNBND = { KKFAFCICAOP.GCABDFDIODM, KKFAFCICAOP.HJNAHPBGCHE },
				BOMMAKIIBMN = NFONACBDMKK.EFNOKNLJFLE(KKFAFCICAOP.HJNAHPBGCHE).BEKHOLNEJPB
			}
		};
	}

	private void ILEPBGLIHKE(MapField<uint, NJPCDBNMGCA> OHHPHBGFGFM)
	{
		foreach (KeyValuePair<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> item in LJELIBLAMIM)
		{
			foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item2 in item.Value)
			{
				KPMGCBPIFBH key = item2.Key;
				if ((key.NLCEOGLCJCH == FEEBKCEFLHH.eSupport || ((key.ABNKINHJJGO || key.IIKLIGKJFEH) && !(key is GLJCHMOIAJE))) && !OHHPHBGFGFM.ContainsKey((uint)key.GPNEDNDNELJ))
				{
					OHHPHBGFGFM.Add((uint)key.GPNEDNDNELJ, item2.Value.APPOLIOGJOJ());
				}
			}
		}
	}

	private ENJMNIGJNJA DIEBEDKPNNK(KHDDIINMHEE JFHPCCEMLGL)
	{
		ENJMNIGJNJA eNJMNIGJNJA = new ENJMNIGJNJA
		{
			BJHIGAPDGBP = (uint)JFHPCCEMLGL.LLKILCOEPNJ.ID
		};
		ENJMNIGJNJA.NDONJNACGIM.JPBLEEHNJFN jPBLEEHNJFN = new ENJMNIGJNJA.NDONJNACGIM.JPBLEEHNJFN
		{
			ECPMGCIJAPF = (uint)JFHPCCEMLGL.BDPECBOJKNO.ID
		};
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(JFHPCCEMLGL.BDPECBOJKNO);
		JMCEDPNENBP jMCEDPNENBP = MLIILGAIONG.IIDJNMIKFKM.FJODACAIMPB(kPMGCBPIFBH.BMIIGAFHLBN);
		jPBLEEHNJFN.EFNHPKGFDGL = jMCEDPNENBP != null;
		jPBLEEHNJFN.AMNFAKLMILB = jMCEDPNENBP?.FMOLDHPPOGG ?? 0;
		eNJMNIGJNJA.PBFEMLDKLEP = jPBLEEHNJFN;
		return eNJMNIGJNJA;
	}

	public override void Release()
	{
		base.Release();
		DPPLAIFILKH.Clear();
		KODDKFCIPLK?.GCOIBHGFMOC();
		KODDKFCIPLK = null;
		foreach (KeyValuePair<long, MLFCNJABPEJ> item in OBNOPCMKMFB)
		{
			item.Value.NIJCKENBIHJ();
		}
		OBNOPCMKMFB.Clear();
		foreach (KeyValuePair<StageSide, Dictionary<KPMGCBPIFBH, NIPANDMMDAJ>> item2 in LJELIBLAMIM)
		{
			item2.Value.Clear();
		}
		LJELIBLAMIM.Clear();
		OIJECDHCEHN.Clear();
		NEJEDHODKAA.Clear();
		CDFDPNNCDIH.Clear();
		MJGLCHAODFP.Clear();
		EFFKJEBPFLI = 0u;
	}

	public void OAMDPHNBGNP(int JFDBEBMJNEE, int BELBFACBIAH)
	{
		BFNINMDGFLE bFNINMDGFLE = new BFNINMDGFLE();
		PONJBOOJEOA pONJBOOJEOA = (bFNINMDGFLE.HPDKHEDKEFP = new PONJBOOJEOA());
		pONJBOOJEOA.JGHOMMNALCB = JFDBEBMJNEE;
		pONJBOOJEOA.HPDKHEDKEFP = BELBFACBIAH;
		MJGLCHAODFP.Add(bFNINMDGFLE);
	}

	public void GJBLDAPGEEP(KPMGCBPIFBH IOJPEFJHEJM, in GIKNDMOJLAH OCHPJOOGPJG, int EKBAKPPKAOJ)
	{
		List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
		list.Clear();
		HIOBLJLFFFG(IOJPEFJHEJM).IFIAFADNKKO(in OCHPJOOGPJG, EKBAKPPKAOJ, list);
		KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(OCHPJOOGPJG.PNLNNEAOHFK);
		if (kPMGCBPIFBH != null)
		{
			HIOBLJLFFFG(kPMGCBPIFBH).JFAIBGCPNIO(OCHPJOOGPJG);
		}
		if (NBKMBBGNFHN != null)
		{
			foreach (FOJPKGOBKPG item in list)
			{
				NBKMBBGNFHN.AFAJKNONLJO(item);
			}
		}
		global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
	}

	public static int OLCCKIFEKOG(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		if (ACCGGGPIHAM < FMDHHEJLPML)
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public MOGOBNBKANE CIKMAEFPOKM(CPIIJIOFBAD CKIABKIPBBL, int IHCHOJFOAAJ)
	{
		if (MJGLCHAODFP.Count > 50000)
		{
			return null;
		}
		BFNINMDGFLE bFNINMDGFLE = new BFNINMDGFLE();
		MOGOBNBKANE mOGOBNBKANE = (bFNINMDGFLE.HHAMDAPJONP = new MOGOBNBKANE());
		mOGOBNBKANE.BJHIGAPDGBP = IHCHOJFOAAJ;
		CKIABKIPBBL.IIODICFOGAD(mOGOBNBKANE);
		MJGLCHAODFP.Add(bFNINMDGFLE);
		return mOGOBNBKANE;
	}

	protected override void GAPOBKFFBGF()
	{
		FDEDCICJEHF.BPPPLLEIOLJ<long>(EGEACALNNBJ.MEKONCAOKFG(FIEGMODNALK.RoleBorn), KJJFOHNAFKG);
		FDEDCICJEHF.BPPPLLEIOLJ(EGEACALNNBJ.MEKONCAOKFG(IAKPLOAHBEL.BattleCoreThreadStart), OKJMCMBCJAJ);
		FDEDCICJEHF.BPPPLLEIOLJ(EGEACALNNBJ.MEKONCAOKFG(IAKPLOAHBEL.BattleCoreThreadStop), NOEDEJBLBBC);
	}

	[IOMHNDKNGCG(new Type[] { typeof(KGKGCEPHPHG) })]
	public override void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		base.Init(LBAGFFMFJLC);
		KODDKFCIPLK = HBNDCADMMEG<CDGFHJGMBCM>();
		NBKMBBGNFHN = HBNDCADMMEG<BDPAHNAAMBG>();
	}

	public void NBEFJDCLNJB(KPMGCBPIFBH IOJPEFJHEJM)
	{
		NOJHELBPJOM(IOJPEFJHEJM);
		NIPANDMMDAJ nIPANDMMDAJ = HIOBLJLFFFG(IOJPEFJHEJM);
		if (IOJPEFJHEJM.CIDMEPDFGNC(out DPPIDJMILDH AAKDAINNPBB))
		{
			CIMBKNEIJFD hLKMHNICBFH = AAKDAINNPBB.BNMEMEAKFGG;
			nIPANDMMDAJ.JPCLECDLBOP(hLKMHNICBFH);
			KPMGCBPIFBH kPMGCBPIFBH = MLIILGAIONG.IDHPIPJFOED.DNBBMBFIJIP(hLKMHNICBFH.NEBJAGIIOKC);
			if (kPMGCBPIFBH != null && kPMGCBPIFBH != IOJPEFJHEJM)
			{
				NIPANDMMDAJ nIPANDMMDAJ2 = HIOBLJLFFFG(kPMGCBPIFBH);
				List<FOJPKGOBKPG> list = global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.BPNNBLKPKGL();
				list.Clear();
				nIPANDMMDAJ2.DNCNFDIGPAB(IOJPEFJHEJM, hLKMHNICBFH, list);
				foreach (FOJPKGOBKPG item in list)
				{
					NBKMBBGNFHN?.AFAJKNONLJO(item);
				}
				global::CBJBMMNFNCJ<List<FOJPKGOBKPG>>.ReleaseGlobal(list);
				NPOMEHBMLJF.PPKBIGCGEPC(MLIILGAIONG.NGKGFIJBBBO, kPMGCBPIFBH.GPNEDNDNELJ, nIPANDMMDAJ.KMGKAMPGNAK.EGPGAHEBPAC);
			}
			NPOMEHBMLJF.EEOIHEMGCKJ(MLIILGAIONG.NGKGFIJBBBO, IOJPEFJHEJM.GPNEDNDNELJ, Unique.MEKONCAOKFG(hLKMHNICBFH.FFJDCDBGPOF), (uint)KDAGBFDAKDA.PNMJLDNDKMG);
			KODDKFCIPLK?.JIMNDAMMBHJ();
		}
		KHFGJJGDMFH();
	}

	public void IDOCDHOFALO(StageSide ECPLMNIMDGH, int IHCHOJFOAAJ, ref List<NIPANDMMDAJ> PLDNADKNAIA, bool BLPBOJNOLBM = false)
	{
		if (BLPBOJNOLBM)
		{
			PLDNADKNAIA.Clear();
		}
		if (!LJELIBLAMIM.ContainsKey(ECPLMNIMDGH))
		{
			return;
		}
		foreach (KeyValuePair<KPMGCBPIFBH, NIPANDMMDAJ> item in LJELIBLAMIM.get_Item(ECPLMNIMDGH))
		{
			if (item.Key is LCNDMDNAKNK lCNDMDNAKNK && lCNDMDNAKNK.MBKFGKEGDKO == IHCHOJFOAAJ)
			{
				PLDNADKNAIA.Add(item.Value);
			}
			else if (item.Key is LACKLKCPMCK lACKLKCPMCK && lACKLKCPMCK.MBKFGKEGDKO == IHCHOJFOAAJ)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	private void JEFPNAIMCMH(FPKJNKJODNN HBDENOOILBE, StageProgress BCEJHGALNMB)
	{
		GJAALHJGGJP.Clear();
		if (BDJPCEMIIJB == null)
		{
			return;
		}
		foreach (ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG item in BDJPCEMIIJB.HLPFBCFMBNI.Transfer.GAJFBCCFMKM)
		{
			if (item.DAMCOCEBPJB != null)
			{
				GJAALHJGGJP.Add(item.DAMCOCEBPJB.BJHIGAPDGBP, item.DAMCOCEBPJB);
			}
		}
		foreach (ulong item2 in AECHGPBGOKN)
		{
			GJAALHJGGJP.Remove(item2);
		}
		foreach (KeyValuePair<ulong, ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB> item3 in GJAALHJGGJP)
		{
			ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG fPDCHBKPFFG = new ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG();
			fPDCHBKPFFG.JHOIKBGPPNG = ABJEDIEEDJO.ADPAILIINPA.OEECCOFCAAN.Del;
			fPDCHBKPFFG.DAMCOCEBPJB = item3.Value.Clone();
			BCEJHGALNMB.TransferInfo.GAJFBCCFMKM.Add(fPDCHBKPFFG);
			NKPCJIMOOLG.GNFCOGGNDKE($"[B_LOG_SLG] SLG带出暗区. 交互物移除:[{fPDCHBKPFFG.DAMCOCEBPJB.BJHIGAPDGBP}] 转换后ID:[{fPDCHBKPFFG.DAMCOCEBPJB.CAPFJNDIMAF}]");
		}
	}

	private void PMGMLCGPDEI(MapField<uint, uint> IHLBMKHFMCK)
	{
		foreach (ENJMNIGJNJA item in DBAIBLJJIEO)
		{
			if (item.AMOOGBFOCCJ != null && item.AMOOGBFOCCJ.IBEPJOMFLOO != 0 && LKPKEOCIFAI.CJBBBNEDPJE.GJLGCAJHOJO.Contains(item.AMOOGBFOCCJ.IBEPJOMFLOO))
			{
				uint key = item.AMOOGBFOCCJ.IBEPJOMFLOO;
				if (IHLBMKHFMCK.TryGetValue(key, out var value))
				{
					IHLBMKHFMCK[key] = value + 1;
				}
				else
				{
					IHLBMKHFMCK[key] = 1u;
				}
			}
		}
		foreach (uint item2 in LKPKEOCIFAI.CJBBBNEDPJE.GJLGCAJHOJO)
		{
			if (!IHLBMKHFMCK.ContainsKey(item2))
			{
				IHLBMKHFMCK[item2] = 0u;
			}
		}
	}
}
