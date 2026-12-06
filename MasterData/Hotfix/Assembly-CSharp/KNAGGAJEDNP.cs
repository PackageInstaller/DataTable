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

public class KNAGGAJEDNP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EENGJJEDLEF
	{
		public MNBCNOONEKO PLDKNIKPHPP;

		public bool MOMJPJODJGC;

		public List<PACDLCIAFCK> MOMJAFBLJIG;

		public int KDJDMBKPEJE => MOMJAFBLJIG.Count;

		public EENGJJEDLEF(MNBCNOONEKO BPOEJJDOANE)
		{
			PLDKNIKPHPP = BPOEJJDOANE;
			MOMJAFBLJIG = new List<PACDLCIAFCK>();
		}
	}

	private List<EENGJJEDLEF> GFPKLPHGDGM;

	private Dictionary<MNBCNOONEKO, EENGJJEDLEF> NCLMDAKMCOE;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BBAHFHJFANH();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		EENGJJEDLEF dMLAAAJAFLL = GFPKLPHGDGM.get_Item(JFDBEBMJNEE);
		(OIAPNLFMIFI.DMLAAAJAFLL as PFOIHJEIDLL).IFJOJDKCDHK(dMLAAAJAFLL, DGDKHGJHMDD);
	}

	[CompilerGenerated]
	private void AEAPBBCNILE(GameObject PJIBLJBPEAO)
	{
		IANMBBGCGEH();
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
	}

	private void DGDKHGJHMDD(PFOIHJEIDLL NBHHMILKFJB, EENGJJEDLEF DHGKOGLOPBN)
	{
		DHGKOGLOPBN.MOMJPJODJGC = !DHGKOGLOPBN.MOMJPJODJGC;
		NBHHMILKFJB.OCJHPGDFPFE(DHGKOGLOPBN.MOMJPJODJGC);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public KNAGGAJEDNP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void LDOHEACBGEG(GameObject PJIBLJBPEAO)
	{
		JOGIKFINNPM();
	}

	[CompilerGenerated]
	private void IIJGNAEAHNE(GameObject PJIBLJBPEAO)
	{
		GIPNOCEGADK();
	}

	private void EKIFFOHJCLB()
	{
		GFPKLPHGDGM = new List<EENGJJEDLEF>();
		NCLMDAKMCOE = new Dictionary<MNBCNOONEKO, EENGJJEDLEF>();
		MNBCNOONEKO mNBCNOONEKO = new MNBCNOONEKO();
		EENGJJEDLEF eENGJJEDLEF = new EENGJJEDLEF(mNBCNOONEKO);
		GFPKLPHGDGM.Add(eENGJJEDLEF);
		NCLMDAKMCOE.Add(mNBCNOONEKO, eENGJJEDLEF);
		for (int i = 0; i < LKPKEOCIFAI.NIGAIOEHJCM.Count; i++)
		{
			MNBCNOONEKO mNBCNOONEKO2 = LKPKEOCIFAI.NIGAIOEHJCM[i];
			EENGJJEDLEF eENGJJEDLEF2 = new EENGJJEDLEF(mNBCNOONEKO2);
			GFPKLPHGDGM.Add(eENGJJEDLEF2);
			NCLMDAKMCOE.Add(mNBCNOONEKO2, eENGJJEDLEF2);
		}
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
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

	private void JOGIKFINNPM()
	{
		List<uint> list = new List<uint>();
		foreach (EENGJJEDLEF item in GFPKLPHGDGM)
		{
			if (item.MOMJPJODJGC)
			{
				list.Add(item.PLDKNIKPHPP.IHCHOJFOAAJ);
			}
		}
		if (list.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(251014);
			return;
		}
		if (!Singleton<PCJKIFLOMPO>.Instance.JAJIJLGPKKC())
		{
			PDOCNHDPILG.LMNJKPJOPIG(251043);
			return;
		}
		Singleton<PCJKIFLOMPO>.Instance.NJNPNBINBGB(list, (int ONIFPOFFDEJ) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251015));
			OBBAHOMKLNP();
		});
	}

	[CompilerGenerated]
	private void OHAEPJCEIMJ(GameObject PJIBLJBPEAO)
	{
		IPALLIBENGJ();
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		PFOIHJEIDLL iMBDBDFDNLH = new PFOIHJEIDLL(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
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

	private void BBAHFHJFANH()
	{
		foreach (KeyValuePair<MNBCNOONEKO, List<PACDLCIAFCK>> item in Singleton<PCJKIFLOMPO>.Instance.BELHIMOCOOD)
		{
			NCLMDAKMCOE.TryGetValue(item.Key, out var value);
			if (value == null)
			{
				LoggerHelper.Error($"mylog:错误的配件技能{item.Key.IHCHOJFOAAJ}");
				return;
			}
			value.MOMJPJODJGC = false;
			value.MOMJAFBLJIG = item.Value;
		}
		GFPKLPHGDGM = (from o in GFPKLPHGDGM
			orderby (o.KDJDMBKPEJE <= 0) ? uint.MaxValue : o.PLDKNIKPHPP.IHCHOJFOAAJ, o.PLDKNIKPHPP.IHCHOJFOAAJ
			select o).ToList();
		CMKMNMPAKDE.NDHGHLJMJKB = GFPKLPHGDGM.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void NJBEFLHFBNM(int ONIFPOFFDEJ)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(251015));
		OBBAHOMKLNP();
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
}
