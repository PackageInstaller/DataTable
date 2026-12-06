using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBAOPKEAMPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class COBFBEOPAIE
	{
		public uint KGJBIMFJJDJ;

		public uint JGJAGAHODOA;

		public override bool Equals(object BPNAMLNEDMJ)
		{
			COBFBEOPAIE cOBFBEOPAIE = null;
			if (BPNAMLNEDMJ is COBFBEOPAIE)
			{
				cOBFBEOPAIE = BPNAMLNEDMJ as COBFBEOPAIE;
				if (cOBFBEOPAIE.KGJBIMFJJDJ == KGJBIMFJJDJ)
				{
					return cOBFBEOPAIE.JGJAGAHODOA == JGJAGAHODOA;
				}
				return false;
			}
			return false;
		}

		public COBFBEOPAIE()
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

	private long BHGIIOLFMDH;

	private KOBPNDINKPM BJIKPGAKIOL;

	private List<COBFBEOPAIE> NLNIAEPEKOI = new List<COBFBEOPAIE>();

	private long JCFDAMEPHAE;

	private AJKNCHEJGEA POMJAFHMFNI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KHCLNLONIIC;

	private Text LDIMAGLOLCN;

	private Button LNIGMFIGPME;

	private GFButton GIGJPDDLAFF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private void MPLDDJLAILH()
	{
		for (int i = 0; i < BJIKPGAKIOL.EABLNAMPHNJ.Count; i++)
		{
			HKKPHCPLLJM dataById = LKPKEOCIFAI.DCBMECMIJED.GetDataById(BJIKPGAKIOL.EABLNAMPHNJ[i]);
			if (dataById == null)
			{
				break;
			}
			for (int j = 0; j < dataById.OFKMGJCHFII.Count; j++)
			{
				GHNJMHJJFPA dataById2 = LKPKEOCIFAI.DICCIMEAJGF.GetDataById(dataById.OFKMGJCHFII[j]);
				if (dataById2 == null)
				{
					return;
				}
				for (int k = 0; k < dataById2.CMGAMLEHGHL.Count; k++)
				{
					COBFBEOPAIE cOBFBEOPAIE = new COBFBEOPAIE();
					cOBFBEOPAIE.KGJBIMFJJDJ = dataById2.LDAEOACEHHM;
					cOBFBEOPAIE.JGJAGAHODOA = dataById2.CMGAMLEHGHL[k];
					if (!NLNIAEPEKOI.Contains(cOBFBEOPAIE))
					{
						NLNIAEPEKOI.Add(cOBFBEOPAIE);
					}
				}
			}
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as NPNLIHABCLN).PKBKGFGNFBL(NLNIAEPEKOI.get_Item(JFDBEBMJNEE));
	}

	[CompilerGenerated]
	private void MMLEFEKBCBF(object GLMFLEDLPEK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 35;
		/*Error near IL_0005: Invalid branch target*/;
	}

	private void KFFLGAFACJG(long HAKHMKADMOO)
	{
		JCFDAMEPHAE = HAKHMKADMOO;
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		long num = JCFDAMEPHAE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num <= 0)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(903725), null, (object GLMFLEDLPEK) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 35;
				/*Error near IL_0005: Invalid branch target*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
			return;
		}
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= JCFDAMEPHAE)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(903725), null, (object GLMFLEDLPEK) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((int[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 35;
					/*Error near IL_0005: Invalid branch target*/;
				}, KOOODOBOGBA.OFPKOLFGBEM.Default);
				POMJAFHMFNI.OFCHJEBIIKP();
				POMJAFHMFNI = null;
			}
		}, null, (int)num + 1);
	}

	public OBAOPKEAMPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		NPNLIHABCLN iMBDBDFDNLH = new NPNLIHABCLN(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CIBHKKGJLFC()
	{
		KHCLNLONIIC.text = BJIKPGAKIOL.MOLMKCBPIAH.EFBNCCHMFCE;
		LDIMAGLOLCN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903098) + " " + DKPKAKAEJLO.ODOGCFLNIEM(BJIKPGAKIOL.OLFFCCHBKAN).ToString("yyyy-MM-dd HH:mm") + " ~ " + DKPKAKAEJLO.ODOGCFLNIEM(BJIKPGAKIOL.OLHCEDOOEKK).ToString("yyyy-MM-dd HH:mm"));
		if (BJIKPGAKIOL != null)
		{
			MPLDDJLAILH();
			CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
			CMKMNMPAKDE.NDHGHLJMJKB = NLNIAEPEKOI.Count;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		NLNIAEPEKOI.Clear();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KHCLNLONIIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityName");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		LNIGMFIGPME = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BattleClose");
		GIGJPDDLAFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpList");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneQuestChapterPanel);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		BHGIIOLFMDH = (long)MMCIMBBDCPD.CEGOMBCLFEM;
		BJIKPGAKIOL = LKPKEOCIFAI.GCDAELJBFOJ.GetDataById(BHGIIOLFMDH);
		CIBHKKGJLFC();
		if (BJIKPGAKIOL != null)
		{
			KFFLGAFACJG(BJIKPGAKIOL.OLHCEDOOEKK);
		}
	}

	[CompilerGenerated]
	private void AKHEGOFAFHJ(object BPHHALPPCME)
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < JCFDAMEPHAE)
		{
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(903725), null, (object GLMFLEDLPEK) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 35;
			/*Error near IL_0005: Invalid branch target*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.Default);
		POMJAFHMFNI.OFCHJEBIIKP();
		POMJAFHMFNI = null;
	}

	[CompilerGenerated]
	private void DJMJOEBNGCO(object GLMFLEDLPEK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 35;
		/*Error near IL_0005: Invalid branch target*/;
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
	}
}
