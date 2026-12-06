using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGOGDMGAIGF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NMPAFHIMNAB
	{
		public uint GLMHFKJLMDP;

		public NMPAFHIMNAB()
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

	private uint GLMHFKJLMDP;

	private OFFBNCHFBGC MDBDHDGEKOC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button GDAFPBPJKPG;

	private Image GDBNNFOBHFA;

	private Text GHKFPDKJFFK;

	private Text IOKACCFEDNC;

	private SuperChatScrollerController NAAEHNHOKMN;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is NMPAFHIMNAB nMPAFHIMNAB)
		{
			GLMHFKJLMDP = nMPAFHIMNAB.GLMHFKJLMDP;
		}
		if (GLMHFKJLMDP == 0)
		{
			LoggerHelper.Error("未传入可用人形Id，无法显示该人形相关消息");
			return;
		}
		MDBDHDGEKOC = LKPKEOCIFAI.DBLBJFHGOJB.GetDataById(GLMHFKJLMDP);
		if (MDBDHDGEKOC == null)
		{
			LoggerHelper.Error($"没有该人形Id({GLMHFKJLMDP})的留言板配置，无法显示该人形相关消息");
			return;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			GHKFPDKJFFK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			int num = Singleton<MNHIKANILBN>.Instance.ADIDBADOAFG(GLMHFKJLMDP);
			IOKACCFEDNC.text = HOMJKCMHFCE.OEFJKLGKDEC(802117, num);
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.LOOJIMMPAKK);
			GDBNNFOBHFA.sprite = APCFNMEIDEM.CEDEKFNOHFJ("Avatar", dataById2.FKDGELDHGHP);
		}
		NAAEHNHOKMN.FHFAPLPACHG(MDBDHDGEKOC.OHNMMOEDKCL.Count);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		IReadOnlyList<LoopListViewItem2ForChat> readOnlyList = NAAEHNHOKMN.LIEAFHPMJJP();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i).DMLAAAJAFLL is GHIJMDIHCDD gHIJMDIHCDD)
			{
				gHIJMDIHCDD.MHEEICBDOEE();
			}
		}
		for (int j = 0; j < MDBDHDGEKOC.OHNMMOEDKCL.Count; j++)
		{
			uint kCLMEGHNBAH = MDBDHDGEKOC.OHNMMOEDKCL[j];
			if (Singleton<MNHIKANILBN>.Instance.IDMGPNMGDKF(kCLMEGHNBAH))
			{
				Singleton<MNHIKANILBN>.Instance.LLCGELLGEJB(kCLMEGHNBAH);
			}
		}
		base.FALCDMCOLAO();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		NAAEHNHOKMN.FNDPOPNPFMI = null;
		NAAEHNHOKMN.PLPAJEHLGFB = null;
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is GHIJMDIHCDD gHIJMDIHCDD)
		{
			gHIJMDIHCDD.PKBKGFGNFBL(MDBDHDGEKOC.OHNMMOEDKCL[JFDBEBMJNEE]);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NAAEHNHOKMN.MIKPPGCBDMC();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NODMPBIEKNK;
		NAAEHNHOKMN.FNDPOPNPFMI = GMEFNBIMCGK;
		NAAEHNHOKMN.PLPAJEHLGFB = LONFKADMIAH;
	}

	private void NODMPBIEKNK(GameObject ILBHDFODPJI)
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

	public PGOGDMGAIGF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void GMEFNBIMCGK(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		GHIJMDIHCDD gHIJMDIHCDD = (GHIJMDIHCDD)(OIAPNLFMIFI.DMLAAAJAFLL = new GHIJMDIHCDD(OIAPNLFMIFI.HEBBAPGFALO));
		gHIJMDIHCDD.BIAOPJMJOEO(CFHIPHDPNFF);
		Vector2 anchorMin = OIAPNLFMIFI.HEBBAPGFALO.anchorMin;
		OIAPNLFMIFI.HEBBAPGFALO.anchorMin = anchorMin;
		anchorMin.x = 0f;
		Vector2 anchorMax = OIAPNLFMIFI.HEBBAPGFALO.anchorMax;
		anchorMax.x = 1f;
		OIAPNLFMIFI.HEBBAPGFALO.anchorMax = anchorMax;
		Vector2 sizeDelta = OIAPNLFMIFI.HEBBAPGFALO.sizeDelta;
		sizeDelta.x = 0f;
		OIAPNLFMIFI.HEBBAPGFALO.sizeDelta = sizeDelta;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GDBNNFOBHFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GunCharacter");
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		IOKACCFEDNC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MessageSimpleInfo");
		NAAEHNHOKMN = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_Message");
	}

	private void CFHIPHDPNFF(uint KCLMEGHNBAH)
	{
		if (!Singleton<MNHIKANILBN>.Instance.IDMGPNMGDKF(KCLMEGHNBAH))
		{
			return;
		}
		AIEKFGCCPFN.GJKLPFKLBHJ gJKLPFKLBHJ = new AIEKFGCCPFN.GJKLPFKLBHJ();
		gJKLPFKLBHJ.FBLIMCOFPBN = new List<PMMKIDDAADL>();
		for (int i = 0; i < MDBDHDGEKOC.OHNMMOEDKCL.Count; i++)
		{
			if (Singleton<MNHIKANILBN>.Instance.KOJPJCKNLFC(MDBDHDGEKOC.OHNMMOEDKCL[i], out var DMLAAAJAFLL))
			{
				gJKLPFKLBHJ.FBLIMCOFPBN.Add(DMLAAAJAFLL);
				if (DMLAAAJAFLL.KCLMEGHNBAH == KCLMEGHNBAH)
				{
					gJKLPFKLBHJ.IHFMCEDJEIG = gJKLPFKLBHJ.FBLIMCOFPBN.Count - 1;
				}
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMessageBoardDetailsDialog, gJKLPFKLBHJ);
	}
}
