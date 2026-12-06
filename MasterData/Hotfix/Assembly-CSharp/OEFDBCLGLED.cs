using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class OEFDBCLGLED : Singleton<OEFDBCLGLED>
{
	public class KLAAHBNOAJK
	{
		public string NOAPMNDAIFC = "";

		public string OHCMJGLHEMP = "";

		public int BJMGBONAAKH = 150;

		public int MOECLEBHDGD = 150;

		public bool OEABFKCPPBL = true;
	}

	public class JCHHEIABHIN
	{
		public uint GICFPAGICGE;

		public uint CPNDFIDKOMJ;

		public uint HCBPPNMEPIP;

		public JCHHEIABHIN()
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

	public enum IPEKGHGAOFF
	{
		None,
		Unlocked,
		TimeLocked
	}

	private Dictionary<uint, KLAAHBNOAJK> KNPFMHHOIML = new Dictionary<uint, KLAAHBNOAJK>
	{
		{
			101u,
			new KLAAHBNOAJK
			{
				NOAPMNDAIFC = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Platform/Img_PlatformEnter_Pic1.png",
				OHCMJGLHEMP = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Platform/Img_PlatformEnter_Pic2.png",
				BJMGBONAAKH = 150,
				MOECLEBHDGD = 200,
				OEABFKCPPBL = true
			}
		},
		{
			102u,
			new KLAAHBNOAJK
			{
				NOAPMNDAIFC = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Platform/Img_PlatformEnter_Pic3.png",
				OHCMJGLHEMP = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Platform/Img_PlatformEnter_Pic4.png",
				BJMGBONAAKH = 70,
				MOECLEBHDGD = 240,
				OEABFKCPPBL = true
			}
		}
	};

	public static uint APFFOOCALJD = 101u;

	private uint KJKIJKKKNGC;

	[CompilerGenerated]
	private uint HPGADMFBCFA__BackingField;

	private PIAHKIGFFHI BJGBJENNIAN;

	private int GJEHPHGFFOO;

	public KCGABDGICPG ECEGOJBKBFG;

	public MFNFLIEADHP CGFGGIAPPFC;

	public DALANANJKPD PPHJINKHGMM;

	public FIIHKPPPKLA KNPGPGKIGOM;

	[CompilerGenerated]
	private long BJNLFKHADJP__BackingField;

	[CompilerGenerated]
	private long BGOIBAODMNH__BackingField;

	private Dictionary<uint, JCHHEIABHIN> IOELGMHGPOG = new Dictionary<uint, JCHHEIABHIN>();

	public uint FHIJJKLFAHG => KJKIJKKKNGC;

	public uint HADLJHNHFNC
	{
		[CompilerGenerated]
		get
		{
			return HPGADMFBCFA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPGADMFBCFA__BackingField = value;
		}
	}

	public long NILKLGIPNMI
	{
		[CompilerGenerated]
		get
		{
			return BJNLFKHADJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJNLFKHADJP__BackingField = value;
		}
	}

	public long DFENLGALDEA
	{
		[CompilerGenerated]
		get
		{
			return BGOIBAODMNH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BGOIBAODMNH__BackingField = value;
		}
	}

	public string IODLLKNFMCN()
	{
		if (KNPFMHHOIML.TryGetValue(APFFOOCALJD, out var value))
		{
			return value.NOAPMNDAIFC;
		}
		return "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Platform/Img_PlatformEnter_Pic1.png";
	}

	public void ICECJHFBGOH(uint KJCIKGFCDEP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!GEBDBPNBOKH())
		{
			DACIMHJKPEK dACIMHJKPEK = new DACIMHJKPEK();
			dACIMHJKPEK.FHIJJKLFAHG = FHIJJKLFAHG;
			dACIMHJKPEK.HGECGHMPGJA = 28001u;
			dACIMHJKPEK.GICFPAGICGE = KJCIKGFCDEP;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dACIMHJKPEK, JJKNCOLEFOO);
		}
	}

	public int DFGEENGGLJM()
	{
		if (KNPFMHHOIML.TryGetValue(APFFOOCALJD, out var value))
		{
			return value.BJMGBONAAKH;
		}
		return 150;
	}

	public int GFFCGMAJIFO()
	{
		if (KNPFMHHOIML.TryGetValue(APFFOOCALJD, out var value))
		{
			return value.MOECLEBHDGD;
		}
		return 150;
	}

	public bool OPFAIHIOACK()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DIDILNELPKD.GetDataById(APFFOOCALJD).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Iwanna, repeatedField[i]) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public void LGHAJOBKAHJ(uint KJCIKGFCDEP, uint MKLGCENPBKL, uint IMAICEODEPA, uint OIECIDLIGLF, GLEEELENEEF PLDNADKNAIA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!GEBDBPNBOKH())
		{
			GNIEOEBLNPD gNIEOEBLNPD = new GNIEOEBLNPD();
			gNIEOEBLNPD.FHIJJKLFAHG = FHIJJKLFAHG;
			gNIEOEBLNPD.HGECGHMPGJA = 28001u;
			gNIEOEBLNPD.GICFPAGICGE = KJCIKGFCDEP;
			gNIEOEBLNPD.FHGFCABIMMN = MKLGCENPBKL;
			gNIEOEBLNPD.DGIHHMGPIGH = new GNIEOEBLNPD.LFGLPOBHNFJ.IOMGHGMIINH();
			gNIEOEBLNPD.DGIHHMGPIGH.CPNDFIDKOMJ = IMAICEODEPA;
			gNIEOEBLNPD.DGIHHMGPIGH.KMJFHKHIHJC = PLDNADKNAIA;
			gNIEOEBLNPD.DGIHHMGPIGH.HCBPPNMEPIP = OIECIDLIGLF;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gNIEOEBLNPD, JJKNCOLEFOO);
		}
	}

	private bool FJECMAHGOEK(int JFDBEBMJNEE)
	{
		if ((GJEHPHGFFOO & (1 << JFDBEBMJNEE)) > 0)
		{
			return false;
		}
		return true;
	}

	public void ENLBJBOLDEJ(uint PAPNJOHELJJ)
	{
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(PAPNJOHELJJ);
		if (dataById != null && FJECMAHGOEK((int)dataById.GLFKENBOMFA))
		{
			PGOKFNAFHJO((int)dataById.GLFKENBOMFA);
			FODMIHOEEBF fODMIHOEEBF = new FODMIHOEEBF();
			fODMIHOEEBF.FHIJJKLFAHG = FHIJJKLFAHG;
			fODMIHOEEBF.HGECGHMPGJA = 28001u;
			fODMIHOEEBF.JKHJNHMFCIF = new HNEKAGAMDAH();
			fODMIHOEEBF.JKHJNHMFCIF.GICFPAGICGE = PAPNJOHELJJ;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fODMIHOEEBF);
		}
	}

	public uint PMHAPIHCIMF(uint NAJIIMOICOE)
	{
		if (IOELGMHGPOG.TryGetValue(NAJIIMOICOE, out var value))
		{
			return value.HCBPPNMEPIP;
		}
		return 0u;
	}

	public void DGBFDBMLKGO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EJNKCOBINJP eJNKCOBINJP = new EJNKCOBINJP();
		eJNKCOBINJP.FHIJJKLFAHG = FHIJJKLFAHG;
		eJNKCOBINJP.HGECGHMPGJA = 28001u;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJNKCOBINJP, JJKNCOLEFOO);
	}

	public string AKAAIBFPFHJ()
	{
		if (KNPFMHHOIML.TryGetValue(APFFOOCALJD, out var value))
		{
			return value.OHCMJGLHEMP;
		}
		return "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Platform/Img_PlatformEnter_Pic2.png";
	}

	private void NPMBDPEPEGC(int JFDBEBMJNEE)
	{
		GJEHPHGFFOO = 0;
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KJMMGIAKGMG>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, KNIPMOPIGJL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LLHAMHOIJGJ>(AFKDMDMGOAJ.MsgScThemeMiniGameStart, ONJPECEHLIF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PPIFEDELPAI>(AFKDMDMGOAJ.MsgScThemeMiniGameFinish, GHBHJJDPNPH);
	}

	private void KNIPMOPIGJL(KJMMGIAKGMG FJIJPJEHALB)
	{
		if (FJIJPJEHALB.HGECGHMPGJA != 28001)
		{
			return;
		}
		KJKIJKKKNGC = FJIJPJEHALB.FHIJJKLFAHG;
		BJGBJENNIAN = FJIJPJEHALB.MJFIOCHAODO;
		IOELGMHGPOG.Clear();
		foreach (KeyValuePair<uint, PMFGKPGPIIP> item in BJGBJENNIAN.NAFMLNDGLNP)
		{
			JCHHEIABHIN jCHHEIABHIN = new JCHHEIABHIN();
			jCHHEIABHIN.GICFPAGICGE = item.Key;
			jCHHEIABHIN.CPNDFIDKOMJ = item.Value.CPNDFIDKOMJ;
			jCHHEIABHIN.HCBPPNMEPIP = item.Value.HCBPPNMEPIP;
			IOELGMHGPOG.Add(item.Key, jCHHEIABHIN);
		}
		GJEHPHGFFOO = (int)FJIJPJEHALB.MJFIOCHAODO.MLAIKCAKFIF;
	}

	public bool LDCJGLCDCBL(uint PAPNJOHELJJ)
	{
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return false;
		}
		return FJECMAHGOEK((int)dataById.GLFKENBOMFA);
	}

	public uint DKJFOEJEANH(uint NAJIIMOICOE)
	{
		if (IOELGMHGPOG.TryGetValue(NAJIIMOICOE, out var value))
		{
			return value.CPNDFIDKOMJ;
		}
		return 0u;
	}

	public void KHKBLAPHDOF(uint LCHBIFICKIB, uint BBADBPKMNDA)
	{
		KJKIJKKKNGC = LCHBIFICKIB;
		HADLJHNHFNC = BBADBPKMNDA;
		DGBFDBMLKGO();
		ECEGOJBKBFG = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(FHIJJKLFAHG);
		if (ECEGOJBKBFG == null)
		{
			return;
		}
		PPHJINKHGMM = Singleton<MGAKAMGODCN>.Instance.GGIPCNNLFNO(ECEGOJBKBFG.IHCHOJFOAAJ);
		CGFGGIAPPFC = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(ECEGOJBKBFG.FNFIJGALEAC);
		if (CGFGGIAPPFC == null)
		{
			return;
		}
		CGFGGIAPPFC.IHKPHLFBMKJ.TryGetValue(28001u, out var value);
		APFFOOCALJD = value;
		foreach (KeyValuePair<uint, uint> item in CGFGGIAPPFC.HOADMGEFGNP)
		{
			if (item.Key.Equals(28001u))
			{
				KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item.Value);
				NILKLGIPNMI = KNPGPGKIGOM.INGKKACELNO;
				DFENLGALDEA = KNPGPGKIGOM.ONICPOLHFEP;
				break;
			}
		}
	}

	public uint EDKFAIALGNC()
	{
		uint num = 0u;
		foreach (KeyValuePair<uint, JCHHEIABHIN> item in IOELGMHGPOG)
		{
			num += item.Value.CPNDFIDKOMJ;
		}
		return num;
	}

	public bool GEBDBPNBOKH()
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > DFENLGALDEA)
		{
			MessageBox.ShowTopMessageBox(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(272001), null, (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, -100, showCancelButton: false);
			return true;
		}
		return false;
	}

	public void HIEEPMPIBJD()
	{
		IOELGMHGPOG.Clear();
	}

	private void GHBHJJDPNPH(PPIFEDELPAI FJIJPJEHALB)
	{
		if (FJIJPJEHALB.HGECGHMPGJA == 28001)
		{
			if (IOELGMHGPOG.TryGetValue(FJIJPJEHALB.GICFPAGICGE, out var value))
			{
				value.CPNDFIDKOMJ = (uint)Math.Max((int)value.CPNDFIDKOMJ, (int)FJIJPJEHALB.DGIHHMGPIGH.CPNDFIDKOMJ);
				value.HCBPPNMEPIP = FJIJPJEHALB.DGIHHMGPIGH.HCBPPNMEPIP;
				return;
			}
			JCHHEIABHIN jCHHEIABHIN = new JCHHEIABHIN();
			jCHHEIABHIN.GICFPAGICGE = FJIJPJEHALB.GICFPAGICGE;
			jCHHEIABHIN.CPNDFIDKOMJ = FJIJPJEHALB.DGIHHMGPIGH.CPNDFIDKOMJ;
			jCHHEIABHIN.HCBPPNMEPIP = FJIJPJEHALB.DGIHHMGPIGH.HCBPPNMEPIP;
			IOELGMHGPOG.Add(FJIJPJEHALB.GICFPAGICGE, jCHHEIABHIN);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KJMMGIAKGMG>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, KNIPMOPIGJL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLHAMHOIJGJ>(AFKDMDMGOAJ.MsgScThemeMiniGameStart, ONJPECEHLIF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PPIFEDELPAI>(AFKDMDMGOAJ.MsgScThemeMiniGameFinish, GHBHJJDPNPH);
	}

	private void PGOKFNAFHJO(int JFDBEBMJNEE)
	{
		GJEHPHGFFOO |= 1 << JFDBEBMJNEE;
	}

	public bool OEABFKCPPBL()
	{
		if (KNPFMHHOIML.TryGetValue(APFFOOCALJD, out var value))
		{
			return value.OEABFKCPPBL;
		}
		return true;
	}

	private void ONJPECEHLIF(LLHAMHOIJGJ FJIJPJEHALB)
	{
		_ = FJIJPJEHALB.HGECGHMPGJA;
		_ = 28001;
	}

	public bool ONPFDBNLCIB()
	{
		LLOALFCNDHD dataById = LKPKEOCIFAI.KJJPPHEDOJL.GetDataById(APFFOOCALJD);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.GICFPAGICGE)
		{
			if (MMEBNDACJAJ(item) != IPEKGHGAOFF.TimeLocked && LDCJGLCDCBL(item))
			{
				return true;
			}
		}
		return false;
	}

	public IPEKGHGAOFF MMEBNDACJAJ(uint NAJIIMOICOE)
	{
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(NAJIIMOICOE);
		long num = NILKLGIPNMI + dataById.AONOBFFFPFK;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			return IPEKGHGAOFF.TimeLocked;
		}
		return IPEKGHGAOFF.Unlocked;
	}
}
