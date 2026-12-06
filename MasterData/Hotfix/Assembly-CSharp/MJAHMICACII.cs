using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MJAHMICACII : EHKDLBMHLFP
{
	[CompilerGenerated]
	private sealed class AMCENFHACDD
	{
		public MJAHMICACII _003C_003E4__this;

		public uint subClassId;

		public int topTabIndex;

		public FPMEMJGMAJF _003C_003E9__2;

		public AMCENFHACDD()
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

		internal void LFCDDHAFPBD(GameObject o)
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<BNCAOIBMLMO>.Instance.NFDAIFGDNPE(_003C_003E4__this.JDELLKJPCJH, subClassId, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					_003C_003E4__this.ANNFPJDOMFP(topTabIndex, KEDFDDOOCCE: true);
					if (_003C_003E4__this.MCCMMBCDOJD >= 0 && _003C_003E4__this.MCCMMBCDOJD < _003C_003E4__this.HGKJJODBDFJ.Count)
					{
						_003C_003E4__this.HGKJJODBDFJ.get_Item(_003C_003E4__this.MCCMMBCDOJD)?.MAIFJPCNBGP();
						_003C_003E4__this.HGKJJODBDFJ.get_Item(_003C_003E4__this.MCCMMBCDOJD)?.DAICJNFOHJJ();
					}
					if (_003C_003E4__this.FPEJHIDENGI >= 0 && _003C_003E4__this.FPEJHIDENGI < _003C_003E4__this.OHMKDEACBJP.Count)
					{
						_003C_003E4__this.OHMKDEACBJP.get_Item(_003C_003E4__this.FPEJHIDENGI)?.MAIFJPCNBGP();
						_003C_003E4__this.OHMKDEACBJP.get_Item(_003C_003E4__this.FPEJHIDENGI)?.DAICJNFOHJJ();
					}
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Amo3D");
				}
			});
		}

		internal int NECJNEGIOJA(uint a, uint b)
		{
			bool flag = Singleton<BNCAOIBMLMO>.Instance.CMAFFHBPGBL(_003C_003E4__this.JDELLKJPCJH, subClassId, a);
			bool flag2 = Singleton<BNCAOIBMLMO>.Instance.CMAFFHBPGBL(_003C_003E4__this.JDELLKJPCJH, subClassId, b);
			if (flag != flag2)
			{
				if (!flag)
				{
					return -1;
				}
				return 1;
			}
			return a.CompareTo(b);
		}

		internal void DCOEHDEEINI(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				_003C_003E4__this.ANNFPJDOMFP(topTabIndex, KEDFDDOOCCE: true);
				if (_003C_003E4__this.MCCMMBCDOJD >= 0 && _003C_003E4__this.MCCMMBCDOJD < _003C_003E4__this.HGKJJODBDFJ.Count)
				{
					_003C_003E4__this.HGKJJODBDFJ.get_Item(_003C_003E4__this.MCCMMBCDOJD)?.MAIFJPCNBGP();
					_003C_003E4__this.HGKJJODBDFJ.get_Item(_003C_003E4__this.MCCMMBCDOJD)?.DAICJNFOHJJ();
				}
				if (_003C_003E4__this.FPEJHIDENGI >= 0 && _003C_003E4__this.FPEJHIDENGI < _003C_003E4__this.OHMKDEACBJP.Count)
				{
					_003C_003E4__this.OHMKDEACBJP.get_Item(_003C_003E4__this.FPEJHIDENGI)?.MAIFJPCNBGP();
					_003C_003E4__this.OHMKDEACBJP.get_Item(_003C_003E4__this.FPEJHIDENGI)?.DAICJNFOHJJ();
				}
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Amo3D");
			}
		}
	}

	private long ONKALIGICOJ;

	private uint JDELLKJPCJH;

	private List<BNCAOIBMLMO.JIEGCODFJCK> MOIIIMGLFNP;

	private int MCCMMBCDOJD;

	private int FPEJHIDENGI;

	private uint IBFLECDAGCG;

	private bool FJJCJJICONG;

	private List<FDIAMBCNNBD> HGKJJODBDFJ = new List<FDIAMBCNNBD>();

	private List<CKADJCAPCAH> OHMKDEACBJP = new List<CKADJCAPCAH>();

	private List<PGPKDHJCKAI> GOFEHDHDGLO = new List<PGPKDHJCKAI>();

	private List<MJHJCPICCOD> HKKLAHLPFAD = new List<MJHJCPICCOD>();

	private bool LBILIMEHOBG = true;

	private uint HMLCNEAJDIL;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LLPGKNLCPBO;

	private Text MNPGFBDPMJC;

	private Image JLAOPHIJGLJ;

	private Animator IIELBLPBLKC;

	private SuperGridScrollerController LIPALFIGGCF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Text EANMNJCIKNF;

	private ScrollRect CAIECOMPLCA;

	private RectTransform ECLICBCMDPP;

	private ScrollListChild MLJPFJFFIIA;

	private RectTransform PFFIJMGJFGA;

	private RectTransform DLKGNKNFGEA;

	private Text PCDAIGGMDHP;

	private GFButton GGMOOAPGDEF;

	private Image PECOHJBOCGA;

	private GFButton HHLCCPMCHCB;

	private RectTransform MDJMMBLOMJP;

	private ScrollListChild PCIDMFNEHIK;

	private RectTransform ICDAFGICMDK;

	private Text KLKEHLCDIKL;

	private Animator NADHCNCKMFF;

	private Text ODBKPPCJABF;

	private ScrollListChild KOONNJEEBHM;

	private GFButton JLOHJEDCHKD;

	private Text IDHMELABGFL;

	private RectTransform MJNOBEOGFMI;

	private RectTransform HKDKPBAIKGF;

	private GFButton EAJPPABOJLF;

	private Text NDJOBBCDPPB;

	private Image CHDGNMLDOAP;

	private RectTransform KDIEBDMIPNC;

	private Image KNGEOLAIADA;

	private Image FONCMLOMEIN;

	private Image FBKJPHGGHNN;

	private RectTransform BANMAPIFICH;

	private RectTransform OGBADFKKNLF;

	private GFButton MDGCGDLGHFA;

	private RectTransform FDPOMPBOMFI;

	public bool BFBPFNKCGJA
	{
		get
		{
			if (IBFLECDAGCG != 0)
			{
				return !FJJCJJICONG;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private void MFADJAPJDID()
	{
		PMFPKGHKKNI(null);
	}

	protected override void LKOLLIOIEBI()
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= HMLCNEAJDIL)
		{
			return;
		}
		GJPABEIAIBC();
		foreach (FDIAMBCNNBD item in HGKJJODBDFJ)
		{
			item?.LKOLLIOIEBI();
		}
	}

	protected override void FALCDMCOLAO()
	{
		foreach (FDIAMBCNNBD item in HGKJJODBDFJ)
		{
			item?.MHEEICBDOEE();
		}
		HGKJJODBDFJ.Clear();
		foreach (CKADJCAPCAH item2 in OHMKDEACBJP)
		{
			item2?.MHEEICBDOEE();
		}
		OHMKDEACBJP.Clear();
		foreach (PGPKDHJCKAI item3 in GOFEHDHDGLO)
		{
			item3?.MHEEICBDOEE();
		}
		GOFEHDHDGLO.Clear();
		foreach (MJHJCPICCOD item4 in HKKLAHLPFAD)
		{
			item4?.MHEEICBDOEE();
		}
		HKKLAHLPFAD.Clear();
		LIPALFIGGCF.NBMOCKPCHGI();
		BNCAOIBMLMO.HKENFKGKKMM(JDELLKJPCJH);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Amo3D");
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
	}

	private void HAFFAJPDMJM(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE <= HGKJJODBDFJ.Count - 1)
		{
			if (MCCMMBCDOJD >= 0 && MCCMMBCDOJD < HGKJJODBDFJ.Count)
			{
				HGKJJODBDFJ.get_Item(MCCMMBCDOJD).GHFBIPNAGJM(NMBFAHLNFFF: true);
			}
			MCCMMBCDOJD = JFDBEBMJNEE;
			HGKJJODBDFJ.get_Item(JFDBEBMJNEE).GHFBIPNAGJM(NMBFAHLNFFF: false);
			HKPLOGHKBNM(JFDBEBMJNEE);
		}
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		FDIAMBCNNBD fDIAMBCNNBD = new FDIAMBCNNBD(BPNAMLNEDMJ.transform);
		HGKJJODBDFJ.Add(fDIAMBCNNBD);
		BPNAMLNEDMJ.DMLAAAJAFLL = fDIAMBCNNBD;
	}

	private void HKPLOGHKBNM(int PPINCGNAMPM)
	{
		FPEJHIDENGI = 0;
		if (PPINCGNAMPM < 0 || PPINCGNAMPM > MOIIIMGLFNP.Count - 1)
		{
			return;
		}
		foreach (CKADJCAPCAH item in OHMKDEACBJP)
		{
			item?.MHEEICBDOEE();
		}
		OHMKDEACBJP.Clear();
		BNCAOIBMLMO.JIEGCODFJCK jIEGCODFJCK = MOIIIMGLFNP.get_Item(PPINCGNAMPM);
		for (int i = 0; i < jIEGCODFJCK.JBMMCODIEGF.Count; i++)
		{
			DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(jIEGCODFJCK.JBMMCODIEGF.get_Item(i));
			if (dataById != null)
			{
				CKADJCAPCAH cKADJCAPCAH = new CKADJCAPCAH(MLJPFJFFIIA.GHHMGPGKEBD());
				cKADJCAPCAH.PKBKGFGNFBL(dataById.IHCHOJFOAAJ, i, ANNFPJDOMFP, JDELLKJPCJH);
				OHMKDEACBJP.Add(cKADJCAPCAH);
			}
		}
		LKPKEOCIFAI.OKJEICMMHNM.GetDataById(jIEGCODFJCK.JBMMCODIEGF.get_Item(0));
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(jIEGCODFJCK.GLMHFKJLMDP);
		MAALHDENBAG dataById3 = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(JDELLKJPCJH);
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.CEDEKFNOHFJ(dataById2.FKDGELDHGHP);
		CHDGNMLDOAP.sprite = APCFNMEIDEM.CEDEKFNOHFJ(dataById2.FKDGELDHGHP);
		if (dataById3 != null)
		{
			string arg = dataById3.JPAOADCNIAN;
			string cLPIBAHMDDP = $"Activity/AmoWish/{arg}/Img_3DAmoWishActivity_Num{PPINCGNAMPM + 1}";
			KNGEOLAIADA.sprite = APCFNMEIDEM.ELMBHNGLMGJ(cLPIBAHMDDP);
			FONCMLOMEIN.sprite = APCFNMEIDEM.ELMBHNGLMGJ(cLPIBAHMDDP);
			FBKJPHGGHNN.sprite = APCFNMEIDEM.ELMBHNGLMGJ(cLPIBAHMDDP);
		}
		IIELBLPBLKC.SetTrigger("Switch");
		int hEDOBFNAEPM = 0;
		if (IBFLECDAGCG != 0 && LBILIMEHOBG)
		{
			LBILIMEHOBG = false;
			for (int j = 0; j < jIEGCODFJCK.JBMMCODIEGF.Count; j++)
			{
				if (jIEGCODFJCK.JBMMCODIEGF.get_Item(j) == IBFLECDAGCG)
				{
					hEDOBFNAEPM = j;
					break;
				}
			}
		}
		else
		{
			bool flag = false;
			for (int k = 0; k < jIEGCODFJCK.JBMMCODIEGF.Count; k++)
			{
				uint jBMMCODIEGF = jIEGCODFJCK.JBMMCODIEGF.get_Item(k);
				if (Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, jBMMCODIEGF) && Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, jBMMCODIEGF) && !Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, jBMMCODIEGF))
				{
					flag = true;
					hEDOBFNAEPM = k;
					break;
				}
			}
			if (!flag)
			{
				for (int l = 0; l < jIEGCODFJCK.JBMMCODIEGF.Count; l++)
				{
					uint jBMMCODIEGF2 = jIEGCODFJCK.JBMMCODIEGF.get_Item(l);
					if (Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, jBMMCODIEGF2) && !Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, jBMMCODIEGF2))
					{
						flag = true;
						hEDOBFNAEPM = l;
						break;
					}
				}
			}
			if (!flag)
			{
				for (int m = 0; m < jIEGCODFJCK.JBMMCODIEGF.Count; m++)
				{
					uint jBMMCODIEGF3 = jIEGCODFJCK.JBMMCODIEGF.get_Item(m);
					if (!Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, jBMMCODIEGF3))
					{
						hEDOBFNAEPM = m;
						break;
					}
				}
			}
		}
		ANNFPJDOMFP(hEDOBFNAEPM, KEDFDDOOCCE: false);
	}

	public MJAHMICACII(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		PPHGMHJPLOG pPHGMHJPLOG = BLBAOLKJKLI.CEGOMBCLFEM as PPHGMHJPLOG;
		JDELLKJPCJH = pPHGMHJPLOG.BBADBPKMNDA;
		IBFLECDAGCG = pPHGMHJPLOG.NHDBGMOPHDO;
		FJJCJJICONG = pPHGMHJPLOG.PMHMCMEDFPD;
		MOIIIMGLFNP = Singleton<BNCAOIBMLMO>.Instance.DEOCNKNCNCF(JDELLKJPCJH);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDELLKJPCJH);
		ONKALIGICOJ = dataById.ONICPOLHFEP;
		EIJFLKEIEOB = false;
	}

	private void ANNFPJDOMFP(int HEDOBFNAEPM, bool KEDFDDOOCCE)
	{
		AMCENFHACDD CS_0024_003C_003E8__locals38 = new AMCENFHACDD();
		CS_0024_003C_003E8__locals38._003C_003E4__this = this;
		CS_0024_003C_003E8__locals38.topTabIndex = HEDOBFNAEPM;
		if (MCCMMBCDOJD < 0 || MCCMMBCDOJD > MOIIIMGLFNP.Count || CS_0024_003C_003E8__locals38.topTabIndex < 0 || CS_0024_003C_003E8__locals38.topTabIndex > OHMKDEACBJP.Count)
		{
			return;
		}
		if (FPEJHIDENGI >= 0 && FPEJHIDENGI < OHMKDEACBJP.Count)
		{
			OHMKDEACBJP.get_Item(FPEJHIDENGI).GHFBIPNAGJM(NMBFAHLNFFF: true);
		}
		FPEJHIDENGI = CS_0024_003C_003E8__locals38.topTabIndex;
		OHMKDEACBJP.get_Item(FPEJHIDENGI).GHFBIPNAGJM(NMBFAHLNFFF: false);
		if (KEDFDDOOCCE)
		{
			IIELBLPBLKC.SetTrigger("InfoChange");
		}
		CS_0024_003C_003E8__locals38.subClassId = MOIIIMGLFNP.get_Item(MCCMMBCDOJD).JBMMCODIEGF.get_Item(CS_0024_003C_003E8__locals38.topTabIndex);
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(CS_0024_003C_003E8__locals38.subClassId);
		if (dataById == null)
		{
			return;
		}
		bool flag = Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId);
		PFFIJMGJFGA.EJIOKCJNFOL(flag);
		DLKGNKNFGEA.EJIOKCJNFOL(!flag);
		NADHCNCKMFF.SetBool("Recived", value: false);
		uint num = 0u;
		if (dataById.NLDIEBOKMDP.OMLJOLDNBOE.Count > 0)
		{
			num = dataById.NLDIEBOKMDP.OMLJOLDNBOE[0];
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (num != 0 && dataById2 != null)
		{
			PECOHJBOCGA.sprite = APCFNMEIDEM.NKNPPPJIJLH(num);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(GGMOOAPGDEF.gameObject, dataById2, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
		ECLICBCMDPP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		FDPOMPBOMFI.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MDJMMBLOMJP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (flag)
		{
			MNPGFBDPMJC.text = dataById.JPLNIBLBCOI.EFBNCCHMFCE;
			bool flag2 = Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId);
			if (!flag2)
			{
				EANMNJCIKNF.text = dataById.IALEONHLMBI.EFBNCCHMFCE;
			}
			else
			{
				EANMNJCIKNF.text = dataById.JBCBCEFCIMI.EFBNCCHMFCE;
			}
			BNCAOIBMLMO.IKMONEIPCDP(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId);
			HGKJJODBDFJ.get_Item(MCCMMBCDOJD).MAIFJPCNBGP();
			OHMKDEACBJP.get_Item(FPEJHIDENGI).MAIFJPCNBGP();
			foreach (PGPKDHJCKAI item in GOFEHDHDGLO)
			{
				item?.MHEEICBDOEE();
			}
			GOFEHDHDGLO.Clear();
			List<uint> list;
			if (flag2)
			{
				list = Singleton<BNCAOIBMLMO>.Instance.DCPFMBOIGPG(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId);
			}
			else
			{
				list = Singleton<BNCAOIBMLMO>.Instance.LHIFDGOJCGF(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId);
				foreach (uint item2 in Singleton<BNCAOIBMLMO>.Instance.EIKPOGEDEBH(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId))
				{
					if (!list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			list.Sort((uint a, uint b) =>
			{
				bool flag3 = Singleton<BNCAOIBMLMO>.Instance.CMAFFHBPGBL(CS_0024_003C_003E8__locals38._003C_003E4__this.JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId, a);
				bool flag4 = Singleton<BNCAOIBMLMO>.Instance.CMAFFHBPGBL(CS_0024_003C_003E8__locals38._003C_003E4__this.JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId, b);
				return (flag3 != flag4) ? (flag3 ? 1 : (-1)) : a.CompareTo(b);
			});
			foreach (uint item3 in list)
			{
				PGPKDHJCKAI pGPKDHJCKAI = new PGPKDHJCKAI(PCIDMFNEHIK.GHHMGPGKEBD());
				pGPKDHJCKAI.PKBKGFGNFBL(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId, item3);
				GOFEHDHDGLO.Add(pGPKDHJCKAI);
			}
			if (Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId))
			{
				ECLICBCMDPP.EJIOKCJNFOL(JMIBAFKJDJF: true);
				NADHCNCKMFF.SetBool("Recived", value: true);
				KLKEHLCDIKL.text = HOMJKCMHFCE.OEFJKLGKDEC(470018);
			}
			else if (flag2)
			{
				MDJMMBLOMJP.EJIOKCJNFOL(JMIBAFKJDJF: true);
				MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = (GameObject o) =>
				{
					if (!CPCHHGOFGPK.NADKMOPHAHO())
					{
						CPCHHGOFGPK.HLOBHDPCLOL();
						Singleton<BNCAOIBMLMO>.Instance.NFDAIFGDNPE(CS_0024_003C_003E8__locals38._003C_003E4__this.JDELLKJPCJH, CS_0024_003C_003E8__locals38.subClassId, (int ret) =>
						{
							if (ret == -1000001)
							{
								Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
								CS_0024_003C_003E8__locals38._003C_003E4__this.ANNFPJDOMFP(CS_0024_003C_003E8__locals38.topTabIndex, KEDFDDOOCCE: true);
								if (CS_0024_003C_003E8__locals38._003C_003E4__this.MCCMMBCDOJD >= 0 && CS_0024_003C_003E8__locals38._003C_003E4__this.MCCMMBCDOJD < CS_0024_003C_003E8__locals38._003C_003E4__this.HGKJJODBDFJ.Count)
								{
									CS_0024_003C_003E8__locals38._003C_003E4__this.HGKJJODBDFJ.get_Item(CS_0024_003C_003E8__locals38._003C_003E4__this.MCCMMBCDOJD)?.MAIFJPCNBGP();
									CS_0024_003C_003E8__locals38._003C_003E4__this.HGKJJODBDFJ.get_Item(CS_0024_003C_003E8__locals38._003C_003E4__this.MCCMMBCDOJD)?.DAICJNFOHJJ();
								}
								if (CS_0024_003C_003E8__locals38._003C_003E4__this.FPEJHIDENGI >= 0 && CS_0024_003C_003E8__locals38._003C_003E4__this.FPEJHIDENGI < CS_0024_003C_003E8__locals38._003C_003E4__this.OHMKDEACBJP.Count)
								{
									CS_0024_003C_003E8__locals38._003C_003E4__this.OHMKDEACBJP.get_Item(CS_0024_003C_003E8__locals38._003C_003E4__this.FPEJHIDENGI)?.MAIFJPCNBGP();
									CS_0024_003C_003E8__locals38._003C_003E4__this.OHMKDEACBJP.get_Item(CS_0024_003C_003E8__locals38._003C_003E4__this.FPEJHIDENGI)?.DAICJNFOHJJ();
								}
								Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Amo3D");
							}
						});
					}
				};
			}
			else
			{
				FDPOMPBOMFI.EJIOKCJNFOL(JMIBAFKJDJF: true);
				ICDAFGICMDK.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			return;
		}
		MNPGFBDPMJC.text = HOMJKCMHFCE.OEFJKLGKDEC(802707);
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(JDELLKJPCJH);
		long num3 = 0L;
		if (aBODIJCIPCF != null)
		{
			num3 = aBODIJCIPCF.INGKKACELNO + dataById.EAFGFACGJOP * 86400;
		}
		if (aBODIJCIPCF != null && num3 > num2)
		{
			PCDAIGGMDHP.text = HOMJKCMHFCE.OEFJKLGKDEC(260019, NJLJGIPKOMP.DPNHHMCGAOC(num3));
		}
		else
		{
			DPMDPKJJOIC dataById3 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(dataById.FAKLGFMHKMI);
			if (dataById3 != null)
			{
				PCDAIGGMDHP.text = HOMJKCMHFCE.OEFJKLGKDEC(802706, dataById3.JPLNIBLBCOI.EFBNCCHMFCE);
			}
		}
		FDPOMPBOMFI.EJIOKCJNFOL(JMIBAFKJDJF: true);
		ICDAFGICMDK.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HMLCNEAJDIL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			PMFPKGHKKNI(null);
		});
		LIPALFIGGCF.FNDPOPNPFMI = GKLOCCJHCMN;
		LIPALFIGGCF.PLPAJEHLGFB = LONFKADMIAH;
		LIPALFIGGCF.NDHGHLJMJKB = MOIIIMGLFNP.Count;
		LIPALFIGGCF.FFBODONHIOJ();
		BANMAPIFICH.EJIOKCJNFOL(IBFLECDAGCG == 0 || FJJCJJICONG);
		OGBADFKKNLF.EJIOKCJNFOL(IBFLECDAGCG != 0 && !FJJCJJICONG);
		MKFMPMFFOLA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDGCGDLGHFA).onClick = PMFPKGHKKNI;
		int jFDBEBMJNEE = 0;
		if (IBFLECDAGCG != 0)
		{
			for (int num = 0; num < MOIIIMGLFNP.Count; num++)
			{
				bool flag = false;
				for (int num2 = 0; num2 < MOIIIMGLFNP.get_Item(num).JBMMCODIEGF.Count; num2++)
				{
					if (MOIIIMGLFNP.get_Item(num).JBMMCODIEGF.get_Item(num2) == IBFLECDAGCG)
					{
						jFDBEBMJNEE = num;
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		else
		{
			bool flag2 = false;
			for (int num3 = 0; num3 < MOIIIMGLFNP.Count; num3++)
			{
				for (int num4 = 0; num4 < MOIIIMGLFNP.get_Item(num3).JBMMCODIEGF.Count; num4++)
				{
					uint jBMMCODIEGF = MOIIIMGLFNP.get_Item(num3).JBMMCODIEGF.get_Item(num4);
					if (Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, jBMMCODIEGF) && Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, jBMMCODIEGF) && !Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, jBMMCODIEGF))
					{
						jFDBEBMJNEE = num3;
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
			if (!flag2)
			{
				for (int num5 = 0; num5 < MOIIIMGLFNP.Count; num5++)
				{
					for (int num6 = 0; num6 < MOIIIMGLFNP.get_Item(num5).JBMMCODIEGF.Count; num6++)
					{
						uint jBMMCODIEGF2 = MOIIIMGLFNP.get_Item(num5).JBMMCODIEGF.get_Item(num6);
						if (Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, jBMMCODIEGF2) && !Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, jBMMCODIEGF2))
						{
							jFDBEBMJNEE = num5;
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
			}
		}
		HAFFAJPDMJM(jFDBEBMJNEE);
		GBGBBJGNANO();
		BNCAOIBMLMO.HKENFKGKKMM(JDELLKJPCJH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LLPGKNLCPBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ongoing");
		MNPGFBDPMJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chr");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		LIPALFIGGCF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVList_GrpList");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		CAIECOMPLCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		ECLICBCMDPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recived");
		MLJPFJFFIIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab");
		PFFIJMGJFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTask");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		PECOHJBOCGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RewardIcon");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		PCIDMFNEHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAccessList");
		ICDAFGICMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RecivedIcon");
		KLKEHLCDIKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecivedText");
		NADHCNCKMFF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnReward");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		KOONNJEEBHM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SpecialRewardList");
		JLOHJEDCHKD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialPlot");
		IDHMELABGFL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SpecialPlotName");
		MJNOBEOGFMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialPlot");
		HKDKPBAIKGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialPlotGray");
		EAJPPABOJLF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialPlotGray");
		NDJOBBCDPPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SpecialPlotGrayName");
		CHDGNMLDOAP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar_1");
		KDIEBDMIPNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialRedPoint");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		FONCMLOMEIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num1");
		FBKJPHGGHNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num2");
		BANMAPIFICH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack");
		OGBADFKKNLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lobby");
		MDGCGDLGHFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBackLobby");
		FDPOMPBOMFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskLock");
	}

	protected override long DMOHGDOLALP()
	{
		return ONKALIGICOJ;
	}

	private void GJPABEIAIBC()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (MCCMMBCDOJD < 0 || MCCMMBCDOJD > MOIIIMGLFNP.Count)
		{
			return;
		}
		BNCAOIBMLMO.JIEGCODFJCK jIEGCODFJCK = MOIIIMGLFNP.get_Item(MCCMMBCDOJD);
		if (jIEGCODFJCK.JBMMCODIEGF == null || FPEJHIDENGI < 0 || FPEJHIDENGI > jIEGCODFJCK.JBMMCODIEGF.Count)
		{
			return;
		}
		uint num2 = jIEGCODFJCK.JBMMCODIEGF.get_Item(FPEJHIDENGI);
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(num2);
		if (dataById == null || Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, num2))
		{
			return;
		}
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(JDELLKJPCJH);
		long num3 = 0L;
		if (aBODIJCIPCF != null)
		{
			num3 = aBODIJCIPCF.INGKKACELNO + dataById.EAFGFACGJOP * 86400;
		}
		if (aBODIJCIPCF != null && num3 > num)
		{
			PCDAIGGMDHP.text = HOMJKCMHFCE.OEFJKLGKDEC(260019, NJLJGIPKOMP.DPNHHMCGAOC(num3));
			return;
		}
		DPMDPKJJOIC dataById2 = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(dataById.FAKLGFMHKMI);
		if (dataById2 != null)
		{
			PCDAIGGMDHP.text = HOMJKCMHFCE.OEFJKLGKDEC(802706, dataById2.JPLNIBLBCOI.EFBNCCHMFCE);
		}
	}

	private void PMFPKGHKKNI(GameObject BPHHALPPCME)
	{
		if (IBFLECDAGCG == 0 || FJJCJJICONG)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishLiushihPanel);
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810108), null, (object obj) =>
		{
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
			Singleton<FBMILMFLJFI>.Instance.MCADJIIJLLM();
		});
	}

	[CompilerGenerated]
	private void MGMODOFCNGM(GameObject BPHHALPPCME)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL = JDELLKJPCJH;
			Singleton<FBMILMFLJFI>.Instance.EDCNLJBFKBJ();
		}
	}

	protected override void HBAGJAEPFOG(object BPNAMLNEDMJ)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			return;
		}
		if (IBFLECDAGCG != 0)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(260007), (object o) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				Singleton<FBMILMFLJFI>.Instance.MCADJIIJLLM();
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
		else
		{
			base.HBAGJAEPFOG(BPNAMLNEDMJ);
		}
	}

	private void GBGBBJGNANO()
	{
		ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(802701);
		IDHMELABGFL.text = HOMJKCMHFCE.OEFJKLGKDEC(802702);
		NDJOBBCDPPB.text = HOMJKCMHFCE.OEFJKLGKDEC(802702);
		foreach (MJHJCPICCOD item in HKKLAHLPFAD)
		{
			item?.MHEEICBDOEE();
		}
		HKKLAHLPFAD.Clear();
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(JDELLKJPCJH);
		bool cEBFNMDHFAA = Singleton<BNCAOIBMLMO>.Instance.FECCAJJNBMA(JDELLKJPCJH);
		if (dataById != null && dataById.JEGNIPDNBCJ != null)
		{
			for (int i = 0; i < dataById.JEGNIPDNBCJ.OMLJOLDNBOE.Count; i++)
			{
				uint num = dataById.JEGNIPDNBCJ.OMLJOLDNBOE[i];
				uint iNBEPFFJIJG = dataById.JEGNIPDNBCJ.DNKINNAGKKE[i];
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KOONNJEEBHM.GHHMGPGKEBD());
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				mJHJCPICCOD.AGBIEHDPONB(dataById2, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.OEHACFHOMIH(cEBFNMDHFAA);
				HKKLAHLPFAD.Add(mJHJCPICCOD);
			}
		}
		bool flag = Singleton<BNCAOIBMLMO>.Instance.MDGEEMMPGKH(JDELLKJPCJH);
		bool flag2 = Singleton<BNCAOIBMLMO>.Instance.FECCAJJNBMA(JDELLKJPCJH);
		MJNOBEOGFMI.EJIOKCJNFOL(flag);
		HKDKPBAIKGF.EJIOKCJNFOL(!flag);
		KDIEBDMIPNC.EJIOKCJNFOL(flag && !flag2);
		MHCKECCEIAH.DCCGIKDBLPO(JLOHJEDCHKD).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL = JDELLKJPCJH;
				Singleton<FBMILMFLJFI>.Instance.EDCNLJBFKBJ();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EAJPPABOJLF).onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802709));
			}
		};
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (IBFLECDAGCG != 0 && !FJJCJJICONG)
		{
			IIELBLPBLKC.SetTrigger("SweepLight");
		}
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem MHKAFCPGLBK)
	{
		BNCAOIBMLMO.JIEGCODFJCK pDPNJFDEKGE = MOIIIMGLFNP.get_Item(JFDBEBMJNEE);
		FDIAMBCNNBD fDIAMBCNNBD = (FDIAMBCNNBD)MHKAFCPGLBK.DMLAAAJAFLL;
		fDIAMBCNNBD.PKBKGFGNFBL(pDPNJFDEKGE, JFDBEBMJNEE == MOIIIMGLFNP.Count - 1, JDELLKJPCJH, HAFFAJPDMJM, JFDBEBMJNEE);
		fDIAMBCNNBD.GHFBIPNAGJM(JFDBEBMJNEE != MCCMMBCDOJD);
	}

	protected override void IOBFIEHDJFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() != this)
		{
			return;
		}
		if (IBFLECDAGCG != 0)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(260010), (object o) =>
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				Singleton<FBMILMFLJFI>.Instance.MCADJIIJLLM();
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
		else
		{
			base.IOBFIEHDJFD(DKMPBDOFJNA);
		}
	}
}
