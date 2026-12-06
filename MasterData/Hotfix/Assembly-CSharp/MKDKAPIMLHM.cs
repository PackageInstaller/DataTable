using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MKDKAPIMLHM
{
	[CompilerGenerated]
	private sealed class EIBAEDAKFPA
	{
		public uint roomId;

		public MKDKAPIMLHM _003C_003E4__this;

		public Action _003C_003E9__3;

		internal void IKKFEFEIOMB()
		{
			_003C_003E4__this.PBBCDLHPMOP();
		}

		internal void HEHCNCBBODP(object confirm)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(roomId, FHLHNHNONFG: true, () =>
			{
				_003C_003E4__this.PBBCDLHPMOP();
			});
		}

		public EIBAEDAKFPA()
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

	private List<uint> OJNMHFANOKH = new List<uint>();

	private DKBGHNBCOHI CEMENNFDPEP;

	private uint DHDKPCMOLND;

	private PANJFFLBDGH MNIGCKGJBEB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController NDOPDHJIMMC;

	private Image FOBCCEGPHCE;

	private Text MDPHBEDHNFI;

	private Button EKLHLCICAGO;

	public MKDKAPIMLHM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OJNMHFANOKH = Singleton<ELCLECKEIGP>.Instance.HKNJFEGIPKO();
		NDOPDHJIMMC.PLPAJEHLGFB = LONFKADMIAH;
		NDOPDHJIMMC.FNDPOPNPFMI = GKLOCCJHCMN;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = BNLBBLFPHLD;
		NDOPDHJIMMC.NDHGHLJMJKB = OJNMHFANOKH.Count;
		if (OJNMHFANOKH.Count > 0)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPNAMLNEDMJ) =>
			{
				FPHNHJEJKHL(0, OJNMHFANOKH.get_Item(0));
			});
		}
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as DKBGHNBCOHI).PKBKGFGNFBL(JFDBEBMJNEE, OJNMHFANOKH.get_Item(JFDBEBMJNEE), FPHNHJEJKHL);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PCJBBBLLILO()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < OJNMHFANOKH.Count; i++)
		{
			if (!Singleton<ELCLECKEIGP>.Instance.OCBPMJEENAK(OJNMHFANOKH.get_Item(i)))
			{
				list.Add(OJNMHFANOKH.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyBirthday, list, (int code) =>
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Care");
			});
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(object BPNAMLNEDMJ)
	{
		FPHNHJEJKHL(0, OJNMHFANOKH.get_Item(0));
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		DKBGHNBCOHI iMBDBDFDNLH = new DKBGHNBCOHI(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDOPDHJIMMC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mLoopGridView_TabList");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
	}

	private void FPHNHJEJKHL(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		if (CEMENNFDPEP != null)
		{
			CEMENNFDPEP.AMMIGFJMANB(NMBFAHLNFFF: true);
		}
		DHDKPCMOLND = IHCHOJFOAAJ;
		CEMENNFDPEP = NDOPDHJIMMC.LKJODPPBHEN(JFDBEBMJNEE).DMLAAAJAFLL as DKBGHNBCOHI;
		CEMENNFDPEP.AMMIGFJMANB(NMBFAHLNFFF: false);
		if (OJNMHFANOKH.Count != 1)
		{
			CEMENNFDPEP.ANBLLJCOING(IDJOLHPECMD: false);
			if (!Singleton<ELCLECKEIGP>.Instance.OCBPMJEENAK(IHCHOJFOAAJ))
			{
				Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyBirthday, new List<uint> { IHCHOJFOAAJ }, (int code) =>
				{
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Care");
				});
			}
		}
		Singleton<ELCLECKEIGP>.Instance.MHKGCEFMEIE(IHCHOJFOAAJ);
		MNIGCKGJBEB = LKPKEOCIFAI.JIPBKELBMME.GetDataById(IHCHOJFOAAJ);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.GLBNBOMAKCG(MNIGCKGJBEB.FGKOBABLIJG);
		MDPHBEDHNFI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802902), MNIGCKGJBEB.EKCNEEEADNC);
	}

	private void PBBCDLHPMOP()
	{
		Singleton<ELCLECKEIGP>.Instance.GEPCCHJCDKG(MNIGCKGJBEB.IOEOPLEFHBJ, NPCPLEDHJPN: true, null, DHDKPCMOLND);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f);
	}

	private void BNLBBLFPHLD(GameObject PJIBLJBPEAO)
	{
		EIBAEDAKFPA CS_0024_003C_003E8__locals6 = new EIBAEDAKFPA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (OJNMHFANOKH.Count == 1)
		{
			CEMENNFDPEP.ANBLLJCOING(IDJOLHPECMD: false);
			if (!Singleton<ELCLECKEIGP>.Instance.OCBPMJEENAK(DHDKPCMOLND))
			{
				Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyBirthday, new List<uint> { DHDKPCMOLND }, (int code) =>
				{
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Care");
				});
			}
		}
		CS_0024_003C_003E8__locals6.roomId = 101u;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != CS_0024_003C_003E8__locals6.roomId)
		{
			LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(CS_0024_003C_003E8__locals6.roomId);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(802904), null, (object confirm) =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(CS_0024_003C_003E8__locals6.roomId, FHLHNHNONFG: true, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.PBBCDLHPMOP();
				});
			}, (object cancel) =>
			{
			});
		}
		else
		{
			PBBCDLHPMOP();
		}
	}

	public void IPPHGLHMOEI()
	{
	}
}
