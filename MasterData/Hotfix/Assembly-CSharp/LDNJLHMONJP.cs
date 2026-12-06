using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDNJLHMONJP
{
	[CompilerGenerated]
	private sealed class EEIIIPJCJFJ
	{
		public Action<LDNJLHMONJP> onClickItem;

		public LDNJLHMONJP _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClickItem?.Invoke(_003C_003E4__this);
		}

		public EEIIIPJCJFJ()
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

	public int JFDBEBMJNEE;

	public uint KOKKEMABOMA;

	public LDLDDKKCPLH APOCEFEPLFD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Image DLABECIBKKA;

	private Animator EOBHELMIIEL;

	private RectTransform DLKGNKNFGEA;

	private Text FEFPGGPEDPN;

	private TextImgColorList GLPHFLODIGK;

	private RectTransform NHIHKEGMKFO;

	private Image MFKJAPBBBAB;

	private RectTransform IDNCLGFLFPG;

	private Text ALECGJNLLNK;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform LCKKJMOMCOM;

	private Image JLAOPHIJGLJ;

	public void MHEEICBDOEE()
	{
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		DLKGNKNFGEA.KJKHOEOBEPE(OLNJLCGMCGL);
	}

	private void HBGKMFLJDCN(uint LCFNFONFHNE)
	{
		if (LCFNFONFHNE != 0)
		{
			LCKKJMOMCOM.KJKHOEOBEPE(JLDANEKNAAH: true);
			DJGINOBGDMO dataById = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(LCFNFONFHNE);
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.KOPEKKOAHAD);
			JLAOPHIJGLJ.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Bust_" + dataById2.CLPIBAHMDDP);
		}
		else
		{
			LCKKJMOMCOM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public LDNJLHMONJP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GHFBIPNAGJM(bool JMIBAFKJDJF)
	{
		BHMBNPHKLKN.interactable = JMIBAFKJDJF;
	}

	public void HLODHDOHHKM(LDLDDKKCPLH APOCEFEPLFD, Sprite GAMLJIFMHDN, Action<LDNJLHMONJP> LFPKAMKDNLC, int JFDBEBMJNEE)
	{
		this.APOCEFEPLFD = APOCEFEPLFD;
		PKBKGFGNFBL((uint)APOCEFEPLFD.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH, GAMLJIFMHDN, LFPKAMKDNLC, JFDBEBMJNEE);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Icon");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		FEFPGGPEDPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Size");
		GLPHFLODIGK = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Color");
		NHIHKEGMKFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Size");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		IDNCLGFLFPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SizeNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		LCKKJMOMCOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHead");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Sprite GAMLJIFMHDN, Action<LDNJLHMONJP> LFPKAMKDNLC, int JFDBEBMJNEE)
	{
		EEIIIPJCJFJ CS_0024_003C_003E8__locals4 = new EEIIIPJCJFJ();
		CS_0024_003C_003E8__locals4.onClickItem = LFPKAMKDNLC;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		KOKKEMABOMA = IHCHOJFOAAJ;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		DLABECIBKKA.sprite = GAMLJIFMHDN;
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		DLKGNKNFGEA.KJKHOEOBEPE(Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L) <= 0);
		if (dataById.PAPJDGEPNMB == 132)
		{
			NHIHKEGMKFO.KJKHOEOBEPE(JLDANEKNAAH: true);
			IDNCLGFLFPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			LCKKJMOMCOM.KJKHOEOBEPE(JLDANEKNAAH: false);
			CNMMKFNGAMN cNMMKFNGAMN = Singleton<OCOKBDONLOK>.Instance.CKFFIHFAHIA(KOKKEMABOMA);
			if (cNMMKFNGAMN != null)
			{
				GLPHFLODIGK.PNEEPLALPDA((int)(cNMMKFNGAMN.MICLJJNHJEA - 1));
				FEFPGGPEDPN.text = Singleton<OCOKBDONLOK>.Instance.LHLDIOICJLL(cNMMKFNGAMN.MICLJJNHJEA);
			}
		}
		else if (dataById.PAPJDGEPNMB == 167)
		{
			NHIHKEGMKFO.KJKHOEOBEPE(JLDANEKNAAH: true);
			IDNCLGFLFPG.KJKHOEOBEPE(JLDANEKNAAH: true);
			LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			LCKKJMOMCOM.KJKHOEOBEPE(JLDANEKNAAH: false);
			AIGPGMOFHLN dataById2 = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(dataById.FJOHFBDLKDH[0]);
			IHLIMPKMAMA dataById3 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(dataById.FJOHFBDLKDH[0]);
			if (dataById2 != null)
			{
				GLPHFLODIGK.PNEEPLALPDA((int)(dataById2.MICLJJNHJEA - 1));
				FEFPGGPEDPN.text = Singleton<OCOKBDONLOK>.Instance.LHLDIOICJLL(dataById2.MICLJJNHJEA);
				ALECGJNLLNK.text = $"{dataById3.IBMHMOOPJKL[0]}×{dataById3.IBMHMOOPJKL[1]}";
			}
		}
		else if (dataById.PAPJDGEPNMB == 161)
		{
			NHIHKEGMKFO.KJKHOEOBEPE(JLDANEKNAAH: false);
			IDNCLGFLFPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			CONDFODNIPL dataById4 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById.FJOHFBDLKDH[0], ignoreEmpty: true);
			HBGKMFLJDCN(dataById4.HCBJALJEOII);
		}
		else if (dataById.PAPJDGEPNMB == 164)
		{
			NHIHKEGMKFO.KJKHOEOBEPE(JLDANEKNAAH: false);
			IDNCLGFLFPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			IHDMGCPOKLN dataById5 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.FJOHFBDLKDH[0], ignoreEmpty: true);
			HBGKMFLJDCN(dataById5.HCBJALJEOII);
		}
		else
		{
			NHIHKEGMKFO.KJKHOEOBEPE(JLDANEKNAAH: false);
			IDNCLGFLFPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			LCKKJMOMCOM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickItem?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}
}
