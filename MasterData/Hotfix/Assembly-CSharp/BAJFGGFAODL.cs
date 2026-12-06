using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAJFGGFAODL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LOFDFDFNAMM
	{
		public KIFAHDCJPML PMKNLNLDOIM;

		public LOFDFDFNAMM()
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

	private KIFAHDCJPML LDOLAPGHMPH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text POLLHGLNHMB;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Image FOBCCEGPHCE;

	private void MPCNKJNKGOL()
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(LDOLAPGHMPH.PMCABJDFNDH);
		POLLHGLNHMB.text = dataById.JOAPNCJEPOL.EFBNCCHMFCE;
	}

	private void IPNFKGMIGKJ()
	{
		MPCNKJNKGOL();
		EKIFFOHJCLB();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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
	private void HGIAEHNKAIA(GameObject PJIBLJBPEAO)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}

	private void EKIFFOHJCLB()
	{
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		uint num = BNBIEELLEML.HHDLIAPMGCE(LDOLAPGHMPH, KLDJMLMACHB.IsoDualInteraction);
		EFMNBKOPFBF dataById = LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num);
		List<NOIEPNFADMM> list = new List<NOIEPNFADMM>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			NOIEPNFADMM dataById2 = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.HHJLMCJMOFD(LDOLAPGHMPH.IEFEGJGGKMH);
		for (int i = 0; i < list.Count; i++)
		{
			NOIEPNFADMM nOIEPNFADMM = list.get_Item(i);
			Transform iIHMKDNGOAA = ((i >= FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.GHHMGPGKEBD() : FAALMOIFKAC.transform.GetChild(i));
			NPLNNAIAFDH nPLNNAIAFDH = new NPLNNAIAFDH(iIHMKDNGOAA);
			nPLNNAIAFDH.AGHHMENBCAK(IDJOLHPECMD: true);
			nPLNNAIAFDH.PKBKGFGNFBL(nOIEPNFADMM);
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nOIEPNFADMM.PFGFLECNPJF);
			if (eOICOPLMKAL == null)
			{
				nPLNNAIAFDH.LPPAJJGAGKC(0);
				nPLNNAIAFDH.FPNPPHIPMGF(ECACABAAFDJ: false);
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (bIEKJCNGBCH != null && bIEKJCNGBCH.ODIOMGCMBHK.OMPKIALFHKL == nOIEPNFADMM.PFGFLECNPJF)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(nOIEPNFADMM.PKKACPLBJDE);
				if (oIJFLKHENML == null)
				{
					continue;
				}
				int num2 = oIJFLKHENML.FJOHFBDLKDH[0];
				flag = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF((uint)num2);
				flag2 = bIEKJCNGBCH.ODIOMGCMBHK.DJJLILLNKDF == num2;
				flag3 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(nOIEPNFADMM.NONLFBHJEGI);
			}
			bool flag4 = flag & flag2 & flag3;
			bool eCACABAAFDJ = flag & flag3;
			nPLNNAIAFDH.LPPAJJGAGKC((!flag4) ? 1 : 2);
			nPLNNAIAFDH.FPNPPHIPMGF(eCACABAAFDJ);
		}
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF(GameObject PJIBLJBPEAO)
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IPNFKGMIGKJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public BAJFGGFAODL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is LOFDFDFNAMM lOFDFDFNAMM)
		{
			LDOLAPGHMPH = lOFDFDFNAMM.PMKNLNLDOIM;
		}
	}
}
