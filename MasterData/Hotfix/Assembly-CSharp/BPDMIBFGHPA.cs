using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Cameras;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BPDMIBFGHPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool IHODFFPEPLG;

	private bool FCGBOEFEDBL = true;

	private bool CFDJHOIHGLD;

	private JLAOALIBKFD KLHHKJNKKLE;

	private JLAOALIBKFD LLJIBEABLKO;

	private float ODMJHICDAHA;

	private bool BNNHIFPBHOA;

	private Vector3 HBCAEMNPGII;

	private string HKFLLGDLFKL = "LobbyPlayerShowSwitch_";

	private float ONMMNMCEFKA = 10f;

	private float JJMIKFBGCBC = 60f;

	private float HFICFKDJCBG = 45f;

	private PAJHHBEOKAA GCOBEMFDPIO;

	private PAJHHBEOKAA BJMMBGDAHHG;

	private PAJHHBEOKAA IOKLGMBFIBH;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFCIHHPGNHE;

	private GFButton HMCPKBLBHIB;

	private GFButton HILCJOFGADC;

	private GFButton JJMAFFFGNIP;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private PCKeyComponent IBIJHKGBNFE;

	private PCKeyComponent PFHKKBFGBCI;

	private ScrollListChild IPIHEBKJFCL;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform FKNLEMMBBID;

	private RectTransform DDMMEIFCNNM;

	private RectTransform ONMMHHADENJ;

	private RectTransform IFFKPHHMPPN;

	private RectTransform FFBDPBFDJHG;

	private Button ADMMDHIMEFG;

	private Button LGOLMEENKAB;

	private AniTime HJEPIIKAEOO;

	private GFButton CLNJEKNFOLO;

	private RectTransform HDNOCBKKKCH;

	private Slider OONEBGHJFBO;

	private GFButton MEINNPALLAK;

	private GFButton DODANKLOPFJ;

	private Component NEPBLBJCOOK;

	private Button NICLADIDOOI;

	private GFButton NJOBBKMMKNE;

	private RectTransform PGAKKCHECEH;

	private RectTransform MMOOINLLIGN;

	private RectTransform OGMAMEIPADH;

	private RectTransform JJCGIKMOGBP;

	private CanvasGroup BCFGOFMGALE;

	private RectTransform DDKJEHBNIIB;

	private Animator GJFFECKGNAH;

	[CompilerGenerated]
	private void GGNGINENLCA(GameObject PJIBLJBPEAO)
	{
		BNNHIFPBHOA = true;
		ODMJHICDAHA = -1f;
	}

	[CompilerGenerated]
	private void DHFDGACGCHN(GameObject PJIBLJBPEAO)
	{
		KNBGMMPIOMB();
	}

	private void KIHKFLICMHJ()
	{
		BCFGOFMGALE.alpha = (FCGBOEFEDBL ? 1f : 0f);
		EOEFCKDNDBN.KJKHOEOBEPE(JLDANEKNAAH: false);
		NJOBBKMMKNE.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
		bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party;
		CLNJEKNFOLO.transform.parent.KJKHOEOBEPE(!flag && FCGBOEFEDBL);
		OGMAMEIPADH.KJKHOEOBEPE(FCGBOEFEDBL);
		JJCGIKMOGBP.KJKHOEOBEPE(FCGBOEFEDBL);
		OONEBGHJFBO.KJKHOEOBEPE(FCGBOEFEDBL);
		MEINNPALLAK.KJKHOEOBEPE(FCGBOEFEDBL);
		DODANKLOPFJ.KJKHOEOBEPE(FCGBOEFEDBL);
		if (IHODFFPEPLG)
		{
			GCOBEMFDPIO?.AGHHMENBCAK(FCGBOEFEDBL);
			NICLADIDOOI.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
			BJMMBGDAHHG?.AGHHMENBCAK(FCGBOEFEDBL);
			ADMMDHIMEFG.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
			IOKLGMBFIBH?.PPFAMNKOMPJ(FCGBOEFEDBL ? HOMJKCMHFCE.OEFJKLGKDEC(280018) : HOMJKCMHFCE.OEFJKLGKDEC(280017));
		}
		else
		{
			DDMMEIFCNNM.KJKHOEOBEPE(!FCGBOEFEDBL);
			ONMMHHADENJ.KJKHOEOBEPE(FCGBOEFEDBL);
			HILCJOFGADC.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
			JJMAFFFGNIP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void OCPJLFBLCPN()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: true);
		}
		if (Input.GetKeyUp(KeyCode.Space))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: false);
		}
		if (Input.GetKeyDown(KeyCode.LeftControl))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: true);
		}
		if (Input.GetKeyUp(KeyCode.LeftControl))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: false);
		}
		if (BNNHIFPBHOA)
		{
			float num = OONEBGHJFBO.value - ODMJHICDAHA * Time.deltaTime;
			MPOFLLCPOJM(num);
			OONEBGHJFBO.SetValueWithoutNotify(num);
		}
		else
		{
			INLNOKLKKLJ inputMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr;
			inputMgr.HPJAGKHKHCJ();
			OONEBGHJFBO.SetValueWithoutNotify(inputMgr.IOBLBOFCFPG());
		}
	}

	[CompilerGenerated]
	private void JNNNKOGMAOA(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<ELCLECKEIGP>.Instance.AJELDMEBJPG())
		{
			PDOCNHDPILG.LMNJKPJOPIG(801609);
			return;
		}
		DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormCommandCenterBgSetDialogV2, new JMOJPEFJKIE.NPNBJIBHHGP(MKGDPDPLAOK: false, () =>
		{
			DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			JMIMJLGFKGJ();
		}));
	}

	private void IPNFKGMIGKJ()
	{
		if (IHODFFPEPLG)
		{
			GCOBEMFDPIO = new PAJHHBEOKAA(NICLADIDOOI.transform);
			GCOBEMFDPIO.HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse4"));
			GCOBEMFDPIO.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(280036));
			GCOBEMFDPIO.AGHHMENBCAK(FCGBOEFEDBL);
			NICLADIDOOI.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
			BJMMBGDAHHG = new PAJHHBEOKAA(ADMMDHIMEFG.transform);
			BJMMBGDAHHG.HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse3"));
			BJMMBGDAHHG.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(230019));
			BJMMBGDAHHG.AGHHMENBCAK(FCGBOEFEDBL);
			CPABNECANMF(KeyCode.Mouse2, HILCJOFGADC);
			ADMMDHIMEFG.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
			IOKLGMBFIBH = new PAJHHBEOKAA(LGOLMEENKAB.transform);
			IOKLGMBFIBH.NHAONKJBFNO("H");
			IOKLGMBFIBH.PPFAMNKOMPJ(FCGBOEFEDBL ? HOMJKCMHFCE.OEFJKLGKDEC(280018) : HOMJKCMHFCE.OEFJKLGKDEC(280017));
			IOKLGMBFIBH.AGHHMENBCAK(FCGBOEFEDBL);
			CPABNECANMF(KeyCode.H, JJMAFFFGNIP);
			LGOLMEENKAB.transform.parent.KJKHOEOBEPE(FCGBOEFEDBL);
			KLHHKJNKKLE = new JLAOALIBKFD(IBIJHKGBNFE.GPJCOMGOKNB().transform);
			KLHHKJNKKLE.MHCBHMHCEJC("Space");
			LLJIBEABLKO = new JLAOALIBKFD(PFHKKBFGBCI.GPJCOMGOKNB().transform);
			LLJIBEABLKO.MHCBHMHCEJC("Ctrl");
		}
		CFDJHOIHGLD = GameSettingConfig.GetBool(HKFLLGDLFKL + Singleton<AccountNetCmdHandler>.Instance.GetUID());
		KIHKFLICMHJ();
		JMIMJLGFKGJ();
	}

	[CompilerGenerated]
	private void LENJNFEMAEA(GameObject PJIBLJBPEAO)
	{
		BNNHIFPBHOA = true;
		ODMJHICDAHA = 1f;
	}

	[CompilerGenerated]
	private void GKGLFFHBCKF(GameObject PJIBLJBPEAO)
	{
		FCGBOEFEDBL = !FCGBOEFEDBL;
		KIHKFLICMHJ();
	}

	private unsafe void MPOFLLCPOJM(float IMBDBDFDNLH)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0004: Stack underflow*/ != *(sbyte*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
		/*Error near IL_000c: Unknown opcode: 0xCB*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		OCPJLFBLCPN();
		GJFFECKGNAH.SetBool("Bool", !Singleton<ELCLECKEIGP>.Instance.AJELDMEBJPG());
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

	private void JMIMJLGFKGJ()
	{
		HDNOCBKKKCH.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.MPMNNGPCDAE());
	}

	[CompilerGenerated]
	private void LBCHPDGNIND()
	{
		DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		JMIMJLGFKGJ();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EDCODFBADKJ()
	{
		PGAKKCHECEH.KJKHOEOBEPE(CFDJHOIHGLD);
		MMOOINLLIGN.KJKHOEOBEPE(!CFDJHOIHGLD);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(CFDJHOIHGLD);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private unsafe void HJOMJBKODMC()
	{
		OMBLGEKENFA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		NJOBBKMMKNE.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			CFDJHOIHGLD = !CFDJHOIHGLD;
			GameSettingConfig.SetBool(HKFLLGDLFKL + Singleton<AccountNetCmdHandler>.Instance.GetUID(), CFDJHOIHGLD);
			EDCODFBADKJ();
			PDOCNHDPILG.DBMKKEFBMDF(CFDJHOIHGLD ? HOMJKCMHFCE.OEFJKLGKDEC(810052) : HOMJKCMHFCE.OEFJKLGKDEC(810051));
		});
		JJMAFFFGNIP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			FCGBOEFEDBL = !FCGBOEFEDBL;
			KIHKFLICMHJ();
		});
		HILCJOFGADC.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			KNBGMMPIOMB();
		});
		CLNJEKNFOLO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (!Singleton<ELCLECKEIGP>.Instance.AJELDMEBJPG())
			{
				PDOCNHDPILG.LMNJKPJOPIG(801609);
			}
			else
			{
				DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormCommandCenterBgSetDialogV2, new JMOJPEFJKIE.NPNBJIBHHGP(MKGDPDPLAOK: false, () =>
				{
					DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: true);
					JMIMJLGFKGJ();
				}));
			}
		});
		ButtonEventTriggerListener.GMBACJEEACH(FFCIHHPGNHE).onDown = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(FFCIHHPGNHE).onUp = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: false);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HMCPKBLBHIB).onDown = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HMCPKBLBHIB).onUp = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: false);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MEINNPALLAK).onDown = (GameObject PJIBLJBPEAO) =>
		{
			BNNHIFPBHOA = true;
			ODMJHICDAHA = 1f;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MEINNPALLAK).onUp = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF1*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(DODANKLOPFJ).onDown = (GameObject PJIBLJBPEAO) =>
		{
			BNNHIFPBHOA = true;
			ODMJHICDAHA = -1f;
		};
		ButtonEventTriggerListener.GMBACJEEACH(DODANKLOPFJ).onUp = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF1*/;
		};
		OONEBGHJFBO.onValueChanged.AddListener(MPOFLLCPOJM);
		OONEBGHJFBO.value = (HFICFKDJCBG - ONMMNMCEFKA) / (JJMIKFBGCBC - ONMMNMCEFKA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.KEMFOPGPKEL(HFICFKDJCBG);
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
		IBIJHKGBNFE = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mBtn_TopPC");
		PFHKKBFGBCI = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mBtn_BottomPC");
		IPIHEBKJFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_KeyPC");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		FKNLEMMBBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top");
		DDMMEIFCNNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon1");
		ONMMHHADENJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon2");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Left");
		FFBDPBFDJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reset");
		ADMMDHIMEFG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ResetPC");
		LGOLMEENKAB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_HidePC");
		HJEPIIKAEOO = EBPOFLJGDIC.GMBACJEEACH<AniTime>("mBtn_AniTime");
		CLNJEKNFOLO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AddCommandCenter");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Increase");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		NEPBLBJCOOK = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Mobile");
		NICLADIDOOI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_VisualPC");
		NJOBBKMMKNE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PlayerHide");
		PGAKKCHECEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerImgIcon1");
		MMOOINLLIGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerImgIcon2");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		BCFGOFMGALE = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_BtnBack");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		GJFFECKGNAH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AddCommandCenter");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OONEBGHJFBO.onValueChanged.RemoveListener(MPOFLLCPOJM);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
	}

	public BPDMIBFGHPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	[CompilerGenerated]
	private unsafe void NIKPBDBPEFO(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	[CompilerGenerated]
	private unsafe void AAGHCNJPJBA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		IHODFFPEPLG = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		HJOMJBKODMC();
		IPNFKGMIGKJ();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HBCAEMNPGII = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localPosition;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<DIHHPLJBMMC>(false);
		EDCODFBADKJ();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.NKFHFNOAFEO();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JMIMJLGFKGJ();
	}

	[CompilerGenerated]
	private void MHLEKJMEMKB(GameObject PJIBLJBPEAO)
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

	private void KNBGMMPIOMB()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.firstPersonVCam.transform.localPosition = HBCAEMNPGII;
		MonoSingleton<LobbyCameraFirstPersonController>.IMEHFOJFKKB?.IFHHAKAMGGF();
		OONEBGHJFBO.value = (HFICFKDJCBG - ONMMNMCEFKA) / (JJMIKFBGCBC - ONMMNMCEFKA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.KEMFOPGPKEL(HFICFKDJCBG);
	}

	[CompilerGenerated]
	private void AGGNNIPNIKB(GameObject PJIBLJBPEAO)
	{
		CFDJHOIHGLD = !CFDJHOIHGLD;
		GameSettingConfig.SetBool(HKFLLGDLFKL + Singleton<AccountNetCmdHandler>.Instance.GetUID(), CFDJHOIHGLD);
		EDCODFBADKJ();
		PDOCNHDPILG.DBMKKEFBMDF(CFDJHOIHGLD ? HOMJKCMHFCE.OEFJKLGKDEC(810052) : HOMJKCMHFCE.OEFJKLGKDEC(810051));
	}
}
