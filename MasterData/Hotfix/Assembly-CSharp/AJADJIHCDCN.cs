using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

internal static class AJADJIHCDCN
{
	[CompilerGenerated]
	private sealed class CDINMGHGEBM
	{
		public uint leader;

		internal bool LFAJKLAJPBI(ICAOPIMILOB member)
		{
			return member.OMPKIALFHKL == leader;
		}

		public CDINMGHGEBM()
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
	}

	[CompilerGenerated]
	private sealed class LPMJLDBIBKE
	{
		public uint gunId;

		internal bool PGBCIGGJCIC(AJMAMPJGHDA x)
		{
			return x.OMPKIALFHKL == gunId;
		}

		public LPMJLDBIBKE()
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
	}

	[CompilerGenerated]
	private sealed class DNOOBHIEAPE
	{
		public ICAOPIMILOB member;

		public Func<PCLOBKKPDMP, int, string> _003C_003E9__0;

		public Func<PCLOBKKPDMP, int, string> _003C_003E9__1;

		internal string FCNLBFLIKOG(PCLOBKKPDMP row, int attributeId)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (string)/*OpCode not supported: Nop*/;
		}

		public DNOOBHIEAPE()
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

		internal string LIDNMIJOABO(PCLOBKKPDMP row, int attributeId)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (string)/*OpCode not supported: Nop*/;
		}
	}

	[CompilerGenerated]
	private sealed class HGDJFCKBIOE
	{
		public Dictionary<int, int> sortByConfigId;

		public HGDJFCKBIOE()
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

		internal int JPGBGMCOHKC(PCLOBKKPDMP left, PCLOBKKPDMP right)
		{
			int num = left.DDFILLABJKL.CompareTo(right.DDFILLABJKL);
			if (num != 0)
			{
				return num;
			}
			int num2 = sortByConfigId.get_Item(left.EEIHHPDOLBF).CompareTo(sortByConfigId.get_Item(right.EEIHHPDOLBF));
			if (num2 == 0)
			{
				return left.EEIHHPDOLBF.CompareTo(right.EEIHHPDOLBF);
			}
			return num2;
		}

		internal int IFOMIOOMECI(PCLOBKKPDMP left, PCLOBKKPDMP right)
		{
			int num = sortByConfigId.get_Item(left.EEIHHPDOLBF).CompareTo(sortByConfigId.get_Item(right.EEIHHPDOLBF));
			if (num == 0)
			{
				return left.EEIHHPDOLBF.CompareTo(right.EEIHHPDOLBF);
			}
			return num;
		}
	}

	[CompilerGenerated]
	private sealed class FPLMIFOOLDM
	{
		public ICAOPIMILOB member;

		internal string MIBHBCBHFJE(PCLOBKKPDMP row, int attributeId)
		{
			return DCIIIBHIMLG(member, row.DDFILLABJKL, attributeId);
		}

		public FPLMIFOOLDM()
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
	}

	private const int LELCBGNJJLL = 3;

	private static readonly KPNIDJECOML[] HLFKLNFPJPN = new KPNIDJECOML[2]
	{
		KPNIDJECOML.BodyArmorLevel,
		KPNIDJECOML.HeadArmorLevel
	};

	private static readonly List<KPNIDJECOML> FLLKNNBIHPN = new List<KPNIDJECOML>();

	private static readonly List<KPNIDJECOML> FKEFGEDANHG = new List<KPNIDJECOML>();

	private static readonly Dictionary<KPNIDJECOML, KPNIDJECOML> DIMIICAPNEJ = new Dictionary<KPNIDJECOML, KPNIDJECOML>
	{
		{
			KPNIDJECOML.Hp,
			KPNIDJECOML.MaxHp
		},
		{
			KPNIDJECOML.SheildCurrent,
			KPNIDJECOML.MaxSheild
		},
		{
			KPNIDJECOML.UnitHeat,
			KPNIDJECOML.UnitHeatMax
		},
		{
			KPNIDJECOML.Energy,
			KPNIDJECOML.EnergyMax
		},
		{
			KPNIDJECOML.UnitDur,
			KPNIDJECOML.UnitDurMax
		}
	};

	private static List<PCLOBKKPDMP> KJCOGGGBBNM;

	private static Dictionary<int, string> PCNNIAMKACF;

	private static readonly HashSet<long> FDCNIDHGCOA = new HashSet<long>();

	private static int IIFINBJLDHM(HEOKCNMKBJH CBJNHMPKKCN, int IMBDBDFDNLH, AJMAMPJGHDA DFJAEEODCFH = null, bool DLBAEMALIHE = false)
	{
		if (CBJNHMPKKCN == null || CBJNHMPKKCN.JPFGBKBFIJJ == 0)
		{
			return IMBDBDFDNLH;
		}
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(CBJNHMPKKCN.JPFGBKBFIJJ, ignoreEmpty: true);
		if (dataById == null || dataById.PODMOKGJGJN != 3)
		{
			return IMBDBDFDNLH;
		}
		if (DLBAEMALIHE && FLMECONOJPA.OBPNGLOKAIB((KPNIDJECOML)CBJNHMPKKCN.IHCHOJFOAAJ, out var JMJPOGNDMID) && JMJPOGNDMID == (KPNIDJECOML)CBJNHMPKKCN.JPFGBKBFIJJ)
		{
			return IMBDBDFDNLH;
		}
		if (DFJAEEODCFH == null || !DFJAEEODCFH.GGIPJPMBKJM.TryGetValue((int)CBJNHMPKKCN.JPFGBKBFIJJ, out var value))
		{
			if (DFJAEEODCFH != null && DFJAEEODCFH.OMPKIALFHKL != NBIGHOPNEMG.HJDOGMMOIGF?.NJPHIOHJBJJ)
			{
				return IMBDBDFDNLH;
			}
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
			if (nOIBENINIII?.MFIOGNJJLCB == null)
			{
				return IMBDBDFDNLH;
			}
			value = FLMECONOJPA.BDCJABPHONE(nOIBENINIII.MFIOGNJJLCB, (KPNIDJECOML)CBJNHMPKKCN.JPFGBKBFIJJ);
		}
		return IMBDBDFDNLH + (int)((float)(IMBDBDFDNLH * value) / 1000f);
	}

	private static GKOGKIDJBAP EGGMAINIOBM(GKOGKIDJBAP MBGNAOPMGKG, KPNIDJECOML CBKPFODNJLH, KPNIDJECOML FMHNNNJBEKH)
	{
		float num = PFCJABMEJMG(CBKPFODNJLH);
		float num2 = PFCJABMEJMG(FMHNNNJBEKH);
		if (CBKPFODNJLH == KPNIDJECOML.SheildCurrent)
		{
			num = Mathf.Min(num, num2);
		}
		MBGNAOPMGKG = MBGNAOPMGKG ?? new GKOGKIDJBAP();
		MBGNAOPMGKG.DAMAFFHJCHG = CBKPFODNJLH;
		MBGNAOPMGKG.MOLMKCBPIAH = AOGICOKKCMM(CBKPFODNJLH);
		MBGNAOPMGKG.KCPECHFCGDA = GCIAMKNJJLE(CBKPFODNJLH, num);
		MBGNAOPMGKG.HCMGNFFOOIB = "/" + GCIAMKNJJLE(FMHNNNJBEKH, num2);
		MBGNAOPMGKG.CPBCCELOMJJ = num;
		MBGNAOPMGKG.ECFJNJHLJDG = num2;
		return MBGNAOPMGKG;
	}

	private static int GJAOFHHDDPN(int LALKNDJHFJA)
	{
		HLGGIEABEGD();
		KPNIDJECOML kPNIDJECOML = (KPNIDJECOML)LALKNDJHFJA;
		if (kPNIDJECOML == KPNIDJECOML.MaxSheildBoostRatio)
		{
			kPNIDJECOML = KPNIDJECOML.MaxSheild;
		}
		for (int i = 0; i < FLLKNNBIHPN.Count; i++)
		{
			if (FLLKNNBIHPN.get_Item(i) == kPNIDJECOML || FKEFGEDANHG.get_Item(i) == kPNIDJECOML)
			{
				return i;
			}
		}
		return -1;
	}

	private static void ACJLHIHAOEO(ICAOPIMILOB KGKLMFJLFGB, int BECGCGLLFNG)
	{
		while (KGKLMFJLFGB.EGNCOAAOEML.Count <= BECGCGLLFNG)
		{
			KGKLMFJLFGB.EGNCOAAOEML.Add(null);
		}
		KGKLMFJLFGB.EGNCOAAOEML.set_Item(BECGCGLLFNG, EGGMAINIOBM(KGKLMFJLFGB.EGNCOAAOEML.get_Item(BECGCGLLFNG), FLLKNNBIHPN.get_Item(BECGCGLLFNG), FKEFGEDANHG.get_Item(BECGCGLLFNG)));
	}

	private static void IALNEIBEICL(StringBuilder MMPPIFAFIOM, string IEMCKNNCCAL, PCLOBKKPDMP MBGNAOPMGKG, int EMFNIKDGKHG)
	{
		MMPPIFAFIOM.AppendLine().Append(' ', EMFNIKDGKHG).Append('[')
			.Append(IEMCKNNCCAL)
			.Append("] configId=")
			.Append(MBGNAOPMGKG.EEIHHPDOLBF)
			.Append(", attributeId=")
			.Append(MBGNAOPMGKG.KDJCJGALJNF)
			.Append(", linkId=")
			.Append(MBGNAOPMGKG.CIMJNDGGMHA)
			.Append(", name=")
			.Append(MBGNAOPMGKG.BHPCKKBDJKE ?? string.Empty)
			.Append(", desc=")
			.Append(MBGNAOPMGKG.CBKAMNBKFLA ?? string.Empty)
			.Append(", sources=[");
		for (int i = 0; i < MBGNAOPMGKG.OANCLJDIAAL.Count; i++)
		{
			if (i > 0)
			{
				MMPPIFAFIOM.Append(',');
			}
			MMPPIFAFIOM.Append(MBGNAOPMGKG.OANCLJDIAAL.get_Item(i));
		}
		MMPPIFAFIOM.Append("]").Append(", format=").Append(MBGNAOPMGKG.PDLJODGBIBL ?? string.Empty)
			.Append(", value=")
			.Append(MBGNAOPMGKG.KCPECHFCGDA ?? string.Empty);
	}

	private static DAHJKMFGKNE CNOKANJLKDP(uint CMIJCFHPPEM)
	{
		if (CMIJCFHPPEM == 0)
		{
			return null;
		}
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return null;
		}
		return new DAHJKMFGKNE
		{
			BOEJKPDMCBH = dataById.IHCHOJFOAAJ,
			MOLMKCBPIAH = (dataById.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty),
			MHEOFPKFHEI = dataById.HJANMMINPGN,
			CBLHHMLLKCE = dataById.JJDBINEHHEK
		};
	}

	private static bool HAMLFDOPFCE(KPNIDJECOML PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB != KPNIDJECOML.SheildCurrent)
		{
			return PAPJDGEPNMB == KPNIDJECOML.MaxSheild;
		}
		return true;
	}

	public static void AJAJGCBMDGJ(ICAOPIMILOB KGKLMFJLFGB)
	{
		DNOOBHIEAPE CS_0024_003C_003E8__locals5 = new DNOOBHIEAPE();
		CS_0024_003C_003E8__locals5.member = KGKLMFJLFGB;
		if (CS_0024_003C_003E8__locals5.member == null)
		{
			return;
		}
		BGLAKEKANHN(CS_0024_003C_003E8__locals5.member);
		for (int i = 0; i < CS_0024_003C_003E8__locals5.member.LKFLEBPCPKE.Count; i++)
		{
			List<PCLOBKKPDMP> lBPOADKAFHA = CS_0024_003C_003E8__locals5.member.LKFLEBPCPKE.get_Item(i).LBPOADKAFHA;
			for (int j = 0; j < lBPOADKAFHA.Count; j++)
			{
				PCLOBKKPDMP pCLOBKKPDMP = lBPOADKAFHA.get_Item(j);
				pCLOBKKPDMP.KCPECHFCGDA = PBBHPMGGMMH.CKNGPJBCGJK(pCLOBKKPDMP, (PCLOBKKPDMP row, int attributeId) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					return (string)/*OpCode not supported: Nop*/;
				});
				for (int num = 0; num < pCLOBKKPDMP.LFGKKNMKONL.Count; num++)
				{
					PCLOBKKPDMP pCLOBKKPDMP2 = pCLOBKKPDMP.LFGKKNMKONL.get_Item(num);
					pCLOBKKPDMP2.KCPECHFCGDA = PBBHPMGGMMH.CKNGPJBCGJK(pCLOBKKPDMP2, (PCLOBKKPDMP row, int attributeId) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						return (string)/*OpCode not supported: Nop*/;
					});
				}
			}
		}
	}

	private static void HLGGIEABEGD()
	{
		HGDJFCKBIOE CS_0024_003C_003E8__locals6 = new HGDJFCKBIOE();
		if (KJCOGGGBBNM != null)
		{
			return;
		}
		KJCOGGGBBNM = new List<PCLOBKKPDMP>();
		PCNNIAMKACF = new Dictionary<int, string>();
		FLLKNNBIHPN.Clear();
		FKEFGEDANHG.Clear();
		List<PCLOBKKPDMP> list = new List<PCLOBKKPDMP>();
		CS_0024_003C_003E8__locals6.sortByConfigId = new Dictionary<int, int>();
		StcTableDataMap<GFCBPIEBHMJ> stcTableDataMap = LKPKEOCIFAI.CIOGNEAICBB;
		stcTableDataMap.ForcePreLoadAll();
		List<GFCBPIEBHMJ> list2 = stcTableDataMap.GetList();
		if (list2 == null)
		{
			return;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			GFCBPIEBHMJ gFCBPIEBHMJ = list2.get_Item(i);
			if (gFCBPIEBHMJ == null)
			{
				continue;
			}
			int num = (int)gFCBPIEBHMJ.OEFMDGGFIAA;
			int num2 = (int)gFCBPIEBHMJ.AAIBFNNFLFD;
			int num3 = (int)gFCBPIEBHMJ.BLBAOLKJKLI;
			if (num2 != 1 && num2 != 2)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Health] invalid AttributePanel row, id={gFCBPIEBHMJ.IHCHOJFOAAJ}, param={num3}, attribute_type={num2}");
				continue;
			}
			if (!Enum.IsDefined(typeof(KPNIDJECOML), num))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Health] AttributePanel.AttributeID has no DarkovAttributeType mapping, id={gFCBPIEBHMJ.IHCHOJFOAAJ}, AttributeID={num}");
				continue;
			}
			if (num2 == 1 && num3 == 3)
			{
				bool flag = num == 1003;
				int num4 = 0;
				while (!flag && num4 < gFCBPIEBHMJ.MICAMJLDEFP.Count)
				{
					flag = gFCBPIEBHMJ.MICAMJLDEFP[num4] == 1003;
					num4++;
				}
				if (!flag)
				{
					continue;
				}
				num3 = 1;
			}
			string text = APHAHOBBCLB(num);
			if (gFCBPIEBHMJ.BJHIGAPDGBP == 202)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(2015009);
			}
			if (gFCBPIEBHMJ.BJHIGAPDGBP == 203)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(2015010);
			}
			PCNNIAMKACF.set_Item(num, text);
			PCLOBKKPDMP pCLOBKKPDMP = new PCLOBKKPDMP
			{
				EEIHHPDOLBF = (int)gFCBPIEBHMJ.IHCHOJFOAAJ,
				KDJCJGALJNF = num,
				DDFILLABJKL = ((num2 == 1) ? num3 : 0),
				DAMAFFHJCHG = num2,
				CIMJNDGGMHA = ((num2 == 2) ? num3 : 0),
				BHPCKKBDJKE = text,
				CBKAMNBKFLA = BOCBADOILAC(num),
				PDLJODGBIBL = gFCBPIEBHMJ.LIOCHCFHAII
			};
			pCLOBKKPDMP.OANCLJDIAAL.Add(num);
			for (int j = 0; j < gFCBPIEBHMJ.MICAMJLDEFP.Count; j++)
			{
				pCLOBKKPDMP.OANCLJDIAAL.Add((int)gFCBPIEBHMJ.MICAMJLDEFP[j]);
			}
			KJCOGGGBBNM.Add(pCLOBKKPDMP);
			CS_0024_003C_003E8__locals6.sortByConfigId.set_Item(pCLOBKKPDMP.EEIHHPDOLBF, (int)gFCBPIEBHMJ.HDLBLNMJEIF);
			if (num2 == 1 && gFCBPIEBHMJ.BLBAOLKJKLI == 1)
			{
				list.Add(pCLOBKKPDMP);
			}
		}
		List<PCLOBKKPDMP> list3 = new List<PCLOBKKPDMP>();
		Dictionary<int, PCLOBKKPDMP> dictionary = new Dictionary<int, PCLOBKKPDMP>();
		for (int k = 0; k < KJCOGGGBBNM.Count; k++)
		{
			PCLOBKKPDMP pCLOBKKPDMP2 = KJCOGGGBBNM.get_Item(k);
			if (pCLOBKKPDMP2.DAMAFFHJCHG == 1)
			{
				if (!PBBHPMGGMMH.JFFOOEIMHPH(pCLOBKKPDMP2.DDFILLABJKL) || dictionary.ContainsKey(pCLOBKKPDMP2.EEIHHPDOLBF))
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[Health] invalid main AttributePanel row, id={pCLOBKKPDMP2.EEIHHPDOLBF}, param={pCLOBKKPDMP2.DDFILLABJKL}");
					continue;
				}
				dictionary.Add(pCLOBKKPDMP2.EEIHHPDOLBF, pCLOBKKPDMP2);
				list3.Add(pCLOBKKPDMP2);
			}
		}
		for (int l = 0; l < KJCOGGGBBNM.Count; l++)
		{
			PCLOBKKPDMP pCLOBKKPDMP3 = KJCOGGGBBNM.get_Item(l);
			if (pCLOBKKPDMP3.DAMAFFHJCHG == 2)
			{
				if (!dictionary.TryGetValue(pCLOBKKPDMP3.CIMJNDGGMHA, out var value))
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[Health] secondary AttributePanel row has no valid main link, id={pCLOBKKPDMP3.EEIHHPDOLBF}, parentId={pCLOBKKPDMP3.CIMJNDGGMHA}");
					continue;
				}
				pCLOBKKPDMP3.DDFILLABJKL = value.DDFILLABJKL;
				list3.Add(pCLOBKKPDMP3);
			}
		}
		KJCOGGGBBNM = list3;
		KJCOGGGBBNM.Sort((PCLOBKKPDMP left, PCLOBKKPDMP right) =>
		{
			int num6 = left.DDFILLABJKL.CompareTo(right.DDFILLABJKL);
			if (num6 != 0)
			{
				return num6;
			}
			int num7 = CS_0024_003C_003E8__locals6.sortByConfigId.get_Item(left.EEIHHPDOLBF).CompareTo(CS_0024_003C_003E8__locals6.sortByConfigId.get_Item(right.EEIHHPDOLBF));
			return (num7 == 0) ? left.EEIHHPDOLBF.CompareTo(right.EEIHHPDOLBF) : num7;
		});
		list.Sort((PCLOBKKPDMP left, PCLOBKKPDMP right) =>
		{
			int num6 = CS_0024_003C_003E8__locals6.sortByConfigId.get_Item(left.EEIHHPDOLBF).CompareTo(CS_0024_003C_003E8__locals6.sortByConfigId.get_Item(right.EEIHHPDOLBF));
			return (num6 == 0) ? left.EEIHHPDOLBF.CompareTo(right.EEIHHPDOLBF) : num6;
		});
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			KPNIDJECOML kDJCJGALJNF = (KPNIDJECOML)list.get_Item(num5).KDJCJGALJNF;
			if (!DIMIICAPNEJ.TryGetValue(kDJCJGALJNF, out var value2))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Health] basic attribute has no max mapping, configId={list.get_Item(num5).EEIHHPDOLBF}, attributeId={(int)kDJCJGALJNF}");
				continue;
			}
			FLLKNNBIHPN.Add(kDJCJGALJNF);
			FKEFGEDANHG.Add(value2);
		}
	}

	private static void IMOBBKDFAGE(ICAOPIMILOB KGKLMFJLFGB)
	{
		HLGGIEABEGD();
		for (int i = 0; i < FLLKNNBIHPN.Count; i++)
		{
			ACJLHIHAOEO(KGKLMFJLFGB, i);
		}
		if (KGKLMFJLFGB.EGNCOAAOEML.Count > FLLKNNBIHPN.Count)
		{
			KGKLMFJLFGB.EGNCOAAOEML.RemoveRange(FLLKNNBIHPN.Count, KGKLMFJLFGB.EGNCOAAOEML.Count - FLLKNNBIHPN.Count);
		}
	}

	private static List<DAHJKMFGKNE> FBPKBGOBDME(uint GLMHFKJLMDP)
	{
		LPMJLDBIBKE CS_0024_003C_003E8__locals2 = new LPMJLDBIBKE();
		CS_0024_003C_003E8__locals2.gunId = GLMHFKJLMDP;
		List<DAHJKMFGKNE> list = new List<DAHJKMFGKNE>();
		AOGPPEHKHIF aOGPPEHKHIF = (NBIGHOPNEMG.HJDOGMMOIGF?.DCAPFGJLHCI().Find((AJMAMPJGHDA x) => x.OMPKIALFHKL == CS_0024_003C_003E8__locals2.gunId))?.GOIGHHDIENL;
		if (aOGPPEHKHIF?.IDGDKDPFHBM == null)
		{
			return list;
		}
		list.Add(CNOKANJLKDP(aOGPPEHKHIF.BOPGMOADCOO()));
		list.Add(CNOKANJLKDP(aOGPPEHKHIF.JLBOABEIDLM()));
		return list;
	}

	private static string DCIIIBHIMLG(ICAOPIMILOB KGKLMFJLFGB, int BLBAOLKJKLI, int LALKNDJHFJA)
	{
		if (BLBAOLKJKLI >= 4 && BLBAOLKJKLI <= 6)
		{
			return DHBLFELCHKG(KGKLMFJLFGB, LALKNDJHFJA);
		}
		return DCIIIBHIMLG(LALKNDJHFJA);
	}

	internal static void GPBIMAKLPOK(int IMMJDDPMPDO, int LALKNDJHFJA)
	{
		long item = ((long)IMMJDDPMPDO << 32) | (uint)LALKNDJHFJA;
		if (FDCNIDHGCOA.Add(item))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Health] runtime attribute unavailable, configId={IMMJDDPMPDO}, attributeId={LALKNDJHFJA}");
		}
	}

	public static bool KHHAIAPMDAF(AKEBEJKEDCK IJGCFGNDKJK)
	{
		if (IJGCFGNDKJK == null)
		{
			return false;
		}
		HLGGIEABEGD();
		FALEJFKFJAB fOKCCMBPPMC = NBIGHOPNEMG.HJDOGMMOIGF;
		BEMAPLEPKKG(IJGCFGNDKJK, fOKCCMBPPMC);
		for (int i = 0; i < IJGCFGNDKJK.DBCOMAOLBOO.Count; i++)
		{
			ICAOPIMILOB kGKLMFJLFGB = IJGCFGNDKJK.DBCOMAOLBOO.get_Item(i);
			BGLAKEKANHN(kGKLMFJLFGB);
			PEHMBMMDDJD(kGKLMFJLFGB);
		}
		if (KJCOGGGBBNM != null)
		{
			return KJCOGGGBBNM.Count > 0;
		}
		return false;
	}

	public static bool CADGDPHNGJE(ICAOPIMILOB KGKLMFJLFGB, int LALKNDJHFJA, out int JMEKBOJGEIM)
	{
		JMEKBOJGEIM = GJAOFHHDDPN(LALKNDJHFJA);
		if (KGKLMFJLFGB == null)
		{
			return false;
		}
		if (JMEKBOJGEIM >= 0)
		{
			ACJLHIHAOEO(KGKLMFJLFGB, JMEKBOJGEIM);
			return true;
		}
		return false;
	}

	private static string DHBLFELCHKG(ICAOPIMILOB KGKLMFJLFGB, int LALKNDJHFJA)
	{
		if (KGKLMFJLFGB == null || !Enum.IsDefined(typeof(KPNIDJECOML), LALKNDJHFJA))
		{
			return null;
		}
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB == null || !fALEJFKFJAB.BGHMKINCFNF.TryGetValue(KGKLMFJLFGB.OMPKIALFHKL, out var value) || value == null)
		{
			return null;
		}
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(LALKNDJHFJA, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		if (dataById.ICMBLMOGINJ)
		{
			return DCIIIBHIMLG(LALKNDJHFJA);
		}
		bool flag = value.GGIPJPMBKJM.TryGetValue(LALKNDJHFJA, out var value2);
		bool dLBAEMALIHE = false;
		if (!flag)
		{
			value2 = DMKADGNKAHF.OMJCOOGGPJB(LALKNDJHFJA);
			if (KGKLMFJLFGB.OMPKIALFHKL == fALEJFKFJAB.NJPHIOHJBJJ)
			{
				NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
				if (nOIBENINIII?.MFIOGNJJLCB == null)
				{
					return null;
				}
				value2 = FLMECONOJPA.BDCJABPHONE(nOIBENINIII.MFIOGNJJLCB, (KPNIDJECOML)LALKNDJHFJA);
				dLBAEMALIHE = true;
			}
		}
		value2 = IIFINBJLDHM(dataById, value2, value, dLBAEMALIHE);
		return MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)LALKNDJHFJA, value2);
	}

	private static float PFCJABMEJMG(KPNIDJECOML PAPJDGEPNMB)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII?.MFIOGNJJLCB == null)
		{
			return 0f;
		}
		if (HAMLFDOPFCE(PAPJDGEPNMB))
		{
			int iMBDBDFDNLH = nOIBENINIII.OOCOIBFDPPE(PAPJDGEPNMB);
			return IIFINBJLDHM(LKPKEOCIFAI.JOADBBHMNJO.GetDataById((long)PAPJDGEPNMB, ignoreEmpty: true), iMBDBDFDNLH);
		}
		if (nOIBENINIII.MFIOGNJJLCB.PJLPKNLMIEL((int)PAPJDGEPNMB, out var IMBDBDFDNLH))
		{
			return IIFINBJLDHM(LKPKEOCIFAI.JOADBBHMNJO.GetDataById((long)PAPJDGEPNMB, ignoreEmpty: true), IMBDBDFDNLH);
		}
		return 0f;
	}

	public static string CDJNNGINEIN(int BLBAOLKJKLI)
	{
		return ((HGJHBEDDAPO)BLBAOLKJKLI) switch
		{
			HGJHBEDDAPO.Combat => IDJGLPLFDCA.GMBACJEEACH(2015006), 
			HGJHBEDDAPO.Action => IDJGLPLFDCA.GMBACJEEACH(2015007), 
			HGJHBEDDAPO.Special => IDJGLPLFDCA.GMBACJEEACH(2015008), 
			_ => string.Empty, 
		};
	}

	public static string DCIIIBHIMLG(int LALKNDJHFJA)
	{
		if (!Enum.IsDefined(typeof(KPNIDJECOML), LALKNDJHFJA))
		{
			return null;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII?.MFIOGNJJLCB == null)
		{
			return null;
		}
		if (HAMLFDOPFCE((KPNIDJECOML)LALKNDJHFJA))
		{
			return GCIAMKNJJLE((KPNIDJECOML)LALKNDJHFJA, PFCJABMEJMG((KPNIDJECOML)LALKNDJHFJA));
		}
		nOIBENINIII.MFIOGNJJLCB.PJLPKNLMIEL(LALKNDJHFJA, out var IMBDBDFDNLH);
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(LALKNDJHFJA, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		if ((long)LALKNDJHFJA == 3013)
		{
			int num = 0;
			KPNIDJECOML[] hLFKLNFPJPN = HLFKLNFPJPN;
			for (int i = 0; i < hLFKLNFPJPN.Length; i++)
			{
				DGCGFGFLLDL dGCGFGFLLDL = EKMHEBOOBIG.NLBGHMPNNMG(hLFKLNFPJPN[i] == KPNIDJECOML.BodyArmorLevel);
				if (dGCGFGFLLDL != null)
				{
					num += dGCGFGFLLDL.CBLHHMLLKCE;
				}
			}
			return MHJIIPMGNOD.CBLFCCPEIII(KPNIDJECOML.BodyArmorLevel, num / HLFKLNFPJPN.Length);
		}
		IMBDBDFDNLH = IIFINBJLDHM(dataById, IMBDBDFDNLH);
		return MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)LALKNDJHFJA, IMBDBDFDNLH);
	}

	private static string APHAHOBBCLB(int LALKNDJHFJA)
	{
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(LALKNDJHFJA);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Health] attribute_info missing, AttributeID={LALKNDJHFJA}");
			return string.Empty;
		}
		return dataById.NALBOGJHKLA?.EFBNCCHMFCE ?? string.Empty;
	}

	private static ICAOPIMILOB EADNEAEBGEL()
	{
		return new ICAOPIMILOB();
	}

	private static void BEMAPLEPKKG(AKEBEJKEDCK IJGCFGNDKJK, FALEJFKFJAB FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC == null)
		{
			IJGCFGNDKJK.DBCOMAOLBOO.Clear();
			IJGCFGNDKJK.DAAPGHMLJMH = 0;
			IJGCFGNDKJK.PPJCEALKHLD = 0u;
			return;
		}
		List<ICAOPIMILOB> list = new List<ICAOPIMILOB>(IJGCFGNDKJK.DBCOMAOLBOO);
		IJGCFGNDKJK.DBCOMAOLBOO.Clear();
		for (int i = 0; i < FOKCCMBPPMC.ELOEFPBIGNP.Count; i++)
		{
			uint num = FOKCCMBPPMC.ELOEFPBIGNP.get_Item(i);
			if (!FOKCCMBPPMC.BGHMKINCFNF.TryGetValue(num, out var value) || value == null || value.JPEPGCHBBKD)
			{
				continue;
			}
			ICAOPIMILOB iCAOPIMILOB = null;
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j).OMPKIALFHKL == num)
				{
					iCAOPIMILOB = list.get_Item(j);
					break;
				}
			}
			if (iCAOPIMILOB == null && i < list.Count && list.get_Item(i).OMPKIALFHKL == 0)
			{
				iCAOPIMILOB = list.get_Item(i);
			}
			iCAOPIMILOB = iCAOPIMILOB ?? EADNEAEBGEL();
			iCAOPIMILOB.OMPKIALFHKL = num;
			iCAOPIMILOB.MOLMKCBPIAH = value.DLIOGPHHGBC?.LOFOELMBDBM?.EFBNCCHMFCE ?? num.ToString();
			iCAOPIMILOB.GCOPPPCPKCF = value.BFBADFOJAOI;
			iCAOPIMILOB.NBLNDODHLNF = num == FOKCCMBPPMC.NJPHIOHJBJJ;
			iCAOPIMILOB.PJOFGPJCPND.Clear();
			iCAOPIMILOB.PJOFGPJCPND.AddRange(FBPKBGOBDME(num));
			IJGCFGNDKJK.DBCOMAOLBOO.Add(iCAOPIMILOB);
		}
		if (IJGCFGNDKJK.PPJCEALKHLD == 0 && IJGCFGNDKJK.DBCOMAOLBOO.Count > 0)
		{
			CDINMGHGEBM CS_0024_003C_003E8__locals3 = new CDINMGHGEBM();
			CS_0024_003C_003E8__locals3.leader = FOKCCMBPPMC.NJPHIOHJBJJ;
			IJGCFGNDKJK.PPJCEALKHLD = (IJGCFGNDKJK.DBCOMAOLBOO.Exists((ICAOPIMILOB member) => member.OMPKIALFHKL == CS_0024_003C_003E8__locals3.leader) ? CS_0024_003C_003E8__locals3.leader : IJGCFGNDKJK.DBCOMAOLBOO.get_Item(0).OMPKIALFHKL);
		}
	}

	private static string AOGICOKKCMM(KPNIDJECOML PAPJDGEPNMB)
	{
		if (PCNNIAMKACF == null || !PCNNIAMKACF.TryGetValue((int)PAPJDGEPNMB, out var value) || string.IsNullOrEmpty(value))
		{
			return PAPJDGEPNMB.ToString();
		}
		return value;
	}

	private static void PEHMBMMDDJD(ICAOPIMILOB KGKLMFJLFGB)
	{
		FPLMIFOOLDM CS_0024_003C_003E8__locals5 = new FPLMIFOOLDM();
		CS_0024_003C_003E8__locals5.member = KGKLMFJLFGB;
		CS_0024_003C_003E8__locals5.member.LKFLEBPCPKE.Clear();
		List<JCENIBEDNEP> list = PBBHPMGGMMH.LCDPGLOIAGK(KJCOGGGBBNM, (PCLOBKKPDMP row, int attributeId) => DCIIIBHIMLG(CS_0024_003C_003E8__locals5.member, row.DDFILLABJKL, attributeId));
		for (int num = 0; num < list.Count; num++)
		{
			CS_0024_003C_003E8__locals5.member.LKFLEBPCPKE.Add(list.get_Item(num));
		}
		IMGDHMCGFMC(CS_0024_003C_003E8__locals5.member);
	}

	private static string BOCBADOILAC(int LALKNDJHFJA)
	{
		return LKPKEOCIFAI.JOADBBHMNJO.GetDataById(LALKNDJHFJA, ignoreEmpty: true)?.CKDEHPPKOEB?.EFBNCCHMFCE ?? string.Empty;
	}

	private static void IMGDHMCGFMC(ICAOPIMILOB KGKLMFJLFGB)
	{
		if (KGKLMFJLFGB == null || !IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.Append("[HealthAttributeBuild] member=").Append(KGKLMFJLFGB.MOLMKCBPIAH ?? string.Empty).Append(", gunId=")
			.Append(KGKLMFJLFGB.OMPKIALFHKL)
			.Append(", tabs=")
			.Append(KGKLMFJLFGB.LKFLEBPCPKE.Count);
		for (int i = 0; i < KGKLMFJLFGB.LKFLEBPCPKE.Count; i++)
		{
			JCENIBEDNEP jCENIBEDNEP = KGKLMFJLFGB.LKFLEBPCPKE.get_Item(i);
			stringBuilder.AppendLine().Append("  [Tab] param=").Append(jCENIBEDNEP.DDFILLABJKL)
				.Append(", name=")
				.Append(jCENIBEDNEP.MOLMKCBPIAH ?? string.Empty)
				.Append(", mainCount=")
				.Append(jCENIBEDNEP.LBPOADKAFHA.Count);
			for (int j = 0; j < jCENIBEDNEP.LBPOADKAFHA.Count; j++)
			{
				IALNEIBEICL(stringBuilder, "Main", jCENIBEDNEP.LBPOADKAFHA.get_Item(j), 4);
				List<PCLOBKKPDMP> lFGKKNMKONL = jCENIBEDNEP.LBPOADKAFHA.get_Item(j).LFGKKNMKONL;
				for (int k = 0; k < lFGKKNMKONL.Count; k++)
				{
					IALNEIBEICL(stringBuilder, "Sub", lFGKKNMKONL.get_Item(k), 6);
				}
			}
		}
	}

	private static void BGLAKEKANHN(ICAOPIMILOB KGKLMFJLFGB)
	{
		KGKLMFJLFGB.ANEBLKMOKEK.Clear();
		IMOBBKDFAGE(KGKLMFJLFGB);
		for (int i = 0; i < HLFKLNFPJPN.Length; i++)
		{
			DGCGFGFLLDL item = EKMHEBOOBIG.NLBGHMPNNMG(HLFKLNFPJPN[i] == KPNIDJECOML.BodyArmorLevel);
			KGKLMFJLFGB.ANEBLKMOKEK.Add(item);
		}
	}

	private static string GCIAMKNJJLE(KPNIDJECOML PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		return MHJIIPMGNOD.CBLFCCPEIII(PAPJDGEPNMB, (int)IMBDBDFDNLH);
	}
}
