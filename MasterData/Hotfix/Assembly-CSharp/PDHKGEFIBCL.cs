using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDHKGEFIBCL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CDAMADIEJLL
	{
		public EOICOPLMKAL JEFBDLHBEME;

		public Action FLENMJFHPKK;

		public CDAMADIEJLL()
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

		public CDAMADIEJLL(EOICOPLMKAL BGPFNGIMGCP)
		{
			JEFBDLHBEME = BGPFNGIMGCP;
		}
	}

	private EOICOPLMKAL BHADJBBLBDL;

	private Action ANJOHJCAHBJ;

	private HOOKCBGHHLC NGJLNIHCBPN;

	private AJKNCHEJGEA EMHNILLNEAL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private Component IKFADAIFPPE;

	private Text FOKODGMLCLC;

	private Text LNEGNJHHKNM;

	private Image NCBGLPENGNA;

	private Animator KNLOEPNJDIK;

	private void GMEOKAOBHFG()
	{
		if (NGJLNIHCBPN != null)
		{
			DCLHIBHKHKB.text = NGJLNIHCBPN.LOFOELMBDBM.EFBNCCHMFCE;
			FOKODGMLCLC.text = (NGJLNIHCBPN.JJDBINEHHEK - 1).ToString();
			LNEGNJHHKNM.text = NGJLNIHCBPN.JJDBINEHHEK.ToString();
			NCBGLPENGNA.sprite = APCFNMEIDEM.CJBCCEIKJMB(NGJLNIHCBPN.HJANMMINPGN, 0u);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IKFADAIFPPE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Stage");
		FOKODGMLCLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mLevelText_Now");
		LNEGNJHHKNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mLevelText_Soon");
		NCBGLPENGNA = EBPOFLJGDIC.GMBACJEEACH<Image>("mSkill_Icon");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NGJLNIHCBPN = null;
		float pBJNMIALFIJ = CPCHHGOFGPK.CPEEOCNICLP(KNLOEPNJDIK, "FadeIn");
		EMHNILLNEAL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
		{
			FAPICEEJJGF();
		});
		uint num = BHADJBBLBDL.DHANAGEHHOM.GEHDGIPELJC + 1;
		uint num2 = BHADJBBLBDL.MFEDIPDEJIO * 100 + num;
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num2);
		uint CMIJCFHPPEM = ((dataById.DOBLPHAOLEE.Count > 0) ? dataById.DOBLPHAOLEE[0] : 0u);
		BKNGDPLPPCJ.LNNEDFDMFJH(BHADJBBLBDL, num, ref CMIJCFHPPEM);
		for (int num3 = 0; num3 < BHADJBBLBDL.OLMGEKNINHE.Count; num3++)
		{
			if (Mathf.Approximately(Mathf.Ceil((float)BHADJBBLBDL.OLMGEKNINHE.get_Item(num3) / 100f), Mathf.Ceil((float)CMIJCFHPPEM / 100f)))
			{
				NGJLNIHCBPN = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(BHADJBBLBDL.OLMGEKNINHE.get_Item(num3));
				GMEOKAOBHFG();
				return;
			}
		}
		if (BKNGDPLPPCJ.EPACCFGHBMA(num2))
		{
			for (int num4 = 0; num4 < BHADJBBLBDL.IHIJPLFHJGK.Count; num4++)
			{
				if (Mathf.Approximately(Mathf.Ceil((float)BHADJBBLBDL.IHIJPLFHJGK.get_Item(num4) / 100f), Mathf.Ceil((float)CMIJCFHPPEM / 100f)))
				{
					NGJLNIHCBPN = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(BHADJBBLBDL.IHIJPLFHJGK.get_Item(num4));
					GMEOKAOBHFG();
					return;
				}
			}
		}
		GDAFPBPJKPG.interactable = false;
	}

	private void FAPICEEJJGF()
	{
		GDAFPBPJKPG.interactable = true;
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			NDEHOHOFJAI();
		};
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(object BPHHALPPCME)
	{
		FAPICEEJJGF();
	}

	public PDHKGEFIBCL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		CDAMADIEJLL cDAMADIEJLL = (CDAMADIEJLL)BLBAOLKJKLI.CEGOMBCLFEM;
		BHADJBBLBDL = cDAMADIEJLL.JEFBDLHBEME;
		ANJOHJCAHBJ = cDAMADIEJLL.FLENMJFHPKK;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NHJPAHAHKBO();
		EMHNILLNEAL?.OFCHJEBIIKP();
		EMHNILLNEAL = null;
	}

	private void NDEHOHOFJAI()
	{
		OBBAHOMKLNP();
		ANJOHJCAHBJ?.Invoke();
	}

	private void NHJPAHAHKBO()
	{
		GDAFPBPJKPG.interactable = false;
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = null;
	}

	[CompilerGenerated]
	private void BGICLMPNIJG(GameObject BPHHALPPCME)
	{
		NDEHOHOFJAI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		ANJOHJCAHBJ?.Invoke();
	}
}
