using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCNHCLENAKF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum JJCEHMGKPAD
	{
		Normal = 1,
		WaitSave = 2,
		WaitSaveOutOfLobby = 102
	}

	public struct GOMHPELPKNL
	{
		public JJCEHMGKPAD NCKJEFLCKJB;

		public ELCLECKEIGP.JNGBJHABHNP FLGFNLOGMDP;

		public ulong ENCPFIOCOPG;

		public uint IDCDOBMGOKG;
	}

	[CompilerGenerated]
	private sealed class OJJODELMENC
	{
		public Action callback;

		internal void GBHFMBEIAOL()
		{
			callback?.Invoke();
		}

		public OJJODELMENC()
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

	private uint ACJCNAEDBAE;

	private JJCEHMGKPAD NCKJEFLCKJB;

	private uint LPCDOKHNLDE;

	private ELCLECKEIGP.JNGBJHABHNP FLGFNLOGMDP;

	private ulong ENCPFIOCOPG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController IEIEJDFFMJJ;

	private RectTransform AEJKHIPKDNJ;

	private Button DEEJPFFHCOL;

	private Button CLGCPGOHAND;

	private Text MDPHBEDHNFI;

	public uint IDCDOBMGOKG
	{
		get
		{
			if (ACJCNAEDBAE == 0)
			{
				return MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager?.EEIEEAHLPLH ?? 0;
			}
			return ACJCNAEDBAE;
		}
	}

	private void EAIELJDFLDI()
	{
		MLMKNPCIAIB(BEPKGMHGKDF.OnSchemeOverwriteSuccess, OGBCPPMIELD);
		MLMKNPCIAIB(BEPKGMHGKDF.OnSchemeSwitchSuccess, DNCPHOJLBOC);
		MLMKNPCIAIB(BEPKGMHGKDF.OnSchemeSetNormalType, ICNDBBOGICM);
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		CLGCPGOHAND.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MPELPFMBEJB();
		});
		DEEJPFFHCOL.HNHNMLLJGOI(GIPOBFPLFOO);
		IEIEJDFFMJJ.FNDPOPNPFMI = KFPHNKPNIPP;
		IEIEJDFFMJJ.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NFANCKAAEDC();
		if (IDCDOBMGOKG != 0)
		{
			Singleton<ELCLECKEIGP>.Instance.BLOMLJENLGB(IDCDOBMGOKG, BLNADMDHGNK);
		}
	}

	private void GIPOBFPLFOO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyProjectImportDialog, new GIDAIDHJBFI.HNPEPKHMHAM
		{
			FEFPCADDDLG = GIDAIDHJBFI.DHNFLFDAMDG.Import,
			OLKOANJKMOK = true
		});
	}

	public HCNHCLENAKF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NCKJEFLCKJB = JJCEHMGKPAD.Normal;
		FLGFNLOGMDP = null;
		ENCPFIOCOPG = 0uL;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GOMHPELPKNL gOMHPELPKNL)
		{
			NCKJEFLCKJB = gOMHPELPKNL.NCKJEFLCKJB;
			FLGFNLOGMDP = gOMHPELPKNL.FLGFNLOGMDP;
			ENCPFIOCOPG = gOMHPELPKNL.ENCPFIOCOPG;
			ACJCNAEDBAE = gOMHPELPKNL.IDCDOBMGOKG;
		}
	}

	[CompilerGenerated]
	private void HCPJEKKMECI(GameObject PJIBLJBPEAO)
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

	public static string OMLLCFBMKPC()
	{
		return "ShowSchemesUserAgreement_" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
	}

	private void ONJDLHMKPFB()
	{
		if (LobbyHelper.CPNLJKGNMAK() && IDCDOBMGOKG != 0)
		{
			Singleton<JAFOLEPKFME>.Instance.JIMDLBGOBOB(IDCDOBMGOKG);
			Singleton<JAFOLEPKFME>.Instance.AGBCJFGLIMO(IDCDOBMGOKG);
			Singleton<JAFOLEPKFME>.Instance.BNFBNGILFME(IDCDOBMGOKG);
		}
	}

	private void DNCPHOJLBOC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OBBAHOMKLNP();
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(810140));
	}

	public static bool IECHOJDEEBN()
	{
		string attr = OMLLCFBMKPC();
		bool result = false;
		if (GameSettingConfig.HasKey(attr))
		{
			result = GameSettingConfig.GetBool(attr);
		}
		return result;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		(FJBGLHBOJJI.DMLAAAJAFLL as IHFPFNHCGIJ)?.PFCMEJCNCJO(JFDBEBMJNEE, IDCDOBMGOKG, NCKJEFLCKJB, FLGFNLOGMDP, ENCPFIOCOPG);
	}

	private void NFANCKAAEDC()
	{
		if (!IECHOJDEEBN())
		{
			MPELPFMBEJB(() =>
			{
				GameSettingConfig.SetBool(OMLLCFBMKPC(), value: true);
			});
		}
	}

	private void BLNADMDHGNK()
	{
		IEIEJDFFMJJ.NDHGHLJMJKB = (int)LKPKEOCIFAI.IHMIGPPBMCB.GLFKNOHFIJN;
		IEIEJDFFMJJ.OOBMAFNFHCM();
		AEJKHIPKDNJ.KJKHOEOBEPE(NCKJEFLCKJB == JJCEHMGKPAD.Normal);
	}

	private void OGBCPPMIELD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BLNADMDHGNK();
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(810149));
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		IHFPFNHCGIJ iMBDBDFDNLH = new IHFPFNHCGIJ(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void DAPFIPFEJFC(GameObject PJIBLJBPEAO)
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
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IEIEJDFFMJJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpProjectList");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		DEEJPFFHCOL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Import");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	[CompilerGenerated]
	private void POIFHCPCIOL(GameObject PJIBLJBPEAO)
	{
		MPELPFMBEJB();
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BLNADMDHGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (IDCDOBMGOKG != 0)
		{
			MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(810175, ELCLECKEIGP.DIMCCCJKNLM(IDCDOBMGOKG)));
		}
		else
		{
			MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(810113));
		}
		AIDJOGOGLEH();
		ONJDLHMKPFB();
		EAIELJDFLDI();
		BLNADMDHGNK();
		MLMKNPCIAIB(42500u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			BLNADMDHGNK();
		});
	}

	private void MPELPFMBEJB(Action JJKNCOLEFOO = null)
	{
		OJJODELMENC CS_0024_003C_003E8__locals2 = new OJJODELMENC();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		int iPHIGCPAMGO = 802238;
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			iPHIGCPAMGO = 802249;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditProjectAgreementDialog, new BJMPNDLOEEC.DIMKBJHJAPF
		{
			GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(802237),
			NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO),
			ENGADFKMDHK = () =>
			{
				CS_0024_003C_003E8__locals2.callback?.Invoke();
			}
		});
	}

	private void AIDJOGOGLEH()
	{
	}

	private void ICNDBBOGICM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (NCKJEFLCKJB == JJCEHMGKPAD.WaitSave)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyProjectImportDialog);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditProjectManagementDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						_ = 6;
						/*Error near IL_0001: Unknown opcode: 0xE5*/;
					});
				});
			});
		}
		else if (NCKJEFLCKJB == JJCEHMGKPAD.WaitSaveOutOfLobby)
		{
			OBBAHOMKLNP();
		}
		else
		{
			BLNADMDHGNK();
		}
	}
}
