using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEONBEDFBCO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CMMJGGDMPJE
	{
		public Action callback;

		public CMMJGGDMPJE()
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

		internal void CMBLJKFNIIL()
		{
			callback?.Invoke();
		}
	}

	private GameObject LEENIECICIJ;

	private BKEDLFAADLC ALPFOOKDCFO;

	private BKEDLFAADLC CPPIAPCLMJM;

	private BKEDLFAADLC CGFNAILGLNH;

	private bool HPMKKJHLDFO = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Button KECFKLELLAA;

	private Button IHHEEBKPLKP;

	private Button MGLENCIAEEM;

	private Button BLAOEKMBPNH;

	private Button MJJFIFEMOPC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild EBMOEDNFMMK;

	private ScrollListChild CAGOOGALKNF;

	private Button EFJNPBKKCMH;

	private Button GJNBABDHOLG;

	private Button FLGGNJJLECD;

	private Button GDOFKFBOJGH;

	private Button ACFDEEKHAGN;

	private KCFANEKNEHK GIBMCBMEBBJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Not a type handle*/;
		}
	}

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	[CompilerGenerated]
	private unsafe void NHGFCPLEAMJ()
	{
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_000a: Invalid comparison between I and Unknown
		//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((nint)(*unchecked((uint*)(nint)/*Error near IL_0007: Stack underflow*/))) > (nint)/*Error near IL_0008: ldloc 51 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
			_ = 1;
		}
		if ((long)/*Error near IL_0016: Stack underflow*/ != ((long[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(MJJFIFEMOPC).onClick = OBAHLFNGEPA;
		if (GDOFKFBOJGH != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDOFKFBOJGH).onClick = ELIPEJNHAOA;
		}
		if (ACFDEEKHAGN != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(ACFDEEKHAGN).onClick = MAMBPCEPLGM;
		}
		EKPJAOICNJG();
	}

	private static bool CIJLMENKHLO(uint GLMHFKJLMDP, bool BJLPIFJPDJJ)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		if (BJLPIFJPDJJ)
		{
			return MHJIIPMGNOD.LKJEFAANEIB(GLMHFKJLMDP);
		}
		return KAKLDIKGGOD(GLMHFKJLMDP);
	}

	private void GOFJPPHDKHI()
	{
		if (!(GDOFKFBOJGH == null))
		{
			GDOFKFBOJGH.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(MHJIIPMGNOD.LOLOGPEIPDN());
		}
	}

	protected override void CBNHIAGIGNK()
	{
		IADCFBGBEMO?.HMBIEJIEJHO(null);
		base.CBNHIAGIGNK();
	}

	public PEONBEDFBCO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	protected override void FALCDMCOLAO()
	{
		IADCFBGBEMO?.HMBIEJIEJHO(null);
		base.FALCDMCOLAO();
	}

	private void EHBFICGNFFB(BKEDLFAADLC DDIGONODMKN)
	{
		if (DDIGONODMKN != null)
		{
			JPJAGDDKINE(DDIGONODMKN.JFDBEBMJNEE);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		DCAOFGFOCGK();
		if (MJJFIFEMOPC != null)
		{
			UIRedPointWatcher.FNHOIPPPNIL(MJJFIFEMOPC.transform.Find("Root/Trans_RedPoint"), "ESMainPanelRedRoot/ESMainPanel_Formation");
		}
		if (ACFDEEKHAGN != null)
		{
			UIRedPointWatcher.FNHOIPPPNIL(ACFDEEKHAGN.transform.Find("Root/Trans_RedPoint"), "ESMainPanelRedRoot/ESMainPanel_Formation");
		}
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Formation");
		GOFJPPHDKHI();
		EKPJAOICNJG();
		IADCFBGBEMO?.NMHHAIKKICJ(HKNPDLOGGMM.Overview, 0, HPMKKJHLDFO: false);
		IADCFBGBEMO?.HDLFDPAOPMF();
		IADCFBGBEMO?.HMBIEJIEJHO(HNJLAMHDAAG);
		CNDCIDPLDGP();
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		MGNLKKMMBNJ(() =>
		{
			IADCFBGBEMO.KKBDPIGBNAH("FadeOut");
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		});
	}

	private void CNDCIDPLDGP()
	{
		EBMOEDNFMMK.PNIJEOPHBEE();
		foreach (IDJMPNOMEDE item in Singleton<LOFJLNJOJHC>.Instance.MIMMMONOGLO)
		{
			new PEBGOAFPNAG(EBMOEDNFMMK.DADLGCOOECC()).PKBKGFGNFBL(item);
		}
	}

	private void AMHJDCNHNBM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			BJHIPKGFDAF();
		}
	}

	private void ELIPEJNHAOA(GameObject PJIBLJBPEAO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MGNLKKMMBNJ(Action JJKNCOLEFOO)
	{
		CMMJGGDMPJE CS_0024_003C_003E8__locals2 = new CMMJGGDMPJE();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		FJMIGGEDOHK(1010011u, AMHJDCNHNBM);
		Singleton<LOFJLNJOJHC>.Instance.HKACKEAMCOP(new List<uint>(GIBMCBMEBBJ.NNLNCDFHMCM), () =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	private unsafe void NNHIIEKMBGE(GameObject ILBHDFODPJI)
	{
		string jJHIEGJDPCP = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ES_FormationKey";
		uint num = Singleton<LOFJLNJOJHC>.Instance.EKBIKFOPPOO();
		int num2 = GIBMCBMEBBJ.LOGFDMFPNFI();
		if (num > num2 && num2 < GIBMCBMEBBJ.GBDOJHNLANF)
		{
			MessageBox.IDEHOODMEJI(jJHIEGJDPCP, HOMJKCMHFCE.OEFJKLGKDEC(2013049), () =>
			{
				MGNLKKMMBNJ(() =>
				{
					//IL_0014: Invalid comparison between Unknown and I8
					//IL_000a: Invalid comparison between I and Unknown
					//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
						if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (checked((nint)(*unchecked((uint*)(nint)/*Error near IL_0007: Stack underflow*/))) > (nint)/*Error near IL_0008: ldloc 51 (out-of-bounds)*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 8;
						_ = 1;
					}
					if ((long)/*Error near IL_0016: Stack underflow*/ != ((long[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/])
					{
						/*Error: Invalid branch target*/;
					}
					_ = 2;
					/*Error: End of method reached without returning.*/;
				});
			}, null, GAMGJNIMBJF: true);
			return;
		}
		MGNLKKMMBNJ(() =>
		{
			//IL_0014: Invalid comparison between Unknown and I8
			//IL_000a: Invalid comparison between I and Unknown
			//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((nint)(*unchecked((uint*)(nint)/*Error near IL_0007: Stack underflow*/))) > (nint)/*Error near IL_0008: ldloc 51 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				_ = 1;
			}
			if ((long)/*Error near IL_0016: Stack underflow*/ != ((long[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
	}

	[CompilerGenerated]
	private unsafe void LILFCHIMOBB()
	{
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_000a: Invalid comparison between I and Unknown
		//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((nint)(*unchecked((uint*)(nint)/*Error near IL_0007: Stack underflow*/))) > (nint)/*Error near IL_0008: ldloc 51 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
			_ = 1;
		}
		if ((long)/*Error near IL_0016: Stack underflow*/ != ((long[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void EKPJAOICNJG()
	{
		ACFDEEKHAGN.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponLevel));
	}

	private void PBINMMIKEGO()
	{
		ALPFOOKDCFO = new BKEDLFAADLC(IHHEEBKPLKP.transform.parent, EFJNPBKKCMH.transform.parent);
		CPPIAPCLMJM = new BKEDLFAADLC(KECFKLELLAA.transform.parent, GJNBABDHOLG.transform.parent);
		CGFNAILGLNH = new BKEDLFAADLC(MGLENCIAEEM.transform.parent, FLGGNJJLECD.transform.parent);
		ALPFOOKDCFO.PKBKGFGNFBL(GIBMCBMEBBJ.NNLNCDFHMCM[0], 0, EHBFICGNFFB);
		CPPIAPCLMJM.PKBKGFGNFBL(GIBMCBMEBBJ.NNLNCDFHMCM[1], 1, EHBFICGNFFB);
		CGFNAILGLNH.PKBKGFGNFBL(GIBMCBMEBBJ.NNLNCDFHMCM[2], 2, EHBFICGNFFB);
	}

	private void JPJAGDDKINE(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < 3)
		{
			ADENGNHDFDJ.CECCFFPBPME cECCFFPBPME = new ADENGNHDFDJ.CECCFFPBPME();
			cECCFFPBPME.PLNDEKDFFBJ = (uint)JFDBEBMJNEE;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESFormationChrSelectPanel, cECCFFPBPME);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IADCFBGBEMO?.FCHGPGONDMM(KGLHBNLBMMA: true);
		IADCFBGBEMO.KKBDPIGBNAH("FadeIn");
		GDOFKFBOJGH.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovAtlas));
		BJHIPKGFDAF();
		PBINMMIKEGO();
	}

	private void BJHIPKGFDAF()
	{
		HFGECEDBIFI hFGECEDBIFI = IADCFBGBEMO;
		if (hFGECEDBIFI == null)
		{
			LoggerHelper.Error("UIESFormationMainPanel初始化失败：DarKovShowScene尚未加载完成。");
			return;
		}
		hFGECEDBIFI.POPMPEIKNMN(GIBMCBMEBBJ.FJJCGMPCCFB, HKNPDLOGGMM.Overview, 0, MOLCMEBFGKM: true, HPMKKJHLDFO: false);
		hFGECEDBIFI.HDLFDPAOPMF();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		MLMKNPCIAIB(1010011u, AMHJDCNHNBM);
	}

	[CompilerGenerated]
	private void NHKFMBEKAFG()
	{
		IADCFBGBEMO.KKBDPIGBNAH("FadeOut");
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	private void HNJLAMHDAAG(int JFDBEBMJNEE)
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show && Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN() == this)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020027);
			JPJAGDDKINE(JFDBEBMJNEE);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KECFKLELLAA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpItem2");
		IHHEEBKPLKP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpItem1");
		MGLENCIAEEM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpItem3");
		BLAOEKMBPNH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SkinChange");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Edit");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		EBMOEDNFMMK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChrAttrList");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		EFJNPBKKCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEmpty1");
		GJNBABDHOLG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEmpty2");
		FLGGNJJLECD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEmpty3");
		GDOFKFBOJGH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SkinHandbook");
		ACFDEEKHAGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Weapon");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private static bool KAKLDIKGGOD(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0)
		{
			if (!MHJIIPMGNOD.EHKDFGMHFMF(GLMHFKJLMDP))
			{
				return MHJIIPMGNOD.LKJEFAANEIB(GLMHFKJLMDP);
			}
			return true;
		}
		return false;
	}

	private void NPGLOBLBMMK()
	{
	}

	private void DCAOFGFOCGK()
	{
		ALPFOOKDCFO.PKBKGFGNFBL(GIBMCBMEBBJ.NNLNCDFHMCM[0], 0, EHBFICGNFFB);
		CPPIAPCLMJM.PKBKGFGNFBL(GIBMCBMEBBJ.NNLNCDFHMCM[1], 1, EHBFICGNFFB);
		CGFNAILGLNH.PKBKGFGNFBL(GIBMCBMEBBJ.NNLNCDFHMCM[2], 2, EHBFICGNFFB);
	}

	private void OBAHLFNGEPA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESFormationChrSelectPanel);
	}

	[CompilerGenerated]
	private unsafe void MHKBGFMNNJE()
	{
		MGNLKKMMBNJ(() =>
		{
			//IL_0014: Invalid comparison between Unknown and I8
			//IL_000a: Invalid comparison between I and Unknown
			//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((nint)(*unchecked((uint*)(nint)/*Error near IL_0007: Stack underflow*/))) > (nint)/*Error near IL_0008: ldloc 51 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				_ = 1;
			}
			if ((long)/*Error near IL_0016: Stack underflow*/ != ((long[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
	}

	protected override void LBIIHAIHDCG(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF HMNBKNHJLAE)
	{
		base.LBIIHAIHDCG(HMNBKNHJLAE);
		if (HMNBKNHJLAE is ADENGNHDFDJ || HMNBKNHJLAE is MNDNNNEEHMK)
		{
			BJHIPKGFDAF();
		}
		else
		{
			IADCFBGBEMO?.BHDLLEIILGN();
		}
		GOFJPPHDKHI();
		EKPJAOICNJG();
	}

	private static uint KNAKLJOJBPL(bool BJLPIFJPDJJ)
	{
		RepeatedField<uint> repeatedField = Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH();
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (CIJLMENKHLO(repeatedField[i], BJLPIFJPDJJ))
				{
					return repeatedField[i];
				}
			}
		}
		Dictionary<uint, GDHAKPPDOJN> dictionary = Singleton<MHJIIPMGNOD>.Instance?.MJBCLIGOCKL;
		if (dictionary == null)
		{
			return 0u;
		}
		uint num = 0u;
		uint num2 = uint.MaxValue;
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in dictionary)
		{
			uint key = item.Key;
			if (CIJLMENKHLO(key, BJLPIFJPDJJ))
			{
				uint num3 = (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(key, ignoreEmpty: true)?.HDLBLNMJEIF) ?? (-1));
				if (num == 0 || num3 < num2 || (num3 == num2 && key < num))
				{
					num = key;
					num2 = num3;
				}
			}
		}
		return num;
	}

	private void MAMBPCEPLGM(GameObject PJIBLJBPEAO)
	{
		uint num = KNAKLJOJBPL(BJLPIFJPDJJ: true);
		uint num2 = ((num != 0) ? num : KNAKLJOJBPL(BJLPIFJPDJJ: false));
		if (num2 == 0)
		{
			num2 = Singleton<LOFJLNJOJHC>.Instance.EGJIMMJDCPM();
		}
		if (num2 != 0)
		{
			uint jJBCLCOGGMF = 0u;
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(num2, out var _);
			if (nJEDNGHNLKB != null)
			{
				jJBCLCOGGMF = nJEDNGHNLKB.LPPNHNIELOA;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESFormationWeaponPanelV2, new MNDNNNEEHMK.HGBHHONGIBH
			{
				GLMHFKJLMDP = num2,
				JJBCLCOGGMF = jJBCLCOGGMF,
				JJPGOHHLFGF = (num != 0)
			});
		}
	}
}
