using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNDOEBANIFF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FOFFOBEIDNN
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public uint DONIJOKCEHD;

		public FIIHKPPPKLA KNPGPGKIGOM;

		public OABCBKACBDC HKDEECGGNOD;

		public FOFFOBEIDNN(uint DJNFMGONDPM, uint KDABBICNPDJ, uint DONIJOKCEHD, FIIHKPPPKLA KNPGPGKIGOM, OABCBKACBDC HKDEECGGNOD = OABCBKACBDC.ActivityJigsaw)
		{
			this.DJNFMGONDPM = DJNFMGONDPM;
			this.KDABBICNPDJ = KDABBICNPDJ;
			this.DONIJOKCEHD = DONIJOKCEHD;
			this.KNPGPGKIGOM = KNPGPGKIGOM;
			this.HKDEECGGNOD = HKDEECGGNOD;
		}
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private uint DONIJOKCEHD;

	private FIIHKPPPKLA KNPGPGKIGOM;

	private bool JDLFKPACGLO;

	private long HAKHMKADMOO;

	private KCGABDGICPG EJHHACEDMEB;

	private uint NJEEJDIOPKA = 2u;

	private OABCBKACBDC HKDEECGGNOD = OABCBKACBDC.ActivityJigsaw;

	private uint JFIKNMHKDKE;

	private AKBODMEOFFN BJBKIFINCEE;

	private float BILAIJGNGMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text MDPHBEDHNFI;

	private Text DCMBJCNLOPN;

	private SuperGridScrollerController KNNILINMBDD;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!JDLFKPACGLO && !(Time.time - BILAIJGNGMJ < 1f))
		{
			BILAIJGNGMJ = Time.time;
			IAOOMKHPKAL();
		}
	}

	private void IAOOMKHPKAL()
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > HAKHMKADMOO)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270354), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
			JDLFKPACGLO = true;
			return;
		}
		foreach (LoopGridViewItem item in KNNILINMBDD.MPMPDFCPKKC())
		{
			((CBDEGLBEBDH)item.DMLAAAJAFLL).IAOOMKHPKAL();
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		CBDEGLBEBDH cBDEGLBEBDH = new CBDEGLBEBDH(OIAPNLFMIFI.HEBBAPGFALO);
		cBDEGLBEBDH.LEFEMHFPPKA(DJNFMGONDPM, KDABBICNPDJ, JFIKNMHKDKE, KNPGPGKIGOM);
		OIAPNLFMIFI.DMLAAAJAFLL = cBDEGLBEBDH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public BNDOEBANIFF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < Singleton<IBNODCBIFKG>.Instance.EAKOHCABGIC.Count && OIAPNLFMIFI.DMLAAAJAFLL is CBDEGLBEBDH cBDEGLBEBDH)
		{
			uint bJHIGAPDGBP = Singleton<IBNODCBIFKG>.Instance.EAKOHCABGIC.get_Item(JFDBEBMJNEE).BJHIGAPDGBP;
			EIIJGLMENCA dMLAAAJAFLL = Singleton<IBNODCBIFKG>.Instance.KBOCGKEKJLM(bJHIGAPDGBP);
			cBDEGLBEBDH.PKBKGFGNFBL(dMLAAAJAFLL);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		KNNILINMBDD.NDHGHLJMJKB = Singleton<IBNODCBIFKG>.Instance.EAKOHCABGIC.Count;
		KNNILINMBDD.OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		KNNILINMBDD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Chapter");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		FOFFOBEIDNN fOFFOBEIDNN = MMCIMBBDCPD.CEGOMBCLFEM as FOFFOBEIDNN;
		DJNFMGONDPM = fOFFOBEIDNN.DJNFMGONDPM;
		KDABBICNPDJ = fOFFOBEIDNN.KDABBICNPDJ;
		DONIJOKCEHD = fOFFOBEIDNN.DONIJOKCEHD;
		KNPGPGKIGOM = fOFFOBEIDNN.KNPGPGKIGOM;
		JDLFKPACGLO = false;
		HAKHMKADMOO = KNPGPGKIGOM.ONICPOLHFEP;
		HKDEECGGNOD = fOFFOBEIDNN.HKDEECGGNOD;
		JFIKNMHKDKE = Singleton<NAPNGFEDADM>.Instance.ICFLMLPCGLO(HKDEECGGNOD, DJNFMGONDPM);
		CPCHHGOFGPK.ALFGLFCAOLK(MLLNNPOCEDM.transform, DJNFMGONDPM, NJEEJDIOPKA, (uint)HKDEECGGNOD, JFIKNMHKDKE);
		CABFAEFNFJI();
		EAIELJDFLDI();
		EJHHACEDMEB = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		KNNILINMBDD.FNDPOPNPFMI = IMEGMNLEKDE;
		KNNILINMBDD.PLPAJEHLGFB = IBKHNIKNMJB;
		BJBKIFINCEE = LKPKEOCIFAI.IAEIPDGGEOO.GetDataById(DONIJOKCEHD);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(BJBKIFINCEE.LOFOELMBDBM);
		DCMBJCNLOPN.text = JPKBLHJDOAI.MEKONCAOKFG(BJBKIFINCEE.JNKJGPLPKNN);
		KNNILINMBDD.NDHGHLJMJKB = Singleton<IBNODCBIFKG>.Instance.EAKOHCABGIC.Count;
		KNNILINMBDD.OOBMAFNFHCM();
	}
}
