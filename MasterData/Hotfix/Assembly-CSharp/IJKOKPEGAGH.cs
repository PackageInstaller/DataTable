using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IJKOKPEGAGH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AJHFGBHEEPJ
	{
		public uint LPONIGMCBGN;

		public bool MOMJPJODJGC;

		public List<FKLGDKPLALF> BOBGACJIBLL;

		public int KDJDMBKPEJE => BOBGACJIBLL.Count;

		public AJHFGBHEEPJ(uint NLICOIEBJDC)
		{
			LPONIGMCBGN = NLICOIEBJDC;
			BOBGACJIBLL = new List<FKLGDKPLALF>();
		}
	}

	private List<ulong> JJOLMIDHPNO = new List<ulong>();

	private List<AJHFGBHEEPJ> FPEKFCFEMOC;

	private Dictionary<uint, AJHFGBHEEPJ> IMODDCLFHFL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text MDPHBEDHNFI;

	private Text PCJMFIDHHLB;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private void EKIFFOHJCLB()
	{
		FPEKFCFEMOC = new List<AJHFGBHEEPJ>();
		IMODDCLFHFL = new Dictionary<uint, AJHFGBHEEPJ>();
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(398110);
		PCJMFIDHHLB.text = HOMJKCMHFCE.OEFJKLGKDEC(398111);
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			AJHFGBHEEPJ aJHFGBHEEPJ = new AJHFGBHEEPJ(nJEACMNLNFB.BJHIGAPDGBP);
			FPEKFCFEMOC.Add(aJHFGBHEEPJ);
			IMODDCLFHFL.Add(nJEACMNLNFB.BJHIGAPDGBP, aJHFGBHEEPJ);
		}
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	[CompilerGenerated]
	private void OEDGBNFEBLN(GameObject PJIBLJBPEAO)
	{
		GIPNOCEGADK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BBAHFHJFANH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PCJMFIDHHLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleDes");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	[CompilerGenerated]
	private void ELGIGEPPMME(GameObject PJIBLJBPEAO)
	{
		IPALLIBENGJ();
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

	private void BBAHFHJFANH()
	{
		Dictionary<uint, List<FKLGDKPLALF>> dictionary = Singleton<BBKGKPONGKH>.Instance.HJPIILBJLLL;
		FPEKFCFEMOC.Clear();
		foreach (KeyValuePair<uint, List<FKLGDKPLALF>> item in dictionary)
		{
			IMODDCLFHFL.TryGetValue(item.Key, out var value);
			if (value == null)
			{
				LoggerHelper.Error($"mylog:错误的配件技能{item.Key}");
				return;
			}
			value.LPONIGMCBGN = item.Key;
			value.MOMJPJODJGC = false;
			value.BOBGACJIBLL = item.Value;
			FPEKFCFEMOC.Add(value);
		}
		FPEKFCFEMOC = (from o in FPEKFCFEMOC
			orderby (o.KDJDMBKPEJE <= 0) ? uint.MaxValue : o.LPONIGMCBGN, o.LPONIGMCBGN
			select o).ToList();
		CMKMNMPAKDE.NDHGHLJMJKB = FPEKFCFEMOC.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void BHOHHGOHPHB(CFDAELKBPEF NBHHMILKFJB, AJHFGBHEEPJ LMMJOEPDIDN)
	{
		LMMJOEPDIDN.MOMJPJODJGC = !LMMJOEPDIDN.MOMJPJODJGC;
		NBHHMILKFJB.OCJHPGDFPFE(LMMJOEPDIDN.MOMJPJODJGC);
	}

	[CompilerGenerated]
	private void DIFBNLBPJDN(GameObject PJIBLJBPEAO)
	{
		JOGIKFINNPM();
	}

	private void JOGIKFINNPM()
	{
		foreach (AJHFGBHEEPJ item in FPEKFCFEMOC)
		{
			if (!item.MOMJPJODJGC)
			{
				continue;
			}
			foreach (FKLGDKPLALF item2 in item.BOBGACJIBLL)
			{
				JJOLMIDHPNO.Add(item2.EJNJEKKMDMC);
			}
		}
		if (JJOLMIDHPNO.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(398114);
			return;
		}
		if (!Singleton<BBKGKPONGKH>.Instance.JAJIJLGPKKC())
		{
			PDOCNHDPILG.LMNJKPJOPIG(251043);
			return;
		}
		Singleton<BBKGKPONGKH>.Instance.HJGPOIMEOFL(JJOLMIDHPNO, OLNJLCGMCGL: false, (int ONIFPOFFDEJ) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398115));
			OBBAHOMKLNP();
		});
	}

	[CompilerGenerated]
	private void CKPPOIDCOLE(int ONIFPOFFDEJ)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398115));
		OBBAHOMKLNP();
	}

	public IJKOKPEGAGH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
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

	[CompilerGenerated]
	private void NFCLKMHKJCF(GameObject PJIBLJBPEAO)
	{
		IANMBBGCGEH();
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

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		AJHFGBHEEPJ dMLAAAJAFLL = FPEKFCFEMOC.get_Item(JFDBEBMJNEE);
		(OIAPNLFMIFI.DMLAAAJAFLL as CFDAELKBPEF)?.PBGKCMLIODG(dMLAAAJAFLL, BHOHHGOHPHB);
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

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		CFDAELKBPEF iMBDBDFDNLH = new CFDAELKBPEF(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
	}
}
