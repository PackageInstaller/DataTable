using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ICIIDFLNPJO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PDOKDIDNGMO
	{
		public uint OMPKIALFHKL;

		public Action<List<int>> EKNGGLBKLLF;

		public PDOKDIDNGMO()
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

	private class GDLIIJLINPF
	{
		[CompilerGenerated]
		private int KIDODLABFEO__BackingField;

		[CompilerGenerated]
		private int EEHILFMHHOH__BackingField;

		[CompilerGenerated]
		private bool KAEPMBNIEPC__BackingField;

		private Animator EOBHELMIIEL;

		private Button GJPKIPBFFGJ;

		private Text DCLHIBHKHKB;

		private RectTransform PMGIGMFDFMD;

		private RectTransform NJLPDBCNGDN;

		private Text ALECGJNLLNK;

		private Action<int> JKEHPFJFLLO;

		public int JGHOMMNALCB
		{
			[CompilerGenerated]
			get
			{
				return KIDODLABFEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KIDODLABFEO__BackingField = value;
			}
		}

		public int BJHIGAPDGBP
		{
			[CompilerGenerated]
			get
			{
				return EEHILFMHHOH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EEHILFMHHOH__BackingField = value;
			}
		}

		public bool LNHBGBEAHIP
		{
			[CompilerGenerated]
			get
			{
				return KAEPMBNIEPC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KAEPMBNIEPC__BackingField = value;
			}
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			JKEHPFJFLLO?.Invoke(JGHOMMNALCB);
		}

		public GDLIIJLINPF(Transform IIHMKDNGOAA, Action<int> JJKNCOLEFOO)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
			component.DEEGNNPPAOH<Button>("mBtn_Action", out GJPKIPBFFGJ);
			component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Selected", out PMGIGMFDFMD);
			component.DEEGNNPPAOH<RectTransform>("mTrans_Team", out NJLPDBCNGDN);
			component.DEEGNNPPAOH<Text>("mText_Num", out ALECGJNLLNK);
			MHCKECCEIAH.DCCGIKDBLPO(GJPKIPBFFGJ).onClick = LFOBCGNGCPB;
			JKEHPFJFLLO = JJKNCOLEFOO;
		}

		public void PKBKGFGNFBL(int JFDBEBMJNEE, int IHCHOJFOAAJ)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
			BJHIGAPDGBP = IHCHOJFOAAJ;
			NJLPDBCNGDN.gameObject.SetActive(IHCHOJFOAAJ > 0);
			if (IHCHOJFOAAJ == 0)
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(900006);
				return;
			}
			ALECGJNLLNK.text = IHCHOJFOAAJ.ToString();
			if (DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(IHCHOJFOAAJ - 1, out var GBBGJIHLGHK))
			{
				DCLHIBHKHKB.text = GBBGJIHLGHK.NHPNKOLHADO();
			}
		}

		public void OCJHPGDFPFE(bool AEGBDPPNNHC)
		{
			LNHBGBEAHIP = AEGBDPPNNHC;
			PMGIGMFDFMD.gameObject.SetActive(LNHBGBEAHIP);
		}
	}

	private bool NNBMPDCCPEB;

	private PDOKDIDNGMO LOCOPFKAMLB;

	private List<int> GDLEOKDBOJD = new List<int>(8);

	private List<GDLIIJLINPF> NJCPAAGCFIA = new List<GDLIIJLINPF>(8);

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private ScrollListChild BPBNPJJHEKA;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BPBNPJJHEKA.GCOIBHGFMOC();
	}

	private void BHMGLFGDPGC(int JFDBEBMJNEE)
	{
		if (NNBMPDCCPEB)
		{
			for (int i = 0; i < NJCPAAGCFIA.Count; i++)
			{
				if (i == JFDBEBMJNEE)
				{
					NJCPAAGCFIA.get_Item(i).OCJHPGDFPFE(!NJCPAAGCFIA.get_Item(i).LNHBGBEAHIP);
				}
			}
			return;
		}
		for (int j = 0; j < NJCPAAGCFIA.Count; j++)
		{
			if (j == JFDBEBMJNEE)
			{
				NJCPAAGCFIA.get_Item(j).OCJHPGDFPFE(!NJCPAAGCFIA.get_Item(j).LNHBGBEAHIP);
			}
			else
			{
				NJCPAAGCFIA.get_Item(j).OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		List<int> list = new List<int> { 0 };
		int num = eKLJLHLAIFM.LNCEEEKAGBJ();
		for (int i = 0; i < num; i++)
		{
			if (eKLJLHLAIFM.BFDCKDFPLCC(i).DEHPDKDDMCN(LOCOPFKAMLB.OMPKIALFHKL) != null)
			{
				list.Add(i + 1);
			}
		}
		BPBNPJJHEKA.PNIJEOPHBEE();
		NJCPAAGCFIA.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			int num2 = list.get_Item(j);
			GDLIIJLINPF gDLIIJLINPF = new GDLIIJLINPF(BPBNPJJHEKA.JBJILGPFMHJ(), BHMGLFGDPGC);
			gDLIIJLINPF.PKBKGFGNFBL(j, num2);
			gDLIIJLINPF.OCJHPGDFPFE(num2 == 0);
			NJCPAAGCFIA.Add(gDLIIJLINPF);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	public ICIIDFLNPJO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is PDOKDIDNGMO lOCOPFKAMLB)
		{
			LOCOPFKAMLB = lOCOPFKAMLB;
		}
		else
		{
			LoggerHelper.Error("传参错误！");
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		GDLEOKDBOJD.Clear();
		foreach (GDLIIJLINPF nJCPAAGCFIum in NJCPAAGCFIA)
		{
			if (nJCPAAGCFIum.LNHBGBEAHIP)
			{
				GDLEOKDBOJD.Add(nJCPAAGCFIum.BJHIGAPDGBP);
			}
		}
		if (GDLEOKDBOJD.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(580048);
			return;
		}
		LOCOPFKAMLB.EKNGGLBKLLF?.Invoke(GDLEOKDBOJD);
		OBBAHOMKLNP();
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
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
