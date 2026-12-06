using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MCNCGGEEOPN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int KAJCKBJBJPD;

	private List<ulong> JJOLMIDHPNO = new List<ulong>();

	private HashSet<uint> IIBDCPMLHCO = new HashSet<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text MDPHBEDHNFI;

	private Text PCJMFIDHHLB;

	[CompilerGenerated]
	private void HDKOFHOGDBM(GameObject PJIBLJBPEAO)
	{
		GIPNOCEGADK();
	}

	private void EKIFFOHJCLB()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(823011);
		PCJMFIDHHLB.text = HOMJKCMHFCE.OEFJKLGKDEC(823012);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	[CompilerGenerated]
	private void GJMCGFHLDNI(GameObject PJIBLJBPEAO)
	{
		JOGIKFINNPM();
	}

	private void IPALLIBENGJ()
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

	private void CKFJPGJHCNL(AAAFJHGOHMK NBHHMILKFJB)
	{
		if (NBHHMILKFJB != null)
		{
			uint cIELNHAOMNP = NBHHMILKFJB.CIELNHAOMNP;
			if (IIBDCPMLHCO.Contains(cIELNHAOMNP))
			{
				IIBDCPMLHCO.Remove(cIELNHAOMNP);
				NBHHMILKFJB.OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
			else
			{
				IIBDCPMLHCO.Add(cIELNHAOMNP);
				NBHHMILKFJB.OCJHPGDFPFE(AEGBDPPNNHC: true);
			}
		}
	}

	private void GIPNOCEGADK()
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

	private void JOGIKFINNPM()
	{
		if (IIBDCPMLHCO.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(823013);
			return;
		}
		if (!Singleton<CDKEAIBCBLG>.Instance.JAJIJLGPKKC())
		{
			PDOCNHDPILG.LMNJKPJOPIG(823014);
			return;
		}
		List<CCACJCMPLPE> aDOJKENBDPO = null;
		if (KAJCKBJBJPD == 1)
		{
			aDOJKENBDPO = Singleton<CDKEAIBCBLG>.Instance.GBEJJHCGDCB(IIBDCPMLHCO);
		}
		List<GFPDJEOLCMC> gDDOBNLKFIG = null;
		if (KAJCKBJBJPD == 2)
		{
			gDDOBNLKFIG = Singleton<CDKEAIBCBLG>.Instance.JKOBLLPIHGN(IIBDCPMLHCO);
		}
		Singleton<CDKEAIBCBLG>.Instance.NLJHENHNHMF(aDOJKENBDPO, gDDOBNLKFIG, OLNJLCGMCGL: false, (int ONIFPOFFDEJ) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823015));
			OBBAHOMKLNP();
		});
	}

	[CompilerGenerated]
	private void HBILOHMAPBG(GameObject PJIBLJBPEAO)
	{
		IPALLIBENGJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
	}

	[CompilerGenerated]
	private void KOLPPNJCIEC(int ONIFPOFFDEJ)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823015));
		OBBAHOMKLNP();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		AAAFJHGOHMK aAAFJHGOHMK = OIAPNLFMIFI.DMLAAAJAFLL as AAAFJHGOHMK;
		uint num = 0u;
		if (KAJCKBJBJPD == 1)
		{
			num = (uint)(JFDBEBMJNEE + 1);
		}
		else if (KAJCKBJBJPD == 2)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < repeatedField.Count)
			{
				num = repeatedField[JFDBEBMJNEE];
			}
		}
		if (num != 0)
		{
			aAAFJHGOHMK?.PKBKGFGNFBL(KAJCKBJBJPD, num, CKFJPGJHCNL);
			aAAFJHGOHMK.OCJHPGDFPFE(IIBDCPMLHCO.Contains((uint)JFDBEBMJNEE));
		}
	}

	[CompilerGenerated]
	private void PKFPDANGDHN(GameObject PJIBLJBPEAO)
	{
		IANMBBGCGEH();
	}

	public MCNCGGEEOPN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		KAJCKBJBJPD = (int)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void BBAHFHJFANH()
	{
		if (KAJCKBJBJPD == 1)
		{
			CMKMNMPAKDE.NDHGHLJMJKB = 6;
		}
		else if (KAJCKBJBJPD == 2)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
			CMKMNMPAKDE.NDHGHLJMJKB = repeatedField.Count;
		}
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BBAHFHJFANH();
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		AAAFJHGOHMK iMBDBDFDNLH = new AAAFJHGOHMK(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IPALLIBENGJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GIPNOCEGADK();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IANMBBGCGEH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JOGIKFINNPM();
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PCJMFIDHHLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleDes");
	}

	private void IANMBBGCGEH()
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
}
