using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class LNLIFLMCFAH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, GDKGLKCMGFB
{
	private UIESMapLoadingCtrl MJAIPLBKJDI;

	private int OBCMBFIKEIC;

	private int ECOABNENOII;

	private OEOEHHODOMN CKGKHOAOMPI;

	public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF KNEHOBDMIMP => this;

	public void DCBAJJNBDMC(float PDHMIFOADMN)
	{
		OBCMBFIKEIC = (int)(PDHMIFOADMN * 100f);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MJAIPLBKJDI = MLLNNPOCEDM.GetComponentInChildren<UIESMapLoadingCtrl>();
		MJAIPLBKJDI?.FAGHHFMMNLH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<MessageSystemEx>.Instance.SendMessage(1214u, null);
		MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
		BPEAMOHJAAJ bPEAMOHJAAJ = (BPEAMOHJAAJ)CKGKHOAOMPI.JOKJKBCBJAG("darKovParam");
		OOMDKHJHFEP dataById = LKPKEOCIFAI.MJHAPCNDCCN.GetDataById(bPEAMOHJAAJ.OBABGIKACIM);
		if (dataById != null)
		{
			if (null != MJAIPLBKJDI)
			{
				MJAIPLBKJDI.OGGCIBGBFGL(dataById.LOFOELMBDBM.EFBNCCHMFCE);
			}
			int count = dataById.HCMGDGKKGPC.Count;
			if (count > 0)
			{
				int index = Random.Range(0, count);
				GLKFPNOPMLB dataById2 = LKPKEOCIFAI.BAHKAIGKOEG.GetDataById(dataById.HCMGDGKKGPC[index]);
				count = dataById2.BJHIGAPDGBP.Count;
				if (count > 0)
				{
					index = Random.Range(0, count);
					GLNJNDDJCKL dataById3 = LKPKEOCIFAI.GIKIAAOBODI.GetDataById(dataById2.BJHIGAPDGBP[index]);
					if (null != MJAIPLBKJDI)
					{
						MJAIPLBKJDI.CFFPNCMJJOG(dataById3.EFAOABPGIJN.EFBNCCHMFCE);
					}
				}
			}
		}
		uint num = bPEAMOHJAAJ.KAAJGHLDADN;
		JAHHDNIMOIC jAHHDNIMOIC = LBKIEKEGODH.JNAELIPFGOL(num);
		string nDLPGCBHKBJ = string.Empty;
		if (dataById != null)
		{
			switch (jAHHDNIMOIC)
			{
			case JAHHDNIMOIC.Day:
				nDLPGCBHKBJ = dataById.EACHHHEDOHE;
				break;
			case JAHHDNIMOIC.Night:
				nDLPGCBHKBJ = dataById.IKIPCCHNOCN;
				break;
			case JAHHDNIMOIC.Sunset:
				nDLPGCBHKBJ = dataById.KJKDKMHBMBN;
				break;
			default:
				nDLPGCBHKBJ = dataById.EACHHHEDOHE;
				NKPCJIMOOLG.HCACLDKOOCC($"错误时间类型, time:{num}!");
				break;
			}
		}
		if (null != MJAIPLBKJDI)
		{
			MJAIPLBKJDI.LIGIOGOIGHA(nDLPGCBHKBJ);
			MJAIPLBKJDI.CAHHANAPPPC(jAHHDNIMOIC);
		}
		if (bPEAMOHJAAJ.KCLNHFELMPA != 0)
		{
			if (null != MJAIPLBKJDI)
			{
				MJAIPLBKJDI.FBLDJAEJGLP(ECACABAAFDJ: true);
				MJAIPLBKJDI.MKBFFOAHNFM(bPEAMOHJAAJ.KCLNHFELMPA);
			}
		}
		else
		{
			MJAIPLBKJDI.FBLDJAEJGLP(ECACABAAFDJ: false);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (ECOABNENOII < OBCMBFIKEIC)
		{
			ECOABNENOII += 3;
			MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
		}
	}

	protected override void FALCDMCOLAO()
	{
		//IL_0004: Expected I4, but got I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(ulong)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_0006: ldloc 236 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: Invalid branch target*/;
		}
		/*Error near IL_0013: Unknown opcode: 0xBB*/;
	}

	public bool JGNCMIAPFFJ()
	{
		if (OBCMBFIKEIC >= 99)
		{
			return ECOABNENOII >= 99;
		}
		return false;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public LNLIFLMCFAH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		OBCMBFIKEIC = 0;
		ECOABNENOII = 0;
		if (BLBAOLKJKLI.CEGOMBCLFEM is OEOEHHODOMN cKGKHOAOMPI)
		{
			CKGKHOAOMPI = cKGKHOAOMPI;
		}
	}
}
