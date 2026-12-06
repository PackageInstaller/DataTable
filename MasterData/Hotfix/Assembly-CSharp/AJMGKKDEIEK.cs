using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJMGKKDEIEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint CCMKHOBFOCB;

	private DDGLJAGIPOG JKFAANKGPAN;

	private List<JOPIFKDFMPK> IDAIGCINHMC;

	private Dictionary<uint, HIOBJGADGBK> EACOIDDBLJG = new Dictionary<uint, HIOBJGADGBK>();

	private uint INLGGFJDACP;

	private List<uint> EPOGMIKCMCC;

	private Transform ADDPFEIOHBH;

	private List<MJHJCPICCOD> JLPIKGDHLNL = new List<MJHJCPICCOD>();

	private HIOBJGADGBK CLLCDBDKKPP;

	private int PJEFIHNCAPN;

	private bool MFKADNDLBPF = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Text PGNJGOFEKHH;

	private Text KBADMONMIGD;

	private Text LDIMAGLOLCN;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform BELDFIMLLEP;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild KOAOKFEEHHA;

	private ScrollRect ODDKEKFADEO;

	private SuperGridScrollerController CMKMNMPAKDE;

	private GFGridLayoutGroup GNALLDOEICN;

	private RectTransform BFOOKOHMLPL;

	private RectTransform BJDKKBHOBPJ;

	private RectTransform GNOOOKHNMEK;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
	}

	private void KFABCALALBH()
	{
		BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (JKFAANKGPAN.JKBFIAPPDKF.AFMEPJCNMBN.Count == 0)
		{
			BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		foreach (KeyValuePair<uint, uint> item in JKFAANKGPAN.JKBFIAPPDKF.AFMEPJCNMBN)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(BFOOKOHMLPL, OCGOGGDCOFE: true);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: false);
			mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: false);
			mJHJCPICCOD.PPCLPDHBEPJ(PPNJJMCIFDC);
			JLPIKGDHLNL.Add(mJHJCPICCOD);
			EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, mJHJCPICCOD.IGPGPFPFPKL(), GNOOOKHNMEK);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void JPNFHOADBNI(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CINGBNDIAGE);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HIOBJGADGBK hIOBJGADGBK = (HIOBJGADGBK)OIAPNLFMIFI.DMLAAAJAFLL;
		if (JFDBEBMJNEE < IDAIGCINHMC.Count)
		{
			JOPIFKDFMPK jOPIFKDFMPK = IDAIGCINHMC.get_Item(JFDBEBMJNEE);
			hIOBJGADGBK.PKBKGFGNFBL(jOPIFKDFMPK);
			hIOBJGADGBK.NBLAJEOAMBG(MLENGMIAAJN);
			if (MFKADNDLBPF && jOPIFKDFMPK.FNLGCMJABCJ && !jOPIFKDFMPK.ANCLLGMIGPE)
			{
				MFKADNDLBPF = false;
				CLLCDBDKKPP = hIOBJGADGBK;
				PJEFIHNCAPN = JFDBEBMJNEE;
				hIOBJGADGBK.MMLIJLICKMB(PLFPEGCIDLJ: true);
			}
			else
			{
				hIOBJGADGBK.DLDNACPGEMK(NLALMFKELLJ);
			}
			if (jOPIFKDFMPK.MOMNFLLAMCD())
			{
				jOPIFKDFMPK.ELJKDMLNCNN();
			}
			EACOIDDBLJG.set_Item(jOPIFKDFMPK.BJHIGAPDGBP, hIOBJGADGBK);
			if (JFDBEBMJNEE == IDAIGCINHMC.Count - 1)
			{
				CMKMNMPAKDE.CHMBEHKCGJE(PJEFIHNCAPN);
			}
			LuaBindingNew component = hIOBJGADGBK.IIOABMACGMK.GetComponent<LuaBindingNew>();
			component.BOMPAAMLPKN();
			component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, component.JOKJKBCBJAG("mBtn_Self").transform, null, PPMBNIEFEDN.Common_Submit, hIOBJGADGBK.PIOLGGEOKDC ? 103404 : 103406);
		}
	}

	private void PPNJJMCIFDC(MJHJCPICCOD ELEIGOAOFKF)
	{
		if (INLGGFJDACP > EPOGMIKCMCC.Count)
		{
			ELEIGOAOFKF.MFHKLOCOCCF();
			return;
		}
		if (JKFAANKGPAN.EDLALKJILIH)
		{
			ELEIGOAOFKF.MFHKLOCOCCF();
			return;
		}
		Singleton<KILGDGPEMBF>.Instance.KJBIAIFOFKO(JKFAANKGPAN.BJHIGAPDGBP, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO.PDGJBGCPCDD())
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CINGBNDIAGE);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
			}
		});
	}

	private void NLALMFKELLJ()
	{
		CLLCDBDKKPP?.MMLIJLICKMB(PLFPEGCIDLJ: false);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FFIHABJCMFF()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void FDHADFIECAJ()
	{
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		GNALLDOEICN.KJKHOEOBEPE(JLDANEKNAAH: true);
		HFNPHAELKID.text = JKFAANKGPAN.JJDHDCMAPJF;
		INLGGFJDACP = JKFAANKGPAN.JKBFIAPPDKF.CDDHKLFMIPN;
		EPOGMIKCMCC = JKFAANKGPAN.HADNAMMMMMK();
		OBOADNPLNMF();
		KFABCALALBH();
		BBLKKICJLDN();
		FDHADFIECAJ();
		EAIELJDFLDI();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HEIOIBOCHLK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CINGBNDIAGE()
	{
		BBLKKICJLDN();
		FDHADFIECAJ();
	}

	private void OBOADNPLNMF()
	{
		IDAIGCINHMC = JKFAANKGPAN.EPNOAJKPMFH;
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		CMKMNMPAKDE.NDHGHLJMJKB = IDAIGCINHMC.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	private void KEIIAFBCGAK()
	{
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			JKFAANKGPAN = MMCIMBBDCPD.CEGOMBCLFEM as DDGLJAGIPOG;
		}
		else
		{
			LoggerHelper.Error("UISimCombatTeachingChapterPanel UIParam.UserData is null");
		}
	}

	private void BBLKKICJLDN()
	{
		BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (JKFAANKGPAN.JKBFIAPPDKF.AFMEPJCNMBN.Count == 0)
		{
			BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		foreach (MJHJCPICCOD item in JLPIKGDHLNL)
		{
			item.LIECKMJFODD(JMIBAFKJDJF: false);
			item.OEHACFHOMIH(CEBFNMDHFAA: false);
			if (INLGGFJDACP != 0 && INLGGFJDACP <= EPOGMIKCMCC.Count)
			{
				if (JKFAANKGPAN.EDLALKJILIH)
				{
					item.OEHACFHOMIH(CEBFNMDHFAA: true);
				}
				else
				{
					item.LIECKMJFODD(JMIBAFKJDJF: true);
				}
			}
		}
		PGNJGOFEKHH.text = "0";
		ColorUtility.TryParseHtmlString("#EFEFEF", out var color);
		PGNJGOFEKHH.color = color;
		KBADMONMIGD.text = "/" + INLGGFJDACP;
		if (INLGGFJDACP > EPOGMIKCMCC.Count)
		{
			PGNJGOFEKHH.text = EPOGMIKCMCC.Count.ToString();
			LDIMAGLOLCN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103412));
			return;
		}
		ColorUtility.TryParseHtmlString("#F18646", out color);
		PGNJGOFEKHH.color = color;
		PGNJGOFEKHH.text = INLGGFJDACP.ToString();
		if (JKFAANKGPAN.EDLALKJILIH)
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(103413);
		}
		else
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(103410);
		}
	}

	public AJMGKKDEIEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		GNALLDOEICN = EBPOFLJGDIC.GMBACJEEACH<GFGridLayoutGroup>("mGFGridLayoutGroup_Content");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
		GNOOOKHNMEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS");
	}

	private void MLENGMIAAJN(uint ADNKHKKOOFP, JOPIFKDFMPK HPMIJGHBOLO)
	{
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(HPMIJGHBOLO.HPOFMLPILJM.BJHIGAPDGBP);
		HNOIJIAPLAD hPOFMLPILJM = HPMIJGHBOLO.HPOFMLPILJM;
		Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(hPOFMLPILJM, hBPIDIGCCAA, 0u);
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		HIOBJGADGBK iMBDBDFDNLH = new HIOBJGADGBK(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NBMOCKPCHGI();
		KEIIAFBCGAK();
		foreach (KeyValuePair<uint, HIOBJGADGBK> item in EACOIDDBLJG)
		{
			item.Value.MHEEICBDOEE();
		}
		EACOIDDBLJG.Clear();
		foreach (MJHJCPICCOD item2 in JLPIKGDHLNL)
		{
			item2.MHEEICBDOEE();
		}
	}
}
