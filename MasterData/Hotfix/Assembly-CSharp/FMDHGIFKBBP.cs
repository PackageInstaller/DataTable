using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Newtonsoft.Json;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMDHGIFKBBP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class PAFPEFPKFEK
	{
		public uint mapID;

		public uint questId;

		public uint groupId;

		public RepeatedField<uint> guns;

		public NODFEJPDEFA darkZoneType;

		public FMDHGIFKBBP _003C_003E4__this;

		public PAFPEFPKFEK()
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

		internal void MIHLIJPPKOG()
		{
			IHCBNBOGPJL.CALHGCIDFHD(mapID, questId, groupId, guns, darkZoneType, _003C_003E4__this.JCHOMONDHAK);
		}
	}

	[CompilerGenerated]
	private sealed class FNNDECPOHDF
	{
		public uint mapID;

		public uint questId;

		public uint groupId;

		public RepeatedField<uint> guns;

		public NODFEJPDEFA darkZoneType;

		public FMDHGIFKBBP _003C_003E4__this;

		public FNNDECPOHDF()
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

		internal void HHFPBMLECFM()
		{
			IHCBNBOGPJL.CALHGCIDFHD(mapID, questId, groupId, guns, darkZoneType, _003C_003E4__this.JCHOMONDHAK);
		}
	}

	[CompilerGenerated]
	private sealed class JMMGDHLOJDD
	{
		public FMDHGIFKBBP _003C_003E4__this;

		public int gunCount;

		public JMMGDHLOJDD()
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

		internal void PDJDOMLBPOE(int ret)
		{
			if (ret == -1000002)
			{
				ICGIBJMKKJL.HCACLDKOOCC("获取服务器编队失败!");
				_003C_003E4__this.JCHOMONDHAK = 0u;
				_003C_003E4__this.KGCCGNOANDA = _003C_003E4__this.PEGHDKNILCJ(gunCount);
				_003C_003E4__this.CAMOGHMGKJE();
			}
		}
	}

	[CompilerGenerated]
	private sealed class GFHDFOOCLPA
	{
		public FMDHGIFKBBP _003C_003E4__this;

		public int index;

		internal void GBDCGFCICPE(CinemachineVirtualCameraBase virtualCamera)
		{
			_003C_003E4__this.MJLBJEAIBEP(index);
		}

		public GFHDFOOCLPA()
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
	private sealed class MHLOMJNFMAM
	{
		public FMDHGIFKBBP _003C_003E4__this;

		public int index;

		public MHLOMJNFMAM()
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

		internal void EKNNBGIFDDP(GameObject go)
		{
			_003C_003E4__this.FBDHCJNKKOB(go, index);
		}

		internal void DKMDAOMBOCP(PAKFDMOIIFN go)
		{
			_003C_003E4__this.FKOIGEMLJEB(go as APNNAJEBNFO, index);
		}
	}

	private NKLLDOHAHLD NKLLDOHAHLD;

	private bool EBJIDMMLKJN;

	public const string BLFEEBACAFL = "UIDarkzoneFleetPanel";

	public const string GCKJDDNBADG = "DzEthnicSaveKey";

	private const string CPLCELPHCPN = "Element{0}SaveGuns";

	private KCFANEKNEHK KGCCGNOANDA;

	private List<DJFBBFELLDA> HKOJAGKCJLL;

	private DJFBBFELLDA PENBNEJGFAL;

	private List<EOICOPLMKAL> DCJMNMDKKJM = new List<EOICOPLMKAL>();

	private List<EOICOPLMKAL> HGGIDGNLLBC = new List<EOICOPLMKAL>();

	private bool HBONFPDMKPM = true;

	private DMOJAFMLIGN OHFJCAOENLI;

	private GMFNPIHCELL CJEGIHOGFNH = GMFNPIHCELL.Element;

	private ComScreenItemV2Gun BLHKGHIELEL;

	private EOICOPLMKAL BFEHKBLJPFG;

	private int IFDBFJOAAJJ = -1;

	private bool LBLPADPJIKD;

	private long HMGGBICOLBH;

	private uint JCHOMONDHAK;

	private int GPHLAAGOKNJ = -1;

	private int MPIEAAJFDIL = -1;

	private Dictionary<MFGDPCEMNDN, long> DKHKBHOIJMN = new Dictionary<MFGDPCEMNDN, long>();

	private HashSet<MFGDPCEMNDN> KIELCFMDGDH = new HashSet<MFGDPCEMNDN>();

	private GNOIKLMHKHD POANBDANDDK;

	private bool MDJPGIPIPKF;

	private DarkZoneTeamCameraCtrl GAICLIBLCAK;

	private PLDIEMHMMEP PLDIEMHMMEP;

	private GameObject LEENIECICIJ;

	private long BLPLCEAMOPM;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button OMBLGEKENFA;

	private RectTransform ACBMDCAFENA;

	private RectTransform GDPAECIKFNC;

	private RectTransform AFDCKGCOCBL;

	private RectTransform IBJOCGEIPMH;

	private Button EKLHLCICAGO;

	private Button EOEFCKDNDBN;

	private GFButton BGMIOADFPCM;

	private Text MAACGDMPJGP;

	private Text JOMMBFFICPB;

	private Text PCKGEPLAIBE;

	private RectTransform EHFMBNFFIDJ;

	private Text CKFIFHNAHHI;

	private KCFANEKNEHK GIBMCBMEBBJ => KGCCGNOANDA;

	private void PGFMGLBHEFA()
	{
		int mMDABBJGEAC = (int)NKLLDOHAHLD.MMDABBJGEAC;
		bool pBGHLEEGPKM = NKLLDOHAHLD.PLECMHDKHMI();
		bool flag = NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM);
		ODCOIAKIDED.MHCJCHNHKKM(GIBMCBMEBBJ, mMDABBJGEAC, pBGHLEEGPKM, flag ? ((int)FEEFMPNHIOM) : (-1), BLHKGHIELEL.FNOOFEDENDP() as List<EOICOPLMKAL>, ref HGGIDGNLLBC);
		NKDLEJEPPMC(MNFLDPGGCLC: true);
		LLEFDKMPAMP();
	}

	protected override void LKOLLIOIEBI()
	{
		PLMGCEHOPKK();
		MNJMMEKGBFO();
		KKHEKKHOLPK();
	}

	private void HECJLPKFAHJ(Vector3 HIBJHKBGELE)
	{
		if (!(LEENIECICIJ == null))
		{
			LEENIECICIJ.transform.position = HIBJHKBGELE;
			AGAKLCLLJEN.FPNPPHIPMGF(LEENIECICIJ, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(LEENIECICIJ, ECACABAAFDJ: true);
		}
	}

	private GDACGAEBKJM KDAJGNHBNAF(uint IHCHOJFOAAJ)
	{
		LHADPNKPPBN dataById = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return null;
		}
		uint num = 0u;
		if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzWeekly)
		{
			num = dataById.FDBEKJELOLI;
		}
		else if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzEthnic)
		{
			num = dataById.CEKMLBKJKBG;
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("意外的暗区类型:{0}", NKLLDOHAHLD.BIJHFJJLPGK);
			num = dataById.FDBEKJELOLI;
		}
		return LKPKEOCIFAI.CCMJJFGNCMC.GetDataById(num);
	}

	private KCFANEKNEHK PEGHDKNILCJ(int ENPGNJGALOD)
	{
		int mMDABBJGEAC = (int)NKLLDOHAHLD.MMDABBJGEAC;
		bool flag = NKLLDOHAHLD.PLECMHDKHMI();
		bool flag2 = NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM);
		return KCFANEKNEHK.KEOHCGODJBM(ODCOIAKIDED.MCKFLLBPBFH(ENPGNJGALOD, true, ODCOIAKIDED.MPCAJCHHCDK.OADDBOKFHNE(mMDABBJGEAC), flag ? ODCOIAKIDED.MPCAJCHHCDK.KNPEFBKLONE() : default(ODCOIAKIDED.MPCAJCHHCDK), flag2 ? ODCOIAKIDED.MPCAJCHHCDK.IINHBNFPJIN((int)FEEFMPNHIOM) : default(ODCOIAKIDED.MPCAJCHHCDK)));
	}

	private void BJHIPKGFDAF()
	{
		RepeatedField<uint> nNLNCDFHMCM = GIBMCBMEBBJ.NNLNCDFHMCM;
		GAICLIBLCAK.gunList = nNLNCDFHMCM;
		PLDIEMHMMEP.AMCFDINFLLL = nNLNCDFHMCM;
		MJEKJOLGPBN(LAPECPONGPF: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		ACBMDCAFENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrList");
		GDPAECIKFNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrInfo");
		AFDCKGCOCBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chrchange");
		IBJOCGEIPMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bottom");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		BGMIOADFPCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DarkzoneMachinery");
		MAACGDMPJGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MachineryName");
		JOMMBFFICPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MachineryLvName");
		PCKGEPLAIBE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MachineryLv");
		EHFMBNFFIDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cd");
		CKFIFHNAHHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cd");
	}

	private EOICOPLMKAL PKBHFINDGGO()
	{
		if (HGGIDGNLLBC.Count == 0)
		{
			return null;
		}
		foreach (EOICOPLMKAL item in HGGIDGNLLBC)
		{
			if (!KGCCGNOANDA.NFFFPGENLKB(item.OMPKIALFHKL).Item1)
			{
				return item;
			}
		}
		return HGGIDGNLLBC.get_Item(0);
	}

	[CompilerGenerated]
	private void BBILOFHAHBK(string LJOKKHADJFE, UnityEngine.Object PJIBLJBPEAO, object DMLAAAJAFLL)
	{
		if (!(PJIBLJBPEAO == null))
		{
			LEENIECICIJ = PJIBLJBPEAO as GameObject;
			LEENIECICIJ.SetActive(value: false);
		}
	}

	private void MFIGKICNJOP(EOICOPLMKAL HFFBNOLPGEK, int JFDBEBMJNEE)
	{
		MHLOMJNFMAM CS_0024_003C_003E8__locals7 = new MHLOMJNFMAM();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.index = JFDBEBMJNEE;
		PLDIEMHMMEP.CNNDFBJMMFH(HFFBNOLPGEK, CS_0024_003C_003E8__locals7.index, BFANDOFGJBP: true, (PAKFDMOIIFN go) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.FKOIGEMLJEB(go as APNNAJEBNFO, CS_0024_003C_003E8__locals7.index);
		}, (GameObject go) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.FBDHCJNKKOB(go, CS_0024_003C_003E8__locals7.index);
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AGAKLCLLJEN.FPNPPHIPMGF(ACBMDCAFENA, ECACABAAFDJ: true);
		OHFJCAOENLI.FPNPPHIPMGF(!GIBMCBMEBBJ.BDFCKFKNCJN);
		AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.AEJKHIPKDNJ, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.OBOEPKHJEBJ, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.FGPPPHHFMNE, ECACABAAFDJ: true);
		IADKPPCFANC(HKOJAGKCJLL.get_Item(0), HIHKIIOOIDL: true);
		OHFJCAOENLI.DIDDCPJDHAC(0);
	}

	private void GJGLDBGDJBH(int CJIFGCHGJHH)
	{
		if (HKOJAGKCJLL != null)
		{
			LoggerHelper.ErrorFormat("队伍人形Tab列表已经初始化过了,Length:{0}", HKOJAGKCJLL.Count);
			return;
		}
		HKOJAGKCJLL = new List<DJFBBFELLDA>(CJIFGCHGJHH);
		ScrollListChild component = ACBMDCAFENA.GetComponent<ScrollListChild>();
		for (int i = 0; i < CJIFGCHGJHH; i++)
		{
			DJFBBFELLDA dJFBBFELLDA = new DJFBBFELLDA(component.JBJILGPFMHJ());
			dJFBBFELLDA.AGHHMENBCAK(IDJOLHPECMD: true);
			dJFBBFELLDA.BAIMCHGAJMC(IADKPPCFANC);
			HKOJAGKCJLL.Add(dJFBBFELLDA);
		}
		AGAKLCLLJEN.FPNPPHIPMGF(ACBMDCAFENA, ECACABAAFDJ: false);
	}

	private void NPGLOBLBMMK()
	{
		int bPOOIOBJPLL = NKLLDOHAHLD.BPOOIOBJPLL;
		GJGLDBGDJBH(bPOOIOBJPLL);
		ALOEJNLBGAE();
		FPCDDOKGAAJ();
		Singleton<JIHMNDGPNMF>.Instance.DEMNALEAGIL("Effect_sum/Other/EFF_Command_Character_Switch", (string LJOKKHADJFE, UnityEngine.Object PJIBLJBPEAO, object DMLAAAJAFLL) =>
		{
			if (!(PJIBLJBPEAO == null))
			{
				LEENIECICIJ = PJIBLJBPEAO as GameObject;
				LEENIECICIJ.SetActive(value: false);
			}
		});
	}

	private void FBDHCJNKKOB(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		if (BFNMHCFDELN != APPKLJPNHMB.Close)
		{
			GAICLIBLCAK.FBDHCJNKKOB(PJIBLJBPEAO, JFDBEBMJNEE);
			bool bLHOPCOFODM = JFDBEBMJNEE == PENBNEJGFAL?.COACHGFPJNP;
			PMLHPOMFPFA(JFDBEBMJNEE, bLHOPCOFODM);
		}
	}

	private void LLEFDKMPAMP()
	{
		HMGGBICOLBH = 0L;
		if (BFEHKBLJPFG == null)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.OBOEPKHJEBJ, ECACABAAFDJ: true);
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.AEJKHIPKDNJ, ECACABAAFDJ: false);
			AGAKLCLLJEN.MEGBENKDIPG(OHFJCAOENLI.FPCKHFEHENJ, HOMJKCMHFCE.OEFJKLGKDEC(240909));
			return;
		}
		if (PENBNEJGFAL?.JPCDKDEOKMG == BFEHKBLJPFG)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.OBOEPKHJEBJ, ECACABAAFDJ: true);
			AGAKLCLLJEN.MEGBENKDIPG(OHFJCAOENLI.FPCKHFEHENJ, HOMJKCMHFCE.OEFJKLGKDEC(903136));
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.AEJKHIPKDNJ, ECACABAAFDJ: false);
			return;
		}
		bool flag = false;
		if (NKLLDOHAHLD.PLECMHDKHMI())
		{
			flag = ODCOIAKIDED.DPJILBEGDKF((uint)BFEHKBLJPFG.IHCHOJFOAAJ, out HMGGBICOLBH);
		}
		if (flag)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.OBOEPKHJEBJ, ECACABAAFDJ: true);
			AGAKLCLLJEN.MEGBENKDIPG(OHFJCAOENLI.FPCKHFEHENJ, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240901), HMGGBICOLBH));
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.AEJKHIPKDNJ, ECACABAAFDJ: false);
			return;
		}
		int num = ODCOIAKIDED.ADAJBPBOHOJ((int)NKLLDOHAHLD.MMDABBJGEAC);
		if (BFEHKBLJPFG.JJDBINEHHEK < num)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.OBOEPKHJEBJ, ECACABAAFDJ: true);
			AGAKLCLLJEN.MEGBENKDIPG(OHFJCAOENLI.FPCKHFEHENJ, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240902), num));
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.AEJKHIPKDNJ, ECACABAAFDJ: false);
		}
		else
		{
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.OBOEPKHJEBJ, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.AEJKHIPKDNJ, ECACABAAFDJ: true);
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	private void MJLBJEAIBEP(int JFDBEBMJNEE)
	{
		GAICLIBLCAK.MJLBJEAIBEP(JFDBEBMJNEE);
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void IADKPPCFANC(DJFBBFELLDA OIAPNLFMIFI, bool HIHKIIOOIDL)
	{
		EOICOPLMKAL eOICOPLMKAL = OIAPNLFMIFI.JPCDKDEOKMG;
		int cOACHGFPJNP = OIAPNLFMIFI.COACHGFPJNP;
		PENBNEJGFAL?.GHFBIPNAGJM(DOPNDNCHIAB: true);
		PENBNEJGFAL = OIAPNLFMIFI;
		PENBNEJGFAL?.GHFBIPNAGJM(DOPNDNCHIAB: false);
		bool eCACABAAFDJ = !HIHKIIOOIDL && !GIBMCBMEBBJ.BDFCKFKNCJN;
		CFJILGMEIGB(eCACABAAFDJ);
		if (eOICOPLMKAL != null)
		{
			CMHKBAHLLEL(eOICOPLMKAL, -1, !HIHKIIOOIDL);
		}
		else
		{
			eOICOPLMKAL = PKBHFINDGGO();
			if (eOICOPLMKAL != null)
			{
				int jFDBEBMJNEE = HGGIDGNLLBC.IndexOf(eOICOPLMKAL);
				CMHKBAHLLEL(eOICOPLMKAL, jFDBEBMJNEE, !HIHKIIOOIDL);
			}
		}
		DAIEJPOKEPG(eOICOPLMKAL, cOACHGFPJNP, HIHKIIOOIDL);
		NKDLEJEPPMC();
		LLEFDKMPAMP();
	}

	private void JLOIKKKBKDG(LoopGridViewItem EFAKEPODPEA)
	{
		MFGDPCEMNDN iMBDBDFDNLH = new MFGDPCEMNDN(EFAKEPODPEA.gameObject.transform);
		EFAKEPODPEA.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		EOICOPLMKAL eOICOPLMKAL = HGGIDGNLLBC.get_Item(JFDBEBMJNEE);
		MFGDPCEMNDN mFGDPCEMNDN = FDMMKGKDJHI.DMLAAAJAFLL as MFGDPCEMNDN;
		uint num = (uint)eOICOPLMKAL.IHCHOJFOAAJ;
		NCFHPNIIJDD oEDJAIAEONJ = new NCFHPNIIJDD
		{
			JGHOMMNALCB = JFDBEBMJNEE
		};
		(bool, int) tuple = GIBMCBMEBBJ.NFFFPGENLKB(num);
		oEDJAIAEONJ.IFGPLMAGBMO = tuple.Item1;
		oEDJAIAEONJ.CIBJAIHBPCE = tuple.Item2;
		int mMDABBJGEAC = (int)NKLLDOHAHLD.MMDABBJGEAC;
		oEDJAIAEONJ.OHPGKFMFGLM = ODCOIAKIDED.ANEHJMLGDEG(mMDABBJGEAC, eOICOPLMKAL.JJDBINEHHEK);
		EOICOPLMKAL bFEHKBLJPFG = BFEHKBLJPFG;
		oEDJAIAEONJ.LGPEGMEDNPO = bFEHKBLJPFG != null && bFEHKBLJPFG.IHCHOJFOAAJ == num;
		oEDJAIAEONJ.HHEDCOIMPKC = MPDIDGJICFF() == num;
		bool flag = NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM);
		oEDJAIAEONJ.FJJPENHNLNJ = flag && EOICOPLMKAL.OMGACANCKJM(eOICOPLMKAL.KHPNDKKKENF.FEEFMPNHIOM, FEEFMPNHIOM);
		if (DKHKBHOIJMN.ContainsKey(mFGDPCEMNDN))
		{
			DKHKBHOIJMN.Remove(mFGDPCEMNDN);
		}
		long LMPKNNDBFFF = 0L;
		if (NKLLDOHAHLD.PLECMHDKHMI() && ODCOIAKIDED.DPJILBEGDKF(num, out LMPKNNDBFFF))
		{
			DKHKBHOIJMN.Add(mFGDPCEMNDN, LMPKNNDBFFF);
		}
		oEDJAIAEONJ.LMFMNLLOOPJ = LMPKNNDBFFF;
		mFGDPCEMNDN.MNGJHMIGMMH(eOICOPLMKAL, oEDJAIAEONJ, (EOICOPLMKAL HFFBNOLPGEK, int FBLOLLOFEGM) =>
		{
			int iFDBFJOAAJJ = IFDBFJOAAJJ;
			CFJILGMEIGB(ECACABAAFDJ: true);
			CMHKBAHLLEL(HFFBNOLPGEK, FBLOLLOFEGM, KOIOGLNOFPH: true);
			LLEFDKMPAMP();
			if (iFDBFJOAAJJ != -1)
			{
				OHFJCAOENLI.AIHNOHMJAKL.GDHKJHHKLAN(iFDBFJOAAJJ);
			}
			if (IFDBFJOAAJJ != -1)
			{
				OHFJCAOENLI.AIHNOHMJAKL.GDHKJHHKLAN(IFDBFJOAAJJ);
			}
		});
	}

	private void OIFOBIEPGAG()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void MPCNKJNKGOL()
	{
		NKLLDOHAHLD = MMCIMBBDCPD.CEGOMBCLFEM as NKLLDOHAHLD;
		GAICLIBLCAK = DarkZoneTeamCameraCtrl.IMEHFOJFKKB;
		PLDIEMHMMEP = Singleton<PLDIEMHMMEP>.Instance;
		CPFEGMNBGBO();
		if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
		{
			GPHLAAGOKNJ = 0;
		}
		else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
		{
			GPHLAAGOKNJ = -1;
		}
		MPIEAAJFDIL = 0;
	}

	private void NKDLEJEPPMC(bool MNFLDPGGCLC = false)
	{
		if (MNFLDPGGCLC)
		{
			if (HGGIDGNLLBC.Count == 0)
			{
				CMHKBAHLLEL(null, -1, KOIOGLNOFPH: true);
				OHFJCAOENLI.AIHNOHMJAKL.NDHGHLJMJKB = 0;
				OHFJCAOENLI.INKOJINOKNI.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				CMHKBAHLLEL(HGGIDGNLLBC.get_Item(0), 0, KOIOGLNOFPH: true);
				OHFJCAOENLI.AIHNOHMJAKL.NDHGHLJMJKB = HGGIDGNLLBC.Count;
				OHFJCAOENLI.INKOJINOKNI.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		OHFJCAOENLI.AIHNOHMJAKL.OOBMAFNFHCM();
	}

	private void BAKFHMJIJCA()
	{
		AGAKLCLLJEN.IBMAIAPBOFM(OMBLGEKENFA, LGAPNPIOIEO);
		CPABNECANMF(KeyCode.Escape, OMBLGEKENFA);
		AGAKLCLLJEN.IBMAIAPBOFM(EKLHLCICAGO, FLHLDODHMAK);
		OHFJCAOENLI.HNGDJPFIHJI = DDJEMGJKOEJ;
		Singleton<MessageSystemEx>.Instance.AddListener(1300u, ICKKDKLDNJF);
		LPODCIIGHID.LAJFHCIHOJL<EJIOHFHKOMC>(AFKDMDMGOAJ.MsgScDarkZoneStageUsableGuns, HJKIBNGAEBO);
	}

	private void MJEKJOLGPBN(bool LAPECPONGPF = false)
	{
		PLDIEMHMMEP.NFAHIIFNOLK(ECACABAAFDJ: false);
		RepeatedField<uint> nNLNCDFHMCM = GIBMCBMEBBJ.NNLNCDFHMCM;
		for (int i = 0; i < nNLNCDFHMCM.Count; i++)
		{
			if (nNLNCDFHMCM[i] != 0)
			{
				MFIGKICNJOP(GIBMCBMEBBJ.FJJCGMPCCFB.get_Item(i), i);
			}
		}
	}

	private void PMLHPOMFPFA(int JFDBEBMJNEE, bool BLHOPCOFODM = true)
	{
		GAICLIBLCAK.PMLHPOMFPFA(JFDBEBMJNEE, BLHOPCOFODM);
	}

	private void ODGOHBOCDOG()
	{
		int num = GPHLAAGOKNJ;
		if (MPIEAAJFDIL != 0)
		{
			if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
			{
				num = 0;
			}
			else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
			{
				num = -1;
			}
		}
		if (JCHOMONDHAK == 0)
		{
			if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
			{
				ODCOIAKIDED.CEHJNHDMMMJ(GIBMCBMEBBJ, num, ref DCJMNMDKKJM);
			}
			else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
			{
				ODCOIAKIDED.PKDIMBMDDDC(GIBMCBMEBBJ, num, ref DCJMNMDKKJM);
			}
		}
		else
		{
			int jFDBEBMJNEE = (int)(JCHOMONDHAK - 1);
			if (DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(jFDBEBMJNEE, out var GBBGJIHLGHK))
			{
				KHBALNPLGDL(GBBGJIHLGHK, num, ref DCJMNMDKKJM);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("获取全局预置编队数据失败！！！");
			}
		}
		BLHKGHIELEL.ELJBEGGFCNM(DCJMNMDKKJM);
	}

	private bool EHKIDJBNNOB(long LMPKNNDBFFF, out long MGDKBABICII)
	{
		MGDKBABICII = LMPKNNDBFFF - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		return MGDKBABICII <= 0;
	}

	private void IHLFFLAONNM()
	{
		bool hBONFPDMKPM = HBONFPDMKPM;
		HBONFPDMKPM = BLHKGHIELEL.FilterId == 0;
		OHFJCAOENLI.GBEAPHGLLEJ(HBONFPDMKPM);
		MPIEAAJFDIL = BLHKGHIELEL.FilterId;
		if (hBONFPDMKPM != HBONFPDMKPM)
		{
			ODGOHBOCDOG();
			BLHKGHIELEL.HJGEEPHJFBJ();
		}
		PGFMGLBHEFA();
	}

	private void NBFGPEPKDMD(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (POANBDANDDK != null)
		{
			POANBDANDDK.FCPBFKMHPKA(HFFBNOLPGEK);
		}
	}

	private void LBDANPGCLAO(string LMPKNNDBFFF)
	{
		AGAKLCLLJEN.MEGBENKDIPG(CKFIFHNAHHI, LMPKNNDBFFF);
	}

	private void PKMCADKMLAF(uint GLMHFKJLMDP, FDHHFHFDMNC PAPJDGEPNMB, GameObject PLLEJDJOAOE, bool HPMKKJHLDFO = true)
	{
		GAICLIBLCAK.PKMCADKMLAF(GLMHFKJLMDP, PAPJDGEPNMB, PLLEJDJOAOE, HPMKKJHLDFO);
	}

	private void FLHLDODHMAK()
	{
		if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzWeekly)
		{
			PAFPEFPKFEK CS_0024_003C_003E8__locals34 = new PAFPEFPKFEK();
			CS_0024_003C_003E8__locals34._003C_003E4__this = this;
			int mMDABBJGEAC = (int)NKLLDOHAHLD.MMDABBJGEAC;
			if (GIBMCBMEBBJ.LAGPOJIDAFE(mMDABBJGEAC) != CIPKODKGAOE.BeReady)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(240905));
				return;
			}
			CS_0024_003C_003E8__locals34.mapID = NKLLDOHAHLD.OBABGIKACIM;
			CS_0024_003C_003E8__locals34.questId = NKLLDOHAHLD.BJJDGJBHGNC;
			CS_0024_003C_003E8__locals34.groupId = NKLLDOHAHLD.NIGNAOPNOIE;
			CS_0024_003C_003E8__locals34.guns = GIBMCBMEBBJ.OPKEHBEIJJK();
			CS_0024_003C_003E8__locals34.darkZoneType = NKLLDOHAHLD.BIJHFJJLPGK;
			string dAGKDNMBOKK = IJNGNNBCAON.PIJJJKMCLNF("UIDarkzoneFleetPanel");
			if (EBJIDMMLKJN || IJNGNNBCAON.CGAOHGHPLPG(dAGKDNMBOKK))
			{
				IHCBNBOGPJL.CALHGCIDFHD(CS_0024_003C_003E8__locals34.mapID, CS_0024_003C_003E8__locals34.questId, CS_0024_003C_003E8__locals34.groupId, CS_0024_003C_003E8__locals34.guns, CS_0024_003C_003E8__locals34.darkZoneType, JCHOMONDHAK);
				return;
			}
			MGCAKNANADC.ANCJLAHBMOB lCHDHKPOFMB = MGCAKNANADC.ANCJLAHBMOB.MGOHKNMMNDN(() =>
			{
				IHCBNBOGPJL.CALHGCIDFHD(CS_0024_003C_003E8__locals34.mapID, CS_0024_003C_003E8__locals34.questId, CS_0024_003C_003E8__locals34.groupId, CS_0024_003C_003E8__locals34.guns, CS_0024_003C_003E8__locals34.darkZoneType, CS_0024_003C_003E8__locals34._003C_003E4__this.JCHOMONDHAK);
			}, GIBMCBMEBBJ.FJJCGMPCCFB, "UIDarkzoneFleetPanel", CIBNPHJHOCG: false);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamTipsDialog, lCHDHKPOFMB);
		}
		else if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzEthnic)
		{
			FNNDECPOHDF CS_0024_003C_003E8__locals40 = new FNNDECPOHDF();
			CS_0024_003C_003E8__locals40._003C_003E4__this = this;
			int num = GIBMCBMEBBJ.LOGFDMFPNFI();
			if (num == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(540029));
				return;
			}
			bool flag = num == GIBMCBMEBBJ.GCAGCPEHKJB();
			bool flag2 = true;
			if (NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM))
			{
				flag2 = GIBMCBMEBBJ.DPMMMPNPMNC(FEEFMPNHIOM);
			}
			CS_0024_003C_003E8__locals40.mapID = NKLLDOHAHLD.OBABGIKACIM;
			CS_0024_003C_003E8__locals40.questId = NKLLDOHAHLD.BJJDGJBHGNC;
			CS_0024_003C_003E8__locals40.groupId = NKLLDOHAHLD.NIGNAOPNOIE;
			CS_0024_003C_003E8__locals40.guns = GIBMCBMEBBJ.OPKEHBEIJJK();
			CS_0024_003C_003E8__locals40.darkZoneType = NKLLDOHAHLD.BIJHFJJLPGK;
			if (flag2 & flag)
			{
				IHCBNBOGPJL.CALHGCIDFHD(CS_0024_003C_003E8__locals40.mapID, CS_0024_003C_003E8__locals40.questId, CS_0024_003C_003E8__locals40.groupId, CS_0024_003C_003E8__locals40.guns, CS_0024_003C_003E8__locals40.darkZoneType, JCHOMONDHAK);
				return;
			}
			string fEKDBLLCBHK = IJNGNNBCAON.LIAPBCFDLCM();
			string dAGKDNMBOKK2 = IJNGNNBCAON.PIJJJKMCLNF("DzEthnicSaveKey");
			if (IJNGNNBCAON.CGAOHGHPLPG(dAGKDNMBOKK2))
			{
				IHCBNBOGPJL.CALHGCIDFHD(CS_0024_003C_003E8__locals40.mapID, CS_0024_003C_003E8__locals40.questId, CS_0024_003C_003E8__locals40.groupId, CS_0024_003C_003E8__locals40.guns, CS_0024_003C_003E8__locals40.darkZoneType, JCHOMONDHAK);
				return;
			}
			string empty = string.Empty;
			if (!flag && !flag2)
			{
				empty = $"1.{HOMJKCMHFCE.OEFJKLGKDEC(540030)}\n 2.{HOMJKCMHFCE.OEFJKLGKDEC(540031)} \n {HOMJKCMHFCE.OEFJKLGKDEC(540056)}";
			}
			else
			{
				empty = (flag ? $"{HOMJKCMHFCE.OEFJKLGKDEC(540031)}\n {HOMJKCMHFCE.OEFJKLGKDEC(540056)}" : $"{HOMJKCMHFCE.OEFJKLGKDEC(540030)}\n {HOMJKCMHFCE.OEFJKLGKDEC(540056)}");
			}
			Action jOCLBKEECAA = () =>
			{
				IHCBNBOGPJL.CALHGCIDFHD(CS_0024_003C_003E8__locals40.mapID, CS_0024_003C_003E8__locals40.questId, CS_0024_003C_003E8__locals40.groupId, CS_0024_003C_003E8__locals40.guns, CS_0024_003C_003E8__locals40.darkZoneType, CS_0024_003C_003E8__locals40._003C_003E4__this.JCHOMONDHAK);
			};
			JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB2 = new JBJDAHEKFPF.GEAMGMBIHOP(empty, dAGKDNMBOKK2, jOCLBKEECAA, null, EIEFPGOLEPL: true, fEKDBLLCBHK, 64);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB2);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("意外的暗区类型:{0}", NKLLDOHAHLD.BIJHFJJLPGK);
		}
	}

	private void KHBALNPLGDL(NDHMMAOAIGH GBBGJIHLGHK, int EAMJDLKEBIC, ref List<EOICOPLMKAL> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		int num = GBBGJIHLGHK.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = GBBGJIHLGHK.POAEDOKBCBL(i);
			if (jABKANNGELA.OMPKIALFHKL != 0)
			{
				PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(jABKANNGELA.OMPKIALFHKL);
				if ((CJEGIHOGFNH != GMFNPIHCELL.Duty || EAMJDLKEBIC == 0 || pCODPEIDJAH.NLICOIEBJDC == EAMJDLKEBIC) && (CJEGIHOGFNH != GMFNPIHCELL.Element || EAMJDLKEBIC == -1 || EOICOPLMKAL.OMGACANCKJM(pCODPEIDJAH.FEEFMPNHIOM, (uint)EAMJDLKEBIC)))
				{
					EOICOPLMKAL item = EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
					PLDNADKNAIA.Add(item);
				}
			}
		}
	}

	private void CMHKBAHLLEL(EOICOPLMKAL HFFBNOLPGEK, int JFDBEBMJNEE, bool KOIOGLNOFPH = false)
	{
		if (KOIOGLNOFPH || BFEHKBLJPFG == null)
		{
			IFDBFJOAAJJ = JFDBEBMJNEE;
			BFEHKBLJPFG = HFFBNOLPGEK;
			if (HFFBNOLPGEK == null)
			{
				CFJILGMEIGB(ECACABAAFDJ: false);
			}
			else
			{
				NBFGPEPKDMD(HFFBNOLPGEK);
			}
		}
	}

	private void BPCBCKPCEMN(APNNAJEBNFO FPGEFLMBLHH, int JFDBEBMJNEE)
	{
		FPGEFLMBLHH.JGHOMMNALCB = JFDBEBMJNEE;
		FPGEFLMBLHH.FJCKNDEFDKB(KGLHBNLBMMA: true);
		GDACGAEBKJM gDACGAEBKJM = KDAJGNHBNAF(FPGEFLMBLHH.GHOANJEJADK);
		if (gDACGAEBKJM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"not find UnitCameraData by id:{FPGEFLMBLHH.GHOANJEJADK}.");
			return;
		}
		RepeatedField<double> repeatedField = null;
		RepeatedField<double> repeatedField2 = null;
		FDHHFHFDMNC pAPJDGEPNMB = HHLIOCMNBLP(JFDBEBMJNEE);
		switch (JFDBEBMJNEE)
		{
		case 0:
			repeatedField = gDACGAEBKJM.CAMIFDMCFPP;
			repeatedField2 = gDACGAEBKJM.KPDECFCGDNL;
			break;
		case 1:
			repeatedField = gDACGAEBKJM.FJFHEGAJBCL;
			repeatedField2 = gDACGAEBKJM.ADKBAPAMGNP;
			break;
		case 2:
			repeatedField = gDACGAEBKJM.PFFEIKBKBPM;
			repeatedField2 = gDACGAEBKJM.HJNDFNPDIKP;
			break;
		case 3:
			repeatedField = gDACGAEBKJM.NALFAAJFODE;
			repeatedField2 = gDACGAEBKJM.PMNGBDOHGFA;
			break;
		case 4:
			repeatedField = gDACGAEBKJM.ADGMOABEFDB;
			repeatedField2 = gDACGAEBKJM.CEAPCMLJGBJ;
			break;
		default:
			repeatedField = gDACGAEBKJM.CAMIFDMCFPP;
			repeatedField2 = gDACGAEBKJM.KPDECFCGDNL;
			LoggerHelper.Error("索引错误,预期外的设置");
			break;
		}
		Vector3 vector = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
		FPGEFLMBLHH.PPJGFEAOAKE.localScale = Vector3.one;
		FPGEFLMBLHH.PPJGFEAOAKE.position = vector;
		FPGEFLMBLHH.PPJGFEAOAKE.localEulerAngles = new Vector3((float)repeatedField2[0], (float)repeatedField2[1], (float)repeatedField2[2]);
		KBEBLHEANKM.CKHENGIOEJI(FPGEFLMBLHH.PPJGFEAOAKE, LayerMask.NameToLayer("Friend"));
		if (JFDBEBMJNEE == PENBNEJGFAL?.COACHGFPJNP)
		{
			PKMCADKMLAF(FPGEFLMBLHH.GHOANJEJADK, pAPJDGEPNMB, FPGEFLMBLHH.LLJMDMEOLKJ);
			HECJLPKFAHJ(vector);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OHFJCAOENLI.BNMIMODLHDJ();
		POANBDANDDK?.FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	private uint MPDIDGJICFF()
	{
		if (PENBNEJGFAL == null)
		{
			return 0u;
		}
		if (PENBNEJGFAL.JPCDKDEOKMG == null)
		{
			return 0u;
		}
		return (uint)PENBNEJGFAL.JPCDKDEOKMG.IHCHOJFOAAJ;
	}

	private void BMOPKHMMPGB()
	{
		if (POANBDANDDK != null)
		{
			POANBDANDDK.MHEEICBDOEE();
			POANBDANDDK = null;
		}
	}

	private void APEIMKMHLLB(KCFANEKNEHK AOOMDAPOHIG, uint FEEFMPNHIOM)
	{
		List<uint> list = AOOMDAPOHIG.NNLNCDFHMCM.ToList();
		list.Add(JCHOMONDHAK);
		string value = ((object)list).NGIDNAJGJGE();
		PlayerPrefs.SetString(IJNGNNBCAON.PIJJJKMCLNF($"Element{FEEFMPNHIOM}SaveGuns"), value);
	}

	private string ICJHMICNCCC()
	{
		if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzWeekly)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(903009);
		}
		if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzEthnic)
		{
			if (!NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM))
			{
				ICGIBJMKKJL.HCACLDKOOCC("意外的暗区类型:{0}", NKLLDOHAHLD.BIJHFJJLPGK);
				return HOMJKCMHFCE.OEFJKLGKDEC(903009);
			}
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(FEEFMPNHIOM);
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(540028), dataById?.LOFOELMBDBM.EFBNCCHMFCE);
		}
		ICGIBJMKKJL.HCACLDKOOCC("意外的暗区类型:{0}", NKLLDOHAHLD.BIJHFJJLPGK);
		return HOMJKCMHFCE.OEFJKLGKDEC(903009);
	}

	private void KKHEKKHOLPK()
	{
		bool flag = false;
		foreach (KeyValuePair<MFGDPCEMNDN, long> item in DKHKBHOIJMN)
		{
			MFGDPCEMNDN key = item.Key;
			long value = item.Value;
			if (EHKIDJBNNOB(value, out var MGDKBABICII))
			{
				KIELCFMDGDH.Add(key);
				flag = true;
			}
			else
			{
				string eFBNCCHMFCE = ODCOIAKIDED.KCDFELMIFOO(MGDKBABICII);
				key.FBACLELAHMH(eFBNCCHMFCE);
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (MFGDPCEMNDN item2 in KIELCFMDGDH)
		{
			DKHKBHOIJMN.Remove(item2);
		}
		KIELCFMDGDH.Clear();
		NKDLEJEPPMC();
	}

	private void PGHIKOLKMJK()
	{
		int mMDABBJGEAC = (int)NKLLDOHAHLD.MMDABBJGEAC;
		NODFEJPDEFA nODFEJPDEFA = NKLLDOHAHLD.BIJHFJJLPGK;
		switch (nODFEJPDEFA)
		{
		case NODFEJPDEFA.DzWeekly:
		{
			CIPKODKGAOE cIPKODKGAOE = GIBMCBMEBBJ.LAGPOJIDAFE(mMDABBJGEAC);
			if (cIPKODKGAOE == CIPKODKGAOE.BeReady || cIPKODKGAOE == CIPKODKGAOE.UnderLevel)
			{
				AGAKLCLLJEN.FPNPPHIPMGF(EKLHLCICAGO, ECACABAAFDJ: true);
				AGAKLCLLJEN.FPNPPHIPMGF(EHFMBNFFIDJ, ECACABAAFDJ: false);
				break;
			}
			long num = ODCOIAKIDED.EMDJNCONAFP(GIBMCBMEBBJ.GCAGCPEHKJB() - GIBMCBMEBBJ.LOGFDMFPNFI(), mMDABBJGEAC);
			if (num == 0L)
			{
				AGAKLCLLJEN.FPNPPHIPMGF(EKLHLCICAGO, ECACABAAFDJ: true);
				AGAKLCLLJEN.FPNPPHIPMGF(EHFMBNFFIDJ, ECACABAAFDJ: false);
				break;
			}
			BLPLCEAMOPM = num;
			AGAKLCLLJEN.FPNPPHIPMGF(EKLHLCICAGO, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(EHFMBNFFIDJ, ECACABAAFDJ: true);
			EHKIDJBNNOB(BLPLCEAMOPM, out var MGDKBABICII);
			string lMPKNNDBFFF = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240904), ODCOIAKIDED.KCDFELMIFOO(MGDKBABICII));
			LBDANPGCLAO(lMPKNNDBFFF);
			break;
		}
		case NODFEJPDEFA.DzEthnic:
			AGAKLCLLJEN.FPNPPHIPMGF(EHFMBNFFIDJ, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(EKLHLCICAGO, ECACABAAFDJ: true);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("意外的暗区类型:{0}", nODFEJPDEFA);
			break;
		}
	}

	private void DAIEJPOKEPG(EOICOPLMKAL HFFBNOLPGEK, int JFDBEBMJNEE, bool HIHKIIOOIDL)
	{
		GFHDFOOCLPA CS_0024_003C_003E8__locals6 = new GFHDFOOCLPA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		bool flag = !HIHKIIOOIDL;
		FDHHFHFDMNC pAPJDGEPNMB = HHLIOCMNBLP(CS_0024_003C_003E8__locals6.index);
		GAICLIBLCAK.cameraBlendFinished.RemoveAllListeners();
		if (HFFBNOLPGEK == null)
		{
			PKMCADKMLAF(0u, pAPJDGEPNMB, null, flag);
		}
		else
		{
			APNNAJEBNFO aPNNAJEBNFO = PLDIEMHMMEP.JHKPHGIPHAL((uint)HFFBNOLPGEK.ABJMLBBDLJF);
			if (aPNNAJEBNFO != null && aPNNAJEBNFO.HKIAHPPIIPP)
			{
				PKMCADKMLAF(aPNNAJEBNFO.GHOANJEJADK, pAPJDGEPNMB, aPNNAJEBNFO.LLJMDMEOLKJ, flag);
			}
			else
			{
				PKMCADKMLAF(0u, pAPJDGEPNMB, null, flag);
			}
		}
		if (flag)
		{
			GAICLIBLCAK.cameraBlendFinished.AddListener((CinemachineVirtualCameraBase virtualCamera) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.MJLBJEAIBEP(CS_0024_003C_003E8__locals6.index);
			});
		}
		else
		{
			MJLBJEAIBEP(CS_0024_003C_003E8__locals6.index);
		}
	}

	private void JNEPHKOMFAJ()
	{
		int num = GIBMCBMEBBJ.GCAGCPEHKJB();
		int pOEOBCOJNLJ = GIBMCBMEBBJ.FKDMDGBGHLF();
		for (int i = 0; i < num; i++)
		{
			int jFDBEBMJNEE = i;
			EOICOPLMKAL hFFBNOLPGEK = GIBMCBMEBBJ.ALCNJAGPAHM(jFDBEBMJNEE);
			EIFCDNLENJL(hFFBNOLPGEK, jFDBEBMJNEE, pOEOBCOJNLJ);
		}
	}

	private void NHLODCDHEDB()
	{
		POANBDANDDK?.PNPHBGHPKII();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LPODCIIGHID.GGBAEPMBPOH<EJIOHFHKOMC>(AFKDMDMGOAJ.MsgScDarkZoneStageUsableGuns, HJKIBNGAEBO);
		MJAAMFMNMOK();
		LLGHCKKNCAG();
		IFDBFJOAAJJ = -1;
		AGAKLCLLJEN.IHDPIKDLLLP(OMBLGEKENFA, LGAPNPIOIEO);
		AGAKLCLLJEN.IHDPIKDLLLP(EKLHLCICAGO, FLHLDODHMAK);
		foreach (DJFBBFELLDA item in HKOJAGKCJLL)
		{
			item.MHEEICBDOEE();
		}
		ACBMDCAFENA.GetComponent<ScrollListChild>().PNIJEOPHBEE();
		GAICLIBLCAK.cameraBlendFinished.RemoveAllListeners();
		GAICLIBLCAK.ANGBPAOJLPO();
		GAICLIBLCAK = null;
		HBOFFMCBFLO(KeyCode.Escape);
		HBOFFMCBFLO(KeyCode.None);
		BLHKGHIELEL.MHEEICBDOEE();
		BLHKGHIELEL = null;
		OHFJCAOENLI.MHEEICBDOEE();
		OHFJCAOENLI = null;
		BMOPKHMMPGB();
		if (LEENIECICIJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LEENIECICIJ);
			LEENIECICIJ = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1300u, ICKKDKLDNJF);
		PLDIEMHMMEP.GCOIBHGFMOC();
	}

	[CompilerGenerated]
	private void LBMJNDBANOH(EOICOPLMKAL HFFBNOLPGEK, int FBLOLLOFEGM)
	{
		int iFDBFJOAAJJ = IFDBFJOAAJJ;
		CFJILGMEIGB(ECACABAAFDJ: true);
		CMHKBAHLLEL(HFFBNOLPGEK, FBLOLLOFEGM, KOIOGLNOFPH: true);
		LLEFDKMPAMP();
		if (iFDBFJOAAJJ != -1)
		{
			OHFJCAOENLI.AIHNOHMJAKL.GDHKJHHKLAN(iFDBFJOAAJJ);
		}
		if (IFDBFJOAAJJ != -1)
		{
			OHFJCAOENLI.AIHNOHMJAKL.GDHKJHHKLAN(IFDBFJOAAJJ);
		}
	}

	private void CAMOGHMGKJE()
	{
		OHFJCAOENLI.GHHBFJAODKI(JCHOMONDHAK);
		BLHKGHIELEL.HJGEEPHJFBJ();
		CFJILGMEIGB(ECACABAAFDJ: false);
		JNEPHKOMFAJ();
		PGHIKOLKMJK();
		BJHIPKGFDAF();
		ODGOHBOCDOG();
		BLHKGHIELEL.CJEKKEPDMHJ();
	}

	private void MJAAMFMNMOK()
	{
		foreach (DJFBBFELLDA item in HKOJAGKCJLL)
		{
			int cOACHGFPJNP = item.COACHGFPJNP;
			int oLJEHEPDEMB = ((!HNPDKPBBNJF.JFJACGAEODM()) ? ((cOACHGFPJNP != 1 && cOACHGFPJNP != 4) ? 1 : 0) : 0);
			OJCIDLOAFEP(cOACHGFPJNP, oLJEHEPDEMB);
		}
	}

	private void IFOLBAALCPC(int MAAAEGGLGON)
	{
		foreach (DJFBBFELLDA item in HKOJAGKCJLL)
		{
			int cOACHGFPJNP = item.COACHGFPJNP;
			int oLJEHEPDEMB = ((!HNPDKPBBNJF.JFJACGAEODM()) ? ((cOACHGFPJNP != MAAAEGGLGON) ? 1 : 0) : 0);
			OJCIDLOAFEP(cOACHGFPJNP, oLJEHEPDEMB);
		}
	}

	private void DFBKBOOHLGA(uint IHCHOJFOAAJ)
	{
		if (JCHOMONDHAK == IHCHOJFOAAJ)
		{
			ICGIBJMKKJL.HCACLDKOOCC("sourceId:{0} not change", IHCHOJFOAAJ);
			return;
		}
		KGCCGNOANDA.HMKMEKMCCEH();
		BJHIPKGFDAF();
		PLDIEMHMMEP.GPCBOPEEPIM();
		JNEPHKOMFAJ();
		IADKPPCFANC(PENBNEJGFAL, HIHKIIOOIDL: true);
		JCHOMONDHAK = IHCHOJFOAAJ;
		ODGOHBOCDOG();
		BLHKGHIELEL.HJGEEPHJFBJ();
	}

	private KCFANEKNEHK CHJOEEOHIEF(uint FEEFMPNHIOM)
	{
		int eNPGNJGALOD = 5;
		string value = PlayerPrefs.GetString(IJNGNNBCAON.PIJJJKMCLNF($"Element{FEEFMPNHIOM}SaveGuns"), string.Empty);
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		List<uint> list = JsonConvert.DeserializeObject<List<uint>>(value);
		if (list == null)
		{
			return null;
		}
		int num = LKPKEOCIFAI.NFHGNKKDPII.GGEGLAAEPID;
		int index = list.Count - 1;
		uint num2 = list.get_Item(index);
		if (num2 <= num)
		{
			JCHOMONDHAK = num2;
			list.RemoveAt(index);
		}
		List<EOICOPLMKAL> list2 = ODCOIAKIDED.NFDDMIOFKJB(list, eNPGNJGALOD, JCHOMONDHAK);
		if (list2 == null)
		{
			return null;
		}
		return KCFANEKNEHK.KEOHCGODJBM(list2);
	}

	private void CPFEGMNBGBO()
	{
		JMMGDHLOJDD CS_0024_003C_003E8__locals12 = new JMMGDHLOJDD();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.gunCount = NKLLDOHAHLD.BPOOIOBJPLL;
		if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzWeekly)
		{
			uint DHIALHLNLFH = NKLLDOHAHLD.OBABGIKACIM;
			if (DHIALHLNLFH != 0)
			{
				KGCCGNOANDA = PEGHDKNILCJ(CS_0024_003C_003E8__locals12.gunCount);
				return;
			}
			bool flag = ODCOIAKIDED.BAOHNOOFGJG(CS_0024_003C_003E8__locals12.gunCount, out KGCCGNOANDA, out DHIALHLNLFH);
			EBJIDMMLKJN = DHIALHLNLFH != 0;
			NKLLDOHAHLD.OBABGIKACIM = DHIALHLNLFH;
			if (!flag)
			{
				KGCCGNOANDA = PEGHDKNILCJ(CS_0024_003C_003E8__locals12.gunCount);
			}
		}
		else if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzEthnic)
		{
			NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM);
			KHEBDPEFJDB kHEBDPEFJDB = new KHEBDPEFJDB();
			kHEBDPEFJDB.OJAABOLCFIE = NODFEJPDEFA.DzEthnic;
			kHEBDPEFJDB.PNHBNHHPGEF = FEEFMPNHIOM;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kHEBDPEFJDB, (int ret) =>
			{
				if (ret == -1000002)
				{
					ICGIBJMKKJL.HCACLDKOOCC("获取服务器编队失败!");
					CS_0024_003C_003E8__locals12._003C_003E4__this.JCHOMONDHAK = 0u;
					CS_0024_003C_003E8__locals12._003C_003E4__this.KGCCGNOANDA = CS_0024_003C_003E8__locals12._003C_003E4__this.PEGHDKNILCJ(CS_0024_003C_003E8__locals12.gunCount);
					CS_0024_003C_003E8__locals12._003C_003E4__this.CAMOGHMGKJE();
				}
			});
			KGCCGNOANDA = KCFANEKNEHK.LPOOPOALEEM(CS_0024_003C_003E8__locals12.gunCount);
		}
		else
		{
			KGCCGNOANDA = PEGHDKNILCJ(CS_0024_003C_003E8__locals12.gunCount);
			ICGIBJMKKJL.HCACLDKOOCC("意外的暗区类型:{0}", NKLLDOHAHLD.BIJHFJJLPGK);
		}
	}

	public FMDHGIFKBBP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	private void CFJILGMEIGB(bool ECACABAAFDJ)
	{
		if (!ECACABAAFDJ && MDJPGIPIPKF)
		{
			NHLODCDHEDB();
		}
		POANBDANDDK?.FPNPPHIPMGF(ECACABAAFDJ);
	}

	private void GAFDBMEIFIK(int BHPBMJDECFP)
	{
		GPHLAAGOKNJ = BHPBMJDECFP;
		ODGOHBOCDOG();
		BLHKGHIELEL.LGCNDICBEGJ();
		PGFMGLBHEFA();
	}

	public void LLGHCKKNCAG()
	{
		GAICLIBLCAK.JBIPKAJILCK();
	}

	private FDHHFHFDMNC HHLIOCMNBLP(int JFDBEBMJNEE)
	{
		FDHHFHFDMNC fDHHFHFDMNC = FDHHFHFDMNC.Position1;
		return JFDBEBMJNEE switch
		{
			0 => FDHHFHFDMNC.Position1, 
			1 => FDHHFHFDMNC.Position2, 
			2 => FDHHFHFDMNC.Position3, 
			3 => FDHHFHFDMNC.Position4, 
			4 => FDHHFHFDMNC.Position5, 
			_ => FDHHFHFDMNC.Position1, 
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		(Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarkZoneTeam) as PCLOOPLMLLF)?.FCHGPGONDMM(KGLHBNLBMMA: true);
		AGAKLCLLJEN.FPNPPHIPMGF(BGMIOADFPCM, ECACABAAFDJ: false);
		MPCNKJNKGOL();
		NPGLOBLBMMK();
		BAKFHMJIJCA();
		CAMOGHMGKJE();
	}

	private void FKOIGEMLJEB(APNNAJEBNFO BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		if (BFNMHCFDELN != APPKLJPNHMB.Close)
		{
			if (BPNAMLNEDMJ == null)
			{
				LoggerHelper.Error("DarkZoneTeamModelGameObject 为空！！");
				return;
			}
			if (BPNAMLNEDMJ.LLJMDMEOLKJ == null)
			{
				LoggerHelper.Error("DarkZoneTeamModelGameObject.gameObject 为空！！");
				return;
			}
			BPNAMLNEDMJ.PPJGFEAOAKE.SetParent(null);
			BPCBCKPCEMN(BPNAMLNEDMJ, JFDBEBMJNEE);
		}
	}

	private void HJKIBNGAEBO(EJIOHFHKOMC FEMKNDJEFEA)
	{
		NODFEJPDEFA nODFEJPDEFA = FEMKNDJEFEA.OJAABOLCFIE;
		uint num = FEMKNDJEFEA.PNHBNHHPGEF;
		NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM);
		int bPOOIOBJPLL = NKLLDOHAHLD.BPOOIOBJPLL;
		if (nODFEJPDEFA != NKLLDOHAHLD.BIJHFJJLPGK || num != FEEFMPNHIOM)
		{
			ICGIBJMKKJL.HCACLDKOOCC("服务器返回的数据和当前界面不匹配，服务器返回的dztype: {0},元素: {1}, 界面dztype: {2},元素: {3}.", nODFEJPDEFA, num, NKLLDOHAHLD.BIJHFJJLPGK, FEEFMPNHIOM);
			JCHOMONDHAK = 0u;
			KGCCGNOANDA = PEGHDKNILCJ(bPOOIOBJPLL);
		}
		else
		{
			JCHOMONDHAK = FEMKNDJEFEA.BOFNDDFNGMD;
			List<EOICOPLMKAL> list = ODCOIAKIDED.NFDDMIOFKJB(FEMKNDJEFEA.MOJENHHBOMH, bPOOIOBJPLL, JCHOMONDHAK);
			if (list == null)
			{
				KGCCGNOANDA = PEGHDKNILCJ(bPOOIOBJPLL);
			}
			else
			{
				KGCCGNOANDA = KCFANEKNEHK.KEOHCGODJBM(list);
			}
		}
		CAMOGHMGKJE();
	}

	private void ICKKDKLDNJF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MDJPGIPIPKF = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		AGAKLCLLJEN.FPNPPHIPMGF(ACBMDCAFENA, !MDJPGIPIPKF);
	}

	private void EIFCDNLENJL(EOICOPLMKAL HFFBNOLPGEK, int JFDBEBMJNEE, int POEOBCOJNLJ)
	{
		DJFBBFELLDA dJFBBFELLDA = HKOJAGKCJLL.get_Item(JFDBEBMJNEE);
		dJFBBFELLDA.PKBKGFGNFBL(HFFBNOLPGEK, JFDBEBMJNEE, POEOBCOJNLJ);
		bool iDJOLHPECMD = NKLLDOHAHLD.MCHBDLECJKA(out var FEEFMPNHIOM);
		dJFBBFELLDA.CBJBPFGBMCH(iDJOLHPECMD, FEEFMPNHIOM);
	}

	private void MNJMMEKGBFO()
	{
		if (HMGGBICOLBH != 0L)
		{
			if (EHKIDJBNNOB(HMGGBICOLBH, out var MGDKBABICII))
			{
				NKDLEJEPPMC();
				LLEFDKMPAMP();
			}
			else
			{
				AGAKLCLLJEN.MEGBENKDIPG(OHFJCAOENLI.FPCKHFEHENJ, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240901), ODCOIAKIDED.KCDFELMIFOO(MGDKBABICII)));
			}
		}
	}

	private void OJCIDLOAFEP(int DFLEKEAPNCA, int OLJEHEPDEMB)
	{
		if (DFLEKEAPNCA >= HKOJAGKCJLL.Count)
		{
			LoggerHelper.ErrorFormat("out of array,index:{0}", DFLEKEAPNCA);
			return;
		}
		DJFBBFELLDA dJFBBFELLDA = HKOJAGKCJLL.get_Item(DFLEKEAPNCA);
		if (dJFBBFELLDA != null && dJFBBFELLDA.JPCDKDEOKMG != null)
		{
			int iHCHOJFOAAJ = dJFBBFELLDA.JPCDKDEOKMG.ABJMLBBDLJF;
			PLDIEMHMMEP.JHKPHGIPHAL((uint)iHCHOJFOAAJ)?.EHOILLBDKKK(OLJEHEPDEMB);
		}
	}

	private void FPCDDOKGAAJ()
	{
		if (!GIBMCBMEBBJ.BDFCKFKNCJN)
		{
			if (POANBDANDDK != null)
			{
				LoggerHelper.ErrorFormat("人形详情界面已经初始化过了");
			}
			else
			{
				POANBDANDDK = new GNOIKLMHKHD(GDPAECIKFNC);
			}
		}
	}

	private void PLMGCEHOPKK()
	{
		if (BLPLCEAMOPM != 0L)
		{
			if (EHKIDJBNNOB(BLPLCEAMOPM, out var MGDKBABICII))
			{
				AGAKLCLLJEN.FPNPPHIPMGF(EKLHLCICAGO, ECACABAAFDJ: true);
				AGAKLCLLJEN.FPNPPHIPMGF(EHFMBNFFIDJ, ECACABAAFDJ: false);
			}
			else
			{
				string lMPKNNDBFFF = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240904), ODCOIAKIDED.KCDFELMIFOO(MGDKBABICII));
				LBDANPGCLAO(lMPKNNDBFFF);
			}
		}
	}

	private void DDJEMGJKOEJ()
	{
		if (GIBMCBMEBBJ.BDFCKFKNCJN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903727));
			return;
		}
		if (BFEHKBLJPFG == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903011));
			return;
		}
		if (PENBNEJGFAL == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903011));
			return;
		}
		if (GIBMCBMEBBJ.JPBDFEOHKOH(BFEHKBLJPFG, PENBNEJGFAL.COACHGFPJNP))
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(903013));
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(903012));
		}
		JNEPHKOMFAJ();
		NKDLEJEPPMC();
		LLEFDKMPAMP();
		MJEKJOLGPBN();
	}

	private void ALOEJNLBGAE()
	{
		if (OHFJCAOENLI != null)
		{
			LoggerHelper.ErrorFormat("所有人形选择Tab已经初始化过了");
			return;
		}
		Transform transform = AGAKLCLLJEN.KELFAFLJCMA(AFDCKGCOCBL.GetComponent<ScrollListChild>().childItem, AFDCKGCOCBL);
		OHFJCAOENLI = new DMOJAFMLIGN(transform.transform, CJEGIHOGFNH);
		if (NKLLDOHAHLD.BIJHFJJLPGK == NODFEJPDEFA.DzEthnic && DMAIBPDOCDD.PLFEPCEOJHB.PDIDMNFOMFG())
		{
			OHFJCAOENLI.DMJMDDHOFGD(DFBKBOOHLGA);
		}
		OHFJCAOENLI.CDGBJPIFIIN(AFDCKGCOCBL);
		AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.LHOBHINFLFO.transform.parent, ECACABAAFDJ: true);
		OHFJCAOENLI.AIHNOHMJAKL.FNDPOPNPFMI = JLOIKKKBKDG;
		OHFJCAOENLI.AIHNOHMJAKL.PLPAJEHLGFB = KPALKOKPGMA;
		OHFJCAOENLI.EMKDEDKGNML = GAFDBMEIFIK;
		OHFJCAOENLI.KGKKKNFCOCH();
		string iHIJNGMLPPK = ICJHMICNCCC();
		AGAKLCLLJEN.MEGBENKDIPG(OHFJCAOENLI.PADFGKGDEJN, iHIJNGMLPPK);
		AGAKLCLLJEN.FPNPPHIPMGF(OHFJCAOENLI.CELCJNLKPAD.transform.parent, ECACABAAFDJ: false);
		OHFJCAOENLI.EEFBLNKDAJP(LHAKAMMMCHM: true);
		OHFJCAOENLI.FPNPPHIPMGF(JMIBAFKJDJF: false);
		BLHKGHIELEL = Singleton<NNHAJKKJGGJ>.Instance.EMGIGOAJONI(OHFJCAOENLI.JABNNADCNAA, HGGIDGNLLBC, IHLFFLAONNM, null, MJFOEKIIKNI: true);
		BLHKGHIELEL.LGCNDICBEGJ();
	}

	private void LGAPNPIOIEO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
