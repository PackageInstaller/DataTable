using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJLPDDJKENH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HEHMFJDCKBO
	{
		public uint OMPKIALFHKL;

		public HEHMFJDCKBO()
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
	private sealed class GFBCMFPIEOH
	{
		public HOAHLABHACH tabItem;

		public KJLPDDJKENH _003C_003E4__this;

		public GFBCMFPIEOH()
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

		internal void DENDFPMKPCC()
		{
			_003C_003E4__this.JANJCJEIHJC(tabItem);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CDHFEDNKJCK
	{
		public Transform parent;

		public KJLPDDJKENH _003C_003E4__this;
	}

	private List<NOIEPNFADMM> KFDHAKFCKNK = new List<NOIEPNFADMM>();

	private NOIEPNFADMM GHLOGIGOCEL;

	private HOAHLABHACH EEIIGLMIPPJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private GFButton DBHBFJCBPNJ;

	private Button AHPKDCHMMLK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform MKHIDAGGAKH;

	private RectTransform NGDHONJOAAM;

	private ScrollListChild BHHAOKAGEED;

	private void KLIOFJIOKHK()
	{
		uint dLENGHKMLKF = Singleton<ELCLECKEIGP>.Instance.BMPJJPBOEPD();
		if (Singleton<ELCLECKEIGP>.Instance.IOJJFIPCBIG((int)dLENGHKMLKF))
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810076), null, (object BPNAMLNEDMJ) =>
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
			}, (object BPNAMLNEDMJ) =>
			{
				Singleton<ELCLECKEIGP>.Instance.OCBFDFEIANE();
				OBBAHOMKLNP();
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PGCDAOHKLNO()
	{
		BHHAOKAGEED.KJKHOEOBEPE(JLDANEKNAAH: true);
		Transform transform = BHHAOKAGEED.transform;
		HNPDKPBBNJF.ABABFFDGNDJ(transform, ECACABAAFDJ: false);
		for (int i = 0; i < KFDHAKFCKNK.Count; i++)
		{
			GFBCMFPIEOH CS_0024_003C_003E8__locals7 = new GFBCMFPIEOH();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			NOIEPNFADMM mJJDLJOKAIP = KFDHAKFCKNK.get_Item(i);
			Transform iIHMKDNGOAA = ((i >= transform.childCount) ? BHHAOKAGEED.GHHMGPGKEBD() : transform.GetChild(i));
			CS_0024_003C_003E8__locals7.tabItem = new HOAHLABHACH(iIHMKDNGOAA);
			CS_0024_003C_003E8__locals7.tabItem.AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals7.tabItem.PKBKGFGNFBL(mJJDLJOKAIP, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals7.tabItem);
			});
			if (i == 0)
			{
				JANJCJEIHJC(CS_0024_003C_003E8__locals7.tabItem);
			}
		}
	}

	private void FBECKECBABO()
	{
		CDHFEDNKJCK cDHFEDNKJCK = default;
		cDHFEDNKJCK._003C_003E4__this = this;
		cDHFEDNKJCK.parent = FAALMOIFKAC.transform;
		HNPDKPBBNJF.ABABFFDGNDJ(cDHFEDNKJCK.parent, ECACABAAFDJ: false);
		new CDILNELJCFD(CADAIEKKHGE(0, ref cDHFEDNKJCK)).PKBKGFGNFBL(new CDILNELJCFD.OMFABEENHAK
		{
			LDDHHGFEBBI = LGKMAACCKOO.Costume,
			HFECNFHCGGM = GHLOGIGOCEL.PKKACPLBJDE,
			COCHMNAMING = GHLOGIGOCEL,
			HDFJHJOCJEK = HDFJHJOCJEK
		});
		new CDILNELJCFD(CADAIEKKHGE(1, ref cDHFEDNKJCK)).PKBKGFGNFBL(new CDILNELJCFD.OMFABEENHAK
		{
			LDDHHGFEBBI = LGKMAACCKOO.LobbyDualAvg,
			HFECNFHCGGM = GHLOGIGOCEL.NONLFBHJEGI,
			COCHMNAMING = GHLOGIGOCEL,
			HDFJHJOCJEK = HDFJHJOCJEK
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800104);
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void JANJCJEIHJC(HOAHLABHACH GBHEEMBOAEC)
	{
		EEIIGLMIPPJ?.NKKEJDKGIKJ(IDFFHLDMBCL: false);
		EEIIGLMIPPJ = GBHEEMBOAEC;
		EEIIGLMIPPJ?.NKKEJDKGIKJ(IDFFHLDMBCL: true);
		GHLOGIGOCEL = GBHEEMBOAEC.COCHMNAMING;
		FBECKECBABO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dressed");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NGDHONJOAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		BHHAOKAGEED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabList");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		PGCDAOHKLNO();
	}

	private void PCPANOLKFGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private Transform CADAIEKKHGE(int JFDBEBMJNEE, ref CDHFEDNKJCK P_1)
	{
		Transform transform = ((JFDBEBMJNEE >= P_1.parent.childCount) ? FAALMOIFKAC.GHHMGPGKEBD() : P_1.parent.GetChild(JFDBEBMJNEE));
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		return transform;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public KJLPDDJKENH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is HEHMFJDCKBO { OMPKIALFHKL: var oMPKIALFHKL }))
		{
			return;
		}
		LKPKEOCIFAI.LJMKHFNPJBI.ForcePreLoadAll();
		foreach (EFMNBKOPFBF item in LKPKEOCIFAI.LJMKHFNPJBI.GetList())
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item2);
				if (dataById.PFGFLECNPJF == oMPKIALFHKL)
				{
					KFDHAKFCKNK.Add(dataById);
				}
			}
		}
	}

	private void HDFJHJOCJEK(bool NGADOECMJMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 24;
		if ((int)/*Error near IL_0006: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void CMGOJNBDHEA(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void EMHHBBGKJDE(object BPNAMLNEDMJ)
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

	[CompilerGenerated]
	private void IAJCMJCEMAK(object BPNAMLNEDMJ)
	{
		Singleton<ELCLECKEIGP>.Instance.OCBFDFEIANE();
		OBBAHOMKLNP();
	}

	[CompilerGenerated]
	private void KDGGECEICBM(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
