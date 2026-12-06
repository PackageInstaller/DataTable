using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLOOBAJHIOJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GJJGMLNLCPI
	{
		public uint HADLJHNHFNC;

		public uint NCJEBBJBGDG;

		public GJJGMLNLCPI()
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

	public class DFIJNJJOEIO
	{
		public uint GKAJGGPDEPI;

		public uint CIHOBLAFLGL;

		public DFIJNJJOEIO()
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

	private uint LNELHJPOFHG;

	private uint DLAPGBMEGJK;

	private uint CMIEBOCHCDO;

	private List<LMCGALJOELI> EBHNFMMPINC = new List<LMCGALJOELI>();

	private MFMKPGMFFHP PKDEOFAPKKL;

	public const int GCMHCLKHJHM = 30;

	public const int DMGBPFHBGKC = 20;

	public const int JLEBBKHHAMD = 2;

	public const float IMEJIFAKFHK = 1.25f;

	private int HMCJJKONELD;

	private bool ILLDLGHFCGK;

	private bool FKGGJOHPKIG;

	private uint NBKCOLMEBMD;

	private uint CJAHMHDNOGF;

	private List<DFIJNJJOEIO> NLLHGEPJJAM = new List<DFIJNJJOEIO>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController HCJADDNCAFI;

	private RectTransform CPLCHNAKKEI;

	private ScrollListChild ANEKEDOMNME;

	public unsafe int DOALOJJPLLL
	{
		get
		{
			//IL_0001: Expected native int or pointer, but got F8
			_ = *(uint*)(nint)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/);
			/*Error near IL_0002: Invalid metadata token*/;
		}
	}

	private void IFOOOPIJHEC(uint CONEILLICCH, uint JCECOLIPJCB)
	{
		FKGGJOHPKIG = true;
		CJAHMHDNOGF = JCECOLIPJCB;
		Singleton<EFEPLNMFCBB>.Instance.BBKJCKNPFBD(LNELHJPOFHG, CMIEBOCHCDO, CONEILLICCH, JCECOLIPJCB, (int ACLKPJIAEPK) =>
		{
			FKGGJOHPKIG = false;
		});
	}

	[CompilerGenerated]
	private void LMFGINBOICP(GameObject BPHHALPPCME)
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

	public DLOOBAJHIOJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		LNELHJPOFHG = (BLBAOLKJKLI.CEGOMBCLFEM as GJJGMLNLCPI)?.HADLJHNHFNC ?? 0;
		DLAPGBMEGJK = (BLBAOLKJKLI.CEGOMBCLFEM as GJJGMLNLCPI)?.NCJEBBJBGDG ?? 0;
		if (DLAPGBMEGJK != 0)
		{
			CMIEBOCHCDO = LKPKEOCIFAI.NNOEJELBJMA.GetDataById(DLAPGBMEGJK)?.NMILCOEHABC ?? 0;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NOGMBEJEMPA();
		KPHIIGMIODK();
		MLMKNPCIAIB(42253u, HEDNFIEOKGB);
	}

	private void EJOKADHKEKG(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (JFDBEBMJNEE < EBHNFMMPINC.Count)
		{
			(FJBGLHBOJJI.DMLAAAJAFLL as MFMKPGMFFHP)?.PKBKGFGNFBL(EBHNFMMPINC.get_Item(JFDBEBMJNEE));
			KCADCMFCLFJ(JFDBEBMJNEE);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LAOCLAMPBCN();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(LNELHJPOFHG);
	}

	private void CKPJFNPFJFP(LoopGridViewItem FJBGLHBOJJI)
	{
		MFMKPGMFFHP iMBDBDFDNLH = new MFMKPGMFFHP(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void GGAKFMFHDPF(int CONEILLICCH, int MCDAKDBJJPP = 20)
	{
		int num = Mathf.Clamp(CONEILLICCH, 1, DOALOJJPLLL);
		int num2 = Mathf.Clamp(MCDAKDBJJPP, 1, 30);
		int num3 = Mathf.Clamp(num + num2 - 1, num, DOALOJJPLLL);
		uint num4 = (uint)num;
		uint num5 = (uint)num3;
		if (!NJMIFLAFJFI(num4, num5))
		{
			ILLDLGHFCGK = num5 >= DOALOJJPLLL;
			NLLHGEPJJAM.Add(new DFIJNJJOEIO
			{
				GKAJGGPDEPI = num4,
				CIHOBLAFLGL = num5
			});
		}
	}

	private void NOGMBEJEMPA()
	{
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
	}

	private void HEDNFIEOKGB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PALKDPJDGJC();
		if (EBHNFMMPINC.Count < CJAHMHDNOGF)
		{
			ILLDLGHFCGK = true;
		}
	}

	protected override void FALCDMCOLAO()
	{
		PKDEOFAPKKL?.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	private void KPHIIGMIODK()
	{
		HCJADDNCAFI.FNDPOPNPFMI = CKPJFNPFJFP;
		HCJADDNCAFI.PLPAJEHLGFB = EJOKADHKEKG;
		PALKDPJDGJC();
	}

	private void ILDFGANJOEH()
	{
		if (!ILLDLGHFCGK)
		{
			int cONEILLICCH = ((CJAHMHDNOGF != 0) ? ((int)(CJAHMHDNOGF + 1)) : (++HMCJJKONELD * 20 + 1));
			if (CJAHMHDNOGF != 0)
			{
				HMCJJKONELD = (int)(CJAHMHDNOGF / 20);
			}
			GGAKFMFHDPF(cONEILLICCH);
		}
	}

	private bool NJMIFLAFJFI(uint CONEILLICCH, uint JCECOLIPJCB)
	{
		bool flag = false;
		int num = -1;
		foreach (DFIJNJJOEIO item2 in NLLHGEPJJAM)
		{
			num++;
			if (item2.GKAJGGPDEPI == CONEILLICCH && item2.CIHOBLAFLGL == JCECOLIPJCB)
			{
				flag = true;
				break;
			}
		}
		if (flag && num != NLLHGEPJJAM.Count - 1)
		{
			DFIJNJJOEIO item = NLLHGEPJJAM.get_Item(num);
			NLLHGEPJJAM.RemoveAt(num);
			NLLHGEPJJAM.Add(item);
		}
		return flag;
	}

	private void PALKDPJDGJC()
	{
		EBHNFMMPINC = Singleton<EFEPLNMFCBB>.Instance.NNDDPOHDLIF(LNELHJPOFHG, CMIEBOCHCDO);
		HCJADDNCAFI.NDHGHLJMJKB = EBHNFMMPINC.Count;
		HCJADDNCAFI.OOBMAFNFHCM();
		JIDCMGEECAG();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HCJADDNCAFI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTargetList");
		CPLCHNAKKEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPlayerself");
		ANEKEDOMNME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerself");
	}

	private void LAOCLAMPBCN()
	{
		if (ILLDLGHFCGK && NLLHGEPJJAM.Count == 0)
		{
			NBKCOLMEBMD = 0u;
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if ((float)(num - NBKCOLMEBMD) >= 1.25f && NLLHGEPJJAM.Count > 0 && !FKGGJOHPKIG)
		{
			int index = NLLHGEPJJAM.Count - 1;
			DFIJNJJOEIO dFIJNJJOEIO = NLLHGEPJJAM.get_Item(index);
			IFOOOPIJHEC(dFIJNJJOEIO.GKAJGGPDEPI, dFIJNJJOEIO.CIHOBLAFLGL);
			NLLHGEPJJAM.RemoveAt(index);
			NBKCOLMEBMD = num;
		}
	}

	[CompilerGenerated]
	private void KLICJGOOLGE(int ACLKPJIAEPK)
	{
		FKGGJOHPKIG = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CCOPLLIFDNL();
	}

	private void CCOPLLIFDNL()
	{
		HMCJJKONELD = 0;
		GGAKFMFHDPF(1);
	}

	private void JIDCMGEECAG()
	{
		LMCGALJOELI lMCGALJOELI = Singleton<EFEPLNMFCBB>.Instance.JAMKLKHBAOH;
		CPLCHNAKKEI.KJKHOEOBEPE(lMCGALJOELI != null);
		if (lMCGALJOELI != null)
		{
			if (PKDEOFAPKKL == null)
			{
				PKDEOFAPKKL = new MFMKPGMFFHP(ANEKEDOMNME.GHHMGPGKEBD());
			}
			PKDEOFAPKKL.PKBKGFGNFBL(lMCGALJOELI);
		}
	}

	[CompilerGenerated]
	private void ECPICABEEPJ(GameObject BPHHALPPCME)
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

	private void KCADCMFCLFJ(int OBMDNDCPMKE)
	{
		if (OBMDNDCPMKE >= 19)
		{
			int num = ((CJAHMHDNOGF != 0) ? ((int)(CJAHMHDNOGF - 1)) : (EBHNFMMPINC.Count - 1));
			if (OBMDNDCPMKE > num - 2)
			{
				ILDFGANJOEH();
			}
		}
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		PALKDPJDGJC();
	}
}
