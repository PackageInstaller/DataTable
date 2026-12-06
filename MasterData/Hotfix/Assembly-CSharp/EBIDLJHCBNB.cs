using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBIDLJHCBNB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CEMILOGKDGE
	{
		public bool curAuto;

		public EBIDLJHCBNB _003C_003E4__this;

		internal void ALNMHPLDJHD(int ret)
		{
			if (ret == -1000001)
			{
				curAuto = Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(_003C_003E4__this.ALFDJPOEEPC.FMCLNLEHKIH);
				_003C_003E4__this.IPIKCNCHHGC.SetBool("Bool", curAuto);
				_003C_003E4__this.CMKMNMPAKDE.OOBMAFNFHCM();
			}
		}

		public CEMILOGKDGE()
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
	private sealed class CKNHHCMIHJM
	{
		public OIJFLKHENML rightItemData;

		public ABGJEMGKPIJ item;

		internal void DHJPLKMJBCI()
		{
			NLMJDPDDGON.JLKLAKGIIAK(rightItemData, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.FMCLNLEHKIH, 0L), BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
		}

		public CKNHHCMIHJM()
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

	private uint MJBDGOFJPKH;

	private int HMBJCPECPPF;

	private ABGJEMGKPIJ ALFDJPOEEPC;

	private List<uint> PGOCDDEBJJB = new List<uint>();

	private List<MJHJCPICCOD> CDHDJGCIBHA = new List<MJHJCPICCOD>();

	private MJHJCPICCOD KDJELCAOEDP;

	private int MKIEDPDFGLG;

	private int CLAMOBEFCLH = 1;

	private bool ABFLMGILOFG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EKLHLCICAGO;

	private Text MDPHBEDHNFI;

	private RectTransform DNBENIJCFAG;

	private RectTransform HKBALBGAEGG;

	private RectTransform GDILILGFDMO;

	private Button MPNJGNMICBC;

	private Button NPONJGIGPIN;

	private Button GLIKJEEEFHH;

	private Button LNAKFGKKMCP;

	private RectTransform PKADAJJHHDP;

	private Slider BKPAABANANL;

	private Text JHLCGCEPODD;

	private ScrollRect BNAAGCCBIII;

	private RectTransform EDOGGLLBNCF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text DOAJLEEHMAH;

	private ScrollListChild OLNKONPOCHL;

	private ScrollListChild KOAOKFEEHHA;

	private Text EPOJBJHJILL;

	private RectTransform OFFDGPGGKEE;

	private Text CMCBCPLOLCJ;

	private Text FLLGMHBEOBL;

	private GFButton COGODCCAHMB;

	private Animator IPIKCNCHHGC;

	private Button CLGCPGOHAND;

	private Text MDBOEIJIIGF;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EDEHJLBAELB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		if (AJHOHMNKFJH >= 0 && PGOCDDEBJJB.Count > AJHOHMNKFJH && MHKAFCPGLBK.DMLAAAJAFLL is ABGJEMGKPIJ aBGJEMGKPIJ)
		{
			aBGJEMGKPIJ.PKBKGFGNFBL(PGOCDDEBJJB.get_Item(AJHOHMNKFJH), FACHAMNODHI);
			if (((MJBDGOFJPKH != 0 && MJBDGOFJPKH == aBGJEMGKPIJ.FMCLNLEHKIH) || (MJBDGOFJPKH == 0 && AJHOHMNKFJH == 0)) && !ABFLMGILOFG)
			{
				ABFLMGILOFG = true;
				FACHAMNODHI(aBGJEMGKPIJ);
			}
		}
	}

	public EBIDLJHCBNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			MJBDGOFJPKH = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void GPFKBKJOJHF(GameObject PJIBLJBPEAO)
	{
		if (MKIEDPDFGLG > 1)
		{
			PJAJDMHKDDN(MKIEDPDFGLG - 1);
		}
	}

	private void FIBPGCAOIPF(GameObject PJIBLJBPEAO)
	{
		PJAJDMHKDDN(1);
	}

	private void PJAJDMHKDDN(int IMBDBDFDNLH)
	{
		MKIEDPDFGLG = IMBDBDFDNLH;
		LNAKFGKKMCP.NPHPGCCJMMO(MKIEDPDFGLG > 1);
		MPNJGNMICBC.NPHPGCCJMMO(MKIEDPDFGLG > 1);
		bool jLDANEKNAAH = MKIEDPDFGLG != CLAMOBEFCLH && MKIEDPDFGLG != 0;
		GLIKJEEEFHH.NPHPGCCJMMO(jLDANEKNAAH);
		NPONJGIGPIN.NPHPGCCJMMO(jLDANEKNAAH);
		BKPAABANANL.SetValueWithoutNotify(MKIEDPDFGLG);
		EPOJBJHJILL.text = HOMJKCMHFCE.OEFJKLGKDEC(820053, MKIEDPDFGLG);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CEHEEIHPJFG(GameObject PJIBLJBPEAO)
	{
		CEMILOGKDGE CS_0024_003C_003E8__locals8 = new CEMILOGKDGE();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (ALFDJPOEEPC == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.curAuto = Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(ALFDJPOEEPC.FMCLNLEHKIH);
		Singleton<CHBCOICEBKF>.Instance.DMICGAEJLJB(ALFDJPOEEPC.FMCLNLEHKIH, !CS_0024_003C_003E8__locals8.curAuto, (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals8.curAuto = Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(CS_0024_003C_003E8__locals8._003C_003E4__this.ALFDJPOEEPC.FMCLNLEHKIH);
				CS_0024_003C_003E8__locals8._003C_003E4__this.IPIKCNCHHGC.SetBool("Bool", CS_0024_003C_003E8__locals8.curAuto);
				CS_0024_003C_003E8__locals8._003C_003E4__this.CMKMNMPAKDE.OOBMAFNFHCM();
			}
		});
	}

	[CompilerGenerated]
	private void JKFGLMBHENG(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(null, HFAKLOGEFPC);
			CMKMNMPAKDE.OOBMAFNFHCM();
			FACHAMNODHI(ALFDJPOEEPC);
		}
	}

	private void LLHAEMJEDBJ(GameObject PJIBLJBPEAO)
	{
		if (ALFDJPOEEPC == null)
		{
			return;
		}
		if (MKIEDPDFGLG == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990019));
			return;
		}
		Singleton<CHBCOICEBKF>.Instance.FNMJGFCLALK(ALFDJPOEEPC.FMCLNLEHKIH, (uint)MKIEDPDFGLG, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(null, HFAKLOGEFPC);
				CMKMNMPAKDE.OOBMAFNFHCM();
				FACHAMNODHI(ALFDJPOEEPC);
			}
		});
	}

	private void AIBJEJEPNJA(GameObject PJIBLJBPEAO)
	{
		PJAJDMHKDDN(CLAMOBEFCLH);
	}

	[CompilerGenerated]
	private void FFNFOIIAFND(GameObject PJIBLJBPEAO)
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

	private void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(NPONJGIGPIN).onClick = ANJMAJHIIFH;
		MHCKECCEIAH.DCCGIKDBLPO(MPNJGNMICBC).onClick = GPFKBKJOJHF;
		MHCKECCEIAH.DCCGIKDBLPO(GLIKJEEEFHH).onClick = AIBJEJEPNJA;
		MHCKECCEIAH.DCCGIKDBLPO(LNAKFGKKMCP).onClick = FIBPGCAOIPF;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = LLHAEMJEDBJ;
		MHCKECCEIAH.DCCGIKDBLPO(COGODCCAHMB).onClick = CEHEEIHPJFG;
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = (GameObject BPHHALPPCME) =>
		{
			MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(823106), HOMJKCMHFCE.OEFJKLGKDEC(823043), HFAKLOGEFPC);
		};
	}

	private void DMGLLIDENOI()
	{
		if (ALFDJPOEEPC == null)
		{
			return;
		}
		GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(ALFDJPOEEPC.FMCLNLEHKIH);
		if (dataById == null)
		{
			return;
		}
		MKIEDPDFGLG = 1;
		CLAMOBEFCLH = (int)LKPKEOCIFAI.HJEOEEHIBHG.PAFBPAPLFFI;
		bool flag = true;
		for (int i = 0; i < dataById.JEPNNFODFBA.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.JEPNNFODFBA.OMLJOLDNBOE[i];
			uint num = dataById.JEPNNFODFBA.DNKINNAGKKE[i];
			if (num != 0)
			{
				int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
				if (num2 <= 0)
				{
					flag = false;
					CLAMOBEFCLH = 1;
					break;
				}
				uint b = (uint)(num2 / num);
				CLAMOBEFCLH = Mathf.Min(CLAMOBEFCLH, (int)b);
			}
		}
		for (int j = 0; j < dataById.NMLNFDPIDBB.OMLJOLDNBOE.Count; j++)
		{
			uint iHCHOJFOAAJ2 = dataById.NMLNFDPIDBB.OMLJOLDNBOE[j];
			uint num3 = dataById.NMLNFDPIDBB.DNKINNAGKKE[j];
			if (num3 != 0)
			{
				int num4 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ2, 0L);
				if (num4 <= 0)
				{
					flag = false;
					CLAMOBEFCLH = 1;
					break;
				}
				uint b2 = (uint)(num4 / num3);
				CLAMOBEFCLH = Mathf.Min(CLAMOBEFCLH, (int)b2);
			}
		}
		if (flag)
		{
			JHLCGCEPODD.text = CLAMOBEFCLH.ToString();
			MDBOEIJIIGF.text = "1";
			BKPAABANANL.minValue = 1f;
			BKPAABANANL.maxValue = CLAMOBEFCLH;
			PJAJDMHKDDN(MKIEDPDFGLG);
		}
		else
		{
			JHLCGCEPODD.text = "1";
			MDBOEIJIIGF.text = "1";
			BKPAABANANL.minValue = 1f;
			BKPAABANANL.maxValue = 1f;
			CLAMOBEFCLH = 1;
			BKPAABANANL.value = 0f;
			MKIEDPDFGLG = 0;
			PJAJDMHKDDN(0);
		}
		EKLHLCICAGO.EJIOKCJNFOL(JMIBAFKJDJF: true);
		OFFDGPGGKEE.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void PAJMOAMBHPK()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = EDEHJLBAELB;
		PGOCDDEBJJB.Clear();
		LKPKEOCIFAI.LGMCFAFKJFM.ForcePreLoadAll();
		foreach (GNJINIOPIKE item in LKPKEOCIFAI.LGMCFAFKJFM.GetList())
		{
			if (item != null && (item.JEPNNFODFBA.OMLJOLDNBOE.Count != 0 || item.NMLNFDPIDBB.OMLJOLDNBOE.Count != 0))
			{
				PGOCDDEBJJB.Add(item.BJHIGAPDGBP);
			}
		}
		PGOCDDEBJJB.Sort((uint a, uint b) =>
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(a);
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(b);
			if (oIJFLKHENML == null || oIJFLKHENML2 == null)
			{
				return 0;
			}
			return (oIJFLKHENML.IILPPJKCLIO == oIJFLKHENML2.IILPPJKCLIO) ? a.CompareTo(b) : oIJFLKHENML2.IILPPJKCLIO.CompareTo(oIJFLKHENML.IILPPJKCLIO);
		});
		CMKMNMPAKDE.NDHGHLJMJKB = PGOCDDEBJJB.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		for (int num = 0; num < PGOCDDEBJJB.Count; num++)
		{
			if (MJBDGOFJPKH != 0 && MJBDGOFJPKH == PGOCDDEBJJB.get_Item(num))
			{
				CMKMNMPAKDE.CHMBEHKCGJE(num);
				break;
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DOAJLEEHMAH.text = HOMJKCMHFCE.OEFJKLGKDEC(820050);
		CMCBCPLOLCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(820051);
		BKPAABANANL.onValueChanged.RemoveAllListeners();
		BKPAABANANL.onValueChanged.AddListener(DOGBDJNFICI);
		FAPICEEJJGF();
		PAJMOAMBHPK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DNBENIJCFAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnRight");
		HKBALBGAEGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ComposeContent");
		GDILILGFDMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemContent");
		MPNJGNMICBC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SliderReduce");
		NPONJGIGPIN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SliderAdd");
		GLIKJEEEFHH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Max");
		LNAKFGKKMCP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Min");
		PKADAJJHHDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Knot");
		BKPAABANANL = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Decompose");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		BNAAGCCBIII = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Item");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		OLNKONPOCHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardList");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		EPOJBJHJILL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ComposeNum");
		OFFDGPGGKEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lack");
		CMCBCPLOLCJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AutoCompose");
		FLLGMHBEOBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lack");
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Switch");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MDBOEIJIIGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Min");
	}

	[CompilerGenerated]
	private void BOLJMIKCJJB(GameObject BPHHALPPCME)
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(823106), HOMJKCMHFCE.OEFJKLGKDEC(823043), HFAKLOGEFPC);
	}

	private void DOGBDJNFICI(float IMBDBDFDNLH)
	{
		PJAJDMHKDDN((int)IMBDBDFDNLH);
	}

	[CompilerGenerated]
	private void PJNMDJLFOMJ(GameObject PJIBLJBPEAO)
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

	private void ANJMAJHIIFH(GameObject PJIBLJBPEAO)
	{
		if (MKIEDPDFGLG < CLAMOBEFCLH)
		{
			PJAJDMHKDDN(MKIEDPDFGLG + 1);
		}
	}

	private void FNDPOPNPFMI(LoopGridViewItem BPNAMLNEDMJ)
	{
		ABGJEMGKPIJ iMBDBDFDNLH = new ABGJEMGKPIJ(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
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

	private void FACHAMNODHI(ABGJEMGKPIJ OIAPNLFMIFI)
	{
		CKNHHCMIHJM CS_0024_003C_003E8__locals11 = new CKNHHCMIHJM();
		CS_0024_003C_003E8__locals11.item = OIAPNLFMIFI;
		if (CS_0024_003C_003E8__locals11.item == null)
		{
			return;
		}
		ALFDJPOEEPC?.GHFBIPNAGJM(FMDHHEJLPML: true);
		CS_0024_003C_003E8__locals11.item.GHFBIPNAGJM(FMDHHEJLPML: false);
		ALFDJPOEEPC = CS_0024_003C_003E8__locals11.item;
		bool value = Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(ALFDJPOEEPC.FMCLNLEHKIH);
		IPIKCNCHHGC.SetBool("Bool", value);
		GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(CS_0024_003C_003E8__locals11.item.FMCLNLEHKIH);
		if (dataById == null)
		{
			return;
		}
		int num = dataById.JEPNNFODFBA.OMLJOLDNBOE.Count + dataById.NMLNFDPIDBB.OMLJOLDNBOE.Count;
		for (int i = CDHDJGCIBHA.Count; i < num; i++)
		{
			CDHDJGCIBHA.Add(new MJHJCPICCOD(OLNKONPOCHL.GHHMGPGKEBD()));
		}
		for (int j = 0; j < CDHDJGCIBHA.Count; j++)
		{
			CDHDJGCIBHA.get_Item(j)?.FPNPPHIPMGF(j < num);
		}
		for (int k = 0; k < dataById.JEPNNFODFBA.OMLJOLDNBOE.Count; k++)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById.JEPNNFODFBA.OMLJOLDNBOE[k]);
			if (oIJFLKHENML != null)
			{
				uint lKGOIHJCDHI = dataById.JEPNNFODFBA.DNKINNAGKKE[k];
				CDHDJGCIBHA.get_Item(k).GGGPDANDFID(oIJFLKHENML, (int)lKGOIHJCDHI);
			}
		}
		for (int l = 0; l < dataById.NMLNFDPIDBB.OMLJOLDNBOE.Count; l++)
		{
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(dataById.NMLNFDPIDBB.OMLJOLDNBOE[l]);
			if (oIJFLKHENML2 != null)
			{
				uint lKGOIHJCDHI2 = dataById.NMLNFDPIDBB.DNKINNAGKKE[l];
				int index = l + dataById.JEPNNFODFBA.OMLJOLDNBOE.Count;
				CDHDJGCIBHA.get_Item(index).GGGPDANDFID(oIJFLKHENML2, (int)lKGOIHJCDHI2);
			}
		}
		if (KDJELCAOEDP == null)
		{
			KDJELCAOEDP = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
		}
		CS_0024_003C_003E8__locals11.rightItemData = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals11.item.FMCLNLEHKIH);
		if (CS_0024_003C_003E8__locals11.rightItemData != null)
		{
			KDJELCAOEDP.AGBIEHDPONB(CS_0024_003C_003E8__locals11.rightItemData, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals11.rightItemData, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals11.item.FMCLNLEHKIH, 0L), BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
			}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
		DMGLLIDENOI();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
