using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using Lobby.World.Cameras;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNKEEHLFDMK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IPCJOFOLJKP
	{
		public bool isCompleteAll;

		public BNKEEHLFDMK _003C_003E4__this;

		internal void PEKCLMEMCAK()
		{
			if (isCompleteAll)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
				{
					HDJNJNKEFCE hDJNJNKEFCE = new HDJNJNKEFCE
					{
						KELAGKMBLLE = true,
						OMLLHNECHED = _003C_003E4__this.IEHJGDFOIFB.OMLLHNECHED,
						IKLMPILBICA = _003C_003E4__this.IEHJGDFOIFB.IKLMPILBICA
					};
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractPhotoComplete, null, hDJNJNKEFCE);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.EIPJDJAJLDK(hDJNJNKEFCE);
					_003C_003E4__this.OBBAHOMKLNP();
				}, Ease.Linear, EECHJBEKAJE: false);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyPhotoShowPanel);
			}
		}

		public IPCJOFOLJKP()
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

	private Vector3 HBCAEMNPGII;

	private Vector3 EEPPAKOIHCM;

	private Vector3 HDNOILILDBL;

	private BBODEAOMNAN EKEJDHNFFOO;

	private bool BNNHIFPBHOA;

	private float ODMJHICDAHA;

	private float ONMMNMCEFKA = 10f;

	private float JJMIKFBGCBC = 60f;

	private float HFICFKDJCBG = 45f;

	private PAJHHBEOKAA GCOBEMFDPIO;

	private PAJHHBEOKAA BJMMBGDAHHG;

	private PAJHHBEOKAA IOKLGMBFIBH;

	private bool IHODFFPEPLG;

	private IACAOJFHMCF IEHJGDFOIFB;

	private bool IDIMDDFKPIE = true;

	private bool GCNNLBBJMOF;

	private string CGGLELKHGIO = "LobbyPhotoTimeStop";

	private bool FJABOOIACPC;

	private PMNFFOHFBMM AHNIHDNIIDH;

	private float KJDIGNOAMCB = 5f;

	private static float KLKFDOIGEPM = Mathf.Cos((float)Math.PI / 4f);

	private bool GDIJCHACPPH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private GFButton EHHCDDFNJNL;

	private GFButton HILCJOFGADC;

	private GFButton JGBDFFCKPKO;

	private RectTransform BDKNCEHHKIB;

	private RectTransform MBAFNKPDHFN;

	private GFButton GBPJHNMCLBN;

	private GFButton DBNLMEACOAH;

	private GFButton IPONACADLBH;

	private GFButton GDAFPBPJKPG;

	private GFButton AIOCOLFELLP;

	private GFButton GAOCDPJLMLH;

	private RectTransform NEPBLBJCOOK;

	private GFButton JDEPFBBEFAN;

	private GFButton JFJDOCLJBFF;

	private GFButton AHPBAFNCAKI;

	private Slider OONEBGHJFBO;

	private GFButton MEINNPALLAK;

	private GFButton DODANKLOPFJ;

	private Animator ECJOHPCCMLL;

	private Animator CJMLCPDKAOG;

	private Animator OHAHMBACDGM;

	private RectTransform NBCNKDGAKIL;

	private RectTransform EECNMCBPGII;

	private ScrollListChild GNFHEGJOLAO;

	private RectTransform AFABEDMILJI;

	private RectTransform LEBJFCNHPMJ;

	private RectTransform OMOOJNLMHDL;

	private Animator LABLFHMGGLE;

	private Animator LJHNCHDMHMN;

	private RectTransform NHKAGNOFANF;

	private Button GKHINIOBIHC;

	private Button BKGOFHOFEIE;

	private Button IPLHFCCHFIA;

	private ScrollListChild NHMJNBJHNPH;

	private ScrollListChild AHMOFOEOPHH;

	private RectTransform MCAADKLAFIJ;

	private List<AEHEKFDGHAJ.JHGHNGJDPKJ> FGPJFMBPIJG = new List<AEHEKFDGHAJ.JHGHNGJDPKJ>();

	private ONOBOMMHEHK KHPPHNEHBCG;

	private List<CDHKONIPNPI> HGGDBIELMME = new List<CDHKONIPNPI>();

	private bool EDDMEEDODEF;

	[CompilerGenerated]
	private void IJFFPFOLPCG()
	{
		HDJNJNKEFCE hDJNJNKEFCE = new HDJNJNKEFCE
		{
			KELAGKMBLLE = true,
			OMLLHNECHED = IEHJGDFOIFB.OMLLHNECHED,
			IKLMPILBICA = IEHJGDFOIFB.IKLMPILBICA
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractPhotoComplete, null, hDJNJNKEFCE);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.EIPJDJAJLDK(hDJNJNKEFCE);
		OBBAHOMKLNP();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void OEACDNDJKIP(AEHEKFDGHAJ.JHGHNGJDPKJ HHMHPFGICKA)
	{
		AEEGJKJMPMJ();
		AHNIHDNIIDH.BKINLHOILOJ(1, IJIMICKLFLP.Animator);
		uint gLMHFKJLMDP = HHMHPFGICKA.LNNPFEIBGOF;
		if (HHMHPFGICKA.PLFCGHGANNE == AEHEKFDGHAJ.EOEBEOAGBKO.Commander)
		{
			gLMHFKJLMDP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HAOCDJKOFDL() + AEHEKFDGHAJ.CGKPJCMCJLN;
		}
		AHNIHDNIIDH.OKGGHBJDBFL(gLMHFKJLMDP);
	}

	public BNKEEHLFDMK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		EKEJDHNFFOO = BBODEAOMNAN.Camera;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as IACAOJFHMCF;
	}

	private void KNBGMMPIOMB()
	{
		if (EKEJDHNFFOO == BBODEAOMNAN.Selfie)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KGIIANHENKM(EKEJDHNFFOO);
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.selfieCam.transform.localPosition = HBCAEMNPGII;
			MonoSingleton<LobbyCameraSelfieController>.IMEHFOJFKKB?.KLOLBGJLOEF();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MFOBPJIEJHP(EEPPAKOIHCM, HDNOILILDBL);
		}
		OONEBGHJFBO.value = (HFICFKDJCBG - ONMMNMCEFKA) / (JJMIKFBGCBC - ONMMNMCEFKA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.KEMFOPGPKEL(HFICFKDJCBG);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EFIFFOJIEOO()
	{
		if (HGGDBIELMME.Count >= FGPJFMBPIJG.Count)
		{
			for (int i = 0; i < FGPJFMBPIJG.Count; i++)
			{
				HGGDBIELMME.get_Item(i).EGEBJJFPHPE();
			}
		}
	}

	[CompilerGenerated]
	private void NMCMLLCOJJP(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void FPDMPLGBLPH(GameObject PJIBLJBPEAO)
	{
		EKEJDHNFFOO = BBODEAOMNAN.Commander;
		LBLMJEPAOFD();
	}

	[CompilerGenerated]
	private void OHEHABHGHBB(GameObject PJIBLJBPEAO)
	{
		BNNHIFPBHOA = true;
		ODMJHICDAHA = 1f;
	}

	private void MCEJOMCHEND()
	{
		AHNIHDNIIDH?.EGEBJJFPHPE();
	}

	private void IPNFKGMIGKJ()
	{
		if (IHODFFPEPLG)
		{
			GCOBEMFDPIO = new PAJHHBEOKAA(GKHINIOBIHC.transform);
			GCOBEMFDPIO.HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse4"));
			GCOBEMFDPIO.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(280036));
			GCOBEMFDPIO.AGHHMENBCAK(IDIMDDFKPIE);
			GKHINIOBIHC.transform.parent.KJKHOEOBEPE(IDIMDDFKPIE);
			BJMMBGDAHHG = new PAJHHBEOKAA(BKGOFHOFEIE.transform);
			BJMMBGDAHHG.HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse3"));
			BJMMBGDAHHG.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(230019));
			BJMMBGDAHHG.AGHHMENBCAK(IDIMDDFKPIE);
			CPABNECANMF(KeyCode.Mouse2, HILCJOFGADC);
			BKGOFHOFEIE.transform.parent.KJKHOEOBEPE(IDIMDDFKPIE);
			IOKLGMBFIBH = new PAJHHBEOKAA(IPLHFCCHFIA.transform);
			IOKLGMBFIBH.NHAONKJBFNO("H");
			IOKLGMBFIBH.PPFAMNKOMPJ(IDIMDDFKPIE ? HOMJKCMHFCE.OEFJKLGKDEC(280018) : HOMJKCMHFCE.OEFJKLGKDEC(280017));
			IOKLGMBFIBH.AGHHMENBCAK(IDIMDDFKPIE);
			IPLHFCCHFIA.transform.parent.KJKHOEOBEPE(IDIMDDFKPIE);
		}
	}

	private void LBLMJEPAOFD(bool NPODLEOBODP = true)
	{
		JDEPFBBEFAN.interactable = EKEJDHNFFOO != BBODEAOMNAN.Camera;
		ECJOHPCCMLL.SetBool("Bool", EKEJDHNFFOO == BBODEAOMNAN.Camera);
		JFJDOCLJBFF.interactable = EKEJDHNFFOO != BBODEAOMNAN.Commander;
		CJMLCPDKAOG.SetBool("Bool", EKEJDHNFFOO == BBODEAOMNAN.Commander);
		AHPBAFNCAKI.interactable = EKEJDHNFFOO != BBODEAOMNAN.Selfie;
		OHAHMBACDGM.SetBool("Bool", EKEJDHNFFOO == BBODEAOMNAN.Selfie);
		BDKNCEHHKIB.KJKHOEOBEPE(EKEJDHNFFOO == BBODEAOMNAN.Camera);
		MBAFNKPDHFN.KJKHOEOBEPE(EKEJDHNFFOO == BBODEAOMNAN.Selfie);
		NEPBLBJCOOK.KJKHOEOBEPE(!IHODFFPEPLG && EKEJDHNFFOO != BBODEAOMNAN.Selfie);
		if (NPODLEOBODP)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KGIIANHENKM(EKEJDHNFFOO);
		}
	}

	private void LHONBKLMPGA()
	{
		CPABNECANMF(KeyCode.E, EHHCDDFNJNL, JAHJKNABLFO: true);
		new JLAOALIBKFD(EHHCDDFNJNL.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("E");
		CPABNECANMF(KeyCode.Space, GBPJHNMCLBN, JAHJKNABLFO: true);
		new JLAOALIBKFD(GBPJHNMCLBN.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("Space");
		CPABNECANMF(KeyCode.LeftControl, DBNLMEACOAH, JAHJKNABLFO: true);
		CPABNECANMF(KeyCode.RightControl, DBNLMEACOAH, JAHJKNABLFO: true);
		new JLAOALIBKFD(DBNLMEACOAH.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("Ctrl");
		CPABNECANMF(KeyCode.Space, IPONACADLBH, JAHJKNABLFO: true);
		new JLAOALIBKFD(IPONACADLBH.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("Space");
		CPABNECANMF(KeyCode.LeftControl, GDAFPBPJKPG, JAHJKNABLFO: true);
		CPABNECANMF(KeyCode.RightControl, GDAFPBPJKPG, JAHJKNABLFO: true);
		new JLAOALIBKFD(GDAFPBPJKPG.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("Ctrl");
		CPABNECANMF(KeyCode.T, AIOCOLFELLP, JAHJKNABLFO: true);
		new JLAOALIBKFD(AIOCOLFELLP.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("T");
		CPABNECANMF(KeyCode.F, GAOCDPJLMLH, JAHJKNABLFO: true);
		new JLAOALIBKFD(GAOCDPJLMLH.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("F");
		CPABNECANMF(KeyCode.Alpha1, JDEPFBBEFAN, JAHJKNABLFO: true);
		CPABNECANMF(KeyCode.Keypad1, JDEPFBBEFAN, JAHJKNABLFO: true);
		new JLAOALIBKFD(JDEPFBBEFAN.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("1");
		CPABNECANMF(KeyCode.Alpha2, JFJDOCLJBFF, JAHJKNABLFO: true);
		CPABNECANMF(KeyCode.Keypad2, JFJDOCLJBFF, JAHJKNABLFO: true);
		new JLAOALIBKFD(JFJDOCLJBFF.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("2");
		CPABNECANMF(KeyCode.Alpha3, AHPBAFNCAKI, JAHJKNABLFO: true);
		CPABNECANMF(KeyCode.Keypad3, AHPBAFNCAKI, JAHJKNABLFO: true);
		new JLAOALIBKFD(AHPBAFNCAKI.transform.parent.GetComponentInChildren<PCKeyComponent>(includeInactive: true)?.GPJCOMGOKNB().transform).MHCBHMHCEJC("3");
		CPABNECANMF(KeyCode.H, JGBDFFCKPKO);
	}

	public void GNGGALABMON(bool IDJOLHPECMD)
	{
		MCAADKLAFIJ.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void JDHLMKDBIHP(Texture2D PLDNADKNAIA)
	{
		LoggerHelper.Info($"shendaxia [OnPhotoComplete] 截图回调触发 OpenByItem={AEHEKFDGHAJ.ODMMMGHDCGH} _targetItemIsNull={KHPPHNEHBCG == null}");
		EODAHAMPHHK.JJBMDAJKBNP jJBMDAJKBNP = new EODAHAMPHHK.JJBMDAJKBNP
		{
			OBODDBICKKF = PLDNADKNAIA
		};
		if (AEHEKFDGHAJ.ODMMMGHDCGH)
		{
			IPCJOFOLJKP CS_0024_003C_003E8__locals7 = new IPCJOFOLJKP();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.isCompleteAll = EDDMEEDODEF;
			LoggerHelper.Info($"shendaxia [OnPhotoComplete] IsCompleteAll={CS_0024_003C_003E8__locals7.isCompleteAll} (来自快照 _photoSuccessSnapshot)");
			jJBMDAJKBNP.DCNCKLOKFJM = new EODAHAMPHHK.MAHKIOMPIEF
			{
				DAEMJHOIEDL = EDDMEEDODEF,
				LBICNHFEIDA = () =>
				{
					if (CS_0024_003C_003E8__locals7.isCompleteAll)
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
						{
							HDJNJNKEFCE hDJNJNKEFCE = new HDJNJNKEFCE
							{
								KELAGKMBLLE = true,
								OMLLHNECHED = CS_0024_003C_003E8__locals7._003C_003E4__this.IEHJGDFOIFB.OMLLHNECHED,
								IKLMPILBICA = CS_0024_003C_003E8__locals7._003C_003E4__this.IEHJGDFOIFB.IKLMPILBICA
							};
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyInteractPhotoComplete, null, hDJNJNKEFCE);
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.EIPJDJAJLDK(hDJNJNKEFCE);
							CS_0024_003C_003E8__locals7._003C_003E4__this.OBBAHOMKLNP();
						}, Ease.Linear, EECHJBEKAJE: false);
					}
					else
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyPhotoShowPanel);
					}
				}
			};
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPhotoShowPanel, jJBMDAJKBNP);
	}

	public DJFCOPFGBLA BFHFJBFFLJF(uint GLMHFKJLMDP)
	{
		if (AHNIHDNIIDH != null)
		{
			return AHNIHDNIIDH.BFHFJBFFLJF(GLMHFKJLMDP);
		}
		return DJFCOPFGBLA.None;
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HBCAEMNPGII = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.localPosition;
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		EEPPAKOIHCM = transform.transform.position;
		HDNOILILDBL = transform.transform.eulerAngles;
		LBLMJEPAOFD();
	}

	private void AEEGJKJMPMJ()
	{
		if (AHNIHDNIIDH == null)
		{
			AHNIHDNIIDH = new PMNFFOHFBMM(GNFHEGJOLAO.GHHMGPGKEBD());
		}
		else
		{
			AHNIHDNIIDH.ABOELDBLCDH(IDJOLHPECMD: true);
		}
	}

	private void GAIAMCGHIAI(int JFDBEBMJNEE, bool IDHNLKIIHLM)
	{
		KHPPHNEHBCG.NFKCGPDCNOM(JFDBEBMJNEE, IDHNLKIIHLM);
	}

	private void HEPNGAECPKJ(bool IDJOLHPECMD)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DFHOKNMLNEA.KJKHOEOBEPE(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void PDCHNDKGOOC(GameObject PJIBLJBPEAO)
	{
		GCNNLBBJMOF = !GCNNLBBJMOF;
		AEGMIAHGHCG();
	}

	private void IKGLLJOOFOD()
	{
		if (GCNNLBBJMOF && EKEJDHNFFOO == BBODEAOMNAN.Commander)
		{
			Vector2 vector = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP();
			if (!FJABOOIACPC && vector != Vector2.zero)
			{
				FJABOOIACPC = true;
				MessageBox.CEBEEOFFCCD(CGGLELKHGIO, HOMJKCMHFCE.OEFJKLGKDEC(802629), () =>
				{
					GCNNLBBJMOF = false;
					AEGMIAHGHCG();
					FJABOOIACPC = false;
				}, () =>
				{
					FJABOOIACPC = false;
				});
			}
		}
		if (!GCNNLBBJMOF && EKEJDHNFFOO == BBODEAOMNAN.Commander)
		{
			Vector2 vector2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP();
			if (vector2 != Vector2.zero)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.FCHMLKJBNBE(DMJKOKHDICF.None);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHFGAIJLBJJ();
			}
			if (AHNIHDNIIDH != null && vector2 != Vector2.zero && AEHEKFDGHAJ.KIMHHNEBDGA)
			{
				AHNIHDNIIDH.MFKMAEHMMCK();
				AEHEKFDGHAJ.KIMHHNEBDGA = false;
			}
		}
	}

	[CompilerGenerated]
	private void MJJNCNJAHEI(GameObject PJIBLJBPEAO)
	{
		KNBGMMPIOMB();
	}

	[CompilerGenerated]
	private unsafe void NHJNKOLGMFC(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xED*/;
	}

	public PNNGEHPGCCC NHHGLKDJGNA(uint GLMHFKJLMDP)
	{
		if (AHNIHDNIIDH != null)
		{
			return AHNIHDNIIDH.NHHGLKDJGNA(GLMHFKJLMDP);
		}
		return PNNGEHPGCCC.None;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IHODFFPEPLG = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		PEFEECLIDJG();
		OOPLABPAPNP();
		LHONBKLMPGA();
		IPNFKGMIGKJ();
		FCDHILENIDM();
	}

	private void FCDHILENIDM()
	{
		NHMJNBJHNPH.KJKHOEOBEPE(AEHEKFDGHAJ.ODMMMGHDCGH);
		AHMOFOEOPHH.KJKHOEOBEPE(AEHEKFDGHAJ.ODMMMGHDCGH);
		if (!AEHEKFDGHAJ.ODMMMGHDCGH || IEHJGDFOIFB == null)
		{
			return;
		}
		uint oMLLHNECHED = IEHJGDFOIFB.OMLLHNECHED;
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(oMLLHNECHED, ignoreEmpty: true);
		if (dataById != null)
		{
			FGPJFMBPIJG = AEHEKFDGHAJ.LHDNCEJGNGD(uint.Parse(dataById.GKDNIPBPBFM));
		}
		else if (IEHJGDFOIFB.IKLMPILBICA != 0)
		{
			FGPJFMBPIJG = AEHEKFDGHAJ.LHDNCEJGNGD(IEHJGDFOIFB.IKLMPILBICA);
		}
		if (FGPJFMBPIJG == null)
		{
			LoggerHelper.Error("_photoDatas为空");
			return;
		}
		if (KHPPHNEHBCG == null)
		{
			KHPPHNEHBCG = new ONOBOMMHEHK(AHMOFOEOPHH.GHHMGPGKEBD());
			KHPPHNEHBCG.LKCGEKJKICH(IJGFEIPLPLK: true);
		}
		KHPPHNEHBCG.BLNADMDHGNK(oMLLHNECHED, FGPJFMBPIJG, this);
		for (int i = 0; i < HGGDBIELMME.Count; i++)
		{
			HGGDBIELMME.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < FGPJFMBPIJG.Count; j++)
		{
			if (j >= HGGDBIELMME.Count)
			{
				CDHKONIPNPI item = new CDHKONIPNPI(NHMJNBJHNPH.GHHMGPGKEBD());
				HGGDBIELMME.Add(item);
			}
			HGGDBIELMME.get_Item(j).PKBKGFGNFBL(j, FGPJFMBPIJG.get_Item(j), GAIAMCGHIAI, this);
		}
	}

	private void OJMPPHDJEMI()
	{
		AEHEKFDGHAJ.LPGHBBNLIFA();
	}

	private void LDMOMBNPBFJ()
	{
		COHEKJIAPEH.COAOAPMCPKK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HAOCDJKOFDL();
		COHEKJIAPEH.IPFFICMAOAA = EKEJDHNFFOO;
		COHEKJIAPEH.IKJKACENAIB = GCNNLBBJMOF;
		COHEKJIAPEH.AJHEBBGKPHA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (IEHJGDFOIFB != null && IEHJGDFOIFB.JDHPJJJDKMD)
		{
			COHEKJIAPEH.MOCNOCHBIGD = 2;
		}
		else
		{
			COHEKJIAPEH.MOCNOCHBIGD = ((MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party) ? 1 : 0);
		}
		LoggerHelper.Info($"shendaxia [StartPhoto] 进入拍照流程 reason={COHEKJIAPEH.MOCNOCHBIGD} ctrlMode={EKEJDHNFFOO} OpenByItem={AEHEKFDGHAJ.ODMMMGHDCGH} NodeId={IEHJGDFOIFB?.OMLLHNECHED} PhotoId={IEHJGDFOIFB?.IKLMPILBICA}");
		if (AEHEKFDGHAJ.ODMMMGHDCGH)
		{
			EDDMEEDODEF = KHPPHNEHBCG != null && KHPPHNEHBCG.ICLCDDELMJG();
		}
		else
		{
			EDDMEEDODEF = true;
		}
		LoggerHelper.Info($"shendaxia [StartPhoto] 快照 _photoSuccessSnapshot={EDDMEEDODEF}");
		BOOPBKPHOMA.IMEHFOJFKKB.FNJHCOAENFF(JDHLMKDBIHP);
	}

	private void AEGMIAHGHCG()
	{
		AEHEKFDGHAJ.MELPHINOKPP = GCNNLBBJMOF;
		LJHNCHDMHMN.SetBool("Stop", GCNNLBBJMOF);
		NHKAGNOFANF.KJKHOEOBEPE(GCNNLBBJMOF);
		string trigger = (GCNNLBBJMOF ? "Stop_In" : "Stop_Out");
		LABLFHMGGLE.SetTrigger(trigger);
		if (GCNNLBBJMOF)
		{
			AHNIHDNIIDH?.GJAHIDKEBMG(IDJOLHPECMD: true);
			LLAIMHIBMGD.EFNEEOJBCEP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IFFHGPEIJDB());
			NHPHBGMOJEI(MPPODPFAKAE: true);
			AEHEKFDGHAJ.FEJJDNKLDPN(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MBFOGGDKIFN();
			FAACJNEEKPB.KMDNALAKFFA(KCILNKKMMAA: true);
		}
		else
		{
			AHNIHDNIIDH?.GJAHIDKEBMG(IDJOLHPECMD: false);
			LLAIMHIBMGD.AGNLGPGKGHI(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IFFHGPEIJDB());
			NHPHBGMOJEI(MPPODPFAKAE: false);
			AEHEKFDGHAJ.FEJJDNKLDPN(NMBFAHLNFFF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KNCCBJBFJKC();
			FAACJNEEKPB.KMDNALAKFFA(KCILNKKMMAA: false);
		}
	}

	[CompilerGenerated]
	private unsafe void FJCDNLAKGKF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xED*/;
	}

	[CompilerGenerated]
	private void JGFHFNBIILA(GameObject PJIBLJBPEAO)
	{
		EKEJDHNFFOO = BBODEAOMNAN.Camera;
		LBLMJEPAOFD();
	}

	[CompilerGenerated]
	private void FDINAMFKAAN(GameObject PJIBLJBPEAO)
	{
		IDIMDDFKPIE = !IDIMDDFKPIE;
		KIHKFLICMHJ();
		if (IDIMDDFKPIE)
		{
			LBLMJEPAOFD(NPODLEOBODP: false);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<GCHHAENGHKG>.Instance.CDPIBICHPEC();
	}

	private static void NHPHBGMOJEI(bool MPPODPFAKAE)
	{
		foreach (KeyValuePair<uint, List<GPDCPOHFKPD>> item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD())
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (item.Value.get_Item(i) != null && item.Value.get_Item(i).LLJMDMEOLKJ != null)
				{
					item.Value.get_Item(i).NHPHBGMOJEI(MPPODPFAKAE);
				}
			}
		}
	}

	private void KIHKFLICMHJ()
	{
		LEBJFCNHPMJ.KJKHOEOBEPE(!IDIMDDFKPIE);
		OMOOJNLMHDL.KJKHOEOBEPE(IDIMDDFKPIE);
		string trigger = (IDIMDDFKPIE ? "UI_In" : "UI_Out");
		LABLFHMGGLE.SetTrigger(trigger);
		if (IDIMDDFKPIE)
		{
			if (GCNNLBBJMOF)
			{
				LABLFHMGGLE.SetTrigger("Stop_In");
			}
		}
		else
		{
			LABLFHMGGLE.SetTrigger("Stop_Out");
		}
		if (AHNIHDNIIDH != null)
		{
			if (AHNIHDNIIDH.CLBCBMHCDLA)
			{
				GDIJCHACPPH = true;
				AHNIHDNIIDH.ABOELDBLCDH(IDIMDDFKPIE);
			}
			else if (GDIJCHACPPH)
			{
				GDIJCHACPPH = false;
				AHNIHDNIIDH.ABOELDBLCDH(IDIMDDFKPIE);
			}
		}
		if (IHODFFPEPLG)
		{
			GCOBEMFDPIO?.AGHHMENBCAK(IDIMDDFKPIE);
			GKHINIOBIHC.transform.parent.KJKHOEOBEPE(IDIMDDFKPIE);
			BJMMBGDAHHG?.AGHHMENBCAK(IDIMDDFKPIE);
			BKGOFHOFEIE.transform.parent.KJKHOEOBEPE(IDIMDDFKPIE);
			IOKLGMBFIBH?.PPFAMNKOMPJ(IDIMDDFKPIE ? HOMJKCMHFCE.OEFJKLGKDEC(280018) : HOMJKCMHFCE.OEFJKLGKDEC(280017));
		}
	}

	[CompilerGenerated]
	private void LNGMCPFJKNH()
	{
		GCNNLBBJMOF = false;
		AEGMIAHGHCG();
		FJABOOIACPC = false;
	}

	[CompilerGenerated]
	private void DKNMKPIHAJH()
	{
		FJABOOIACPC = false;
	}

	private void OOPLABPAPNP()
	{
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, DLAMDBGNDGO);
		OJMPPHDJEMI();
		KIHKFLICMHJ();
		AEGMIAHGHCG();
		HEPNGAECPKJ(IDJOLHPECMD: false);
		NHKAGNOFANF.KJKHOEOBEPE(JLDANEKNAAH: false);
		JGBDFFCKPKO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			IDIMDDFKPIE = !IDIMDDFKPIE;
			KIHKFLICMHJ();
			if (IDIMDDFKPIE)
			{
				LBLMJEPAOFD(NPODLEOBODP: false);
			}
		});
		AIOCOLFELLP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			GCNNLBBJMOF = !GCNNLBBJMOF;
			AEGMIAHGHCG();
		});
		EHHCDDFNJNL.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			AEEGJKJMPMJ();
		});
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

	[CompilerGenerated]
	private void HAELHGJNFKG(GameObject PJIBLJBPEAO)
	{
		BNNHIFPBHOA = true;
		ODMJHICDAHA = -1f;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		EHHCDDFNJNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Set");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		JGBDFFCKPKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_UIHide");
		BDKNCEHHKIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHeight");
		MBAFNKPDHFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScale");
		GBPJHNMCLBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Up");
		DBNLMEACOAH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Down");
		IPONACADLBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Far");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		AIOCOLFELLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Stop");
		GAOCDPJLMLH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Photo");
		NEPBLBJCOOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mobile");
		JDEPFBBEFAN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveCamera");
		JFJDOCLJBFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveChr");
		AHPBAFNCAKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ScaleCamera");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Increase");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		ECJOHPCCMLL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_MoveCamera");
		CJMLCPDKAOG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_MoveChr");
		OHAHMBACDGM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ScaleCamera");
		NBCNKDGAKIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpTopLeftBtn");
		EECNMCBPGII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpCentent");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_GrpLeft");
		AFABEDMILJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpHint");
		LEBJFCNHPMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHideImgIcon1");
		OMOOJNLMHDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHideImgIcon2");
		LABLFHMGGLE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimaRoot");
		LJHNCHDMHMN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimaBtnStop");
		NHKAGNOFANF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stop");
		GKHINIOBIHC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnVisual");
		BKGOFHOFEIE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnReset");
		IPLHFCCHFIA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnUIHide");
		NHMJNBJHNPH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Dot");
		AHMOFOEOPHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Target");
		MCAADKLAFIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Light");
	}

	private void FGCPFBCNLFC()
	{
		AHNIHDNIIDH?.MHEEICBDOEE();
		HEPNGAECPKJ(IDJOLHPECMD: true);
		GCNNLBBJMOF = false;
		AEGMIAHGHCG();
		AEHEKFDGHAJ.FGCPFBCNLFC();
		Singleton<FHBNACNALEO>.Instance.JJNBKAACNCA();
	}

	[CompilerGenerated]
	private void AGLENIOOBCI(GameObject PJIBLJBPEAO)
	{
		EKEJDHNFFOO = BBODEAOMNAN.Selfie;
		LBLMJEPAOFD();
	}

	private unsafe void PEFEECLIDJG()
	{
		NLHEFBAELJH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		HILCJOFGADC.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			KNBGMMPIOMB();
		});
		JDEPFBBEFAN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			EKEJDHNFFOO = BBODEAOMNAN.Camera;
			LBLMJEPAOFD();
		});
		JFJDOCLJBFF.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			EKEJDHNFFOO = BBODEAOMNAN.Commander;
			LBLMJEPAOFD();
		});
		AHPBAFNCAKI.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			EKEJDHNFFOO = BBODEAOMNAN.Selfie;
			LBLMJEPAOFD();
		});
		ButtonEventTriggerListener.GMBACJEEACH(GBPJHNMCLBN).onDown = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(GBPJHNMCLBN).onUp = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: false);
		};
		ButtonEventTriggerListener.GMBACJEEACH(DBNLMEACOAH).onDown = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(DBNLMEACOAH).onUp = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: false);
		};
		ButtonEventTriggerListener.GMBACJEEACH(IPONACADLBH).onDown = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(IPONACADLBH).onUp = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: true, PHMPAFCIINF: false);
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onDown = (GameObject go) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MEHLCIPMCIJ(JJGCJDLBELD: false, PHMPAFCIINF: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onUp = (GameObject go) =>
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
			/*Error near IL_0003: Unknown opcode: 0xED*/;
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
			/*Error near IL_0003: Unknown opcode: 0xED*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GAOCDPJLMLH).onClick = (GameObject NAPOICNDPCB) =>
		{
			LDMOMBNPBFJ();
		};
		OONEBGHJFBO.onValueChanged.AddListener(MPOFLLCPOJM);
		OONEBGHJFBO.value = (HFICFKDJCBG - ONMMNMCEFKA) / (JJMIKFBGCBC - ONMMNMCEFKA);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.KEMFOPGPKEL(HFICFKDJCBG);
	}

	public IACAOJFHMCF MGOHKNMMNDN()
	{
		return IEHJGDFOIFB;
	}

	protected override void FALCDMCOLAO()
	{
		COHEKJIAPEH.NIJCKENBIHJ();
		FGCPFBCNLFC();
		base.FALCDMCOLAO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.MADONAHIFDM(IDJOLHPECMD: true);
		AEHEKFDGHAJ.ODMMMGHDCGH = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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
		IKGLLJOOFOD();
		COKBNDEABHA();
		MCEJOMCHEND();
		EFIFFOJIEOO();
	}

	private void DLAMDBGNDGO()
	{
		if (AHNIHDNIIDH != null && AHNIHDNIIDH.CLBCBMHCDLA)
		{
			AHNIHDNIIDH.NNHIIEKMBGE(null);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private void INHOPAOLGMH(GameObject NAPOICNDPCB)
	{
		LDMOMBNPBFJ();
	}

	[CompilerGenerated]
	private void DAHONKGBAAL(GameObject PJIBLJBPEAO)
	{
		AEEGJKJMPMJ();
	}

	private void COKBNDEABHA()
	{
		if (AEHEKFDGHAJ.GKJMJEHIGOB)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ().transform;
			Vector3 rhs = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform.position - transform.position;
			rhs.y = 0f;
			rhs.Normalize();
			Vector3 forward = transform.forward;
			forward.y = 0f;
			forward.Normalize();
			float num = Vector3.Dot(forward, rhs);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PGCDLCCLEJP(num >= KLKFDOIGEPM);
		}
	}
}
