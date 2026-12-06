using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBDJGIAEGHK
{
	[CompilerGenerated]
	private sealed class LBKPKBJLECJ
	{
		public Action callback;

		public LBKPKBJLECJ()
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

		internal void BKCCEEPOPLL(GameObject o)
		{
			callback();
		}
	}

	private LuaBindingNew GBHFPGOGBNO;

	private Transform BDPENFDOCPE;

	private Text GPBGLFCDLDF;

	private GFButton OOCJHDHMJIJ;

	private Animator IOLNINABNNA;

	private RectTransform KNCJIPJELIJ;

	private void GKDFENLFNNF(ulong CFPDINLKEEA, uint LLHOLOLDGHL = 0u, uint JPMACMEMCEM = 0u)
	{
		if (LLHOLOLDGHL == 0 && JPMACMEMCEM == 0)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
			{
				GPBGLFCDLDF.text = $"{CFPDINLKEEA} ({HOMJKCMHFCE.OEFJKLGKDEC(303)})";
			}
			else
			{
				GPBGLFCDLDF.text = $"{CFPDINLKEEA}";
			}
		}
		else if (LLHOLOLDGHL != 0)
		{
			GPBGLFCDLDF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399379), CFPDINLKEEA, $"{LLHOLOLDGHL}");
		}
		else if (JPMACMEMCEM != 0)
		{
			GPBGLFCDLDF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399378), CFPDINLKEEA, $"{JPMACMEMCEM}%");
		}
		else
		{
			GPBGLFCDLDF.text = "";
		}
	}

	public void NALMLFBHNBK()
	{
	}

	public void FNHOIPPPNIL(string LMNHOPMGFEA)
	{
		UIRedPointWatcher.FNHOIPPPNIL(KNCJIPJELIJ, LMNHOPMGFEA);
	}

	public void MPGEKFIBLGF()
	{
		bool flag = !Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH();
		int num = 0;
		if (flag)
		{
			GKDFENLFNNF(Singleton<DJPFBGFCPHG>.Instance.NDPMIDIMJLH());
			return;
		}
		List<KFJCEKBMONE> jNGECFFPOBL = Singleton<BGOLELMCJCK>.Instance.JNGECFFPOBL;
		for (int i = 0; i < jNGECFFPOBL.Count; i++)
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(jNGECFFPOBL.get_Item(i).JBGLLFEKJMH);
			if (fAKAOGGEFPN != null && fAKAOGGEFPN.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
			{
				num = i;
				break;
			}
		}
		uint lLHOLOLDGHL = (uint)(num + 1);
		GKDFENLFNNF(Singleton<DJPFBGFCPHG>.Instance.NDPMIDIMJLH(), lLHOLOLDGHL);
	}

	public void LNFKPABNIAK(FDILLEHIEAH GGELCJBEGHB)
	{
		if (GGELCJBEGHB.IILPPJKCLIO == 0)
		{
			GKDFENLFNNF(GGELCJBEGHB.FMGBEOFMIDM, 0u, GGELCJBEGHB.MCGNBCBJBIM);
		}
		else
		{
			GKDFENLFNNF(GGELCJBEGHB.FMGBEOFMIDM, GGELCJBEGHB.IILPPJKCLIO);
		}
	}

	public void BNIPLCDAOHK(bool MDGMOALONOI)
	{
		IOLNINABNNA?.SetBool("Unlock", MDGMOALONOI);
	}

	public DBDJGIAEGHK(Transform PPJGFEAOAKE, Action JJKNCOLEFOO)
	{
		LBKPKBJLECJ CS_0024_003C_003E8__locals2 = new LBKPKBJLECJ();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		base._002Ector();
		BDPENFDOCPE = PPJGFEAOAKE;
		JEILEMCBPCL();
		ButtonEventTriggerListener.GMBACJEEACH(OOCJHDHMJIJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback();
		};
	}

	private void JEILEMCBPCL()
	{
		GBHFPGOGBNO = BDPENFDOCPE.GetComponent<LuaBindingNew>();
		GPBGLFCDLDF = GBHFPGOGBNO.GMBACJEEACH<Text>("mText_Num");
		OOCJHDHMJIJ = GBHFPGOGBNO.GMBACJEEACH<GFButton>("mBtn_Root");
		IOLNINABNNA = GBHFPGOGBNO.GMBACJEEACH<Animator>("mAnimator_Root");
		IOLNINABNNA.keepAnimatorControllerStateOnDisable = true;
		KNCJIPJELIJ = GBHFPGOGBNO.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}
}
