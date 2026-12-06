using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Lenna.MiniGame;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHFEEMOGEKE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int ODMJHICDAHA;

	private bool JMIBAFKJDJF;

	private readonly int OJFMPMOCOIF = -52;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFCIHHPGNHE;

	private GFButton HMCPKBLBHIB;

	private GFButton HILCJOFGADC;

	private GFButton JJMAFFFGNIP;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform DDMMEIFCNNM;

	private RectTransform ONMMHHADENJ;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform IFFKPHHMPPN;

	private RectTransform FFBDPBFDJHG;

	private AniTime HJEPIIKAEOO;

	private TouchPad MOGMAAEJBAB;

	public Slider DBGLIAAOHPJ;

	private GFButton MEINNPALLAK;

	private GFButton DODANKLOPFJ;

	private MiniShootJoystick IOACJCJNGLB;

	[CompilerGenerated]
	private void BBBGKADCDPK(GameObject MDLJCPCEJCM)
	{
		MEEEPGDIAEK(NLNIOFKGBOH.isTop, NMBFAHLNFFF: false);
		ELINNMKBDNF(IGJMBMNMDMN: false);
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void JHHHDCHKCDI(Vector2 MAFGBGEHLBJ)
	{
		LoungeCameraPreObj.nowMoveInputDir = MAFGBGEHLBJ;
		LoungeCameraPreObj.eNowDirection &= OJFMPMOCOIF;
		if (!(MAFGBGEHLBJ == Vector2.zero))
		{
			LoungeCameraPreObj.eNowDirection |= ((!(MAFGBGEHLBJ.x > 0f)) ? 1 : 2);
			LoungeCameraPreObj.eNowDirection |= ((MAFGBGEHLBJ.y > 0f) ? 16 : 32);
		}
	}

	public void BJBMHPDPNIE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector2 mAFGBGEHLBJ = (Vector2)IHIJNGMLPPK.NGKDJOAJPGD;
		JHHHDCHKCDI(mAFGBGEHLBJ);
	}

	[CompilerGenerated]
	private unsafe void LAPOCGMLCBM(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEF*/;
	}

	public void CIBHKKGJLFC()
	{
		JMIBAFKJDJF = Singleton<CBKFICBBIIB>.Instance.EMKDBNAFNNJ;
		LPPBOMMPEEE(JMIBAFKJDJF);
		DBGLIAAOHPJ.minValue = 0f;
		DBGLIAAOHPJ.maxValue = 1f;
		IOACJCJNGLB.GDCEDEJPNLN(IBDMHNIPKOL.Move);
		IOACJCJNGLB.OAIOFELIGDJ(LHAKAMMMCHM: true, 0);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (Singleton<CBKFICBBIIB>.Instance.NCILKNIAGJD)
		{
			Singleton<CBKFICBBIIB>.Instance.NCILKNIAGJD = false;
			Singleton<FBMILMFLJFI>.Instance.BJAHNHPMBOO();
			MODICEEOPPK();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (Singleton<CBKFICBBIIB>.Instance.HNAMHMKIOGL)
		{
			Singleton<CBKFICBBIIB>.Instance.NCILKNIAGJD = false;
			Singleton<FBMILMFLJFI>.Instance.BJAHNHPMBOO();
			HJEPIIKAEOO.m_FadeOutTime = 0.33f;
		}
	}

	public void MEEEPGDIAEK(NLNIOFKGBOH MAFGBGEHLBJ, bool NMBFAHLNFFF = true)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void ANCPNFDNBLG(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -103;
		/*Error near IL_0004: Unknown opcode: 0xB1*/;
	}

	private void MPOFLLCPOJM(float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = Mathf.Clamp(IMBDBDFDNLH, DBGLIAAOHPJ.minValue, DBGLIAAOHPJ.maxValue);
		MEINNPALLAK.interactable = IMBDBDFDNLH < DBGLIAAOHPJ.minValue;
		DODANKLOPFJ.interactable = IMBDBDFDNLH > DBGLIAAOHPJ.maxValue;
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.NBJECADAJDJ.OBLPDHOENEK(IMBDBDFDNLH);
		}
	}

	[CompilerGenerated]
	private void AAONMNNJIKG(GameObject MDLJCPCEJCM)
	{
		MEEEPGDIAEK(NLNIOFKGBOH.isBottom);
		ELINNMKBDNF(IGJMBMNMDMN: true);
	}

	[CompilerGenerated]
	private void GAFHCADKMJN(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -103;
		/*Error near IL_0004: Unknown opcode: 0xB1*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.gameObject.SetActive(value: false);
			LoungeCameraPreObj.nowMoveInputDir = Vector2.zero;
		}
	}

	[CompilerGenerated]
	private unsafe void FFEHPHKHGEJ(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEF*/;
	}

	[CompilerGenerated]
	private void AFOCFEKMCJB(GameObject MDLJCPCEJCM)
	{
		ODMJHICDAHA = 1;
		ELINNMKBDNF(IGJMBMNMDMN: true);
	}

	[CompilerGenerated]
	private void LHLMFGGBGDM(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -103;
		/*Error near IL_0004: Unknown opcode: 0xB1*/;
	}

	public void AABKBDMJANA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JHHHDCHKCDI(Vector2.zero);
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.NBJECADAJDJ.HPGNIEBJBLM(IOACJCJNGLB.EDPGPOMIBJB);
		}
	}

	public void ELINNMKBDNF(bool IGJMBMNMDMN)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE8*/;
	}

	[CompilerGenerated]
	private void IGLPCDNLPKP(GameObject MDLJCPCEJCM)
	{
		ODMJHICDAHA = -1;
		ELINNMKBDNF(IGJMBMNMDMN: true);
	}

	public void EIPGHANAJME()
	{
		JMIBAFKJDJF = !JMIBAFKJDJF;
		LPPBOMMPEEE(JMIBAFKJDJF);
		Singleton<CBKFICBBIIB>.Instance.EMKDBNAFNNJ = JMIBAFKJDJF;
		if (!JMIBAFKJDJF && LoungeCameraPreObj.isUIClick)
		{
			PCBFDHPABKD();
		}
	}

	public void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(MHLBHAGNBMO.CameraDirChange, AFMCODKAMOF);
		DBGLIAAOHPJ.onValueChanged.RemoveListener(MPOFLLCPOJM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickPointerUp, AABKBDMJANA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickPointerDown, BODJKGJNCML);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickChanged, BJBMHPDPNIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.ForceReleaseMoveKey, FHIDNPDCNGD);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFCIHHPGNHE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Top");
		HMCPKBLBHIB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Bottom");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		JJMAFFFGNIP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hide");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		DDMMEIFCNNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon1");
		ONMMHHADENJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon2");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Left");
		FFBDPBFDJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reset");
		HJEPIIKAEOO = EBPOFLJGDIC.GMBACJEEACH<AniTime>("mBtn_AniTime");
		MOGMAAEJBAB = EBPOFLJGDIC.GMBACJEEACH<TouchPad>("mTouchPad");
		DBGLIAAOHPJ = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Increase");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		IOACJCJNGLB = EBPOFLJGDIC.GMBACJEEACH<MiniShootJoystick>("mMiniShootJoystick_Btn_MoveArea");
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

	private void LPPBOMMPEEE(bool JMIBAFKJDJF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(AEJKHIPKDNJ, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(DDMMEIFCNNM, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(IFFKPHHMPPN, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(FFBDPBFDJHG, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(FFCIHHPGNHE, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(HMCPKBLBHIB, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(MEINNPALLAK, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(DODANKLOPFJ, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(DBGLIAAOHPJ, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(ONMMHHADENJ, !JMIBAFKJDJF);
	}

	public void FHIDNPDCNGD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PCBFDHPABKD();
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LoungeHelper.ILNFNOGCAIG(DOPNDNCHIAB: false);
		LoungeHelper.OKCIGDAPKMO.isDebug = false;
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.gameObject.SetActive(value: false);
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.NBJECADAJDJ.HPGNIEBJBLM(int.MinValue);
		}
		PCBFDHPABKD();
		MODICEEOPPK();
	}

	[CompilerGenerated]
	private void HOFLDAJEPBO(GameObject MDLJCPCEJCM)
	{
		MEEEPGDIAEK(NLNIOFKGBOH.isTop);
		ELINNMKBDNF(IGJMBMNMDMN: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LoungeHelper.OKCIGDAPKMO != null && JMIBAFKJDJF)
		{
			if (ODMJHICDAHA != 0)
			{
				float fovZoomSpeed = LoungeHelper.OKCIGDAPKMO.CameraPreObj.FovZoomSpeed;
				float iMBDBDFDNLH = DBGLIAAOHPJ.value - (float)ODMJHICDAHA * fovZoomSpeed * Time.deltaTime;
				MPOFLLCPOJM(iMBDBDFDNLH);
			}
			DBGLIAAOHPJ.SetValueWithoutNotify(LoungeHelper.OKCIGDAPKMO.CameraPreObj.NBJECADAJDJ.LBEOFIJIMBJ());
		}
	}

	public void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(MHLBHAGNBMO.CameraDirChange, AFMCODKAMOF);
		DBGLIAAOHPJ.onValueChanged.AddListener(MPOFLLCPOJM);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickPointerUp, AABKBDMJANA);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickPointerDown, BODJKGJNCML);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickChanged, BJBMHPDPNIE);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.ForceReleaseMoveKey, FHIDNPDCNGD);
	}

	public void BODJKGJNCML(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector2 mAFGBGEHLBJ = (Vector2)IHIJNGMLPPK.NGKDJOAJPGD;
		JHHHDCHKCDI(mAFGBGEHLBJ);
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.NBJECADAJDJ.HPGNIEBJBLM(IOACJCJNGLB.EDPGPOMIBJB);
		}
	}

	public void AFMCODKAMOF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ScreenOrientation screenOrientation = (ScreenOrientation)DKMPBDOFJNA.PGLIFEADPLM;
		if (screenOrientation == ScreenOrientation.LandscapeLeft || screenOrientation == ScreenOrientation.LandscapeRight || screenOrientation == ScreenOrientation.LandscapeLeft)
		{
			if (!HNPDKPBBNJF.HKAJBNMPFNJ(HJEPIIKAEOO))
			{
				HJEPIIKAEOO.m_FadeOutTime = 0f;
			}
			KOGMNNPOCNG = false;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormVisualVPanel);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVisualHPanel);
		}
	}

	public unsafe void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			LoungeHelper.OKCIGDAPKMO.isDebug = false;
			Singleton<CBKFICBBIIB>.Instance.HNAMHMKIOGL = true;
			LoungeHelper.ILNFNOGCAIG(DOPNDNCHIAB: false);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormVisualVPanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA = false;
			Singleton<CBKFICBBIIB>.Instance.LKNDMLLFEOM(ONMEDFCHEMJ: false);
			Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
			LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			if (LoungeHelper.OKCIGDAPKMO != null)
			{
				LoungeHelper.OKCIGDAPKMO.JMCKOMCKCMH(ENJJOABNCPO: false);
			}
			Singleton<CBKFICBBIIB>.Instance.HNAMHMKIOGL = true;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onDown = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -103;
			/*Error near IL_0004: Unknown opcode: 0xB1*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onUp = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -103;
			/*Error near IL_0004: Unknown opcode: 0xB1*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(FFCIHHPGNHE.gameObject).onDown = (GameObject MDLJCPCEJCM) =>
		{
			MEEEPGDIAEK(NLNIOFKGBOH.isTop);
			ELINNMKBDNF(IGJMBMNMDMN: true);
		};
		MHCKECCEIAH.DCCGIKDBLPO(FFCIHHPGNHE.gameObject).onUp = (GameObject MDLJCPCEJCM) =>
		{
			MEEEPGDIAEK(NLNIOFKGBOH.isTop, NMBFAHLNFFF: false);
			ELINNMKBDNF(IGJMBMNMDMN: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HMCPKBLBHIB.gameObject).onDown = (GameObject MDLJCPCEJCM) =>
		{
			MEEEPGDIAEK(NLNIOFKGBOH.isBottom);
			ELINNMKBDNF(IGJMBMNMDMN: true);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HMCPKBLBHIB.gameObject).onUp = (GameObject MDLJCPCEJCM) =>
		{
			MEEEPGDIAEK(NLNIOFKGBOH.isBottom, NMBFAHLNFFF: false);
			ELINNMKBDNF(IGJMBMNMDMN: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MEINNPALLAK.gameObject).onDown = (GameObject MDLJCPCEJCM) =>
		{
			ODMJHICDAHA = 1;
			ELINNMKBDNF(IGJMBMNMDMN: true);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MEINNPALLAK.gameObject).onUp = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEF*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ.gameObject).onDown = (GameObject MDLJCPCEJCM) =>
		{
			ODMJHICDAHA = -1;
			ELINNMKBDNF(IGJMBMNMDMN: true);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ.gameObject).onUp = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEF*/;
		};
		MHCKECCEIAH.KKIHAGBLDDF(DBGLIAAOHPJ.gameObject).onDown = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -103;
			/*Error near IL_0004: Unknown opcode: 0xB1*/;
		};
		MHCKECCEIAH.KKIHAGBLDDF(DBGLIAAOHPJ.gameObject).onUp = (GameObject MDLJCPCEJCM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -103;
			/*Error near IL_0004: Unknown opcode: 0xB1*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC.gameObject).onClick = (GameObject x) =>
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.KNBGMMPIOMB();
		};
		MHCKECCEIAH.DCCGIKDBLPO(JJMAFFFGNIP.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			EIPGHANAJME();
		};
		MOGMAAEJBAB.PointerDownHandler = (PointerEventData eventData) =>
		{
			Singleton<IMKEPHDNLPG>.Instance.CPIKNGNMFGK(eventData);
		};
	}

	[CompilerGenerated]
	private void GCNGKEIMLKG(GameObject MDLJCPCEJCM)
	{
		EIPGHANAJME();
	}

	protected void PCBFDHPABKD()
	{
		LoungeCameraPreObj.isUIClick = false;
		LoungeCameraPreObj.eNowDirection = 0;
		LoungeCameraPreObj.nowMoveInputDir = Vector2.zero;
		ODMJHICDAHA = 0;
	}

	[CompilerGenerated]
	private void IOOEPBLDEII(GameObject MDLJCPCEJCM)
	{
		MEEEPGDIAEK(NLNIOFKGBOH.isBottom, NMBFAHLNFFF: false);
		ELINNMKBDNF(IGJMBMNMDMN: false);
	}

	public MHFEEMOGEKE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LoungeHelper.OKCIGDAPKMO.isDebug = true;
		LoungeHelper.ILNFNOGCAIG(DOPNDNCHIAB: true);
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.gameObject.SetActive(value: true);
			Singleton<CBKFICBBIIB>.Instance.LKNDMLLFEOM(ONMEDFCHEMJ: true);
		}
	}

	[CompilerGenerated]
	private void DNMIABBLEEO(GameObject MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -103;
		/*Error near IL_0004: Unknown opcode: 0xB1*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		CIBHKKGJLFC();
		BKLNOBHICGJ();
		KOGMNNPOCNG = true;
		Singleton<CBKFICBBIIB>.Instance.GHHBNGADGJL();
	}
}
