using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGLEPJLHBAI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BOOIECFCHBG
	{
		public uint OMPKIALFHKL;

		public List<uint> DCMOEJEFPBL;

		public KODADNOCELN GKIHLOFIBPP;

		public Action<NOIEPNFADMM, uint> CAJJPCKDJLG;

		public BOOIECFCHBG()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LOFCGIKMDMN
	{
		public Transform parent;

		public HGLEPJLHBAI _003C_003E4__this;
	}

	private List<NOIEPNFADMM> KFDHAKFCKNK = new List<NOIEPNFADMM>();

	private NOIEPNFADMM GHLOGIGOCEL;

	private uint DBLAEIFKBCF;

	private uint GLMHFKJLMDP;

	private bool KPIIBPNOJAO;

	private BOOIECFCHBG PMPAIBDPJIO;

	private FLDOFCEJCDF OHKCIDEALPH;

	private List<uint> BBPGCBAGPAN = new List<uint>();

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private CDILNELJCFD JIIPNLOAJNN;

	private CDILNELJCFD MGOGCGFAOBD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button AHPKDCHMMLK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform MKHIDAGGAKH;

	private SuperGridScrollerController ACMHOLFIKCH;

	private Animator KNLOEPNJDIK;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomModelLoaded, ONEEAHCOMIJ);
		HBOFFMCBFLO(KeyCode.Escape);
	}

	private void LCNBMLFCFLH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		PMPAIBDPJIO.CAJJPCKDJLG?.Invoke(GHLOGIGOCEL, 0u);
	}

	private void FCIOBBFCGPL()
	{
		KODADNOCELN gKIHLOFIBPP = PMPAIBDPJIO.GKIHLOFIBPP;
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GHLOGIGOCEL.PFGFLECNPJF);
		if (gPDCPOHFKPD != null && gPDCPOHFKPD.LLJMDMEOLKJ != null)
		{
			gPDCPOHFKPD.NKFIAPEPOBP(gKIHLOFIBPP.JNDFOMBONDE.ENJFAHGNLKK);
		}
	}

	[CompilerGenerated]
	private unsafe void PHELCOEDMBA(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*// Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void DODJAFFGIPK(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Not a type handle*/;
	}

	private void FBECKECBABO()
	{
		LOFCGIKMDMN lOFCGIKMDMN = default;
		lOFCGIKMDMN._003C_003E4__this = this;
		lOFCGIKMDMN.parent = FAALMOIFKAC.transform;
		HNPDKPBBNJF.ABABFFDGNDJ(lOFCGIKMDMN.parent, ECACABAAFDJ: false);
		bool flag = OHKCIDEALPH.COCHMNAMING.PKKACPLBJDE != 0;
		if (flag)
		{
			if (JIIPNLOAJNN == null)
			{
				JIIPNLOAJNN = new CDILNELJCFD(JBEIIBJBEGF(0, ref lOFCGIKMDMN));
			}
			JIIPNLOAJNN.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			JIIPNLOAJNN.PKBKGFGNFBL(new CDILNELJCFD.OMFABEENHAK
			{
				LDDHHGFEBBI = LGKMAACCKOO.Costume,
				HFECNFHCGGM = GHLOGIGOCEL.PKKACPLBJDE,
				COCHMNAMING = GHLOGIGOCEL,
				HDFJHJOCJEK = HDFJHJOCJEK
			});
		}
		JBEIIBJBEGF(0, ref lOFCGIKMDMN).KJKHOEOBEPE(flag);
		if (MGOGCGFAOBD == null)
		{
			MGOGCGFAOBD = new CDILNELJCFD(JBEIIBJBEGF(1, ref lOFCGIKMDMN));
		}
		MGOGCGFAOBD.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		MGOGCGFAOBD.PKBKGFGNFBL(new CDILNELJCFD.OMFABEENHAK
		{
			LDDHHGFEBBI = LGKMAACCKOO.LobbyDualAvg,
			HFECNFHCGGM = GHLOGIGOCEL.NONLFBHJEGI,
			COCHMNAMING = GHLOGIGOCEL,
			HDFJHJOCJEK = HDFJHJOCJEK
		});
		PKELODICMAE();
	}

	[CompilerGenerated]
	private void CJNILJJANCA(GameObject PJIBLJBPEAO)
	{
		LCNBMLFCFLH();
	}

	private void KLIOFJIOKHK()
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

	[CompilerGenerated]
	private unsafe void GILNAGMBMJG(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*// Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public HGLEPJLHBAI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void HCCMCICOILE(FLDOFCEJCDF DMLAAAJAFLL)
	{
		OHKCIDEALPH = DMLAAAJAFLL;
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: true);
		GHLOGIGOCEL = DMLAAAJAFLL.COCHMNAMING;
		FBECKECBABO();
		PKELODICMAE();
	}

	private void BCJJIPCBBEC(FLDOFCEJCDF DMLAAAJAFLL)
	{
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: false);
		OHKCIDEALPH = DMLAAAJAFLL;
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: true);
		GHLOGIGOCEL = DMLAAAJAFLL.COCHMNAMING;
		FBECKECBABO();
		PKELODICMAE();
		KNLOEPNJDIK.SetTrigger(GGKJCGLJEKO);
	}

	private unsafe void PCPANOLKFGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*// Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*// Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LCNBMLFCFLH();
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MPCNKJNKGOL();
		CABFAEFNFJI();
		PCPANOLKFGF();
		DBAJCGGFNIK();
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomModelLoaded, ONEEAHCOMIJ);
		KPIIBPNOJAO = true;
		CPABNECANMF(KeyCode.Escape, GDAFPBPJKPG);
	}

	private void PKELODICMAE()
	{
		NOIEPNFADMM nOIEPNFADMM = OHKCIDEALPH.COCHMNAMING;
		bool flag = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nOIEPNFADMM.PFGFLECNPJF) != null;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nOIEPNFADMM.PFGFLECNPJF);
		bool flag2 = nOIEPNFADMM.PKKACPLBJDE != 0;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(nOIEPNFADMM.OPCDNGHFMDE);
		bool flag3 = eOICOPLMKAL.DECHLBKEAOK == dataById.IHCHOJFOAAJ || !flag2;
		bool flag4 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(nOIEPNFADMM.NONLFBHJEGI);
		MKHIDAGGAKH.KJKHOEOBEPE(flag & flag3 & flag4);
	}

	private void MPCNKJNKGOL()
	{
		PMPAIBDPJIO = (BOOIECFCHBG)MMCIMBBDCPD.CEGOMBCLFEM;
		if (PMPAIBDPJIO == null)
		{
			return;
		}
		GLMHFKJLMDP = PMPAIBDPJIO.OMPKIALFHKL;
		BBPGCBAGPAN.Clear();
		BBPGCBAGPAN.AddRange(PMPAIBDPJIO.DCMOEJEFPBL);
		LKPKEOCIFAI.LJMKHFNPJBI.ForcePreLoadAll();
		foreach (uint item in BBPGCBAGPAN)
		{
			NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item);
			KFDHAKFCKNK.Add(dataById);
		}
	}

	private void DBAJCGGFNIK()
	{
		ACMHOLFIKCH.FNDPOPNPFMI = DODJAFFGIPK;
		ACMHOLFIKCH.PLPAJEHLGFB = HMCMOKAKCLK;
		int cCFNJIAIHMB = ((BBPGCBAGPAN.Count > 5) ? BBPGCBAGPAN.Count : 5);
		ACMHOLFIKCH.FHFAPLPACHG(cCFNJIAIHMB);
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private Transform JBEIIBJBEGF(int JFDBEBMJNEE, ref LOFCGIKMDMN P_1)
	{
		Transform transform = ((JFDBEBMJNEE >= P_1.parent.childCount) ? FAALMOIFKAC.GHHMGPGKEBD() : P_1.parent.GetChild(JFDBEBMJNEE));
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		return transform;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (KPIIBPNOJAO)
		{
			KPIIBPNOJAO = false;
		}
		else
		{
			JIIPNLOAJNN?.JJOIGNONPFN();
			MGOGCGFAOBD?.JJOIGNONPFN();
			PKELODICMAE();
		}
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	private void HDFJHJOCJEK(bool NGADOECMJMP)
	{
		KODADNOCELN gKIHLOFIBPP = PMPAIBDPJIO.GKIHLOFIBPP;
		DLODMMBEMDK(NGADOECMJMP);
		Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(GLMHFKJLMDP, gKIHLOFIBPP.IJGFCLHOGPL(), GHLOGIGOCEL.OPCDNGHFMDE, 0u, FCIOBBFCGPL, FJCGEGLFAMI: false, AMFICNDPLML: false, MGFANELHGJO: true);
		PKELODICMAE();
	}

	private void HMCMOKAKCLK(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		if (!(FJBGLHBOJJI.DMLAAAJAFLL is FLDOFCEJCDF fLDOFCEJCDF))
		{
			return;
		}
		if (LMOJOLOLOCJ < BBPGCBAGPAN.Count)
		{
			uint num = BBPGCBAGPAN.get_Item(LMOJOLOLOCJ);
			NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(num);
			fLDOFCEJCDF?.PKBKGFGNFBL(dataById, OAONPMIMEJA: false, BCJJIPCBBEC);
			if (GLMHFKJLMDP != 0 && dataById.PFGFLECNPJF == GLMHFKJLMDP)
			{
				HCCMCICOILE(fLDOFCEJCDF);
			}
		}
		else
		{
			fLDOFCEJCDF.NBOILJEKBNC();
		}
	}

	private void ONEEAHCOMIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FCIOBBFCGPL();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800104);
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
