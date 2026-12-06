using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FOHJKELCBMJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, EDIICGIBCKP.JNOIBDOLKEE
{
	private enum LPAHJMEHICG
	{
		PlayerInfo,
		Achievement,
		Settings,
		Num
	}

	public class FOCFFEKNPGA
	{
		public bool NKGGHPAMPLD;

		public FOCFFEKNPGA()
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
	private sealed class AHOKOEELHJH
	{
		public int j;

		public FOHJKELCBMJ _003C_003E4__this;

		internal void LOLAHEANDMD(object o)
		{
			if (j == 1)
			{
				_003C_003E4__this.HIMNNBEICHB.ADCKOGOAJLO();
			}
			else if (j == 3)
			{
				_003C_003E4__this.HIMNNBEICHB.KDKOFFAKAJI();
				_003C_003E4__this.HIMNNBEICHB.JANJCJEIHJC(1);
			}
		}

		public AHOKOEELHJH()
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
	private sealed class FHDOGPPFAHP
	{
		public EGELLHPEDOM item;

		public FOHJKELCBMJ _003C_003E4__this;

		internal void OCFAFPGCNCP(GameObject go)
		{
			_003C_003E4__this.JANJCJEIHJC(item.DLLNHEHNJLO);
		}

		public FHDOGPPFAHP()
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

	private FOCFFEKNPGA JPCDKDEOKMG;

	private int JEEJEINCEHB = -1;

	private int PCMAMNPKDBI;

	private Dictionary<int, EGELLHPEDOM> IOCHLGEMNJI = new Dictionary<int, EGELLHPEDOM>();

	private List<Transform> CNAJEDHCLGM = new List<Transform>();

	private DOIIAGHEEMJ DEHBJBFKHNN;

	public MIPGMOJKKFA HIMNNBEICHB;

	private int DODKDMCAGLE;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private VerticalLayoutGroup MPLFOKIMHHN;

	private Scrollbar OPMNFCMFIDH;

	private Scrollbar GMCHJPGGEFO;

	private Scrollbar OEMJELOPMGJ;

	private RectTransform GDHKLGKFCEG;

	private RectTransform GCPCFFICOJO;

	private RectTransform NIJJMDPEENE;

	private RectTransform HOOBIIGPOBO;

	private RectTransform EBLOHOHMIGN;

	private RectTransform NDNHPHEPNCA;

	private GFButton BFLNCKPFMEO;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		int jEEJEINCEHB = JEEJEINCEHB;
		JEEJEINCEHB = -1;
		JANJCJEIHJC(jEEJEINCEHB);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		uint num = Singleton<AGGGDPHMFMI>.Instance.FOMCDLLHKEN();
		if (num != 0)
		{
			Singleton<AGGGDPHMFMI>.Instance.PKLFJJDGHPC(num);
		}
	}

	private void JANJCJEIHJC(int IHCHOJFOAAJ)
	{
		if ((IHCHOJFOAAJ != 1 || !Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(26001)) && JEEJEINCEHB != IHCHOJFOAAJ && IHCHOJFOAAJ >= 0)
		{
			if (JEEJEINCEHB >= 0)
			{
				IOCHLGEMNJI.get_Item(JEEJEINCEHB).APHONHMEMJG(JJBLGHEKMCD: false);
			}
			IOCHLGEMNJI.get_Item(IHCHOJFOAAJ).APHONHMEMJG(JJBLGHEKMCD: true);
			JEEJEINCEHB = IHCHOJFOAAJ;
			GDHKLGKFCEG.KJKHOEOBEPE(JEEJEINCEHB == 0);
			GCPCFFICOJO.KJKHOEOBEPE(JLDANEKNAAH: false);
			NIJJMDPEENE.KJKHOEOBEPE(JEEJEINCEHB == 2);
			JODIKCJCEIP.SetInteger("SwitchTab", JEEJEINCEHB);
			GAIJHGPHPDE(IHCHOJFOAAJ);
			GEJGHCCGLGH();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		HEIOIBOCHLK();
	}

	private void HFCLCFONNPB()
	{
		JEEJEINCEHB = -1;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommanderInfoPanel);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	private void AFKCCGPGCHC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(BFLNCKPFMEO).onClick = KMDCGHCLLCJ;
	}

	public void NNGOFICJPIM(bool NMBFAHLNFFF)
	{
		HIMNNBEICHB.IMHFBMBLIJC.enabled = NMBFAHLNFFF;
	}

	private new void CGECMKLPJAO()
	{
		if (JEEJEINCEHB == 2 && HIMNNBEICHB != null)
		{
			HIMNNBEICHB.CGECMKLPJAO();
		}
	}

	public static FOCFFEKNPGA LKPDHCCCLAI(object HEOHPEAKKPJ)
	{
		FOCFFEKNPGA fOCFFEKNPGA = null;
		if (HEOHPEAKKPJ != null)
		{
			fOCFFEKNPGA = HEOHPEAKKPJ as FOCFFEKNPGA;
			if (fOCFFEKNPGA == null)
			{
				fOCFFEKNPGA = new FOCFFEKNPGA();
				LACJHPEEBJD lACJHPEEBJD = HEOHPEAKKPJ as LACJHPEEBJD;
				fOCFFEKNPGA.NKGGHPAMPLD = HNPDKPBBNJF.HPMPMEAOIDN(lACJHPEEBJD.JOKJKBCBJAG("isSelf"));
			}
		}
		else
		{
			fOCFFEKNPGA = new FOCFFEKNPGA();
			fOCFFEKNPGA.NKGGHPAMPLD = false;
		}
		return fOCFFEKNPGA;
	}

	private void GAIJHGPHPDE(int IHCHOJFOAAJ)
	{
		switch (JEEJEINCEHB)
		{
		case 0:
			if (DEHBJBFKHNN == null)
			{
				DEHBJBFKHNN = new DOIIAGHEEMJ(NDNHPHEPNCA, this);
				DEHBJBFKHNN.MGGLKKGJDED(NDNHPHEPNCA.transform, GDHKLGKFCEG.transform);
			}
			DEHBJBFKHNN.PKBKGFGNFBL(Singleton<AccountNetCmdHandler>.Instance.EPNDKOLOEAJ(), JPCDKDEOKMG.NKGGHPAMPLD);
			break;
		case 2:
			if (HIMNNBEICHB == null)
			{
				HIMNNBEICHB = new MIPGMOJKKFA(NIJJMDPEENE, this);
			}
			else
			{
				HIMNNBEICHB.FJCKNDEFDKB();
			}
			break;
		case 1:
			break;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		MPLFOKIMHHN = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mContent_Tab");
		OPMNFCMFIDH = EBPOFLJGDIC.GMBACJEEACH<Scrollbar>("mScrollbar_Other");
		GMCHJPGGEFO = EBPOFLJGDIC.GMBACJEEACH<Scrollbar>("mScrollbar_PictureQuality");
		OEMJELOPMGJ = EBPOFLJGDIC.GMBACJEEACH<Scrollbar>("mScrollbar_Sound");
		GDHKLGKFCEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_0");
		GCPCFFICOJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_1");
		NIJJMDPEENE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_2");
		HOOBIIGPOBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropDown");
		EBLOHOHMIGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupChrReplace");
		NDNHPHEPNCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPlayerInfo");
		BFLNCKPFMEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ExitGame");
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		MHEEICBDOEE();
	}

	private void KMDCGHCLLCJ(GameObject PJIBLJBPEAO)
	{
		_ = 4;
		/*Error near IL_0001: Invalid branch target*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KeyValuePair<int, EGELLHPEDOM> item in IOCHLGEMNJI)
		{
			item.Value.MHEEICBDOEE();
		}
		IOCHLGEMNJI.Clear();
		for (int i = 0; i < CNAJEDHCLGM.Count; i++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(CNAJEDHCLGM.get_Item(i));
		}
		CNAJEDHCLGM.Clear();
		DOIAAKIFOEE.MFMMLCGFOJB();
		if (HIMNNBEICHB != null)
		{
			HIMNNBEICHB.GCOIBHGFMOC();
		}
		HIMNNBEICHB = null;
		if (DEHBJBFKHNN != null)
		{
			DEHBJBFKHNN.MHEEICBDOEE();
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1608u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1150u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1607u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1610u, BHCIFAKBNFI);
		DEHBJBFKHNN = null;
	}

	public void NGIKAGBBJMJ()
	{
		Transform transform = MPLFOKIMHHN.GetComponent<ScrollListChild>()?.childItem;
		if (transform == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			FHDOGPPFAHP CS_0024_003C_003E8__locals10 = new FHDOGPPFAHP();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			Transform transform2 = Object.Instantiate(transform, MPLFOKIMHHN.transform);
			CS_0024_003C_003E8__locals10.item = new EGELLHPEDOM(transform2);
			if (i == 1)
			{
				transform2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			CS_0024_003C_003E8__locals10.item.DLLNHEHNJLO = i;
			CS_0024_003C_003E8__locals10.item.DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(900016 + i);
			CS_0024_003C_003E8__locals10.item.NGKBJFMIKIF.text = EGELLHPEDOM.IKGGLHFGFJJ();
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals10.item.LGIJLGKEHGO.gameObject).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals10.item.DLLNHEHNJLO);
			};
			CNAJEDHCLGM.Add(transform2);
			if (IOCHLGEMNJI.ContainsKey(i))
			{
				IOCHLGEMNJI.set_Item(i, CS_0024_003C_003E8__locals10.item);
			}
			else
			{
				IOCHLGEMNJI.Add(i, CS_0024_003C_003E8__locals10.item);
			}
		}
		GEJGHCCGLGH();
	}

	protected override void CADMIGPKNIM()
	{
		HEIOIBOCHLK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		JPCDKDEOKMG = LKPDHCCCLAI(MMCIMBBDCPD.CEGOMBCLFEM);
		CABFAEFNFJI();
		AFKCCGPGCHC();
		NGIKAGBBJMJ();
		JANJCJEIHJC(0);
		Singleton<MessageSystemEx>.Instance.AddListener(1608u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(1150u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(1607u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(1610u, BHCIFAKBNFI);
		HIMNNBEICHB = new MIPGMOJKKFA(NIJJMDPEENE, this);
		for (int i = 1; i < 4; i++)
		{
			AHOKOEELHJH CS_0024_003C_003E8__locals7 = new AHOKOEELHJH();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			DODKDMCAGLE++;
			CS_0024_003C_003E8__locals7.j = i;
			ADCEMEHOMOE(4 + DODKDMCAGLE, (object o) =>
			{
				if (CS_0024_003C_003E8__locals7.j == 1)
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.HIMNNBEICHB.ADCKOGOAJLO();
				}
				else if (CS_0024_003C_003E8__locals7.j == 3)
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.HIMNNBEICHB.KDKOFFAKAJI();
					CS_0024_003C_003E8__locals7._003C_003E4__this.HIMNNBEICHB.JANJCJEIHJC(1);
				}
			});
		}
	}

	private void BHCIFAKBNFI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GEJGHCCGLGH();
	}

	public FOHJKELCBMJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	public void GEJGHCCGLGH()
	{
		for (int i = 0; i < 3; i++)
		{
			switch (i)
			{
			case 0:
				IOCHLGEMNJI.get_Item(i).HDNOCBKKKCH.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.IANNGGPILMD() != 0);
				break;
			case 2:
				IOCHLGEMNJI.get_Item(i).HDNOCBKKKCH.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.PENLFIBNPCG() != 0);
				break;
			}
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		HFCLCFONNPB();
	}
}
