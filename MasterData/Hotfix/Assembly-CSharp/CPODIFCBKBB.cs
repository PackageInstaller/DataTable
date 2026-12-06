using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class CPODIFCBKBB : Singleton<CPODIFCBKBB>
{
	[CompilerGenerated]
	private sealed class AABMGKGMEDM
	{
		public Dictionary<uint, int> seqMap;

		internal int GLAHFBEPJOP(uint a, uint b)
		{
			return seqMap.get_Item(a) - seqMap.get_Item(b);
		}

		public AABMGKGMEDM()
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

	private MapField<uint, HBINEAKOOGO> CBJGIFBABNL = new MapField<uint, HBINEAKOOGO>();

	public MapField<uint, JDEJMJAMGAI> DENFBGKLOIG = new MapField<uint, JDEJMJAMGAI>();

	private RepeatedField<uint> NJGHKFICDFN;

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NHHLPFMNKBC>(AFKDMDMGOAJ.MsgScAfkAssistantInfo, EHJFMEFMBHF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DLOEOFPJMDI>(AFKDMDMGOAJ.MsgScAfkAssistantEnd, PCAEBBHDLOE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DBKLALFACGC>(AFKDMDMGOAJ.MsgScAfkAssistantSetSeq, BMDOFBEBFFI);
	}

	public void OIJPNDFGGJJ()
	{
		DENFBGKLOIG = null;
	}

	public void IHPBOFABBOB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HEGLKNGFCCM dKMPBDOFJNA = new HEGLKNGFCCM();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void PEHPOAFBEEE(OCIEHHIFJED IHCHOJFOAAJ, FPMEMJGMAJF PJOEPJLIBJB = null)
	{
		PEHPOAFBEEE((uint)IHCHOJFOAAJ, PJOEPJLIBJB);
	}

	private void EHJFMEFMBHF(NHHLPFMNKBC BPNAMLNEDMJ)
	{
		CBJGIFBABNL = BPNAMLNEDMJ.MDOEPDEILIN.MDOEPDEILIN;
		if (BPNAMLNEDMJ.MDOEPDEILIN.FDAHKFEJPBI != null && BPNAMLNEDMJ.MDOEPDEILIN.FDAHKFEJPBI.Count > 0 && !Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
		{
			JDFKNJPMCAA(CEDIIINDDMP: false);
		}
		NJGHKFICDFN = BPNAMLNEDMJ.MDOEPDEILIN.CNOGGPFOGFB;
		HBINEAKOOGO hBINEAKOOGO = KEOHCGODJBM(OCIEHHIFJED.ResourceComp);
		if (hBINEAKOOGO != null)
		{
			if (hBINEAKOOGO.JEACPPPFBFN == null)
			{
				hBINEAKOOGO.JEACPPPFBFN = new IODJGOCLLGP();
			}
			if (hBINEAKOOGO.JEACPPPFBFN.LGMKIGJKIKE == 0 || hBINEAKOOGO.JEACPPPFBFN.DOHLBIOGOFE == 0)
			{
				hBINEAKOOGO.JEACPPPFBFN.LGMKIGJKIKE = LKHAOEKNNFK(out var INOOHKKLAAB);
				hBINEAKOOGO.JEACPPPFBFN.DOHLBIOGOFE = INOOHKKLAAB;
			}
		}
	}

	public void FBELAEMEIKM(Dictionary<uint, int> GAPCPHNBJAB, FPMEMJGMAJF PJOEPJLIBJB)
	{
		AABMGKGMEDM CS_0024_003C_003E8__locals5 = new AABMGKGMEDM();
		CS_0024_003C_003E8__locals5.seqMap = GAPCPHNBJAB;
		bool flag = false;
		if (NJGHKFICDFN == null || NJGHKFICDFN.Count <= 0)
		{
			flag = true;
		}
		else
		{
			foreach (KeyValuePair<uint, int> item in CS_0024_003C_003E8__locals5.seqMap)
			{
				if (NJGHKFICDFN.Count <= item.Value || NJGHKFICDFN[item.Value] != item.Key)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			List<uint> list = new List<uint>();
			foreach (KeyValuePair<uint, int> item2 in CS_0024_003C_003E8__locals5.seqMap)
			{
				list.Add(item2.Key);
			}
			list.Sort((uint a, uint b) => CS_0024_003C_003E8__locals5.seqMap.get_Item(a) - CS_0024_003C_003E8__locals5.seqMap.get_Item(b));
			ICIMDDJDFBO iCIMDDJDFBO = new ICIMDDJDFBO();
			iCIMDDJDFBO.CNOGGPFOGFB.Clear();
			for (int num = 0; num < list.Count; num++)
			{
				iCIMDDJDFBO.CNOGGPFOGFB.Add(list.get_Item(num));
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iCIMDDJDFBO, PJOEPJLIBJB);
		}
		else
		{
			PJOEPJLIBJB?.Invoke(0);
		}
	}

	private void PCAEBBHDLOE(DLOEOFPJMDI BPNAMLNEDMJ)
	{
		DENFBGKLOIG = BPNAMLNEDMJ.FDAHKFEJPBI;
	}

	public void HBNMFMAFPJE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EICLIJJMEOJ dKMPBDOFJNA = new EICLIJJMEOJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public MapField<uint, JDEJMJAMGAI> EGAJHCPILKF()
	{
		return DENFBGKLOIG;
	}

	public List<EPNAAAKLIGB> IIKBEJBFINI()
	{
		List<EPNAAAKLIGB> list = new List<EPNAAAKLIGB>();
		list.Clear();
		List<EPNAAAKLIGB> list2 = LKPKEOCIFAI.OFBEMNHEFDJ.GetList();
		if (NJGHKFICDFN != null && NJGHKFICDFN.Count > 0)
		{
			for (int i = 0; i < NJGHKFICDFN.Count; i++)
			{
				list.Add(LKPKEOCIFAI.OFBEMNHEFDJ.GetDataById(NJGHKFICDFN[i]));
			}
		}
		else
		{
			foreach (EPNAAAKLIGB item in list2)
			{
				list.Add(item);
			}
			list.Sort(INACFJDDPHI);
		}
		if (list.Count < list2.Count)
		{
			List<EPNAAAKLIGB> list3 = new List<EPNAAAKLIGB>();
			foreach (EPNAAAKLIGB item2 in list2)
			{
				if (!list.Contains(item2))
				{
					list3.Add(item2);
				}
			}
			list3.Sort(INACFJDDPHI);
			list.AddRange(list3);
		}
		return list;
	}

	private int INACFJDDPHI(EPNAAAKLIGB ACCGGGPIHAM, EPNAAAKLIGB FMDHHEJLPML)
	{
		PBPLEOGBFDJ pBPLEOGBFDJ = Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE((OCIEHHIFJED)ACCGGGPIHAM.IHCHOJFOAAJ);
		PBPLEOGBFDJ pBPLEOGBFDJ2 = Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE((OCIEHHIFJED)FMDHHEJLPML.IHCHOJFOAAJ);
		bool flag = pBPLEOGBFDJ.DDFOJMHHHLA(out var _);
		bool flag2 = pBPLEOGBFDJ2.DDFOJMHHHLA(out var _);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return (int)(ACCGGGPIHAM.HDLBLNMJEIF - FMDHHEJLPML.HDLBLNMJEIF);
	}

	public HBINEAKOOGO KEOHCGODJBM(OCIEHHIFJED IHCHOJFOAAJ)
	{
		return KEOHCGODJBM((uint)IHCHOJFOAAJ);
	}

	public void PEHPOAFBEEE(uint IHCHOJFOAAJ, FPMEMJGMAJF PJOEPJLIBJB = null)
	{
		FHPEGJLKPOF fHPEGJLKPOF = new FHPEGJLKPOF();
		fHPEGJLKPOF.BJHIGAPDGBP = IHCHOJFOAAJ;
		HBINEAKOOGO hBINEAKOOGO = KEOHCGODJBM(IHCHOJFOAAJ);
		fHPEGJLKPOF.GNFCOGGNDKE = KEOHCGODJBM(IHCHOJFOAAJ);
		if (IHCHOJFOAAJ == 7 && hBINEAKOOGO.BKENNDJMADP == null)
		{
			hBINEAKOOGO.BKENNDJMADP = new IMJKHGDIEMO();
			hBINEAKOOGO.BKENNDJMADP.JOFKANPGNHN = 43u;
		}
		fHPEGJLKPOF.GNFCOGGNDKE = hBINEAKOOGO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fHPEGJLKPOF, PJOEPJLIBJB);
	}

	public HBINEAKOOGO KEOHCGODJBM(uint IHCHOJFOAAJ)
	{
		if (!CBJGIFBABNL.ContainsKey(IHCHOJFOAAJ))
		{
			CBJGIFBABNL[IHCHOJFOAAJ] = new HBINEAKOOGO();
		}
		return CBJGIFBABNL[IHCHOJFOAAJ];
	}

	private void BMDOFBEBFFI(DBKLALFACGC BPNAMLNEDMJ)
	{
		NJGHKFICDFN = BPNAMLNEDMJ.CNOGGPFOGFB;
	}

	public uint LKHAOEKNNFK(out uint INOOHKKLAAB)
	{
		uint num = Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL();
		INOOHKKLAAB = 0u;
		uint num2 = 0u;
		if (num != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.NHGMELIBPCD.GetDataById(num).BJHIGAPDGBP;
			if (repeatedField != null && HOMJKCMHFCE.LCKCNCHCODK(repeatedField[0], HOMJKCMHFCE.AMIMOHLAOML.SuitGun))
			{
				FKIMCGPHGID dataById = LKPKEOCIFAI.EMFJMALGIBD.GetDataById(repeatedField[0]);
				num2 = dataById.PEFBIDEENCM;
				INOOHKKLAAB = dataById.BCDIJIDJAON;
			}
		}
		if (num2 == 0)
		{
			num2 = 30u;
			INOOHKKLAAB = 102u;
		}
		return num2;
	}

	public void HIEEPMPIBJD()
	{
		Singleton<KIENJEIHOOM>.Instance.IJLOBKNAMBJ();
		CBJGIFBABNL.Clear();
		EPGDJIIPJEK.BKMFHPOLGJC = 0u;
	}

	public void JDFKNJPMCAA(bool CEDIIINDDMP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GOMFCBBNEEC gOMFCBBNEEC = new GOMFCBBNEEC();
		gOMFCBBNEEC.MAAHNFPPCKM = ((!CEDIIINDDMP) ? 1u : 0u);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gOMFCBBNEEC, JJKNCOLEFOO);
	}
}
