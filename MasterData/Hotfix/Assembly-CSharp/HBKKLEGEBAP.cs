using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBKKLEGEBAP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AOCNCHBALPK NOJHBDKOLMG;

	private INFPEFNEJMB NAHEPDAHGII;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text MDPHBEDHNFI;

	private Text HKBFFCPCLEB;

	private Text GMKMFJMJLDD;

	private Button GDAFPBPJKPG;

	private RectTransform GKBIENKCDPM;

	private Image AGMHGHKDCEM;

	public HBKKLEGEBAP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NOJHBDKOLMG = BLBAOLKJKLI.CEGOMBCLFEM as AOCNCHBALPK;
		NAHEPDAHGII = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(NOJHBDKOLMG.EKOGLCCPAPK);
	}

	private void GIMMPEFFKPK()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
			{
				Singleton<ELCLECKEIGP>.Instance.GNDDAICCFHE();
				return;
			}
			foreach (KGMCKCGNLHH value in Singleton<ELCLECKEIGP>.Instance.EKENMLGLFNJ.Values)
			{
				if (value.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable || value.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
				{
					Singleton<ELCLECKEIGP>.Instance.LGCCABJJNCP(value);
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeUpdate, null, null);
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			Singleton<BNCAOIBMLMO>.Instance.IBPILFIILPL();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GIMMPEFFKPK();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GKBIENKCDPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPosition");
		AGMHGHKDCEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLogo");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LDIMAGLOLCN.text = NAHEPDAHGII.NAHEPDAHGII.LOFOELMBDBM.EFBNCCHMFCE;
		MDPHBEDHNFI.text = NOJHBDKOLMG.LFCEIDHJLBJ.IAIJNOLCJLE.EFBNCCHMFCE;
		HKBFFCPCLEB.text = NOJHBDKOLMG.LFCEIDHJLBJ.BCMOKBGFIMO.EFBNCCHMFCE;
		KGMCKCGNLHH value = NOJHBDKOLMG.NCMEIHFIDKA.FirstOrDefault((KeyValuePair<uint, KGMCKCGNLHH> p) => p.Value.NFPHIGDBHBG).Value;
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(value?.CNLMPCFIHMD?.FDDMBOMMIPI ?? 101);
		GMKMFJMJLDD.text = dataById.NAIMIILIFKG.EFBNCCHMFCE;
	}
}
