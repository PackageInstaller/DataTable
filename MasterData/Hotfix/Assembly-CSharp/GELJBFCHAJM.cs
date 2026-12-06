using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GELJBFCHAJM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MHLMPGHBDJK
	{
		public NOADNCDGBHJ item;

		internal void GEGBAGAACON()
		{
			item.KNOKICHNNED();
		}

		public MHLMPGHBDJK()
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

	private PDHELMCACLO NBFKAFNNCFF;

	private bool GNMIEBIBGJL;

	private bool JHBILBOGGDI;

	private MJHJCPICCOD KIFKOBBEPBO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Text ALECGJNLLNK;

	private RectTransform IIONBKGHCFA;

	private RectTransform PNCGHFIDPEC;

	private ScrollListChild MOGCKCFMJIK;

	private Button KHLJLAAKCNI;

	private Button IDFKLFPGCPN;

	private Button HLBCLDBCECP;

	private RectTransform ABDALNLHEPI;

	private Animation BCEKAABIDPO;

	private Animator BGIFEBFIFFM;

	private EventTriggerListener FAONOMHIOGC;

	private ClickResponseComponent DAAJPCIJADA;

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.02f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE8*/;
		});
	}

	public void HCHAJBCAAHE()
	{
		JHBILBOGGDI = true;
		GNMIEBIBGJL = false;
		FBOIPIDOLGF();
		ALECGJNLLNK.transform.parent.gameObject.SetActive(value: false);
		HEIFJELJAGN();
		ABDALNLHEPI.gameObject.SetActive(JHBILBOGGDI);
		NBFKAFNNCFF.HCHAJBCAAHE(JHBILBOGGDI);
	}

	public void BPPJJHGHIME(MJHJCPICCOD OIAPNLFMIFI)
	{
		KIFKOBBEPBO?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		OIAPNLFMIFI.KAEKFEPMOGF(JMIBAFKJDJF: true);
		GNMIEBIBGJL = true;
		FBOIPIDOLGF();
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.JPCDKDEOKMG.BJHIGAPDGBP);
		NBFKAFNNCFF.NBHDKLKGGIJ(oEDJAIAEONJ);
		KIFKOBBEPBO = OIAPNLFMIFI;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KJIBCHGNCPB();
		DJBEDMEBMDI();
		JOPOBCPDHCB();
		Singleton<MessageSystemEx>.Instance.AddListener(2000074u, EIOKHOEIMKK);
	}

	public void FBOIPIDOLGF()
	{
		NBFKAFNNCFF.FBOIPIDOLGF(GNMIEBIBGJL);
	}

	public void HEBGPAINMJP(MJHJCPICCOD OIAPNLFMIFI, uint LLHOLOLDGHL)
	{
		KIFKOBBEPBO?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		OIAPNLFMIFI.KAEKFEPMOGF(JMIBAFKJDJF: true);
		GNMIEBIBGJL = true;
		FBOIPIDOLGF();
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.JPCDKDEOKMG.BJHIGAPDGBP);
		NBFKAFNNCFF.NBHDKLKGGIJ(oEDJAIAEONJ, LLHOLOLDGHL);
		KIFKOBBEPBO = OIAPNLFMIFI;
	}

	public void HEIFJELJAGN()
	{
		GFOCHDELBED();
	}

	public GELJBFCHAJM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IIONBKGHCFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discard");
		PNCGHFIDPEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContent_Item");
		MOGCKCFMJIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Right");
		KHLJLAAKCNI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Discard");
		IDFKLFPGCPN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_DiscardConfirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		BCEKAABIDPO = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Discard");
		BGIFEBFIFFM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Discard");
		FAONOMHIOGC = EBPOFLJGDIC.GMBACJEEACH<EventTriggerListener>("mBtn_DetailClose");
		DAAJPCIJADA = EBPOFLJGDIC.GMBACJEEACH<ClickResponseComponent>("mViewport_Item");
	}

	private void DJBEDMEBMDI()
	{
		Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "BtnHome");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
	}

	private void KJIBCHGNCPB()
	{
		Transform transform = MOGCKCFMJIK.GHHMGPGKEBD().transform;
		NBFKAFNNCFF = new PDHELMCACLO(transform, FAONOMHIOGC, DAAJPCIJADA);
	}

	private void EIOKHOEIMKK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE8*/;
	}

	[CompilerGenerated]
	private void HKHEMFBBKJF(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PNCGHFIDPEC.GetComponent<ScrollListChild>().PNIJEOPHBEE();
		NBFKAFNNCFF.FALCDMCOLAO();
		Object.Destroy(NBFKAFNNCFF.IIOABMACGMK.gameObject);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000074u, EIOKHOEIMKK);
	}

	public void GFOCHDELBED()
	{
		_ = PNCGHFIDPEC.transform;
		StcTableDataMap<MGBJACPEEPJ> stcTableDataMap = LKPKEOCIFAI.KGOOEEDJBEN;
		ScrollListChild component = PNCGHFIDPEC.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		JKPFGPHNHNE.EDOBMDCJEDJ.CPHBJDAMEMD();
		for (int i = 0; i < stcTableDataMap.Count; i++)
		{
			MHLMPGHBDJK CS_0024_003C_003E8__locals5 = new MHLMPGHBDJK();
			if (JKPFGPHNHNE.EDOBMDCJEDJ.KFHGMLGBFLK(i, stcTableDataMap[i].GFJBMGCOCDC).Count != 0)
			{
				JHBILBOGGDI = false;
				Transform iIHMKDNGOAA = component.JBJILGPFMHJ();
				CS_0024_003C_003E8__locals5.item = new NOADNCDGBHJ(iIHMKDNGOAA, MGGCPEDCKBF.BNJDLOOAEBI.DarkzoneBag);
				CS_0024_003C_003E8__locals5.item.GFLKJFMLJML(i, () =>
				{
					CS_0024_003C_003E8__locals5.item.KNOKICHNNED();
				});
				CS_0024_003C_003E8__locals5.item.AGHHMENBCAK(IDJOLHPECMD: true);
				CS_0024_003C_003E8__locals5.item.FNAAPHKPAOI(stcTableDataMap[i], i, HEBGPAINMJP, BPPJJHGHIME);
			}
		}
	}

	[CompilerGenerated]
	private void MFEAEMFFBDM(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE8*/;
	}
}
