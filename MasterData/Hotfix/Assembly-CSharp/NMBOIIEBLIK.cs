using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMBOIIEBLIK
{
	private LuaBindingNew CHGDHFKLIFB;

	public readonly GameObject LLJMDMEOLKJ;

	public readonly Transform PPJGFEAOAKE;

	public readonly Transform IIHMKDNGOAA;

	public readonly Button PHINPJBEJAI;

	public readonly Text NPEOMKOAPBN;

	public readonly Text FNLFMPNGCNA;

	public readonly Image ODPIFFOKEJB;

	public readonly Text GPEIOKAKBEO;

	public readonly Text JOCGKDFDFIG;

	public readonly Image FPGCKLKHHLP;

	public readonly Text NIFJCKKLDEH;

	public readonly Button IAKFJAGDLNL;

	public readonly Transform DDOIDNGALOF;

	public readonly Button LNMEDHIKHAB;

	public readonly Button MOFBHNALGKM;

	public readonly Transform CKGGLKHLEJL;

	public readonly Text OILNBJOFAML;

	public readonly SmoothMask GKBBJKFGEFN;

	public readonly Transform MKNMHKPICKP;

	public void GCOIBHGFMOC()
	{
	}

	public NMBOIIEBLIK(Transform KMJIHGABOMM)
	{
		PPJGFEAOAKE = KMJIHGABOMM;
		LLJMDMEOLKJ = KMJIHGABOMM.gameObject;
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		IIHMKDNGOAA = KMJIHGABOMM.Find("Root");
		PHINPJBEJAI = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("BtnSetting") as Transform);
		OILNBJOFAML = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("DarkCountTime") as Transform);
		GKBBJKFGEFN = BJELBPNBMGF.HFDJAMHIMAA<SmoothMask>(CHGDHFKLIFB.JOKJKBCBJAG("DarkCountSm") as Transform);
		NPEOMKOAPBN = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("CountDownTxt") as Transform);
		FNLFMPNGCNA = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("OurNameTxt") as Transform);
		JOCGKDFDFIG = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("RivalNameTxt") as Transform);
		GPEIOKAKBEO = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("OurLvTxt") as Transform);
		NIFJCKKLDEH = BJELBPNBMGF.HFDJAMHIMAA<Text>(CHGDHFKLIFB.JOKJKBCBJAG("RivalLvTxt") as Transform);
		ODPIFFOKEJB = BJELBPNBMGF.HFDJAMHIMAA<Image>(CHGDHFKLIFB.JOKJKBCBJAG("OurImg") as Transform);
		FPGCKLKHHLP = BJELBPNBMGF.HFDJAMHIMAA<Image>(CHGDHFKLIFB.JOKJKBCBJAG("RivalImg") as Transform);
		IAKFJAGDLNL = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("StartBattleBtn") as Transform);
		DDOIDNGALOF = CHGDHFKLIFB.JOKJKBCBJAG("CardsTrans") as Transform;
		LNMEDHIKHAB = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("LeftCameraBtn") as Transform);
		MOFBHNALGKM = MHCKECCEIAH.LAHMENLJLNI(CHGDHFKLIFB.JOKJKBCBJAG("RightCameraBtn") as Transform);
		CKGGLKHLEJL = CHGDHFKLIFB.JOKJKBCBJAG("HPBarTrans") as Transform;
		MKNMHKPICKP = CHGDHFKLIFB.JOKJKBCBJAG("RoleInfoTrans") as Transform;
	}
}
