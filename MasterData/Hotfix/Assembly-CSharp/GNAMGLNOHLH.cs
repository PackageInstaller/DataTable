using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNAMGLNOHLH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private long JPIDJJEIBGM;

	private Dictionary<uint, ODMGHJLOOHH> DHHMMJACFJM;

	private ODMGHJLOOHH MAHPKDMBJEI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Text BENCIODCELI;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private Animator KNLOEPNJDIK;

	private RectTransform CNHDPMBDCHH;

	private RectTransform HFGHFMJGDEH;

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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PFBMCKCIJAH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PFBMCKCIJAH;
	}

	private void MEMBGPBNPNG()
	{
		MAHPKDMBJEI?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		foreach (KeyValuePair<uint, ODMGHJLOOHH> item in DHHMMJACFJM)
		{
			bool flag = item.Key == JPIDJJEIBGM;
			item.Value.OCJHPGDFPFE(flag);
			if (flag)
			{
				MAHPKDMBJEI = item.Value;
			}
		}
	}

	private void PFBMCKCIJAH(GameObject PJIBLJBPEAO)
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

	public GNAMGLNOHLH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		JPIDJJEIBGM = (long)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MEMBGPBNPNG();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		OBAEEDGCHHA();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OBAEEDGCHHA()
	{
		if (DHHMMJACFJM == null)
		{
			DHHMMJACFJM = new Dictionary<uint, ODMGHJLOOHH>();
			for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
			{
				NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
				Transform iIHMKDNGOAA = ((HFGHFMJGDEH.childCount <= i) ? Object.Instantiate(CNHDPMBDCHH, HFGHFMJGDEH) : HFGHFMJGDEH.GetChild(i));
				ODMGHJLOOHH oDMGHJLOOHH = new ODMGHJLOOHH(iIHMKDNGOAA);
				oDMGHJLOOHH.MOIOEJPEKHF(nJEACMNLNFB);
				DHHMMJACFJM.Add(nJEACMNLNFB.IHCHOJFOAAJ, oDMGHJLOOHH);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CNHDPMBDCHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Duty1");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
