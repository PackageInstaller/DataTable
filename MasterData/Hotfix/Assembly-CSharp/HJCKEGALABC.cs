using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJCKEGALABC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> EGEPAPIPAOE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private ScrollListChild FAALMOIFKAC;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController ACMHOLFIKCH;

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		ACMHOLFIKCH.FNDPOPNPFMI = null;
		ACMHOLFIKCH.PLPAJEHLGFB = null;
		Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC("Main/Lobby/LobbyMessageBoard/NewCollection", EEGJCNKJCGO);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is CKCPGGOKAJC cKCPGGOKAJC)
		{
			uint num = EGEPAPIPAOE.get_Item(JFDBEBMJNEE);
			cKCPGGOKAJC.PKBKGFGNFBL(num);
			bool flag = Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(num);
			cKCPGGOKAJC.NEKENOLFAJM(flag);
			cKCPGGOKAJC.LIECKMJFODD(!flag && Singleton<MNHIKANILBN>.Instance.FIEBFLFIFMH(num));
		}
	}

	private void CFHIPHDPNFF(uint IHCHOJFOAAJ)
	{
		if (Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(IHCHOJFOAAJ))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802119));
			return;
		}
		PGOGDMGAIGF.NMPAFHIMNAB lCHDHKPOFMB = new PGOGDMGAIGF.NMPAFHIMNAB
		{
			GLMHFKJLMDP = IHCHOJFOAAJ
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMessageBoardPlotDetailsPanel, lCHDHKPOFMB);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		Singleton<MNHIKANILBN>.Instance.IDEKAHNMEDO();
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
	}

	public HJCKEGALABC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		CKCPGGOKAJC cKCPGGOKAJC = (CKCPGGOKAJC)(OIAPNLFMIFI.DMLAAAJAFLL = new CKCPGGOKAJC(OIAPNLFMIFI.HEBBAPGFALO));
		cKCPGGOKAJC.BIAOPJMJOEO(CFHIPHDPNFF);
	}

	private void EEGJCNKJCGO(string JOKMLKMJMFD, int IMBDBDFDNLH)
	{
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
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

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		ACMHOLFIKCH.FNDPOPNPFMI = GMEFNBIMCGK;
		ACMHOLFIKCH.PLPAJEHLGFB = LONFKADMIAH;
		Singleton<EDKIFPKEJCF>.Instance.ICPFKGDAFPK("Main/Lobby/LobbyMessageBoard/NewCollection", EEGJCNKJCGO);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		LKPKEOCIFAI.DBLBJFHGOJB.ForcePreLoadAll();
		long count = LKPKEOCIFAI.DBLBJFHGOJB.Count;
		EGEPAPIPAOE = new List<uint>();
		for (int i = 0; i < count; i++)
		{
			OFFBNCHFBGC dataByIndex = LKPKEOCIFAI.DBLBJFHGOJB.GetDataByIndex(i);
			if (HOMJKCMHFCE.LCKCNCHCODK(dataByIndex.OMPKIALFHKL, HOMJKCMHFCE.AMIMOHLAOML.Gun))
			{
				EGEPAPIPAOE.Add(dataByIndex.OMPKIALFHKL);
			}
		}
		EGEPAPIPAOE.Sort((uint l, uint r) =>
		{
			int num = 0;
			bool flag = Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(l);
			bool value = Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(r);
			num = flag.CompareTo(value);
			if (num == 0)
			{
				num = l.CompareTo(r);
			}
			return num;
		});
		ACMHOLFIKCH.FHFAPLPACHG(EGEPAPIPAOE.Count);
	}
}
