using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOIKALGEJJG
{
	[CompilerGenerated]
	private sealed class CKOBJENOMED
	{
		public Action<int, GOIKALGEJJG> onClick;

		public int index;

		public GOIKALGEJJG _003C_003E4__this;

		public CKOBJENOMED()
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

		internal void IONALCKIEOG(GameObject go)
		{
			if (onClick != null)
			{
				onClick.OIGDDKFNLFK(index, _003C_003E4__this);
			}
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image CKGMOEGALKN;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text DCMBJCNLOPN;

	private GFButton FFMKONOGMHJ;

	private Image HJJFKAAPBBD;

	private CanvasGroup HJIMJMKOGDP;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		HJIMJMKOGDP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpSel");
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void DFIDBCJBPLO(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public GOIKALGEJJG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BPEABJHNNOE.JFHELBAHNIM(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint JDIOPLGDMBD, Action<int, GOIKALGEJJG> FAPMMFAGJFE)
	{
		CKOBJENOMED CS_0024_003C_003E8__locals7 = new CKOBJENOMED();
		CS_0024_003C_003E8__locals7.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals7.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals7.onClick != null)
			{
				CS_0024_003C_003E8__locals7.onClick.OIGDDKFNLFK(CS_0024_003C_003E8__locals7.index, CS_0024_003C_003E8__locals7._003C_003E4__this);
			}
		});
		AACNJJHLDHM aACNJJHLDHM = null;
		aACNJJHLDHM = LKPKEOCIFAI.DLFKBKIOHNE.GetDataById(JDIOPLGDMBD);
		if (aACNJJHLDHM == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("找不到IngameBuff数据，buffId：" + JDIOPLGDMBD);
			return;
		}
		HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(aACNJJHLDHM.OCHPJOOGPJG);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("找不到关联Buff数据，buffId：" + JDIOPLGDMBD);
			return;
		}
		if (Singleton<CKLDCNIBFAG>.Instance.ABLMAHPEOOL)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(aACNJJHLDHM.LOFOELMBDBM) + " " + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410185), dataById.JJDBINEHHEK);
		}
		else
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(aACNJJHLDHM.LOFOELMBDBM);
		}
		DCMBJCNLOPN.text = JPKBLHJDOAI.MEKONCAOKFG(aACNJJHLDHM.CKDEHPPKOEB);
		CKGMOEGALKN.sprite = APCFNMEIDEM.IIJIOGDLGDF(aACNJJHLDHM.HJANMMINPGN);
		DFIDBCJBPLO(GFDABLKFBKG: false);
	}
}
