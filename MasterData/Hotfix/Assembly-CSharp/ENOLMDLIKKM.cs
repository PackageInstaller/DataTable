using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ENOLMDLIKKM : ADFMKEAFHMJ
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text AEAEMNGPIFA;

	private Text NMKAEOOJCOO;

	private Text PEJFJCDLECH;

	private Text DLDEMHMKPKI;

	private GFButton NAOJIKOGCMD;

	private GFButton KGEOMFFGCLN;

	private Button ACEIMHCGOLO;

	private Button PJNDKEIMJAM;

	private Button FPICBCPEFDD;

	private Button NLHEFBAELJH;

	private Image JLNFBKDFJEN;

	private Image IBBMCPMDBPK;

	private RectTransform IDIIJDPIMGM;

	private RectTransform PKDOLLMAFDL;

	private RectTransform PLHIHPLCNED;

	private RectTransform NGGFJBAHEKK;

	private RectTransform JCCJNMLICOC;

	private RectTransform AGJABOCMCOD;

	private RectTransform GGLFEBDBFON;

	private RectTransform LCDNMHPLGEL;

	private Animator KNLOEPNJDIK;

	private GFButton PNHKJBMNNOI;

	private Animator FMHLPDMDAON;

	private RectTransform FNDKCMOADND;

	[CompilerGenerated]
	private void BDAOOBMDPAI(GameObject PJIBLJBPEAO)
	{
		CFHIPHDPNFF(25001u);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, 25001u, out var _, out var _))
		{
			uint num = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
			if (num != 0)
			{
				INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(num);
				if (iNFPEFNEJMB != null && iNFPEFNEJMB.DNGDKJONIMN())
				{
					FMHLPDMDAON.SetInteger("Switch", 2);
				}
				else if (!LobbyHelper.JJCNPPPLHIE())
				{
					FMHLPDMDAON.SetInteger("Switch", 0);
				}
				else
				{
					FMHLPDMDAON.SetInteger("Switch", 1);
				}
			}
			else
			{
				FMHLPDMDAON.SetInteger("Switch", 0);
			}
		}
		else
		{
			FMHLPDMDAON.SetInteger("Switch", 2);
		}
	}

	protected override void JMIMJLGFKGJ(bool FBKEOCOJAHL = true)
	{
		base.JMIMJLGFKGJ(FBKEOCOJAHL);
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(KDABBICNPDJ, 25001u);
		FNDKCMOADND.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public ENOLMDLIKKM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0005: Unknown opcode: 0xE4*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		NMKAEOOJCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Countdown");
		PEJFJCDLECH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoreNum1");
		DLDEMHMKPKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoreNum2");
		NAOJIKOGCMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Target");
		KGEOMFFGCLN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Store");
		ACEIMHCGOLO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Game1");
		PJNDKEIMJAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Game2");
		FPICBCPEFDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Game3");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		JLNFBKDFJEN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StoreIcon1");
		IBBMCPMDBPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StoreIcon2");
		IDIIJDPIMGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum1");
		PKDOLLMAFDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum2");
		PLHIHPLCNED = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TargetRedPoint");
		NGGFJBAHEKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StoreRedPoint");
		JCCJNMLICOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge1");
		AGJABOCMCOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge2");
		GGLFEBDBFON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chapter1");
		LCDNMHPLGEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chapter2");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PNHKJBMNNOI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Party");
		FMHLPDMDAON = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Party");
		FNDKCMOADND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransReddot_Party");
	}

	public override void CEFDMAEDFGN()
	{
		HMFDPAGOLHP(PAOHBBIKMBI.StoryChallenge, JCCJNMLICOC.transform);
		HMFDPAGOLHP(PAOHBBIKMBI.Story, GGLFEBDBFON.transform, 274620, FPDBHCDBCEH: false, 274621);
		HMFDPAGOLHP(PAOHBBIKMBI.StoryChallenge_2, AGJABOCMCOD.transform);
		HMFDPAGOLHP(PAOHBBIKMBI.Story_2, LCDNMHPLGEL.transform, 274620, FPDBHCDBCEH: false, 274621);
		HMFDPAGOLHP(PAOHBBIKMBI.KittyCafe2, ACEIMHCGOLO.transform);
		HMFDPAGOLHP(PAOHBBIKMBI.Audition, PJNDKEIMJAM.transform);
		HMFDPAGOLHP(PAOHBBIKMBI.ShootSpace, FPICBCPEFDD.transform);
		ButtonEventTriggerListener.GMBACJEEACH(PNHKJBMNNOI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CFHIPHDPNFF(25001u);
		};
	}

	protected override void FAGHHFMMNLH()
	{
		CABFAEFNFJI();
		base.FAGHHFMMNLH();
	}
}
