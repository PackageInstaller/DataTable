using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BJNKMGMKGLB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LPLKPNLAIIG
	{
		public bool EFCPIOAJNKF;

		public List<uint> NCDKNKNDIMD = new List<uint>();

		public LPLKPNLAIIG(bool ANKMHLHJHDM, List<uint> CFJNONMOGME)
		{
			EFCPIOAJNKF = ANKMHLHJHDM;
			NCDKNKNDIMD = CFJNONMOGME;
		}
	}

	[CompilerGenerated]
	private sealed class EABOBPPALJP
	{
		public EOICOPLMKAL gunCmdData;

		internal bool LOLAHEANDMD(JAMFFPELABC i)
		{
			return i.OMPKIALFHKL == gunCmdData.OMPKIALFHKL;
		}

		public EABOBPPALJP()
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

	private bool EFCPIOAJNKF;

	private List<uint> JCLIDDGEJHA = new List<uint>();

	private List<uint> NCDKNKNDIMD = new List<uint>();

	private List<EOICOPLMKAL> DGENDJHBAOM = new List<EOICOPLMKAL>();

	private ComScreenItemV2LobbyGun NIMGLPGDHAB;

	private uint LBHOBBJNDJP = 7u;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Text IBHJBEJPCGH;

	private RectTransform CAILJJFNBBN;

	private RectTransform PPDMMCNHDJA;

	private SuperGridScrollerController BJNODLHHOPO;

	private ScrollListChild AEHJMOJHBPF;

	private Button EKLHLCICAGO;

	private Button JPEDFMKLAKP;

	private Text MEEEMHEBNOF;

	private RectTransform PEJKICLDGMI;

	private RectTransform MCICICNEPDL;

	private Text ALECGJNLLNK;

	private void LDHEBOHNDDC()
	{
		NIMGLPGDHAB = Singleton<NNHAJKKJGGJ>.Instance.BDLGCKNEJJF(AEHJMOJHBPF.gameObject, DGENDJHBAOM, BDKNOKGCHKB);
		if (NIMGLPGDHAB != null)
		{
			NIMGLPGDHAB.IsDown = false;
		}
		DGENDJHBAOM = (List<EOICOPLMKAL>)NIMGLPGDHAB.FNOOFEDENDP();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void HFJLHANHKFM(LNHECHIEIEM OIAPNLFMIFI, EOICOPLMKAL HFFBNOLPGEK)
	{
		if (OIAPNLFMIFI != null && HFFBNOLPGEK != null)
		{
			int num = NCDKNKNDIMD.IndexOf(HFFBNOLPGEK.OMPKIALFHKL);
			if (EFCPIOAJNKF)
			{
				OIAPNLFMIFI.OCJHPGDFPFE(num >= 0);
			}
			else
			{
				OIAPNLFMIFI.IJLLKDOOGNI(num >= 0, num + 1);
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private bool PIALGJHAEAG(EOICOPLMKAL LMOJOLOLOCJ)
	{
		return NCDKNKNDIMD.IndexOf(LMOJOLOLOCJ.OMPKIALFHKL) >= 0;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void BJKCODJJFOG()
	{
		ALECGJNLLNK.text = $"<color=#F36D1C>{NCDKNKNDIMD.Count}</color>/{LBHOBBJNDJP}";
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
		BJNODLHHOPO.FNDPOPNPFMI = GMEFNBIMCGK;
		BJNODLHHOPO.PLPAJEHLGFB = LONFKADMIAH;
		LKPKEOCIFAI.FKNMLHNNPKI.ForcePreLoadAll();
		List<JAMFFPELABC> list = LKPKEOCIFAI.FKNMLHNNPKI.GetList();
		using (List<EOICOPLMKAL>.Enumerator enumerator = Singleton<JPNCPBHPNLA>.Instance.ADOHHHDJEMC.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				EABOBPPALJP CS_0024_003C_003E8__locals4 = new EABOBPPALJP();
				CS_0024_003C_003E8__locals4.gunCmdData = enumerator.Current;
				if (CS_0024_003C_003E8__locals4.gunCmdData != null && list.Exists((JAMFFPELABC i) => i.OMPKIALFHKL == CS_0024_003C_003E8__locals4.gunCmdData.OMPKIALFHKL))
				{
					DGENDJHBAOM.Add(CS_0024_003C_003E8__locals4.gunCmdData);
				}
			}
		}
		PEJKICLDGMI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MCICICNEPDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		JPEDFMKLAKP.KJKHOEOBEPE(JLDANEKNAAH: false);
		LDHEBOHNDDC();
		GGDIOGELLHC();
		BJKCODJJFOG();
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		LNHECHIEIEM lNHECHIEIEM = FJBGLHBOJJI.DMLAAAJAFLL as LNHECHIEIEM;
		EOICOPLMKAL hFFBNOLPGEK = DGENDJHBAOM.get_Item(JFDBEBMJNEE);
		if (lNHECHIEIEM != null)
		{
			lNHECHIEIEM.PKBKGFGNFBL(hFFBNOLPGEK, EHBFICGNFFB);
			HFJLHANHKFM(lNHECHIEIEM, hFFBNOLPGEK);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		IBHJBEJPCGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_VowNum");
		CAILJJFNBBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_Empty");
		PPDMMCNHDJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_ChrList");
		BJNODLHHOPO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollView_ChrList");
		AEHJMOJHBPF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Screen");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JPEDFMKLAKP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_OneKey");
		MEEEMHEBNOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum");
		PEJKICLDGMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChr");
		MCICICNEPDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChoose");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void EHBFICGNFFB(LNHECHIEIEM GHKPJBPOGLC)
	{
		if (!NCDKNKNDIMD.Contains(GHKPJBPOGLC.EOICOPLMKAL.OMPKIALFHKL))
		{
			if (NCDKNKNDIMD.Count < LBHOBBJNDJP)
			{
				NCDKNKNDIMD.Add(GHKPJBPOGLC.EOICOPLMKAL.OMPKIALFHKL);
				BJKCODJJFOG();
				NKBEHAKAMBM();
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(270312));
			}
		}
		else if (NCDKNKNDIMD.Contains(GHKPJBPOGLC.EOICOPLMKAL.OMPKIALFHKL))
		{
			NCDKNKNDIMD.Remove(GHKPJBPOGLC.EOICOPLMKAL.OMPKIALFHKL);
			BJKCODJJFOG();
			NKBEHAKAMBM();
		}
	}

	private void NKBEHAKAMBM()
	{
		foreach (LoopGridViewItem item in BJNODLHHOPO.MPMPDFCPKKC())
		{
			LNHECHIEIEM oIAPNLFMIFI = item.DMLAAAJAFLL as LNHECHIEIEM;
			EOICOPLMKAL hFFBNOLPGEK = DGENDJHBAOM.get_Item(item.CKBCDPFIMLH);
			HFJLHANHKFM(oIAPNLFMIFI, hFFBNOLPGEK);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (JCLIDDGEJHA.Count != NCDKNKNDIMD.Count || !JCLIDDGEJHA.SequenceEqual(NCDKNKNDIMD))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnWelcomeSetGuns, null, NCDKNKNDIMD);
		}
		OBBAHOMKLNP();
	}

	private void GGDIOGELLHC()
	{
		DGENDJHBAOM = (from LMOJOLOLOCJ in DGENDJHBAOM
			orderby NCDKNKNDIMD.IndexOf(LMOJOLOLOCJ.OMPKIALFHKL) >= 0 descending, (NCDKNKNDIMD.IndexOf(LMOJOLOLOCJ.OMPKIALFHKL) < 0) ? int.MaxValue : NCDKNKNDIMD.IndexOf(LMOJOLOLOCJ.OMPKIALFHKL)
			select LMOJOLOLOCJ).ToList();
		BJNODLHHOPO.NDHGHLJMJKB = DGENDJHBAOM.Count;
		BJNODLHHOPO.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private int GAKOBNKOOON(EOICOPLMKAL LMOJOLOLOCJ)
	{
		if (NCDKNKNDIMD.IndexOf(LMOJOLOLOCJ.OMPKIALFHKL) < 0)
		{
			return int.MaxValue;
		}
		return NCDKNKNDIMD.IndexOf(LMOJOLOLOCJ.OMPKIALFHKL);
	}

	public BJNKMGMKGLB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is LPLKPNLAIIG lPLKPNLAIIG)
		{
			EFCPIOAJNKF = lPLKPNLAIIG.EFCPIOAJNKF;
			NCDKNKNDIMD = lPLKPNLAIIG.NCDKNKNDIMD;
			JCLIDDGEJHA = NCDKNKNDIMD.ToList();
		}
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

	private void BDKNOKGCHKB()
	{
		if (NIMGLPGDHAB != null && NIMGLPGDHAB.FNOOFEDENDP() is List<EOICOPLMKAL> dGENDJHBAOM)
		{
			DGENDJHBAOM = dGENDJHBAOM;
		}
		GGDIOGELLHC();
	}
}
