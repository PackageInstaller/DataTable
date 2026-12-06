using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHCOKJOHHDB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PONMGHEPLAJ
	{
		[CompilerGenerated]
		private List<BDMLBCHPDJA> EJAAEIKLJLO__BackingField;

		private List<bool> NEKDNPIKMNM;

		[CompilerGenerated]
		private Action<int> EHHIDJBOPLI__BackingField;

		[CompilerGenerated]
		private bool HGJFLFKHKFJ__BackingField;

		[CompilerGenerated]
		private int MKFODDKBPGH__BackingField;

		[CompilerGenerated]
		private int HHNHHIANFEG__BackingField;

		public PCOILLAMMGA OONDKLOOFHB;

		public List<BDMLBCHPDJA> JDJNGNMMLNM
		{
			[CompilerGenerated]
			get
			{
				return EJAAEIKLJLO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EJAAEIKLJLO__BackingField = value;
			}
		}

		public Action<int> DAEDCPGHJAG
		{
			[CompilerGenerated]
			get
			{
				return EHHIDJBOPLI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EHHIDJBOPLI__BackingField = value;
			}
		}

		public bool AGCNMEEOLME
		{
			[CompilerGenerated]
			get
			{
				return HGJFLFKHKFJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HGJFLFKHKFJ__BackingField = value;
			}
		}

		public int EMJBMLAGDBJ
		{
			[CompilerGenerated]
			get
			{
				return MKFODDKBPGH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MKFODDKBPGH__BackingField = value;
			}
		}

		public int DJFOOMDGCBK
		{
			[CompilerGenerated]
			get
			{
				return HHNHHIANFEG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HHNHHIANFEG__BackingField = value;
			}
		}

		public bool FODBJDFHHJC(int JFDBEBMJNEE)
		{
			if (NEKDNPIKMNM == null)
			{
				return false;
			}
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= NEKDNPIKMNM.Count)
			{
				return false;
			}
			return NEKDNPIKMNM.get_Item(JFDBEBMJNEE);
		}

		private static uint OEFACLOBIOG(int JFDBEBMJNEE)
		{
			switch (JFDBEBMJNEE)
			{
			case 0:
				return 540084u;
			case 1:
				return 540085u;
			case 2:
				return 540086u;
			case 3:
				return 540087u;
			default:
				ICGIBJMKKJL.HCACLDKOOCC("超出预期的索引, index:{0}", JFDBEBMJNEE);
				return 540084u;
			}
		}

		private PONMGHEPLAJ()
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

		public static PONMGHEPLAJ PNBEHKMOMOF(PKGAMGGALAG.JANPAGKLBHA.EJOFFDPNHFP GACNCMMMLIM)
		{
			LOONMDDEMOG lOONMDDEMOG = GACNCMMMLIM.AIOKFMEHHLI;
			List<BDMLBCHPDJA> list = new List<BDMLBCHPDJA>();
			BDMLBCHPDJA item = BDMLBCHPDJA.CBPPBBIJIFP(lOONMDDEMOG.GICFPAGICGE, lOONMDDEMOG, CPHCBKFOFHO: true, GACNCMMMLIM.EIJHCFIFEOE);
			list.Add(item);
			return new PONMGHEPLAJ
			{
				JDJNGNMMLNM = list,
				AGCNMEEOLME = false,
				EMJBMLAGDBJ = (int)GACNCMMMLIM.EIJHCFIFEOE
			};
		}

		public static PONMGHEPLAJ PNBEHKMOMOF(JAHFLAFPBBB.CDGBIGLCLLK.HOFJEPPDMMK GACNCMMMLIM)
		{
			LOONMDDEMOG lOONMDDEMOG = GACNCMMMLIM.AIOKFMEHHLI;
			List<BDMLBCHPDJA> list = new List<BDMLBCHPDJA>();
			BDMLBCHPDJA item = BDMLBCHPDJA.CBPPBBIJIFP(lOONMDDEMOG.GICFPAGICGE, lOONMDDEMOG, CPHCBKFOFHO: true);
			list.Add(item);
			return new PONMGHEPLAJ
			{
				JDJNGNMMLNM = list,
				AGCNMEEOLME = false,
				EMJBMLAGDBJ = (int)GACNCMMMLIM.EIJHCFIFEOE
			};
		}

		public static PONMGHEPLAJ MKJHMCAJFIM(List<Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint>> NCOHNFGLEOG, uint PAPNJOHELJJ, bool FGNIEEDGJLO, List<HDNNIADDKFP> LOKKEDBOGIP, bool HLCMJPCBOAN = true)
		{
			List<BDMLBCHPDJA> list = new List<BDMLBCHPDJA>();
			BDMLBCHPDJA item = BDMLBCHPDJA.CBPPBBIJIFP(NCOHNFGLEOG, PAPNJOHELJJ, FGNIEEDGJLO, LOKKEDBOGIP);
			list.Add(item);
			return new PONMGHEPLAJ
			{
				JDJNGNMMLNM = list,
				AGCNMEEOLME = HLCMJPCBOAN,
				EMJBMLAGDBJ = (int)Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI
			};
		}

		public static PONMGHEPLAJ BEJMABKKFBJ(List<LOONMDDEMOG> AKPICBEFMKP, int AIDJDIOEFFF, List<bool> ANFMHCBADJC, Action<int> JOCJBAHOMDD)
		{
			List<BDMLBCHPDJA> list = new List<BDMLBCHPDJA>();
			for (int i = 0; i < AKPICBEFMKP.Count; i++)
			{
				LOONMDDEMOG lOONMDDEMOG = AKPICBEFMKP.get_Item(i);
				BDMLBCHPDJA item = BDMLBCHPDJA.CBPPBBIJIFP(lOONMDDEMOG?.GICFPAGICGE ?? OEFACLOBIOG(i), lOONMDDEMOG);
				list.Add(item);
			}
			return new PONMGHEPLAJ
			{
				JDJNGNMMLNM = list,
				NEKDNPIKMNM = ANFMHCBADJC,
				DAEDCPGHJAG = JOCJBAHOMDD,
				DJFOOMDGCBK = AIDJDIOEFFF
			};
		}
	}

	public class BDMLBCHPDJA
	{
		[CompilerGenerated]
		private sealed class JDFKILPCKKK
		{
			public Dictionary<uint, AMPKFGEEPJM> allGunStatisticsInfos;

			public JDFKILPCKKK()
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

			internal int IENNEMIJGJB(Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> a, Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> b)
			{
				if (a.Item2 == null && a.Item3 == null)
				{
					return 0;
				}
				if (b.Item2 == null && b.Item3 == null)
				{
					return 0;
				}
				IMIPKEGHHMP item = a.Item1;
				HAGAKAADOFL item2 = a.Item3;
				uint num = 0u;
				num = ((item.DDOHNMDHHDA == null) ? a.Item2.OMPKIALFHKL : item2.PMFHNCIIDAG);
				AMPKFGEEPJM aMPKFGEEPJM = allGunStatisticsInfos.get_Item(num);
				IMIPKEGHHMP item3 = b.Item1;
				HAGAKAADOFL item4 = b.Item3;
				uint num2 = 0u;
				num2 = ((item3.DDOHNMDHHDA == null) ? b.Item2.OMPKIALFHKL : item4.PMFHNCIIDAG);
				AMPKFGEEPJM aMPKFGEEPJM2 = allGunStatisticsInfos.get_Item(num2);
				if (aMPKFGEEPJM != null && aMPKFGEEPJM2 != null)
				{
					long num3 = aMPKFGEEPJM.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
					long num4 = aMPKFGEEPJM2.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
					if (num3 <= num4)
					{
						return -1;
					}
					return 1;
				}
				return 0;
			}
		}

		public uint PAPNJOHELJJ;

		public bool JCKLKPMBLED;

		public long FLCDKPIMIDD;

		public long NPNJKLGGBCH;

		public long MDONAPAPCNK;

		public long PCEPFNKONMF;

		public int LBFHGAHGCKE;

		public List<BNDMPGJFCBJ.KILGHBNNLDE> EIDMNJGANNP = new List<BNDMPGJFCBJ.KILGHBNNLDE>();

		public string FGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(371001);

		public static BDMLBCHPDJA CBPPBBIJIFP(uint PAPNJOHELJJ, LOONMDDEMOG GACNCMMMLIM, bool CPHCBKFOFHO = false, uint OOALEDABJPE = 0u)
		{
			BDMLBCHPDJA bDMLBCHPDJA = new BDMLBCHPDJA();
			bDMLBCHPDJA.PAPNJOHELJJ = PAPNJOHELJJ;
			bDMLBCHPDJA.JCKLKPMBLED = GACNCMMMLIM == null;
			if (GACNCMMMLIM == null)
			{
				return bDMLBCHPDJA;
			}
			long num = 0L;
			long num2 = 0L;
			long num3 = 0L;
			long num4 = 0L;
			int lBFHGAHGCKE = (int)GACNCMMMLIM.BEILDEGLDFI;
			List<BNDMPGJFCBJ.KILGHBNNLDE> list = new List<BNDMPGJFCBJ.KILGHBNNLDE>();
			foreach (LOONMDDEMOG.LLPMGKIMGLP.BPNAFCMFHEC item3 in GACNCMMMLIM.NNLNCDFHMCM)
			{
				int num5 = item3.NBDLGELMEMF;
				int num6 = item3.GBMMNNEEGJI;
				int num7 = item3.FHDCOFGGCOI;
				int num8 = item3.FELKPDOMENF;
				num += num5;
				num2 += num6;
				num3 += num7;
				num4 += num8;
			}
			if (GACNCMMMLIM.AFCENJIMHOP != null)
			{
				num += GACNCMMMLIM.AFCENJIMHOP.NBDLGELMEMF;
				num2 += GACNCMMMLIM.AFCENJIMHOP.GBMMNNEEGJI;
				num4 += GACNCMMMLIM.AFCENJIMHOP.FELKPDOMENF;
			}
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 0f;
			float num12 = 0f;
			for (int i = 0; i < GACNCMMMLIM.NNLNCDFHMCM.Count; i++)
			{
				LOONMDDEMOG.LLPMGKIMGLP.BPNAFCMFHEC bPNAFCMFHEC = GACNCMMMLIM.NNLNCDFHMCM[i];
				int num13 = bPNAFCMFHEC.NBDLGELMEMF;
				int num14 = bPNAFCMFHEC.GBMMNNEEGJI;
				int num15 = bPNAFCMFHEC.FHDCOFGGCOI;
				int num16 = bPNAFCMFHEC.FELKPDOMENF;
				float num17 = ALOPDJDECOA(num13, num);
				float num18 = ALOPDJDECOA(num14, num2);
				float num19 = ALOPDJDECOA(num15, num3);
				float num20 = ALOPDJDECOA(num16, num4);
				if (i == GACNCMMMLIM.NNLNCDFHMCM.Count - 1)
				{
					if (num13 != 0)
					{
						num17 = 100f - num9;
					}
					if (num14 != 0)
					{
						num18 = 100f - num10;
					}
					if (num15 != 0)
					{
						num19 = 100f - num11;
					}
					if (num16 != 0)
					{
						num20 = 100f - num12;
					}
				}
				num9 += num17;
				num10 += num18;
				num11 += num19;
				num12 += num20;
				if (CPHCBKFOFHO)
				{
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(bPNAFCMFHEC.OMPKIALFHKL);
					BNDMPGJFCBJ.KILGHBNNLDE item = BNDMPGJFCBJ.KILGHBNNLDE.GBFFPPEGPJO(bPNAFCMFHEC.OMPKIALFHKL, num, num2, num3, num4, num13, num14, num15, num16, num17, num18, num19, num20, dataById.DJALINLLLHN.EFBNCCHMFCE, bPNAFCMFHEC.CBLHHMLLKCE, bPNAFCMFHEC.LMDNLBCMGBO, bPNAFCMFHEC.AEEDENDIJDM);
					list.Add(item);
					HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(bDMLBCHPDJA.PAPNJOHELJJ);
					if (dataById2 != null)
					{
						if (dataById2.PAPJDGEPNMB == 73)
						{
							OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(OOALEDABJPE, ignoreEmpty: true);
							bDMLBCHPDJA.FGEANDDHBBM = ((dataById3 != null) ? JPKBLHJDOAI.MEKONCAOKFG(dataById3.CLPIBAHMDDP) : dataById2.LOFOELMBDBM.EFBNCCHMFCE);
						}
						else
						{
							bDMLBCHPDJA.FGEANDDHBBM = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
						}
					}
				}
				else
				{
					BNDMPGJFCBJ.KILGHBNNLDE item2 = BNDMPGJFCBJ.KILGHBNNLDE.ALAAHAAFIBJ(bPNAFCMFHEC.OMPKIALFHKL, num, num2, num3, num4, num13, num14, num15, num16, num17, num18, num19, num20);
					list.Add(item2);
				}
			}
			if (GACNCMMMLIM.AFCENJIMHOP != null)
			{
				bool flag = false;
				HNOIJIAPLAD dataById4 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
				if (dataById4 != null)
				{
					flag = dataById4.EHNDLHDLMDE.Count > 0;
				}
				float aFFEDAAOMJI = ALOPDJDECOA(GACNCMMMLIM.AFCENJIMHOP.NBDLGELMEMF, num);
				float gHCPJAIBIBB = ALOPDJDECOA(GACNCMMMLIM.AFCENJIMHOP.GBMMNNEEGJI, num2);
				float bFGDKKHNJKL = ALOPDJDECOA(0L, num3);
				float kJJPFNEEAKM = ALOPDJDECOA(GACNCMMMLIM.AFCENJIMHOP.FELKPDOMENF, num4);
				BNDMPGJFCBJ.KILGHBNNLDE kILGHBNNLDE = BNDMPGJFCBJ.KILGHBNNLDE.BNJGLLPHOCD(IDJOLHPECMD: true, num, num2, num3, num4, GACNCMMMLIM.AFCENJIMHOP.NBDLGELMEMF, GACNCMMMLIM.AFCENJIMHOP.GBMMNNEEGJI, 0L, GACNCMMMLIM.AFCENJIMHOP.FELKPDOMENF, aFFEDAAOMJI, gHCPJAIBIBB, bFGDKKHNJKL, kJJPFNEEAKM, FGNIEEDGJLO: false, GACNCMMMLIM.AFCENJIMHOP.GDEFOKDILKO, GACNCMMMLIM.AFCENJIMHOP.JBPHBDMPAMD, 0L, GACNCMMMLIM.AFCENJIMHOP.PNKFOPPLIAJ);
				kILGHBNNLDE.CIBFCNOAAFI = flag && (GACNCMMMLIM.AFCENJIMHOP.GDEFOKDILKO != 0 || GACNCMMMLIM.AFCENJIMHOP.JBPHBDMPAMD != 0 || GACNCMMMLIM.AFCENJIMHOP.PNKFOPPLIAJ != 0);
				list.Add(kILGHBNNLDE);
			}
			IJLFAPABOED(list);
			list.Sort(LPJCNKEEHAC);
			bDMLBCHPDJA.FLCDKPIMIDD = num;
			bDMLBCHPDJA.NPNJKLGGBCH = num2;
			bDMLBCHPDJA.MDONAPAPCNK = num3;
			bDMLBCHPDJA.PCEPFNKONMF = num4;
			bDMLBCHPDJA.LBFHGAHGCKE = lBFHGAHGCKE;
			bDMLBCHPDJA.EIDMNJGANNP = list;
			return bDMLBCHPDJA;
		}

		public static BDMLBCHPDJA CBPPBBIJIFP(List<Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint>> CAHJMFFKNEF, uint PAPNJOHELJJ, bool FGNIEEDGJLO, List<HDNNIADDKFP> LOKKEDBOGIP)
		{
			JDFKILPCKKK CS_0024_003C_003E8__locals5 = new JDFKILPCKKK();
			long num = 0L;
			long num2 = 0L;
			long num3 = 0L;
			long num4 = 0L;
			int num5 = 0;
			List<BNDMPGJFCBJ.KILGHBNNLDE> list = new List<BNDMPGJFCBJ.KILGHBNNLDE>();
			Tuple<long, long, int> tuple = Singleton<KILGDGPEMBF>.Instance.CCOEOCFABEM();
			num = tuple.Item1;
			num3 = tuple.Item2;
			num5 = tuple.Item3;
			CS_0024_003C_003E8__locals5.allGunStatisticsInfos = new Dictionary<uint, AMPKFGEEPJM>();
			Dictionary<long, AMPKFGEEPJM> dictionary = new Dictionary<long, AMPKFGEEPJM>();
			uint num6 = 0u;
			foreach (Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> item13 in CAHJMFFKNEF)
			{
				if (item13.Item2 != null || item13.Item3 != null)
				{
					num6++;
					IMIPKEGHHMP item = item13.Item1;
					EOICOPLMKAL item2 = item13.Item2;
					HAGAKAADOFL item3 = item13.Item3;
					_ = item13.Item4;
					uint num7 = 0u;
					num7 = ((item.DDOHNMDHHDA == null) ? item2.OMPKIALFHKL : item3.PMFHNCIIDAG);
					AMPKFGEEPJM aMPKFGEEPJM = Singleton<KILGDGPEMBF>.Instance.HBEPOLEFLIO(num7);
					CS_0024_003C_003E8__locals5.allGunStatisticsInfos.set_Item(num7, aMPKFGEEPJM);
					if (aMPKFGEEPJM != null)
					{
						num2 += Math.Abs(aMPKFGEEPJM.LKCPDBKPLDG(PGGJOLMPBDN.Will));
						num4 += aMPKFGEEPJM.LKCPDBKPLDG(PGGJOLMPBDN.Heal);
					}
				}
			}
			foreach (HDNNIADDKFP item14 in LOKKEDBOGIP)
			{
				num6++;
				AMPKFGEEPJM aMPKFGEEPJM2 = Singleton<KILGDGPEMBF>.Instance.BIIDICIMOFC(item14.GPNEDNDNELJ);
				dictionary.set_Item(item14.GPNEDNDNELJ, aMPKFGEEPJM2);
				if (aMPKFGEEPJM2 != null)
				{
					num2 += Math.Abs(aMPKFGEEPJM2.LKCPDBKPLDG(PGGJOLMPBDN.Will));
					num4 += aMPKFGEEPJM2.LKCPDBKPLDG(PGGJOLMPBDN.Heal);
				}
			}
			CAHJMFFKNEF.Sort((Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> a, Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> b) =>
			{
				if (a.Item2 == null && a.Item3 == null)
				{
					return 0;
				}
				if (b.Item2 == null && b.Item3 == null)
				{
					return 0;
				}
				IMIPKEGHHMP item9 = a.Item1;
				HAGAKAADOFL item10 = a.Item3;
				uint num10 = 0u;
				num10 = ((item9.DDOHNMDHHDA == null) ? a.Item2.OMPKIALFHKL : item10.PMFHNCIIDAG);
				AMPKFGEEPJM aMPKFGEEPJM5 = CS_0024_003C_003E8__locals5.allGunStatisticsInfos.get_Item(num10);
				IMIPKEGHHMP item11 = b.Item1;
				HAGAKAADOFL item12 = b.Item3;
				uint num11 = 0u;
				num11 = ((item11.DDOHNMDHHDA == null) ? b.Item2.OMPKIALFHKL : item12.PMFHNCIIDAG);
				AMPKFGEEPJM aMPKFGEEPJM6 = CS_0024_003C_003E8__locals5.allGunStatisticsInfos.get_Item(num11);
				if (aMPKFGEEPJM5 != null && aMPKFGEEPJM6 != null)
				{
					long num12 = aMPKFGEEPJM5.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
					long num13 = aMPKFGEEPJM6.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
					if (num12 <= num13)
					{
						return -1;
					}
					return 1;
				}
				return 0;
			});
			float EAHHPNOJOHI = 0f;
			float MJLCOGBDHCF = 0f;
			float EDOAGBKBBGK = 0f;
			float DMNAEACNHPE = 0f;
			uint num8 = 0u;
			foreach (Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> item15 in CAHJMFFKNEF)
			{
				if (item15.Item2 != null || item15.Item3 != null)
				{
					num8++;
					IMIPKEGHHMP item4 = item15.Item1;
					EOICOPLMKAL item5 = item15.Item2;
					HAGAKAADOFL item6 = item15.Item3;
					_ = item15.Item4;
					uint num9 = 0u;
					num9 = ((item4.DDOHNMDHHDA == null) ? item5.OMPKIALFHKL : item6.PMFHNCIIDAG);
					AMPKFGEEPJM aMPKFGEEPJM3 = CS_0024_003C_003E8__locals5.allGunStatisticsInfos.get_Item(num9);
					if (aMPKFGEEPJM3 != null)
					{
						BNDMPGJFCBJ.KILGHBNNLDE item7 = BFNCIMCJMEG(aMPKFGEEPJM3, num, num2, num3, num4, ref EAHHPNOJOHI, ref MJLCOGBDHCF, ref EDOAGBKBBGK, ref DMNAEACNHPE, num6 == num8, FGNIEEDGJLO, item15, null, MCMAJHFHLAM: false);
						list.Add(item7);
					}
				}
			}
			bool mCMAJHFHLAM = false;
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
			if (dataById != null)
			{
				mCMAJHFHLAM = dataById.EHNDLHDLMDE.Count > 0;
			}
			foreach (HDNNIADDKFP item16 in LOKKEDBOGIP)
			{
				num8++;
				AMPKFGEEPJM aMPKFGEEPJM4 = dictionary.get_Item(item16.GPNEDNDNELJ);
				if (aMPKFGEEPJM4 != null)
				{
					BNDMPGJFCBJ.KILGHBNNLDE item8 = BFNCIMCJMEG(aMPKFGEEPJM4, num, num2, num3, num4, ref EAHHPNOJOHI, ref MJLCOGBDHCF, ref EDOAGBKBBGK, ref DMNAEACNHPE, num6 == num8, FGNIEEDGJLO, null, item16, mCMAJHFHLAM);
					list.Add(item8);
				}
			}
			IJLFAPABOED(list);
			return new BDMLBCHPDJA
			{
				FLCDKPIMIDD = num,
				NPNJKLGGBCH = num2,
				MDONAPAPCNK = num3,
				PCEPFNKONMF = num4,
				LBFHGAHGCKE = num5,
				EIDMNJGANNP = list,
				JCKLKPMBLED = false,
				PAPNJOHELJJ = PAPNJOHELJJ
			};
		}

		private static void IJLFAPABOED(List<BNDMPGJFCBJ.KILGHBNNLDE> EIDMNJGANNP)
		{
			long num = 0L;
			long num2 = 0L;
			long num3 = 0L;
			long num4 = 0L;
			foreach (BNDMPGJFCBJ.KILGHBNNLDE item in EIDMNJGANNP)
			{
				if (item.OPPNPPIIEPE <= 0)
				{
					num = Math.Abs(item.OPPNPPIIEPE);
					item.OPPNPPIIEPE = 0L;
				}
				if (item.PFKJPHNABAL <= 0)
				{
					num2 = Math.Abs(item.PFKJPHNABAL);
					item.PFKJPHNABAL = 0L;
				}
				if (item.EABFPGPJCKK <= 0)
				{
					num3 = Math.Abs(item.EABFPGPJCKK);
					item.EABFPGPJCKK = 0L;
				}
				if (item.PAFNLPFLIAP <= 0)
				{
					num4 = Math.Abs(item.PAFNLPFLIAP);
					item.PAFNLPFLIAP = 0L;
				}
			}
			foreach (BNDMPGJFCBJ.KILGHBNNLDE item2 in EIDMNJGANNP)
			{
				if (item2.OPPNPPIIEPE > 0 && num != 0L)
				{
					item2.OPPNPPIIEPE += num;
					num = 0L;
				}
				if (item2.PFKJPHNABAL > 0 && num2 != 0L)
				{
					item2.PFKJPHNABAL += num2;
					num2 = 0L;
				}
				if (item2.EABFPGPJCKK > 0 && num3 != 0L)
				{
					item2.EABFPGPJCKK += num3;
					num3 = 0L;
				}
				if (item2.PAFNLPFLIAP > 0 && num4 != 0L)
				{
					item2.PAFNLPFLIAP += num4;
					num4 = 0L;
				}
			}
		}

		private static int LPJCNKEEHAC(BNDMPGJFCBJ.KILGHBNNLDE MDANKFBCFDK, BNDMPGJFCBJ.KILGHBNNLDE KOKKONFAHHP)
		{
			long num = MDANKFBCFDK.OPPNPPIIEPE;
			long num2 = KOKKONFAHHP.OPPNPPIIEPE;
			if (num <= num2)
			{
				return -1;
			}
			return 1;
		}

		public static BNDMPGJFCBJ.KILGHBNNLDE BFNCIMCJMEG(AMPKFGEEPJM DMLAAAJAFLL, long FLCDKPIMIDD, long NPNJKLGGBCH, long MDONAPAPCNK, long PCEPFNKONMF, ref float EAHHPNOJOHI, ref float MJLCOGBDHCF, ref float EDOAGBKBBGK, ref float DMNAEACNHPE, bool HPACDJGFHPC, bool FGNIEEDGJLO, Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> ELGLHKIEFJO, HDNNIADDKFP KDMNOIHHLHH, bool MCMAJHFHLAM)
		{
			long num = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.Damage);
			long num2 = Math.Abs(DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.Will));
			long num3 = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.BeDamage);
			long num4 = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.Heal);
			float num5 = ALOPDJDECOA(num, FLCDKPIMIDD);
			float num6 = ALOPDJDECOA(num2, NPNJKLGGBCH);
			float num7 = ALOPDJDECOA(num3, MDONAPAPCNK);
			float num8 = ALOPDJDECOA(num4, PCEPFNKONMF);
			if (HPACDJGFHPC)
			{
				if (num != 0L)
				{
					num5 = 100f - EAHHPNOJOHI;
				}
				if (num2 != 0L)
				{
					num6 = 100f - MJLCOGBDHCF;
				}
				if (num3 != 0L)
				{
					num7 = 100f - EDOAGBKBBGK;
				}
				if (num4 != 0L)
				{
					num8 = 100f - DMNAEACNHPE;
				}
			}
			EAHHPNOJOHI += num5;
			MJLCOGBDHCF += num6;
			EDOAGBKBBGK += num7;
			DMNAEACNHPE += num8;
			if (ELGLHKIEFJO != null)
			{
				return BNDMPGJFCBJ.KILGHBNNLDE.GFGHHJCAMLG(ELGLHKIEFJO, FLCDKPIMIDD, NPNJKLGGBCH, MDONAPAPCNK, PCEPFNKONMF, num, num2, num3, num4, num5, num6, num7, num8, FGNIEEDGJLO);
			}
			if (KDMNOIHHLHH != null)
			{
				long num9 = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.Damage, HCKMMCBAMHA: true);
				long num10 = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.Will, HCKMMCBAMHA: true);
				long num11 = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.BeDamage, HCKMMCBAMHA: true);
				long num12 = DMLAAAJAFLL.LKCPDBKPLDG(PGGJOLMPBDN.Heal, HCKMMCBAMHA: true);
				BNDMPGJFCBJ.KILGHBNNLDE kILGHBNNLDE = BNDMPGJFCBJ.KILGHBNNLDE.BNJGLLPHOCD(KDMNOIHHLHH, FLCDKPIMIDD, NPNJKLGGBCH, MDONAPAPCNK, PCEPFNKONMF, num, num2, num3, num4, num5, num6, num7, num8, FGNIEEDGJLO, num9, num10, num11, num12);
				kILGHBNNLDE.CIBFCNOAAFI = MCMAJHFHLAM && (num9 > 0 || num10 > 0 || num11 > 0 || num12 > 0);
				return kILGHBNNLDE;
			}
			return null;
		}

		public static float ALOPDJDECOA(long IMBDBDFDNLH, long CCFNJIAIHMB)
		{
			if (CCFNJIAIHMB != 0L)
			{
				return (float)Math.Round((float)IMBDBDFDNLH / (float)CCFNJIAIHMB * 100f, 2);
			}
			return 0f;
		}

		private BDMLBCHPDJA()
		{
		}
	}

	public enum FOHJHMANFIJ
	{
		Chr = 1,
		Attack,
		Steady,
		DamageTaken,
		Hp
	}

	public class EMHEPOJFMPD : NMLFELCLBME
	{
		private Text DCLHIBHKHKB;

		private RectTransform HDNOCBKKKCH;

		private BDMLBCHPDJA DMLAAAJAFLL;

		public void PKBKGFGNFBL(BDMLBCHPDJA DMLAAAJAFLL)
		{
			this.DMLAAAJAFLL = DMLAAAJAFLL;
		}

		public EMHEPOJFMPD(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		}

		public void FBEGMJAJGNH(bool ECACABAAFDJ)
		{
			HDNOCBKKKCH.KJKHOEOBEPE(ECACABAAFDJ);
		}

		public override void OOBMAFNFHCM()
		{
			if (DMLAAAJAFLL.JCKLKPMBLED)
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC((int)DMLAAAJAFLL.PAPNJOHELJJ);
				return;
			}
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DMLAAAJAFLL.PAPNJOHELJJ);
			DCLHIBHKHKB.text = dataById?.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	private PONMGHEPLAJ MECNPFFHNPA;

	private int PEKMKCKLCPI;

	private readonly global::HPDPDBICJFG<EMHEPOJFMPD> MJPGHMECBDF = new global::HPDPDBICJFG<EMHEPOJFMPD>();

	private List<BNDMPGJFCBJ> NHMLLAAPHLF = new List<BNDMPGJFCBJ>();

	private OLDHENODBEC LFLJENJFFFI;

	private OLDHENODBEC ONDCPOPPHKC;

	private OLDHENODBEC KKMNAHBKMGF;

	private OLDHENODBEC CFKEDMJMBEG;

	private OLDHENODBEC GBBBDBJPOHD;

	private FOHJHMANFIJ OLJJICCBOFJ;

	private Dictionary<FOHJHMANFIJ, OLDHENODBEC> NMNGCAHKAOC = new Dictionary<FOHJHMANFIJ, OLDHENODBEC>();

	private bool LEIBIMAOAPK;

	private const FOHJHMANFIJ PCNOLFLKEDF = FOHJHMANFIJ.Attack;

	private KLBCPHEONHC NKICBDHEOKE;

	private static Dictionary<string, bool> CIMDJDGDIOB = new Dictionary<string, bool>();

	private string[] MDIIKKEFPEF = new string[5] { "Icon_Guild_Rated_1_S", "Icon_Guild_Rated_2_S", "Icon_Guild_Rated_3_S", "Icon_Guild_Rated_4_S", "Icon_Guild_Rated_5_S" };

	private List<int> MNINEJFAHCI = new List<int> { 800, 1400, 2000, 2400 };

	private string[] MEIJNAFLLLN = new string[5] { "Icon_TargetPractice_Rated_1_S", "Icon_TargetPractice_Rated_2_S", "Icon_TargetPractice_Rated_3_S", "Icon_TargetPractice_Rated_4_S", "Icon_TargetPractice_Rated_5_S" };

	private List<int> EJOLEDAGNGK = new List<int> { 800, 1600, 2400, 3200 };

	private static bool GGMCMPOKMME = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild CMKMNMPAKDE;

	private Text KBOMLNAKKAE;

	private Text LDCDKHAHBBH;

	private Text HNJKNIDOJKG;

	private Text PMGJIDAGABA;

	private Text MDBNFAOKBDB;

	private Text FCPBNGAJGJK;

	private Text FDHNMJEHAOK;

	private RectTransform DDAMOEMFCAE;

	private RectTransform LJFPCJMLFGJ;

	private RectTransform HHCBJEHNCCP;

	private RectTransform MIFBKDLCEEH;

	private RectTransform POCENKKDAOF;

	private ScrollListChild BLIDCBAGCLL;

	private RectTransform ABDALNLHEPI;

	private RectTransform GDPAECIKFNC;

	private RectTransform ECJJMIACKLD;

	private Button GELMJBIIPIG;

	private RectTransform HNEPKDHCIPD;

	private GFButton AFLCIAHIMLG;

	private ScrollListChild FNBPAHPKPHE;

	private RectTransform PCEMCHKKCAP;

	private Text DFDFPADLEEE;

	private Image IHOCHODDJPF;

	private Animator IIELBLPBLKC;

	private RectTransform GNOOOKHNMEK;

	private RectTransform KEILLAHJCCJ;

	private BDMLBCHPDJA GEKOMAMNHNI => MECNPFFHNPA.JDJNGNMMLNM.get_Item(PEKMKCKLCPI);

	private void AGOMOMMIBBC()
	{
		uint num = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		if (num == 0)
		{
			return;
		}
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num);
		if (dataById != null)
		{
			MNINEJFAHCI.Clear();
			for (int i = 0; i < dataById.OOPCDMFNNIE.Count; i++)
			{
				MNINEJFAHCI.Add((int)dataById.OOPCDMFNNIE[i]);
			}
		}
	}

	private void GOOLMAOBMHJ()
	{
		List<BDMLBCHPDJA> list = MECNPFFHNPA.JDJNGNMMLNM;
		bool jLDANEKNAAH = list.Count > 1;
		BLIDCBAGCLL.KJKHOEOBEPE(jLDANEKNAAH);
		for (int i = 0; i < list.Count; i++)
		{
			EMHEPOJFMPD eMHEPOJFMPD = new EMHEPOJFMPD(BLIDCBAGCLL.JBJILGPFMHJ() as RectTransform);
			eMHEPOJFMPD.PKBKGFGNFBL(list.get_Item(i));
			eMHEPOJFMPD.OOBMAFNFHCM();
			eMHEPOJFMPD.FBEGMJAJGNH(MECNPFFHNPA.FODBJDFHHJC(i));
			MJPGHMECBDF.EFODBKIKGHK(eMHEPOJFMPD);
		}
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (EMHEPOJFMPD item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.LNHBGBEAHIP)
			{
				item.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
		}
		MJPGHMECBDF.GCOIBHGFMOC();
		BLIDCBAGCLL.PNIJEOPHBEE();
		foreach (BNDMPGJFCBJ item2 in NHMLLAAPHLF)
		{
			item2?.MHEEICBDOEE();
		}
		NHMLLAAPHLF.Clear();
		LFLJENJFFFI.MHEEICBDOEE();
		ONDCPOPPHKC.MHEEICBDOEE();
		KKMNAHBKMGF.MHEEICBDOEE();
		CFKEDMJMBEG.MHEEICBDOEE();
		GBBBDBJPOHD.MHEEICBDOEE();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		NKICBDHEOKE?.MHEEICBDOEE();
		NKICBDHEOKE = null;
	}

	private void GJIICCFIFCD(GameObject PJIBLJBPEAO, FOHJHMANFIJ GPOELMKMMCB)
	{
		if (!NMNGCAHKAOC.TryGetValue(GPOELMKMMCB, out var value))
		{
			return;
		}
		if (OLJJICCBOFJ == GPOELMKMMCB)
		{
			LEIBIMAOAPK = true;
			value.JIJMCNJCLGC();
		}
		else
		{
			LEIBIMAOAPK = false;
			if (NMNGCAHKAOC.TryGetValue(OLJJICCBOFJ, out var value2))
			{
				value2.LIFGEAPPCNK(NGADOECMJMP: false);
				value2.KHBLACCDBMC();
			}
			value.LIFGEAPPCNK(NGADOECMJMP: true);
			value.JIJMCNJCLGC();
			OLJJICCBOFJ = GPOELMKMMCB;
		}
		List<BNDMPGJFCBJ.KILGHBNNLDE> eIDMNJGANNP = GEKOMAMNHNI.EIDMNJGANNP;
		if (LEIBIMAOAPK)
		{
			eIDMNJGANNP.Reverse();
		}
		else
		{
			eIDMNJGANNP.Sort(IKAPBGIJFDA);
		}
		for (int i = 0; i < GEKOMAMNHNI.EIDMNJGANNP.Count; i++)
		{
			if (NHMLLAAPHLF.Count > i)
			{
				NHMLLAAPHLF.get_Item(i).PKBKGFGNFBL(GEKOMAMNHNI.EIDMNJGANNP.get_Item(i));
			}
		}
	}

	[CompilerGenerated]
	private void GLDBONHCHJN()
	{
		if (NMNGCAHKAOC.TryGetValue(OLJJICCBOFJ, out var value))
		{
			value.KGMKBBCKJJO.onClick.Invoke();
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ACMGMJDGJHH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ACMGMJDGJHH;
		Button button = DDAMOEMFCAE.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button2 = LJFPCJMLFGJ.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button3 = HHCBJEHNCCP.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button4 = MIFBKDLCEEH.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button5 = POCENKKDAOF.GetComponent<UIContainer>().BAELAHFIHKD();
		LFLJENJFFFI = new OLDHENODBEC(button.transform, FOHJHMANFIJ.Chr);
		LFLJENJFFFI.LNOLELKHBPE(GJIICCFIFCD);
		ONDCPOPPHKC = new OLDHENODBEC(button2.transform, FOHJHMANFIJ.Attack);
		ONDCPOPPHKC.LNOLELKHBPE(GJIICCFIFCD);
		KKMNAHBKMGF = new OLDHENODBEC(button3.transform, FOHJHMANFIJ.Steady);
		KKMNAHBKMGF.LNOLELKHBPE(GJIICCFIFCD);
		CFKEDMJMBEG = new OLDHENODBEC(button4.transform, FOHJHMANFIJ.DamageTaken);
		CFKEDMJMBEG.LNOLELKHBPE(GJIICCFIFCD);
		GBBBDBJPOHD = new OLDHENODBEC(button5.transform, FOHJHMANFIJ.Hp);
		GBBBDBJPOHD.LNOLELKHBPE(GJIICCFIFCD);
		NMNGCAHKAOC.set_Item(FOHJHMANFIJ.Chr, LFLJENJFFFI);
		NMNGCAHKAOC.set_Item(FOHJHMANFIJ.Attack, ONDCPOPPHKC);
		NMNGCAHKAOC.set_Item(FOHJHMANFIJ.Steady, KKMNAHBKMGF);
		NMNGCAHKAOC.set_Item(FOHJHMANFIJ.DamageTaken, CFKEDMJMBEG);
		NMNGCAHKAOC.set_Item(FOHJHMANFIJ.Hp, GBBBDBJPOHD);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KMIEIPEOLAP()
	{
		LKPKEOCIFAI.LDJCMOIHKFN.ForcePreLoadAll();
		List<FHBBKBEFOKC> list = LKPKEOCIFAI.LDJCMOIHKFN.GetList();
		FHBBKBEFOKC fHBBKBEFOKC = list.get_Item(list.Count - 1);
		EJOLEDAGNGK.Clear();
		for (int i = 0; i < fHBBKBEFOKC.OOPCDMFNNIE.Count; i++)
		{
			EJOLEDAGNGK.Add((int)fHBBKBEFOKC.OOPCDMFNNIE[i]);
		}
	}

	public CHCOKJOHHDB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private int IKAPBGIJFDA(BNDMPGJFCBJ.KILGHBNNLDE ACCGGGPIHAM, BNDMPGJFCBJ.KILGHBNNLDE FMDHHEJLPML)
	{
		int num = -1;
		switch (OLJJICCBOFJ)
		{
		case FOHJHMANFIJ.Chr:
			if (string.Compare(ACCGGGPIHAM.PPHAGOAIDPN, FMDHHEJLPML.PPHAGOAIDPN) < 0)
			{
				return ((!LEIBIMAOAPK) ? 1 : (-1)) * num;
			}
			return (LEIBIMAOAPK ? 1 : (-1)) * num;
		case FOHJHMANFIJ.Attack:
			if (ACCGGGPIHAM.OPPNPPIIEPE >= FMDHHEJLPML.OPPNPPIIEPE)
			{
				return ((!LEIBIMAOAPK) ? 1 : (-1)) * num;
			}
			return (LEIBIMAOAPK ? 1 : (-1)) * num;
		case FOHJHMANFIJ.Steady:
			if (ACCGGGPIHAM.PFKJPHNABAL >= FMDHHEJLPML.PFKJPHNABAL)
			{
				return ((!LEIBIMAOAPK) ? 1 : (-1)) * num;
			}
			return (LEIBIMAOAPK ? 1 : (-1)) * num;
		case FOHJHMANFIJ.DamageTaken:
			if (ACCGGGPIHAM.EABFPGPJCKK >= FMDHHEJLPML.EABFPGPJCKK)
			{
				return ((!LEIBIMAOAPK) ? 1 : (-1)) * num;
			}
			return (LEIBIMAOAPK ? 1 : (-1)) * num;
		case FOHJHMANFIJ.Hp:
			if (ACCGGGPIHAM.PAFNLPFLIAP >= FMDHHEJLPML.PAFNLPFLIAP)
			{
				return ((!LEIBIMAOAPK) ? 1 : (-1)) * num;
			}
			return (LEIBIMAOAPK ? 1 : (-1)) * num;
		default:
			return ((!LEIBIMAOAPK) ? 1 : (-1)) * num;
		}
	}

	private void GPJCOMGOKNB()
	{
		EAIELJDFLDI();
		GOOLMAOBMHJ();
		for (int i = 0; i < GEKOMAMNHNI.EIDMNJGANNP.Count; i++)
		{
			BNDMPGJFCBJ item = new BNDMPGJFCBJ(CMKMNMPAKDE.GHHMGPGKEBD(CMKMNMPAKDE.transform));
			NHMLLAAPHLF.Add(item);
		}
	}

	private void EAHEOGHAAMB()
	{
		KBOMLNAKKAE.text = GEKOMAMNHNI.FGEANDDHBBM;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MPCNKJNKGOL()
	{
		MECNPFFHNPA = MMCIMBBDCPD.CEGOMBCLFEM as PONMGHEPLAJ;
		LEIBIMAOAPK = false;
		PEKMKCKLCPI = MECNPFFHNPA.DJFOOMDGCBK;
	}

	private void AEAINNLLLDF()
	{
		LEIBIMAOAPK = false;
		if (NMNGCAHKAOC.TryGetValue(OLJJICCBOFJ, out var value))
		{
			value.KHBLACCDBMC();
		}
		OLJJICCBOFJ = (FOHJHMANFIJ)0;
		_ = GEKOMAMNHNI;
		if (GEKOMAMNHNI.JCKLKPMBLED)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			GDPAECIKFNC.KJKHOEOBEPE(JLDANEKNAAH: false);
			ECJJMIACKLD.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		GDPAECIKFNC.KJKHOEOBEPE(JLDANEKNAAH: true);
		ECJJMIACKLD.KJKHOEOBEPE(JLDANEKNAAH: true);
		EAHEOGHAAMB();
		LIEAJIKMFND();
		if (NMNGCAHKAOC.ContainsKey(FOHJHMANFIJ.Attack))
		{
			GJIICCFIFCD(NMNGCAHKAOC.get_Item(FOHJHMANFIJ.Attack).IIOABMACGMK.gameObject, FOHJHMANFIJ.Attack);
			EBPOFLJGDIC.JDDIIOKDCEM(KEILLAHJCCJ, NMNGCAHKAOC.get_Item(FOHJHMANFIJ.Attack).IIOABMACGMK);
		}
	}

	private void LIGLKMPBJCK(GameObject PJIBLJBPEAO)
	{
		HNEPKDHCIPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	private static void BBGLPMGMIPL()
	{
		GGMCMPOKMME = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LKPKEOCIFAI.EKBDJOKEDPG.NKIIHGBLCLK, (object obj) =>
		{
			GGMCMPOKMME = true;
		});
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		if (PEKMKCKLCPI != MBJFDNPFFDM)
		{
			MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM).FBEGMJAJGNH(ECACABAAFDJ: false);
		}
		AGAKLCLLJEN.CIAEDPEJOJI(IIELBLPBLKC, "Switch");
		MECNPFFHNPA.DAEDCPGHJAG?.Invoke(MBJFDNPFFDM);
		PEKMKCKLCPI = MBJFDNPFFDM;
		AEAINNLLLDF();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSuperGridScrollerController_GrpList");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		LDCDKHAHBBH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttackText");
		HNJKNIDOJKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttackNum");
		PMGJIDAGABA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DamageText");
		MDBNFAOKBDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DamageNum");
		FCPBNGAJGJK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RoundText");
		FDHNMJEHAOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RoundNum");
		DDAMOEMFCAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnChr");
		LJFPCJMLFGJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAttack");
		HHCBJEHNCCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSteady");
		MIFBKDLCEEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDamageTaken");
		POCENKKDAOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHp");
		BLIDCBAGCLL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_ChangeSourceRoot");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		GDPAECIKFNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrInfo");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		GELMJBIIPIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Share");
		HNEPKDHCIPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChatShare");
		AFLCIAHIMLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseChatShare");
		FNBPAHPKPHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ChatShare");
		PCEMCHKKCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconNum");
		DFDFPADLEEE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_IconNum");
		IHOCHODDJPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconNum");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GNOOOKHNMEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS");
		KEILLAHJCCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTabBtn");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LJGGLKKDKPB()
	{
		HNEPKDHCIPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GELMJBIIPIG.transform.parent.gameObject.JMHGAPHAOEO(MECNPFFHNPA.AGCNMEEOLME);
		GELMJBIIPIG.transform.parent.parent.gameObject.JMHGAPHAOEO(MECNPFFHNPA.AGCNMEEOLME);
		GELMJBIIPIG.transform.Find("GrpText/Text").gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(GELMJBIIPIG).onClick = HNAKJCHLIAF;
		MHCKECCEIAH.DCCGIKDBLPO(AFLCIAHIMLG).onClick = LIGLKMPBJCK;
		if (NKICBDHEOKE == null)
		{
			NKICBDHEOKE = new KLBCPHEONHC(FNBPAHPKPHE.GHHMGPGKEBD());
		}
		NKICBDHEOKE.PKBKGFGNFBL(0, 390427, OEPKELEFEKL);
		NKMOJPAHJCM();
	}

	private void NKMOJPAHJCM()
	{
		PCEMCHKKCAP.gameObject.JMHGAPHAOEO(MECNPFFHNPA.EMJBMLAGDBJ > 0);
		if (MECNPFFHNPA.EMJBMLAGDBJ > 0)
		{
			DFDFPADLEEE.text = MECNPFFHNPA.EMJBMLAGDBJ.ToString();
			uint pAPNJOHELJJ = MECNPFFHNPA.JDJNGNMMLNM.get_Item(0).PAPNJOHELJJ;
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(pAPNJOHELJJ);
			if (dataById.NLCEOGLCJCH == 43 || dataById.NLCEOGLCJCH == 44)
			{
				AGOMOMMIBBC();
				int num = CMHGEDJMCAC(MECNPFFHNPA.EMJBMLAGDBJ, MNINEJFAHCI);
				IHOCHODDJPF.sprite = APCFNMEIDEM.OBCOFMDHLHD(MDIIKKEFPEF[Mathf.Min(num + 1, MDIIKKEFPEF.Length - 1)]);
			}
			else if (dataById.NLCEOGLCJCH == 60)
			{
				KMIEIPEOLAP();
				int num2 = CMHGEDJMCAC(MECNPFFHNPA.EMJBMLAGDBJ, EJOLEDAGNGK);
				IHOCHODDJPF.sprite = APCFNMEIDEM.HIBECGBMDFN(MEIJNAFLLLN[Mathf.Min(num2 + 1, MEIJNAFLLLN.Length - 1)]);
			}
			else if (dataById.NLCEOGLCJCH == 70)
			{
				LIHCODLJIHA lIHCODLJIHA = HFKAEGCLGKO.FGDKENFKNHM(MECNPFFHNPA.OONDKLOOFHB.HANLLKICLBO.WorldBoss.KPHCPDGPJBC, (uint)MECNPFFHNPA.EMJBMLAGDBJ);
				IHOCHODDJPF.sprite = APCFNMEIDEM.OOIALDOLBOF(lIHCODLJIHA.CFIICNKCDFJ);
			}
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		List<BNDMPGJFCBJ.KILGHBNNLDE> eIDMNJGANNP = GEKOMAMNHNI.EIDMNJGANNP;
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < eIDMNJGANNP.Count && OIAPNLFMIFI.DMLAAAJAFLL is BNDMPGJFCBJ bNDMPGJFCBJ)
		{
			bNDMPGJFCBJ.PKBKGFGNFBL(eIDMNJGANNP.get_Item(JFDBEBMJNEE));
		}
	}

	private void HNAKJCHLIAF(GameObject PJIBLJBPEAO)
	{
		DFLOMKNPCPD.OPNKANBOONI(KEOFKJALCNO.EMMGKHPFCFB.Damage);
	}

	private void LIEAJIKMFND()
	{
		BDMLBCHPDJA bDMLBCHPDJA = GEKOMAMNHNI;
		long fLCDKPIMIDD = bDMLBCHPDJA.FLCDKPIMIDD;
		long mDONAPAPCNK = bDMLBCHPDJA.MDONAPAPCNK;
		int lBFHGAHGCKE = bDMLBCHPDJA.LBFHGAHGCKE;
		HNJKNIDOJKG.text = CPCHHGOFGPK.GBNNCEMEJID(fLCDKPIMIDD);
		MDBNFAOKBDB.text = CPCHHGOFGPK.GBNNCEMEJID(mDONAPAPCNK);
		FDHNMJEHAOK.text = lBFHGAHGCKE.ToString();
	}

	private void OEPKELEFEKL(int JFDBEBMJNEE)
	{
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MJPGHMECBDF.MLOGMAKDOEA(MECNPFFHNPA.DJFOOMDGCBK);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		GPJCOMGOKNB();
		LJGGLKKDKPB();
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right, GNOOOKHNMEK, () =>
		{
			if (NMNGCAHKAOC.TryGetValue(OLJJICCBOFJ, out var value))
			{
				value.KGMKBBCKJJO.onClick.Invoke();
			}
		});
	}

	private void ACMGMJDGJHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private int CMHGEDJMCAC(int CFPDINLKEEA, List<int> FACBBEPHINM)
	{
		int result = -1;
		for (int i = 0; i < FACBBEPHINM.Count; i++)
		{
			if (CFPDINLKEEA >= FACBBEPHINM.get_Item(i))
			{
				result = i;
			}
		}
		return result;
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new BNDMPGJFCBJ(OIAPNLFMIFI.HEBBAPGFALO);
	}
}
