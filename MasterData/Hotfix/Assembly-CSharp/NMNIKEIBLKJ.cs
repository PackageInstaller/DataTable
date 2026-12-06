using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMNIKEIBLKJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint FOCPFJKAFND;

	private List<JLLANONGIKM> PKEPOIKEOGO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button MFBDLILLIFB;

	private Text EGGFMCMCMOK;

	private ScrollListChild BPBNPJJHEKA;

	private Button MDOKDHOMPNJ;

	private void OBHAGKAMKNE()
	{
		if (PKEPOIKEOGO != null)
		{
			for (int num = PKEPOIKEOGO.Count - 1; num >= 0; num--)
			{
				PKEPOIKEOGO.get_Item(num).MHEEICBDOEE();
				PKEPOIKEOGO.RemoveAt(num);
			}
			PKEPOIKEOGO = null;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OBHAGKAMKNE();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MFBDLILLIFB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_close");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	public NMNIKEIBLKJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		HAFHJLGFFCN hAFHJLGFFCN = BLBAOLKJKLI.CEGOMBCLFEM as HAFHJLGFFCN;
		FOCPFJKAFND = hAFHJLGFFCN.JOFKANPGNHN;
	}

	private new void OOBMAFNFHCM()
	{
		EGGFMCMCMOK.text = Singleton<MKEEOCNKMMM>.Instance.GGJHOCDFHKH();
		OBHAGKAMKNE();
		PKEPOIKEOGO = new List<JLLANONGIKM>();
		uint num = Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)FOCPFJKAFND);
		if (num != 0)
		{
			int cPBCCELOMJJ = Singleton<MKEEOCNKMMM>.Instance.ACHCJLMAABI(FOCPFJKAFND);
			JLLANONGIKM jLLANONGIKM = new JLLANONGIKM(BPBNPJJHEKA.GHHMGPGKEBD());
			jLLANONGIKM.PKBKGFGNFBL(new EAHPMLGAGEL
			{
				OFFDHDECAML = true,
				EANJAPGEDGE = true,
				ECFJNJHLJDG = (int)num,
				CPBCCELOMJJ = cPBCCELOMJJ
			});
			PKEPOIKEOGO.Add(jLLANONGIKM);
		}
		foreach (uint item in Singleton<FMGKANMIAHD>.Instance.FHKOCLCPOJL())
		{
			if (Singleton<FMGKANMIAHD>.Instance.IKMHELCCEOL(FOCPFJKAFND, item, out var HIDMHKCBMGC))
			{
				long num2 = Singleton<FMGKANMIAHD>.Instance.ILDJNFAHIEI(FOCPFJKAFND, item);
				JLLANONGIKM jLLANONGIKM2 = new JLLANONGIKM(BPBNPJJHEKA.GHHMGPGKEBD());
				long oNICPOLHFEP = Singleton<FMGKANMIAHD>.Instance.DMOHGDOLALP(item);
				jLLANONGIKM2.PKBKGFGNFBL(new EAHPMLGAGEL
				{
					BJHIGAPDGBP = item,
					ECFJNJHLJDG = (int)HIDMHKCBMGC,
					CPBCCELOMJJ = (int)num2,
					ONICPOLHFEP = oNICPOLHFEP
				});
				PKEPOIKEOGO.Add(jLLANONGIKM2);
			}
		}
		int hOPNIEACGGL = 100048;
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(hOPNIEACGGL) != 1)
		{
			return;
		}
		uint iHCHOJFOAAJ = 9u;
		KHLHEMECDPM kHLHEMECDPM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ).NDNLKANMBJF();
		uint num3 = 70000u;
		BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(num3);
		string[] array = kHLHEMECDPM.AGIAEBKPEIM.Substring(0, kHLHEMECDPM.AGIAEBKPEIM.Length - 1).Split(',');
		foreach (uint item2 in dataById.JOFKANPGNHN)
		{
			if ((int)item2 != FOCPFJKAFND)
			{
				continue;
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				uint iHCHOJFOAAJ2 = uint.Parse(array2[i].Split(':')[0]);
				long num4 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				KDPAGOKLCAH kDPAGOKLCAH = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(iHCHOJFOAAJ2);
				if (kDPAGOKLCAH != null && kDPAGOKLCAH.CDBNNOBMGMK > num4)
				{
					JLLANONGIKM jLLANONGIKM3 = new JLLANONGIKM(BPBNPJJHEKA.GHHMGPGKEBD());
					long num5 = Singleton<FMGKANMIAHD>.Instance.ILDJNFAHIEI(FOCPFJKAFND, num3);
					jLLANONGIKM3.PKBKGFGNFBL(new EAHPMLGAGEL
					{
						AGNEHJDBJMP = true,
						GAOMIEAAKID = true,
						BJHIGAPDGBP = num3,
						ECFJNJHLJDG = (int)dataById.MFBIJCHNECN,
						CPBCCELOMJJ = (int)num5
					});
					PKEPOIKEOGO.Add(jLLANONGIKM3);
				}
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CPCHHGOFGPK.JPPFKIJODAG(MFBDLILLIFB.gameObject, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		});
		CPCHHGOFGPK.JPPFKIJODAG(MDOKDHOMPNJ.gameObject, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		});
	}
}
