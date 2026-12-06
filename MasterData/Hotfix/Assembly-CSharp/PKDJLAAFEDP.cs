using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PKDJLAAFEDP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum JODFOEIEAIN : uint
	{
		Normal,
		Simple
	}

	[CompilerGenerated]
	private sealed class DNOHPPJDFMN
	{
		public GFButton buttonMask;

		public PKDJLAAFEDP _003C_003E4__this;

		internal void LCKOOIGPJKJ()
		{
			_003C_003E4__this.LFPHBCLMCHF(buttonMask.gameObject);
		}

		public DNOHPPJDFMN()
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

	[CompilerGenerated]
	private sealed class JINLLLEIKEL
	{
		public PKDJLAAFEDP _003C_003E4__this;

		public KeyCode keyCode;

		public JINLLLEIKEL()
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

		internal void HIFFEMHMKKN()
		{
			_003C_003E4__this.GFJOFAGGKLH(keyCode);
		}
	}

	private Dictionary<JODFOEIEAIN, IIGFEDEEJDA> FGGMLAOKDMA;

	private IIGFEDEEJDA GFLGCKMJAMP;

	private Image NOJLBLOINFH;

	private Button CGFCFHBBMGP;

	private RectTransform GPIEPMLFKAI;

	private GAFOPEFOJHC CKBBEBNHJAD;

	private ABLIPPCGLLA NGJCEMGOABF;

	private float PLKKIAFBMMM;

	private float IJJMHHBOJOF;

	private bool DGFNHEKFACP;

	private bool OKCAMKGDCAM;

	private float FOPDPMHDPAK;

	private bool PBHJDHCDDBK;

	private void JJLCHJKCIJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (GFLGCKMJAMP != null)
		{
			GKBNKAOLIOP();
			CKBBEBNHJAD = null;
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.1f, null, Ease.Linear, EECHJBEKAJE: false);
		OKCAMKGDCAM = true;
		CriWareAudioController.IHFGPPKGHDL(AIHNDAKLADB: true);
	}

	private void CPABNECANMF(KeyCode ENOPGNALLNL)
	{
		JINLLLEIKEL CS_0024_003C_003E8__locals5 = new JINLLLEIKEL();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.keyCode = ENOPGNALLNL;
		KOLLBCBJPCF.CPABNECANMF(CS_0024_003C_003E8__locals5.keyCode, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.GFJOFAGGKLH(CS_0024_003C_003E8__locals5.keyCode);
		}, null, null, 0.5f);
	}

	private void HNHFMDDDKDP(ABLIPPCGLLA DMLAAAJAFLL)
	{
		GKBNKAOLIOP();
		PLKKIAFBMMM = (float)DMLAAAJAFLL.LDFDKFBCNIF + 0.1f;
		JODFOEIEAIN pAPJDGEPNMB = (JODFOEIEAIN)DMLAAAJAFLL.CCKNHHLEHHK;
		IOFMEPMPFOF(pAPJDGEPNMB);
		GFLGCKMJAMP.FJCKNDEFDKB(DMLAAAJAFLL);
	}

	private void OMBKFEGMPML()
	{
		CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
		Singleton<MessageSystemEx>.Instance.SendMessage(101161u, null);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (PLKKIAFBMMM > 0f)
		{
			PLKKIAFBMMM -= Time.deltaTime;
		}
		if (IJJMHHBOJOF > 0f)
		{
			IJJMHHBOJOF -= Time.deltaTime;
			if (IJJMHHBOJOF <= 0f)
			{
				CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}
		if (FOPDPMHDPAK > 0f)
		{
			FOPDPMHDPAK -= Time.deltaTime;
			if (FOPDPMHDPAK <= 0f)
			{
				PBHJDHCDDBK = false;
			}
		}
	}

	private void GKBNKAOLIOP()
	{
		if (GFLGCKMJAMP != null)
		{
			GFLGCKMJAMP.ENGADFKMDHK();
			GFLGCKMJAMP = null;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Transform transform = MLLNNPOCEDM.transform;
		int length = Enum.GetValues(typeof(JODFOEIEAIN)).Length;
		FGGMLAOKDMA = new Dictionary<JODFOEIEAIN, IIGFEDEEJDA>(length);
		OCCCJKHHEEP oCCCJKHHEEP = new OCCCJKHHEEP(transform.Find("GuideBaseDialog").gameObject);
		oCCCJKHHEEP.LPGHBBNLIFA();
		FGGMLAOKDMA.set_Item(JODFOEIEAIN.Normal, (IIGFEDEEJDA)oCCCJKHHEEP);
		NOJLBLOINFH = transform.Find("Mask").GetComponent<Image>();
		EventTriggerListener.GMBACJEEACH(NOJLBLOINFH.gameObject).onClick = LFPHBCLMCHF;
		NOJLBLOINFH.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		LuaBindingNew component = transform.Find("GashaponSkipPanelV2").GetComponent<LuaBindingNew>();
		CGFCFHBBMGP = component.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		CGFCFHBBMGP.gameObject.SetActive(value: false);
		GPIEPMLFKAI = component.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		HNPDKPBBNJF.EJIOKCJNFOL(GPIEPMLFKAI, JLDANEKNAAH: false);
		CPABNECANMF(KeyCode.Escape);
		EventTriggerListener.GMBACJEEACH(NOJLBLOINFH.gameObject).onClick = LFPHBCLMCHF;
		EventTriggerListener.GMBACJEEACH(CGFCFHBBMGP.gameObject).onUp = NOMHCGKFOFA;
		EventTriggerListener.GMBACJEEACH(CGFCFHBBMGP.gameObject).onPress = FGADABAMDCJ;
		CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			DNOHPPJDFMN CS_0024_003C_003E8__locals6 = new DNOHPPJDFMN();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CGFCFHBBMGP.onClick.RemoveAllListeners();
			CGFCFHBBMGP.onClick.AddListener(() =>
			{
				FGADABAMDCJ(CGFCFHBBMGP.gameObject);
				NOMHCGKFOFA(CGFCFHBBMGP.gameObject);
			});
			CS_0024_003C_003E8__locals6.buttonMask = NOJLBLOINFH.GetComponent<GFButton>();
			CS_0024_003C_003E8__locals6.buttonMask.onClick.RemoveAllListeners();
			CS_0024_003C_003E8__locals6.buttonMask.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.LFPHBCLMCHF(CS_0024_003C_003E8__locals6.buttonMask.gameObject);
			});
		}
		HNPDKPBBNJF.EJIOKCJNFOL(GPIEPMLFKAI, JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.AddListener(101158u, JJLCHJKCIJJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101159u, FJAAEHNIFHH);
		Singleton<MessageSystemEx>.Instance.AddListener(101160u, MOJKAGEPAGO);
	}

	private void IOFMEPMPFOF(JODFOEIEAIN PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case JODFOEIEAIN.Simple:
			if (!FGGMLAOKDMA.TryGetValue(PAPJDGEPNMB, out GFLGCKMJAMP))
			{
				HIJFKHELODE hIJFKHELODE = new HIJFKHELODE(MLLNNPOCEDM.transform.Find("SimpleDialogue").gameObject.GetComponent<ScrollListChild>().GHHMGPGKEBD().gameObject);
				hIJFKHELODE.LPGHBBNLIFA();
				FGGMLAOKDMA.set_Item(JODFOEIEAIN.Simple, (IIGFEDEEJDA)hIJFKHELODE);
				GFLGCKMJAMP = hIJFKHELODE;
			}
			break;
		case JODFOEIEAIN.Normal:
			GFLGCKMJAMP = FGGMLAOKDMA.get_Item(PAPJDGEPNMB);
			break;
		default:
			throw new NotSupportedException("不支持的CurScene的对话表现类型，请添加！");
		}
	}

	private void HENEDKNAGBA()
	{
		IJJMHHBOJOF = -1f;
		CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NOJLBLOINFH.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(101192u, null);
	}

	[CompilerGenerated]
	private void CMDCNMIHFCH()
	{
		FGADABAMDCJ(CGFCFHBBMGP.gameObject);
		NOMHCGKFOFA(CGFCFHBBMGP.gameObject);
	}

	private void NOMHCGKFOFA(GameObject BPNAMLNEDMJ)
	{
		if (Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG != null)
		{
			DGFNHEKFACP = Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG.isCanSkip;
		}
		else
		{
			DGFNHEKFACP = true;
		}
		if (DGFNHEKFACP)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			string text = dateTime.Year + "_" + dateTime.Month + "_" + dateTime.Day;
			string text2 = "CutSceneSkip_" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
			if (PlayerPrefs.GetString(text2) == text)
			{
				OMBKFEGMPML();
				return;
			}
			JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(70043), text2, OMBKFEGMPML, HENEDKNAGBA, EIEFPGOLEPL: true, text, 64, KOOODOBOGBA.OFPKOLFGBEM.CutScene);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.CutScene);
			CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			NOJLBLOINFH.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(101191u, null);
		}
	}

	private void MOJKAGEPAGO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CKBBEBNHJAD = (GAFOPEFOJHC)IHIJNGMLPPK.PGLIFEADPLM;
		NGJCEMGOABF = CKBBEBNHJAD.HGIFPOPNJNF();
		HNHFMDDDKDP(NGJCEMGOABF);
	}

	private void FGADABAMDCJ(GameObject BPNAMLNEDMJ)
	{
		if (Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG != null)
		{
			DGFNHEKFACP = Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG.isCanSkip;
		}
		else
		{
			DGFNHEKFACP = true;
		}
		if (DGFNHEKFACP)
		{
			IJJMHHBOJOF = 2.5f;
		}
	}

	private void KIMMALGDLBN(Button ILBHDFODPJI)
	{
		if (ILBHDFODPJI.enabled && ILBHDFODPJI.interactable)
		{
			EventTriggerListener.GMBACJEEACH(ILBHDFODPJI.gameObject).onUp(ILBHDFODPJI.gameObject);
		}
	}

	private void GFJOFAGGKLH(KeyCode ENOPGNALLNL)
	{
		if (ENOPGNALLNL == KeyCode.Escape)
		{
			KIMMALGDLBN(CGFCFHBBMGP);
		}
	}

	public PKDJLAAFEDP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void LFPHBCLMCHF(GameObject BPNAMLNEDMJ)
	{
		if (Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG != null)
		{
			DGFNHEKFACP = Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG.isCanSkip;
		}
		else
		{
			DGFNHEKFACP = true;
		}
		if (PLKKIAFBMMM > 0f)
		{
			if (PBHJDHCDDBK)
			{
				if (!(IJJMHHBOJOF > 0f) && DGFNHEKFACP)
				{
					CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
					IJJMHHBOJOF = 2.5f;
				}
			}
			else
			{
				FOPDPMHDPAK = 0.5f;
				PBHJDHCDDBK = true;
			}
		}
		else if (CKBBEBNHJAD != null)
		{
			NGJCEMGOABF = CKBBEBNHJAD.HGIFPOPNJNF();
			if (NGJCEMGOABF == null)
			{
				GKBNKAOLIOP();
				CKBBEBNHJAD = null;
			}
			else
			{
				HNHFMDDDKDP(NGJCEMGOABF);
			}
			if (PBHJDHCDDBK)
			{
				if (!(IJJMHHBOJOF > 0f) && DGFNHEKFACP)
				{
					CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
					IJJMHHBOJOF = 2.5f;
				}
			}
			else
			{
				FOPDPMHDPAK = 0.5f;
				PBHJDHCDDBK = true;
			}
		}
		else if (!(IJJMHHBOJOF > 0f) && DGFNHEKFACP)
		{
			CGFCFHBBMGP.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			IJJMHHBOJOF = 2.5f;
		}
	}

	private void FJAAEHNIFHH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
		OKCAMKGDCAM = false;
		CriWareAudioController.IHFGPPKGHDL(AIHNDAKLADB: false);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NGJCEMGOABF = null;
		CKBBEBNHJAD = null;
		if (OKCAMKGDCAM)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.1f);
			CriWareAudioController.IHFGPPKGHDL(AIHNDAKLADB: false);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(101158u, JJLCHJKCIJJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101159u, FJAAEHNIFHH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101160u, MOJKAGEPAGO);
	}
}
