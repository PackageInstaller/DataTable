using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JOCEBALPAIE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HMNDAHPLALB
	{
		public uint CNDOPKAALBE;

		public HMNDAHPLALB(uint GHKGFMEAKCM)
		{
			CNDOPKAALBE = GHKGFMEAKCM;
		}
	}

	private uint GHKGFMEAKCM;

	private List<uint> MEDKOIDPIIE = new List<uint>();

	private uint LPAMKMICPCL;

	private DLCIDMEINPP ICEEOKIEEPA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private SuperGridScrollerController LCIMIBJICDL;

	private Text ALECGJNLLNK;

	private GFButton DFKHKPJCBEP;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public JOCEBALPAIE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private bool DBPEGPCDEDB(uint IEPEBCKJHKF)
	{
		return IEPEBCKJHKF != LPAMKMICPCL;
	}

	[CompilerGenerated]
	private void IHJJFCMJBKE(object BPHHALPPCME)
	{
		Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(GHKGFMEAKCM, LPAMKMICPCL, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void HPBEBJFOBPJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		LCIMIBJICDL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Weapon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BgClose");
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = ADKMKDNDAGE;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = PMFPKGHKKNI;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		DLCIDMEINPP iMBDBDFDNLH = new DLCIDMEINPP(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		HMNDAHPLALB hMNDAHPLALB = MMCIMBBDCPD.CEGOMBCLFEM as HMNDAHPLALB;
		GHKGFMEAKCM = hMNDAHPLALB.CNDOPKAALBE;
		CABFAEFNFJI();
		EAIELJDFLDI();
		NHFEMGHNHNM();
	}

	private void NGDBENFKADG(DLCIDMEINPP OIAPNLFMIFI)
	{
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		if (LPAMKMICPCL == OIAPNLFMIFI.BJHIGAPDGBP)
		{
			LPAMKMICPCL = 0u;
			ICEEOKIEEPA = null;
		}
		else
		{
			LPAMKMICPCL = OIAPNLFMIFI.BJHIGAPDGBP;
			ICEEOKIEEPA = OIAPNLFMIFI;
			OIAPNLFMIFI.OCJHPGDFPFE(GFDABLKFBKG: true);
		}
	}

	private void NHFEMGHNHNM()
	{
		MEDKOIDPIIE.Clear();
		ALECGJNLLNK.text = "0/1";
		PPFOGGEBJNC dataById = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(GHKGFMEAKCM);
		MEDKOIDPIIE.AddRange(dataById.KPLGEAHEPBG);
		LPAMKMICPCL = 0u;
		IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(GHKGFMEAKCM);
		if (iECBCGLGBGM != null)
		{
			LPAMKMICPCL = iECBCGLGBGM.LCHBPNMACIJ;
			int num = (iECBCGLGBGM.FDDLILPKBME ? 1 : 0);
			ALECGJNLLNK.text = $"{num}/1";
		}
		MEDKOIDPIIE = MEDKOIDPIIE.OrderBy((uint IEPEBCKJHKF) => IEPEBCKJHKF != LPAMKMICPCL).ThenBy((uint w) => Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, w)).ToList();
		LCIMIBJICDL.FNDPOPNPFMI = IMEGMNLEKDE;
		LCIMIBJICDL.PLPAJEHLGFB = IBKHNIKNMJB;
		LCIMIBJICDL.NDHGHLJMJKB = MEDKOIDPIIE.Count;
		LCIMIBJICDL.OOBMAFNFHCM();
		EBPOFLJGDIC.DHNDPMHPEJB(LCIMIBJICDL.transform);
		for (int num2 = 0; num2 < MEDKOIDPIIE.Count; num2++)
		{
			if (MEDKOIDPIIE.get_Item(num2) == LPAMKMICPCL)
			{
				LCIMIBJICDL.CHMBEHKCGJE(num2);
				break;
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LPAMKMICPCL = 0u;
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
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

	private void ADKMKDNDAGE(GameObject PJIBLJBPEAO)
	{
		if (LPAMKMICPCL == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(440032));
			return;
		}
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(LPAMKMICPCL);
		MessageBox.KMAIKLFCPGD(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(440034), dataById.LOFOELMBDBM.EFBNCCHMFCE), (object BPHHALPPCME) =>
		{
			Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(GHKGFMEAKCM, LPAMKMICPCL, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
			});
		});
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MEDKOIDPIIE.Count && OIAPNLFMIFI.DMLAAAJAFLL is DLCIDMEINPP dLCIDMEINPP)
		{
			uint num = MEDKOIDPIIE.get_Item(JFDBEBMJNEE);
			dLCIDMEINPP.PKBKGFGNFBL(num, NGDBENFKADG);
			if (num == LPAMKMICPCL)
			{
				ICEEOKIEEPA = dLCIDMEINPP;
			}
			dLCIDMEINPP.OCJHPGDFPFE(num == LPAMKMICPCL);
		}
	}
}
