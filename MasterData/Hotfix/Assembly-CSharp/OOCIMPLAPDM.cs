using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOCIMPLAPDM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA LIKMPCPKANB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MKMMNKBBIED;

	private Button GDAFPBPJKPG;

	private Image JLAOPHIJGLJ;

	private Text OICNKDAPIOK;

	private Image NIHLPKOBICD;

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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MKMMNKBBIED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TipTime");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		OICNKDAPIOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunTalk");
		NIHLPKOBICD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarLine");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
		IEBNHDHNMMN();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyMainPanelBlackBg, 0u, null);
		base.FALCDMCOLAO();
	}

	public OOCIMPLAPDM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	[CompilerGenerated]
	private void JKJBPCKDIHN(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		OBBAHOMKLNP();
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
			OBBAHOMKLNP();
		};
	}

	[CompilerGenerated]
	private void BOKNBHEAPIE(object BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
		LIKMPCPKANB?.OFCHJEBIIKP();
		LIKMPCPKANB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object objNext) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyMainPanelBlackBg, 0u, null);
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyMainPanelBlackBg, 1u, null);
		LIKMPCPKANB?.OFCHJEBIIKP();
		LIKMPCPKANB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPNAMLNEDMJ) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
			LIKMPCPKANB?.OFCHJEBIIKP();
			LIKMPCPKANB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object objNext) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyMainPanelBlackBg, 0u, null);
			});
		});
	}

	private void IEBNHDHNMMN()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AGCBHDIAJLG);
		if (dataById != null)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.OKKOOLHAJIJ);
			if (dataById2 != null)
			{
				Sprite sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + dataById2.CLPIBAHMDDP);
				JLAOPHIJGLJ.sprite = sprite;
				NIHLPKOBICD.sprite = sprite;
			}
		}
		if (MKMMNKBBIED != null && MKMMNKBBIED.transform != null && MKMMNKBBIED.transform.parent != null)
		{
			MKMMNKBBIED.transform.parent.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BKFJPIPEFNE() != 0);
		}
		string arg = NJLJGIPKOMP.GALPPFGJDPA(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BKFJPIPEFNE());
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BKFJPIPEFNE() > MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CMMPIOAIOKE)
		{
			arg = NJLJGIPKOMP.GALPPFGJDPA(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CMMPIOAIOKE);
		}
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800604), dataById.NKJEENJHGMG.EFBNCCHMFCE, arg);
		MKMMNKBBIED.text = text;
		IFDEINKBFDD dataById3 = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AGCBHDIAJLG);
		if (dataById3 != null)
		{
			OICNKDAPIOK.text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.BBNMFHLOONG);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
