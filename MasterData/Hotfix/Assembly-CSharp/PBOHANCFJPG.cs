using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBOHANCFJPG
{
	[CompilerGenerated]
	private sealed class JNNLOBFLNPP
	{
		public Action callback;

		public JNNLOBFLNPP()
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

		internal void NKJLJJLOBEP(GameObject o)
		{
			callback?.Invoke();
		}
	}

	private Animator CKEKLHMHBFF;

	private uint LNELHJPOFHG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text CCCKGMCOKIN;

	private Text NILHFACAFPL;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform MAPPPADFFEB;

	private RectTransform LNPBCLBBDPO;

	private RectTransform PFFBJCGBJHG;

	private RectTransform HDNOCBKKKCH;

	private UIReplaceSkin HCBGMNHGDHO;

	private Image JLAOPHIJGLJ;

	private Image GBPKIOJKBPO;

	public PBOHANCFJPG(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "Main/Activity/WorldBoss");
		CDCNNFAABNH(0u);
		JPLCPOBMELG();
	}

	private void JLALGAFDJJN()
	{
		LNPBCLBBDPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		MAPPPADFFEB.KJKHOEOBEPE(JLDANEKNAAH: false);
		PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		BMFDDGNPPEC("");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CCCKGMCOKIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDeco");
		NILHFACAFPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TabTitle");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		MAPPPADFFEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge");
		LNPBCLBBDPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Support");
		PFFBJCGBJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_End");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCBGMNHGDHO = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_CommandCenterWorldBossItem");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	public void LIECKMJFODD(bool JMIBAFKJDJF)
	{
	}

	public void OGGCIBGBFGL(string OHDCDGHMLOG)
	{
		DCLHIBHKHKB.text = OHDCDGHMLOG;
	}

	public void BMFDDGNPPEC(string OHDCDGHMLOG)
	{
		NILHFACAFPL.text = OHDCDGHMLOG;
	}

	public void DHDDIAKBKOB(int BLBAOLKJKLI)
	{
		if (CKEKLHMHBFF == null)
		{
			CKEKLHMHBFF = FFMKONOGMHJ.GetComponent<Animator>();
		}
		if (CKEKLHMHBFF != null)
		{
			if (BLBAOLKJKLI == 1)
			{
				CKEKLHMHBFF.Play("FadeOut");
			}
			else
			{
				CKEKLHMHBFF.Play("FadeIn");
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CDCNNFAABNH(uint BBADBPKMNDA)
	{
		if (LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA, ignoreEmpty: true) == null)
		{
			JLALGAFDJJN();
			return;
		}
		GKJLPBCKBLK gKJLPBCKBLK = BNDNAEHHCIL.FBGJMJOALOO(BBADBPKMNDA);
		LNPBCLBBDPO.KJKHOEOBEPE(gKJLPBCKBLK == GKJLPBCKBLK.Prepare);
		MAPPPADFFEB.KJKHOEOBEPE(gKJLPBCKBLK == GKJLPBCKBLK.Battle);
		PFFBJCGBJHG.KJKHOEOBEPE(gKJLPBCKBLK == GKJLPBCKBLK.Result);
		switch (gKJLPBCKBLK)
		{
		case GKJLPBCKBLK.Prepare:
			BMFDDGNPPEC(HOMJKCMHFCE.OEFJKLGKDEC(570158));
			break;
		case GKJLPBCKBLK.Battle:
			BMFDDGNPPEC(HOMJKCMHFCE.OEFJKLGKDEC(570159));
			break;
		case GKJLPBCKBLK.Result:
			BMFDDGNPPEC(HOMJKCMHFCE.OEFJKLGKDEC(570160));
			break;
		default:
			BMFDDGNPPEC("");
			break;
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void GOFECCKNCBK(Action JJKNCOLEFOO)
	{
		JNNLOBFLNPP CS_0024_003C_003E8__locals2 = new JNNLOBFLNPP();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	private void JPLCPOBMELG()
	{
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, HCBGMNHGDHO);
		uint num = BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG);
		MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(num);
		if (dataById != null)
		{
			string[] array = dataById.HCACBJKHKPB.Split(';');
			if (array.Length >= 2)
			{
				string text = array[0];
				string text2 = array[1];
				GBPKIOJKBPO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/CommandCenter/" + text2);
				JLAOPHIJGLJ.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/CommandCenter/" + text);
			}
		}
	}
}
