using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMABOKFJLMB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CAHLOPCOOEE
	{
		public uint KOKKEMABOMA;

		public CAHLOPCOOEE()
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

	private uint KBOGGDOGLHB;

	private OIJFLKHENML BDCGBOKJNDA;

	private List<uint> COEPDOMKBKH = new List<uint>();

	private List<LLBFAJEKOAI> FJCKKPPFOEF = new List<LLBFAJEKOAI>();

	private uint DBJNJEMPMIM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private RectTransform ABDALNLHEPI;

	private RectTransform HFGHFMJGDEH;

	private SuperGridScrollerController JBOBDDPIHMG;

	private RectTransform COMMPNEGLEG;

	private Button DCIBENLFOJL;

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		JBOBDDPIHMG.FNDPOPNPFMI = GMEFNBIMCGK;
		JBOBDDPIHMG.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	public MMABOKFJLMB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is CAHLOPCOOEE cAHLOPCOOEE)
		{
			KBOGGDOGLHB = cAHLOPCOOEE.KOKKEMABOMA;
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			FJCKKPPFOEF.get_Item(i).MHEEICBDOEE();
		}
		FJCKKPPFOEF.Clear();
		base.FALCDMCOLAO();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		if (COEPDOMKBKH.Count <= 0)
		{
			OBBAHOMKLNP();
			return;
		}
		if (DBJNJEMPMIM == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1122));
			return;
		}
		IOBECPBBLBO dKMPBDOFJNA = new IOBECPBBLBO
		{
			BBIPLPPPFFN = KBOGGDOGLHB,
			MLOGMAKDOEA = { DBJNJEMPMIM },
			DLNMMODBIIJ = 1u
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, checked((int errorCode) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC5*/;
		}));
		OBBAHOMKLNP();
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PPLNFIIFLHP(LLBFAJEKOAI OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && OIAPNLFMIFI.MDOEPDEILIN != null && OIAPNLFMIFI.MDOEPDEILIN.FJOHFBDLKDH.Count > 0)
		{
			DBJNJEMPMIM = (uint)OIAPNLFMIFI.MDOEPDEILIN.FJOHFBDLKDH[0];
		}
		List<LoopGridViewItem> list = JBOBDDPIHMG.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			LHHHPBKIBJF(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
		COMMPNEGLEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cancel");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		BDCGBOKJNDA = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KBOGGDOGLHB);
		if ((long)BDCGBOKJNDA.PAPJDGEPNMB == 127)
		{
			MDPHBEDHNFI.text = BDCGBOKJNDA.LOFOELMBDBM.EFBNCCHMFCE;
			CKGDPONIFDJ();
			COMMPNEGLEG.KJKHOEOBEPE(COEPDOMKBKH.Count > 0);
		}
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		LLBFAJEKOAI lLBFAJEKOAI = (LLBFAJEKOAI)(OIAPNLFMIFI.DMLAAAJAFLL = new LLBFAJEKOAI(OIAPNLFMIFI.HEBBAPGFALO));
		lLBFAJEKOAI.BIAOPJMJOEO(PPLNFIIFLHP);
		FJCKKPPFOEF.Add(lLBFAJEKOAI);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is LLBFAJEKOAI lLBFAJEKOAI)
		{
			uint num = COEPDOMKBKH.get_Item(JFDBEBMJNEE);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(Singleton<CPEBOKAGMIK>.Instance.ADIDLNLACOG(num));
			if (dataById != null)
			{
				lLBFAJEKOAI.PKBKGFGNFBL(dataById);
				bool flag = DBJNJEMPMIM == num;
				lLBFAJEKOAI.OCJHPGDFPFE(flag);
				lLBFAJEKOAI.LJIFGCCBABD(!flag);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (COEPDOMKBKH.Count > 0)
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			JBOBDDPIHMG.FHFAPLPACHG(COEPDOMKBKH.Count);
		}
		else
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void CKGDPONIFDJ()
	{
		COEPDOMKBKH.Clear();
		foreach (int item in BDCGBOKJNDA.FJOHFBDLKDH)
		{
			HPCFEEFLHGJ dataById = LKPKEOCIFAI.ANHGPKLEHEB.GetDataById(item);
			if (dataById == null)
			{
				return;
			}
			foreach (uint item2 in dataById.BJHIGAPDGBP)
			{
				if (!Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(item2))
				{
					uint eONGALBBLOO = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item2).ICEADEAOIJM;
					LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(eONGALBBLOO);
					if (lDLDDKKCPLH.NFMJLLHLHJE() && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= lDLDDKKCPLH.MLJBDOFEPOG.MKLECLPNDJG)
					{
						COEPDOMKBKH.Add(item2);
					}
				}
			}
		}
		COEPDOMKBKH.Sort((uint l, uint r) =>
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(l);
			OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(r);
			int num = -dataById2.MFEDIPDEJIO.CompareTo(dataById3.MFEDIPDEJIO);
			if (num == 0)
			{
				uint num2 = Singleton<CPEBOKAGMIK>.Instance.ADIDLNLACOG(l);
				uint value = Singleton<CPEBOKAGMIK>.Instance.ADIDLNLACOG(r);
				num = -num2.CompareTo(value);
			}
			return num;
		});
	}
}
