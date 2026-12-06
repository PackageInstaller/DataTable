using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CAMJOBJEOLF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BGPIPNMKCNC
	{
		public uint JCLIANGLPBP;

		public uint NDJODELPCEN;

		public BGPIPNMKCNC()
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

	private uint PELAELOMLDL;

	private uint GMJACPPKDDG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private Animator KNLOEPNJDIK;

	private Text BALPIFAECBK;

	private CriManaMoviePlayerForUI OKDFCCKKCJE;

	private Button MDOKDHOMPNJ;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		OKDFCCKKCJE = EBPOFLJGDIC.GMBACJEEACH<CriManaMoviePlayerForUI>("mVideo");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject BPHHALPPCME)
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

	private void BJEGMCBPABM()
	{
		if (!(OKDFCCKKCJE == null))
		{
			string text = GIACFPCIBDG();
			if (!string.IsNullOrEmpty(text))
			{
				string oICLNGFHCKK = "Darkov/" + text + ".usm";
				OKDFCCKKCJE.FHPIIEHCGHG(ABIFNFEAIOP: true);
				OKDFCCKKCJE.PDHKMCGAFGI(oICLNGFHCKK);
			}
		}
	}

	private string GIACFPCIBDG()
	{
		if (GMJACPPKDDG != 0)
		{
			return LKPKEOCIFAI.MNPEKGHPONG.GetDataById(GMJACPPKDDG, ignoreEmpty: true)?.MLBCNIFLDOB;
		}
		if (PELAELOMLDL == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.HOPDEKKEICI.GetDataById(PELAELOMLDL, ignoreEmpty: true)?.MLBCNIFLDOB;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (GDAFPBPJKPG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		if (MDOKDHOMPNJ != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		BLNADMDHGNK();
	}

	private OIJFLKHENML EDBGHLOBHKO()
	{
		if (GMJACPPKDDG != 0)
		{
			return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GMJACPPKDDG, ignoreEmpty: true);
		}
		uint num = ((PELAELOMLDL == 0) ? null : LKPKEOCIFAI.HOPDEKKEICI.GetDataById(PELAELOMLDL, ignoreEmpty: true))?.FABHGKBLCDP ?? 0;
		if (num != 0)
		{
			return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true);
		}
		return null;
	}

	public CAMJOBJEOLF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is BGPIPNMKCNC bGPIPNMKCNC)
		{
			PELAELOMLDL = bGPIPNMKCNC.JCLIANGLPBP;
			GMJACPPKDDG = bGPIPNMKCNC.NDJODELPCEN;
		}
	}

	[CompilerGenerated]
	private void OEOILPCELMA(GameObject BPHHALPPCME)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OKDFCCKKCJE?.OFCHJEBIIKP();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OKDFCCKKCJE?.OFCHJEBIIKP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BJEGMCBPABM();
	}

	private void BLNADMDHGNK()
	{
		OIJFLKHENML oIJFLKHENML = EDBGHLOBHKO();
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = ((oIJFLKHENML != null && oIJFLKHENML.LOFOELMBDBM != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		}
		if (BALPIFAECBK != null)
		{
			BALPIFAECBK.text = ((oIJFLKHENML != null && oIJFLKHENML.HPIFBBHAPHL != null) ? oIJFLKHENML.HPIFBBHAPHL.EFBNCCHMFCE : string.Empty);
		}
	}
}
