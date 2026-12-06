using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPHBGFLBCMH
{
	[CompilerGenerated]
	private sealed class KINNLNPKMHP
	{
		public Action<PPHBGFLBCMH> onClick;

		public PPHBGFLBCMH _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.Invoke(_003C_003E4__this);
		}

		public KINNLNPKMHP()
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

	public OAOJAPKLNJB JPCDKDEOKMG;

	public uint DMNJEFGCLIP;

	public int COACHGFPJNP;

	public float JHGKLNAOMEG;

	public float CNJDFCDMMDJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private RectTransform ENMINDNPMPG;

	private RectTransform IMMJFLDAPLO;

	private Text JCBLFGPKLKL;

	private RectTransform OPMCAAFEACI;

	private Text INFDEOJJGED;

	private RectTransform GAJNMMIBOMI;

	private Image DMNCJAGECHH;

	private RectTransform CMKLGAFEKJI;

	private Image LMOJAIEHJMC;

	private Text GJDCICPAIFF;

	private GFButton FFMKONOGMHJ;

	private RectTransform MAPPKGKABIM;

	private Text DCLHIBHKHKB;

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void PKBKGFGNFBL(OAOJAPKLNJB DMLAAAJAFLL, int JFDBEBMJNEE, uint ADGAEJOCILH, Action<PPHBGFLBCMH> FAPMMFAGJFE)
	{
		KINNLNPKMHP CS_0024_003C_003E8__locals4 = new KINNLNPKMHP();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		JPCDKDEOKMG = DMLAAAJAFLL;
		COACHGFPJNP = JFDBEBMJNEE;
		DMNJEFGCLIP = ADGAEJOCILH;
		DCLHIBHKHKB.text = JPCDKDEOKMG.GDPKCKNNJFG.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.IIJIOGDLGDF(JPCDKDEOKMG.ALFOJDBONCM);
		DMNCJAGECHH.sprite = APCFNMEIDEM.IIJIOGDLGDF(JPCDKDEOKMG.HAKKCELCLLH);
		LMOJAIEHJMC.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		Tuple<uint, uint> tuple = Singleton<HNODGCDADKL>.Instance.LFLFDIIEEEN(JPCDKDEOKMG.IHCHOJFOAAJ, DMNJEFGCLIP);
		if (tuple != null)
		{
			JHGKLNAOMEG = tuple.Item1;
			CNJDFCDMMDJ = tuple.Item2;
			GJDCICPAIFF.text = (((float)Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA >= CNJDFCDMMDJ) ? CNJDFCDMMDJ.ToString() : $"<color=#ff5e41>{CNJDFCDMMDJ}</color>");
			IMMJFLDAPLO.KJKHOEOBEPE(CNJDFCDMMDJ < JHGKLNAOMEG);
			OPMCAAFEACI.KJKHOEOBEPE(CNJDFCDMMDJ > JHGKLNAOMEG);
			JCBLFGPKLKL.text = Mathf.CeilToInt((CNJDFCDMMDJ - JHGKLNAOMEG) / JHGKLNAOMEG * 100f) + "%";
			INFDEOJJGED.text = "+" + Mathf.CeilToInt((CNJDFCDMMDJ - JHGKLNAOMEG) / JHGKLNAOMEG * 100f) + "%";
		}
		ENMINDNPMPG.KJKHOEOBEPE(JHGKLNAOMEG != 0f);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClick?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
	}

	public void MFGADDJOJEM(uint ENFBKPMPDNP)
	{
		MAPPKGKABIM.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (ENFBKPMPDNP != 0 && JPCDKDEOKMG.IHCHOJFOAAJ == ENFBKPMPDNP)
		{
			CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: false);
			GJDCICPAIFF.text = HOMJKCMHFCE.OEFJKLGKDEC(410229);
		}
		else
		{
			CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: true);
			GJDCICPAIFF.text = "0";
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		IMMJFLDAPLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Down");
		JCBLFGPKLKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DownNum");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		INFDEOJJGED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpNum");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		GJDCICPAIFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Price");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		MAPPKGKABIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Currency");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public PPHBGFLBCMH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
