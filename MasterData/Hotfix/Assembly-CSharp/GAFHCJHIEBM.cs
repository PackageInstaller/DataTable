using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GAFHCJHIEBM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class APIMMGKPCKG
	{
		public NJEDNGHNLKB GNBHCCKEFNG;

		public NJEDNGHNLKB JOCLPKEJGPM;

		public uint LINPCKEJOHJ;

		public uint BDFMLIHEGNP;

		public uint NDNFMCIDBHE;

		public APIMMGKPCKG()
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

	public NJEDNGHNLKB GNBHCCKEFNG;

	public NJEDNGHNLKB JOCLPKEJGPM;

	public uint LINPCKEJOHJ;

	public uint BDFMLIHEGNP;

	public uint NDNFMCIDBHE;

	public static NJEDNGHNLKB OJAOGIDFDPL;

	public static NJEDNGHNLKB ANOCBIAFPNM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button EKLHLCICAGO;

	private ScrollListChild MOCLFNAFAJM;

	private ScrollListChild GHNAMOOIFPK;

	private Text DOAJLEEHMAH;

	public void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject BPHHALPPCME) =>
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
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, EKLHLCICAGO);
	}

	public void MBIEPMJIFBL(DNJBEJGCEKM IHIJNGMLPPK)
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
		OJAOGIDFDPL = null;
		ANOCBIAFPNM = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(43015u, MBIEPMJIFBL);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
	}

	protected override void FAGHHFMMNLH()
	{
		if (GNBHCCKEFNG == null || JOCLPKEJGPM == null)
		{
			LoggerHelper.Error("equipped or current null!");
			return;
		}
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		OJAOGIDFDPL = GNBHCCKEFNG;
		ANOCBIAFPNM = JOCLPKEJGPM;
		if (NDNFMCIDBHE != 0 && DOAJLEEHMAH != null)
		{
			DOAJLEEHMAH.text = HOMJKCMHFCE.OEFJKLGKDEC((int)NDNFMCIDBHE);
		}
		Transform transform = MLLNNPOCEDM.transform;
		CBCLKFGOEII cBCLKFGOEII = new CBCLKFGOEII(GHNAMOOIFPK.GHHMGPGKEBD());
		cBCLKFGOEII.MPEPGBOCBLE(transform);
		cBCLKFGOEII.PKBKGFGNFBL(GNBHCCKEFNG, HJIDLMLOJGF.None, 0u, ANKHKMGHHOB.JJPPFNCJNIA.Compare, null, IBKGIMEHCIL: false, null, ALIGIBEFJCE: false, POEIBLHLOPK: false, BDFMLIHEGNP);
		CBCLKFGOEII cBCLKFGOEII2 = new CBCLKFGOEII(MOCLFNAFAJM.GHHMGPGKEBD());
		cBCLKFGOEII2.MPEPGBOCBLE(transform);
		cBCLKFGOEII2.PKBKGFGNFBL(JOCLPKEJGPM, HJIDLMLOJGF.None, 0u, ANKHKMGHHOB.JJPPFNCJNIA.Compare, null, IBKGIMEHCIL: false, null, ALIGIBEFJCE: false, POEIBLHLOPK: true, LINPCKEJOHJ);
	}

	[CompilerGenerated]
	private void MJJPLBFOIFB(GameObject BPHHALPPCME)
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

	public GAFHCJHIEBM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is APIMMGKPCKG aPIMMGKPCKG)
		{
			GNBHCCKEFNG = aPIMMGKPCKG.GNBHCCKEFNG;
			JOCLPKEJGPM = aPIMMGKPCKG.JOCLPKEJGPM;
			LINPCKEJOHJ = aPIMMGKPCKG.LINPCKEJOHJ;
			BDFMLIHEGNP = aPIMMGKPCKG.BDFMLIHEGNP;
			NDNFMCIDBHE = aPIMMGKPCKG.NDNFMCIDBHE;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(43015u, MBIEPMJIFBL);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		MOCLFNAFAJM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps1");
		GHNAMOOIFPK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps2");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
	}
}
