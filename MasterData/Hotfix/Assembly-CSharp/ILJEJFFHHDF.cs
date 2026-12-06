using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILJEJFFHHDF
{
	public class IMBENKMNECF
	{
		public int JJDBINEHHEK;

		public int NGNBKGPOOIK;

		public int CMIIOMBDEHC;

		public Transform PPJGFEAOAKE;

		private string GLGCPLNGDLM;

		private Text KFOOIKNOGNE;

		public IMBENKMNECF(int NCBNMLHIEGE, int DLNMMODBIIJ, int FMGBEOFMIDM, Transform NLNGAMAOCKO, string EFBNCCHMFCE)
		{
			JJDBINEHHEK = NCBNMLHIEGE;
			NGNBKGPOOIK = DLNMMODBIIJ;
			CMIIOMBDEHC = FMGBEOFMIDM;
			PPJGFEAOAKE = NLNGAMAOCKO;
			GLGCPLNGDLM = EFBNCCHMFCE;
			KFOOIKNOGNE = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "Text_Num");
		}

		public void NIJCKENBIHJ()
		{
			NGNBKGPOOIK = 0;
			KFOOIKNOGNE.text = NGNBKGPOOIK.ToString();
		}

		public void Update()
		{
			NGNBKGPOOIK++;
			KFOOIKNOGNE.text = NGNBKGPOOIK.ToString();
		}
	}

	[CompilerGenerated]
	private sealed class ELHACPBKLOD
	{
		public int leValue;

		internal bool AJCIPCNJCDM(IMBENKMNECF s)
		{
			return s.JJDBINEHHEK == leValue;
		}

		public ELHACPBKLOD()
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
	private sealed class PMFPOBLPECA
	{
		public int leValue;

		public PMFPOBLPECA()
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

		internal bool DDPAKLKLPCE(IMBENKMNECF s)
		{
			return s.JJDBINEHHEK == leValue;
		}
	}

	private Transform NMLAAJIJKFD;

	private Image MGEDGHNCIAE;

	private Transform IPGIEGONMNF;

	private Transform BKPPDHDDHII;

	private Transform EHFADPFJKBG;

	private Text HMOBMDCNOLG;

	private Text DNJDEAPHCKG;

	private Image OKIBCJPDNPI;

	private long LKJLCHBAMMH;

	private int LMMPEMFIIEI;

	private List<uint> APMDENOKMKP;

	private List<string> FGNDPFEHIOJ;

	private List<IMBENKMNECF> ELDAJDINDGD;

	private Dictionary<uint, int> CGHLOLKOIKH;

	private Transform LMHBJFKDBKB;

	private Transform HPEHIAOAKDC;

	private Transform PDJECJLBDLD;

	private Text OBGGEHIHMLO;

	private Animator IOLNINABNNA;

	private int JJDBINEHHEK;

	private string BHAMMPDABJN = "Icon_SimcombatGold_Rated_0_S";

	private string COPCEHNPBCI = "Icon_MultiDefense_Rated_0";

	private string JOOMOLCBDPB = "Icon_Guild_Rated_1_S";

	private string PKGOMAAHBMJ = "Icon_TargetPractice_Rated_1_S";

	private bool ECACABAAFDJ;

	private bool NJHMCNJPCAI;

	private int CECJHNFPEKF;

	private string[] ODPFLIDEAFC = new string[5] { "Icon_SimcombatGold_Enemy_1", "Icon_SimcombatGold_Enemy_2", "Icon_SimcombatGold_Enemy_3", "Icon_SimcombatGold_Enemy_4", "Icon_SimcombatGold_Enemy_5" };

	private string[] MDIIKKEFPEF = new string[5] { "Icon_Guild_Rated_1_S", "Icon_Guild_Rated_2_S", "Icon_Guild_Rated_3_S", "Icon_Guild_Rated_4_S", "Icon_Guild_Rated_5_S" };

	private string[] MEIJNAFLLLN = new string[5] { "Icon_TargetPractice_Rated_1_S", "Icon_TargetPractice_Rated_2_S", "Icon_TargetPractice_Rated_3_S", "Icon_TargetPractice_Rated_4_S", "Icon_TargetPractice_Rated_5_S" };

	private void FMACPHOOEBB()
	{
		switch ((IPJEBGDPLAL)CECJHNFPEKF)
		{
		case IPJEBGDPLAL.CashStage:
			NIGOFJADNMD();
			break;
		case IPJEBGDPLAL.EventScoreStage:
			NGCPBMMGAKJ();
			break;
		case IPJEBGDPLAL.GuildOutpostStage:
		case IPJEBGDPLAL.GuildBossStage:
			GPEHKFLOEFF();
			EDCPAHMMPKP(null);
			break;
		case IPJEBGDPLAL.StakeScoreStage:
			EDLEDDFNFFC();
			EDCPAHMMPKP(null);
			break;
		case IPJEBGDPLAL.GuildwarBossrushStage:
			EBKDAKFGBOE();
			EDCPAHMMPKP(null);
			break;
		}
	}

	public void HCBMGOFIGLH()
	{
		IOLNINABNNA.Rebind();
	}

	private void ONNMOBDIPCJ(uint IKFDAONOKLM)
	{
		LKJLCHBAMMH = 0L;
		LMMPEMFIIEI = 0;
		APMDENOKMKP = new List<uint>();
		FGNDPFEHIOJ = new List<string>();
		foreach (LMGGHNEBIOA item in LKPKEOCIFAI.CIMOCEBPKIC.GetList())
		{
			if (item.IJHFJNJANJL == IKFDAONOKLM)
			{
				APMDENOKMKP.Add(item.DNFOLBANAFI);
				IBMJMCGFLHG dataById = LKPKEOCIFAI.LJJBKBHPMKF.GetDataById(item.HBAJGBJBAAD);
				FGNDPFEHIOJ.Add(dataById.HEKAPLDLAML);
			}
		}
		if (APMDENOKMKP.Count != 0)
		{
			IEHIOEDNFAH();
			PDJECJLBDLD.gameObject.SetActive(value: true);
			DNJDEAPHCKG.text = "0";
			OBGGEHIHMLO.text = APMDENOKMKP.get_Item(0).ToString();
			OKIBCJPDNPI.sprite = APCFNMEIDEM.LPKLHGMNCMM(COPCEHNPBCI);
		}
	}

	private void GPEHKFLOEFF()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI == null)
		{
			return;
		}
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.Guild.MFLABPHCKND);
		if (dataById != null)
		{
			NMLAAJIJKFD.gameObject.SetActive(value: true);
			APMDENOKMKP = new List<uint>();
			for (int i = 0; i < dataById.CFPDINLKEEA.Length; i++)
			{
				APMDENOKMKP.Add(dataById.CFPDINLKEEA[i]);
			}
			if (APMDENOKMKP.Count != 0)
			{
				IEHIOEDNFAH();
				PDJECJLBDLD.gameObject.SetActive(value: true);
				DNJDEAPHCKG.text = "0";
				OBGGEHIHMLO.text = APMDENOKMKP.get_Item(0).ToString();
				OKIBCJPDNPI.sprite = APCFNMEIDEM.OBCOFMDHLHD(JOOMOLCBDPB);
				CGHLOLKOIKH = new Dictionary<uint, int>();
				ELDAJDINDGD = new List<IMBENKMNECF>();
				EHFADPFJKBG.gameObject.SetActive(value: false);
				BKPPDHDDHII.gameObject.SetActive(value: false);
			}
		}
	}

	private void HBIAGNEBMJD(uint BMCAMKHFFFA)
	{
		LKJLCHBAMMH = 0L;
		LMMPEMFIIEI = 0;
		APMDENOKMKP = new List<uint>();
		FGNDPFEHIOJ = new List<string>();
		LKPKEOCIFAI.KFOALMADJNO.ForcePreLoadAll();
		foreach (NGKADABBKCO item in LKPKEOCIFAI.KFOALMADJNO.GetList())
		{
			if (item.BIHLIIBIOGJ == BMCAMKHFFFA)
			{
				APMDENOKMKP.Add(item.DNFOLBANAFI);
				FGNDPFEHIOJ.Add(item.HEKAPLDLAML);
			}
		}
		if (APMDENOKMKP.Count != 0)
		{
			IEHIOEDNFAH();
			PDJECJLBDLD.gameObject.SetActive(value: true);
			DNJDEAPHCKG.text = "0";
			OBGGEHIHMLO.text = APMDENOKMKP.get_Item(0).ToString();
			OKIBCJPDNPI.sprite = APCFNMEIDEM.PBDECEBAPDE(BHAMMPDABJN);
		}
	}

	private void FPNPPHIPMGF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ECACABAAFDJ = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		if (ECACABAAFDJ && NJHMCNJPCAI)
		{
			IOLNINABNNA.SetTrigger("Refresh");
			NJHMCNJPCAI = false;
		}
	}

	private void NIGOFJADNMD()
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
		if (dataById.JBHBOPPCCAK.Count != 0)
		{
			NMLAAJIJKFD.gameObject.SetActive(value: true);
			KHBOOABEOGJ dataById2 = LKPKEOCIFAI.OPLCJNEJGDI.GetDataById(dataById.JBHBOPPCCAK[0]);
			LKPKEOCIFAI.KFOALMADJNO.GetDataById(dataById.JBHBOPPCCAK[1]);
			GNCIBOGEPMA(dataById2, FNALHCEELGE: false);
			HBIAGNEBMJD(dataById.JBHBOPPCCAK[1]);
		}
	}

	private void EBKDAKFGBOE()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI == null)
		{
			return;
		}
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.GuildwarBossrush.EBMDNLECIFP);
		if (dataById != null)
		{
			NMLAAJIJKFD.gameObject.SetActive(value: true);
			APMDENOKMKP = new List<uint>();
			for (int i = 0; i < dataById.CFPDINLKEEA.Length; i++)
			{
				APMDENOKMKP.Add(dataById.CFPDINLKEEA[i]);
			}
			if (APMDENOKMKP.Count != 0)
			{
				IEHIOEDNFAH();
				PDJECJLBDLD.gameObject.SetActive(value: true);
				DNJDEAPHCKG.text = "0";
				OBGGEHIHMLO.text = APMDENOKMKP.get_Item(0).ToString();
				OKIBCJPDNPI.sprite = APCFNMEIDEM.OBCOFMDHLHD(JOOMOLCBDPB);
				CGHLOLKOIKH = new Dictionary<uint, int>();
				ELDAJDINDGD = new List<IMBENKMNECF>();
				EHFADPFJKBG.gameObject.SetActive(value: false);
				BKPPDHDDHII.gameObject.SetActive(value: false);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101172u, FPNPPHIPMGF);
		Object.Destroy(HPEHIAOAKDC.gameObject);
		HPEHIAOAKDC = null;
	}

	public void EDCPAHMMPKP(MJDGGFCLNLM IOJPEFJHEJM, bool FEFFIGKPGFD = false)
	{
		if (CECJHNFPEKF != 43 && CECJHNFPEKF != 44 && CECJHNFPEKF != 60 && CECJHNFPEKF != 72)
		{
			if (!FEFFIGKPGFD)
			{
				ELHACPBKLOD CS_0024_003C_003E8__locals4 = new ELHACPBKLOD();
				if (!CGHLOLKOIKH.TryGetValue(IOJPEFJHEJM.LCJGEJKPIFD.IHCHOJFOAAJ, out CS_0024_003C_003E8__locals4.leValue))
				{
					return;
				}
				ELDAJDINDGD.Find((IMBENKMNECF s) => s.JJDBINEHHEK == CS_0024_003C_003E8__locals4.leValue)?.Update();
			}
			else
			{
				IDOKMKAAFBL iDOKMKAAFBL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<IDOKMKAAFBL>();
				List<AMPKFGEEPJM> PLDNADKNAIA = global::CBJBMMNFNCJ<List<AMPKFGEEPJM>>.BPNNBLKPKGL();
				iDOKMKAAFBL?.GLKNIPMLGDK(StageSide.Player2, ref PLDNADKNAIA);
				foreach (IMBENKMNECF item in ELDAJDINDGD)
				{
					item.NIJCKENBIHJ();
				}
				foreach (AMPKFGEEPJM item2 in PLDNADKNAIA)
				{
					PMFPOBLPECA CS_0024_003C_003E8__locals5 = new PMFPOBLPECA();
					if (item2 != null && CGHLOLKOIKH.TryGetValue((uint)item2.MCGAGLHLLPG, out CS_0024_003C_003E8__locals5.leValue))
					{
						ELDAJDINDGD.Find((IMBENKMNECF s) => s.JJDBINEHHEK == CS_0024_003C_003E8__locals5.leValue)?.Update();
					}
				}
				global::CBJBMMNFNCJ<List<AMPKFGEEPJM>>.ReleaseGlobal(PLDNADKNAIA);
			}
		}
		long num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		int num2 = 0;
		int num3 = -1;
		for (int num4 = 0; num4 < APMDENOKMKP.Count; num4++)
		{
			if (num >= APMDENOKMKP.get_Item(num4))
			{
				num3 = num4;
				num2 = num4 + 1;
			}
		}
		if (num2 != JJDBINEHHEK && !FEFFIGKPGFD)
		{
			if (ECACABAAFDJ)
			{
				IOLNINABNNA.SetTrigger("Refresh");
				NJHMCNJPCAI = false;
			}
			else
			{
				NJHMCNJPCAI = true;
			}
		}
		JJDBINEHHEK = num2;
		if (num3 >= 0)
		{
			PDJECJLBDLD.gameObject.SetActive(value: true);
			DNJDEAPHCKG.text = num.ToString();
			OBGGEHIHMLO.text = APMDENOKMKP.get_Item((num3 + 1 <= APMDENOKMKP.Count - 1) ? (num3 + 1) : 0).ToString();
			if (CECJHNFPEKF == 20)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.PBDECEBAPDE(FGNDPFEHIOJ.get_Item(num3));
			}
			else if (CECJHNFPEKF == 53)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.LPKLHGMNCMM(FGNDPFEHIOJ.get_Item(num3));
			}
			else if (CECJHNFPEKF == 44 || CECJHNFPEKF == 43 || CECJHNFPEKF == 72)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.OBCOFMDHLHD(MDIIKKEFPEF[Mathf.Min(num3 + 1, MDIIKKEFPEF.Length - 1)]);
			}
			else if (CECJHNFPEKF == 60)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.HIBECGBMDFN(MEIJNAFLLLN[Mathf.Min(num3 + 1, MEIJNAFLLLN.Length - 1)]);
			}
		}
		else
		{
			PDJECJLBDLD.gameObject.SetActive(value: true);
			DNJDEAPHCKG.text = num.ToString();
			OBGGEHIHMLO.text = APMDENOKMKP.get_Item(0).ToString();
		}
		if (num3 == APMDENOKMKP.Count - 1)
		{
			PDJECJLBDLD.gameObject.SetActive(value: false);
			DNJDEAPHCKG.text = num.ToString();
			if (CECJHNFPEKF == 20)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.PBDECEBAPDE(FGNDPFEHIOJ.get_Item(num3));
			}
			else if (CECJHNFPEKF == 53)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.LPKLHGMNCMM(FGNDPFEHIOJ.get_Item(num3));
			}
			else if (CECJHNFPEKF == 44 || CECJHNFPEKF == 43 || CECJHNFPEKF == 72)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.OBCOFMDHLHD(MDIIKKEFPEF[Mathf.Min(num3 + 1, MDIIKKEFPEF.Length - 1)]);
			}
			else if (CECJHNFPEKF == 60)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.HIBECGBMDFN(MEIJNAFLLLN[Mathf.Min(num3 + 1, MEIJNAFLLLN.Length - 1)]);
			}
		}
	}

	public ILJEJFFHHDF(bool FNALHCEELGE, Transform KMJIHGABOMM, int FHHHHHIMABG)
	{
		HPEHIAOAKDC = KMJIHGABOMM;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		NMLAAJIJKFD = component.GMBACJEEACH<Transform>("m_GrpScore");
		MGEDGHNCIAE = component.GMBACJEEACH<Image>("m_ScoreIcon");
		IPGIEGONMNF = component.GMBACJEEACH<Transform>("m_GrpEnemyScore");
		BKPPDHDDHII = component.GMBACJEEACH<Transform>("m_GrpEnemyNum");
		EHFADPFJKBG = component.GMBACJEEACH<Transform>("m_GrpEnemyNumEm");
		HMOBMDCNOLG = component.GMBACJEEACH<Text>("m_GrpScoreText");
		DNJDEAPHCKG = component.GMBACJEEACH<Text>("m_GrpScoreTextNum");
		OKIBCJPDNPI = component.GMBACJEEACH<Image>("m_Icon");
		LMHBJFKDBKB = component.GMBACJEEACH<Transform>("m_GrpEnemy");
		PDJECJLBDLD = component.GMBACJEEACH<Transform>("m_LayOut");
		OBGGEHIHMLO = component.GMBACJEEACH<Text>("m_TextAllScore");
		IOLNINABNNA = component.GMBACJEEACH<Animator>("m_Animator");
		LMHBJFKDBKB.gameObject.SetActive(value: false);
		JJDBINEHHEK = 0;
		ECACABAAFDJ = true;
		NJHMCNJPCAI = false;
		CECJHNFPEKF = FHHHHHIMABG;
		Singleton<MessageSystemEx>.Instance.AddListener(101172u, FPNPPHIPMGF);
		if (FNALHCEELGE)
		{
			BPIGNNOPBEM();
		}
		else
		{
			FMACPHOOEBB();
		}
	}

	private void NGCPBMMGAKJ()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is IOPFGAFMMPO iOPFGAFMMPO)
		{
			KANPPIMFNGK dataById = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(iOPFGAFMMPO.NNBEKCIJEKK);
			uint num = dataById.LIBLKGEACBI;
			BEFANNEEEME dataById2 = LKPKEOCIFAI.ICLIMAPLMGB.GetDataById(num);
			NMLAAJIJKFD.gameObject.SetActive(value: true);
			CEOKKCKOAGD(dataById2, FNALHCEELGE: false);
			ONNMOBDIPCJ(dataById.NLDIEBOKMDP);
		}
	}

	public string HCIEDLOPBAJ(int JJDBINEHHEK, bool FNALHCEELGE, int PLBJLNMMDCI = 0)
	{
		string result = string.Empty;
		switch (JJDBINEHHEK)
		{
		case 1:
			result = ((!FNALHCEELGE) ? HOMJKCMHFCE.OEFJKLGKDEC(103143) : HOMJKCMHFCE.OEFJKLGKDEC(103143));
			break;
		case 2:
			result = ((!FNALHCEELGE) ? HOMJKCMHFCE.OEFJKLGKDEC(103142) : HOMJKCMHFCE.OEFJKLGKDEC(103142));
			break;
		case 3:
			result = ((!FNALHCEELGE) ? HOMJKCMHFCE.OEFJKLGKDEC(103141) : HOMJKCMHFCE.OEFJKLGKDEC(103141));
			break;
		case 4:
			result = ((!FNALHCEELGE) ? HOMJKCMHFCE.OEFJKLGKDEC(103140) : HOMJKCMHFCE.OEFJKLGKDEC(103140));
			break;
		case 5:
			result = ((!FNALHCEELGE) ? HOMJKCMHFCE.OEFJKLGKDEC(103139) : HOMJKCMHFCE.OEFJKLGKDEC(103139));
			break;
		}
		return result;
	}

	private void BPIGNNOPBEM()
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
		if (dataById.JBHBOPPCCAK.Count != 0)
		{
			KHBOOABEOGJ dataById2 = LKPKEOCIFAI.OPLCJNEJGDI.GetDataById(dataById.JBHBOPPCCAK[0]);
			NMLAAJIJKFD.gameObject.SetActive(value: false);
			GNCIBOGEPMA(dataById2, FNALHCEELGE: true);
		}
	}

	private void GNCIBOGEPMA(KHBOOABEOGJ DMLAAAJAFLL, bool FNALHCEELGE)
	{
		CGHLOLKOIKH = new Dictionary<uint, int>();
		ELDAJDINDGD = new List<IMBENKMNECF>();
		EHFADPFJKBG.gameObject.SetActive(value: false);
		BKPPDHDDHII.gameObject.SetActive(value: false);
		int JFDBEBMJNEE = 0;
		JAMJPIILIGA(DMLAAAJAFLL.LBAMLKGMGGD, 5, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.JIDIPGMLNNM, 4, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.ANFBEELJJLL, 3, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.FGJPLGAPHDM, 2, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.CEOICIIJGNG, 1, ref JFDBEBMJNEE, FNALHCEELGE);
	}

	private void IEHIOEDNFAH()
	{
		if (FGNDPFEHIOJ == null)
		{
			return;
		}
		for (int i = 1; i < APMDENOKMKP.Count; i++)
		{
			uint num = APMDENOKMKP.get_Item(i);
			string value = FGNDPFEHIOJ.get_Item(i);
			int num2 = i;
			while (num2 > 0 && APMDENOKMKP.get_Item(num2 - 1) >= num)
			{
				APMDENOKMKP.set_Item(num2, APMDENOKMKP.get_Item(num2 - 1));
				FGNDPFEHIOJ.set_Item(num2, FGNDPFEHIOJ.get_Item(num2 - 1));
				num2--;
			}
			APMDENOKMKP.set_Item(num2, num);
			FGNDPFEHIOJ.set_Item(num2, value);
		}
	}

	private void JAMJPIILIGA(string IADPPFAFLEM, int JJDBINEHHEK, ref int JFDBEBMJNEE, bool FNALHCEELGE)
	{
		if (string.IsNullOrEmpty(IADPPFAFLEM))
		{
			return;
		}
		GameObject gameObject = null;
		Transform transform = (FNALHCEELGE ? EHFADPFJKBG : BKPPDHDDHII);
		string text = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[1];
		string[] array = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		foreach (string text2 in array)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				CGHLOLKOIKH.Add(uint.Parse(text2), JJDBINEHHEK);
			}
		}
		gameObject = ((JFDBEBMJNEE <= 0) ? transform.gameObject : Object.Instantiate(transform.gameObject, transform.parent, worldPositionStays: true));
		LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
		Text text3 = component.GMBACJEEACH<Text>("Text");
		Text text4 = component.GMBACJEEACH<Text>("Text_Num");
		component.GMBACJEEACH<Transform>("GrpIcon");
		component.GMBACJEEACH<Image>("Icon_Rated").sprite = APCFNMEIDEM.PBDECEBAPDE(ODPFLIDEAFC[JJDBINEHHEK - 1]);
		string text5 = HCIEDLOPBAJ(JJDBINEHHEK, FNALHCEELGE);
		if (FNALHCEELGE)
		{
			text3.text = text5;
			text4.text = text;
		}
		else
		{
			text3.text = text;
			text4.text = "0";
		}
		JFDBEBMJNEE++;
		gameObject.gameObject.SetActive(value: true);
		ELDAJDINDGD.Add(new IMBENKMNECF(JJDBINEHHEK, 0, int.Parse(text), gameObject.transform, text5));
	}

	public void CIAEDPEJOJI(int IHCHOJFOAAJ)
	{
		IOLNINABNNA.SetTrigger(IHCHOJFOAAJ);
	}

	private void CEOKKCKOAGD(BEFANNEEEME DMLAAAJAFLL, bool FNALHCEELGE)
	{
		CGHLOLKOIKH = new Dictionary<uint, int>();
		ELDAJDINDGD = new List<IMBENKMNECF>();
		EHFADPFJKBG.gameObject.SetActive(value: false);
		BKPPDHDDHII.gameObject.SetActive(value: false);
		int JFDBEBMJNEE = 0;
		JAMJPIILIGA(DMLAAAJAFLL.LBAMLKGMGGD, 5, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.JIDIPGMLNNM, 4, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.ANFBEELJJLL, 3, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.FGJPLGAPHDM, 2, ref JFDBEBMJNEE, FNALHCEELGE);
		JAMJPIILIGA(DMLAAAJAFLL.CEOICIIJGNG, 1, ref JFDBEBMJNEE, FNALHCEELGE);
	}

	private void EDLEDDFNFFC()
	{
		FHBBKBEFOKC dataById = LKPKEOCIFAI.LDJCMOIHKFN.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
		if (dataById != null)
		{
			NMLAAJIJKFD.gameObject.SetActive(value: true);
			APMDENOKMKP = new List<uint>();
			for (int i = 0; i < dataById.CFPDINLKEEA.Length; i++)
			{
				APMDENOKMKP.Add(dataById.CFPDINLKEEA[i]);
			}
			if (APMDENOKMKP.Count != 0)
			{
				IEHIOEDNFAH();
				PDJECJLBDLD.gameObject.SetActive(value: true);
				DNJDEAPHCKG.text = "0";
				OBGGEHIHMLO.text = APMDENOKMKP.get_Item(0).ToString();
				OKIBCJPDNPI.sprite = APCFNMEIDEM.HIBECGBMDFN(PKGOMAAHBMJ);
				CGHLOLKOIKH = new Dictionary<uint, int>();
				ELDAJDINDGD = new List<IMBENKMNECF>();
				EHFADPFJKBG.gameObject.SetActive(value: false);
				BKPPDHDDHII.gameObject.SetActive(value: false);
				IPGIEGONMNF.gameObject.SetActive(value: false);
			}
		}
	}
}
