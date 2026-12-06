using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGFPIAFJKKJ
{
	[CompilerGenerated]
	private sealed class ACIGEPMNIDC
	{
		public FAKAOGGEFPN userData;

		public CGFPIAFJKKJ _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			_003C_003E4__this.CLPBAHLDDKC(userData);
		}

		public ACIGEPMNIDC()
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

	[CompilerGenerated]
	private sealed class AJOEBPJKGJF
	{
		public RolePublicCmdData mRolePublicCmdData;

		public AJOEBPJKGJF()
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

		internal void EGDIDABKFCE(int ret)
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		}
	}

	private OLDEEANKNNL AEJFDIDKOAN;

	private List<EMFNBILIDGO> AIGLECDBOGD = new List<EMFNBILIDGO>();

	private List<FODCHEGBGHE> NACFBFJIPIC = new List<FODCHEGBGHE>();

	private JKEGHMGGLNJ IMGCJBJNGAB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private ScrollListChild NPOKMAKLLFI;

	private RectTransform NFKIDPLLFGA;

	private RectTransform NBDJEHCKODH;

	private ScrollListChild NDKBOALKGPN;

	private ScrollListChild EMCODOKJOGB;

	private TextImgColorList GHAEDHGIBOG;

	private TextImgColorList CIFCCPIBCNP;

	private Image CKANCNINGEC;

	private void CLPBAHLDDKC(FAKAOGGEFPN OOOGHJHIOOK)
	{
		AJOEBPJKGJF CS_0024_003C_003E8__locals5 = new AJOEBPJKGJF();
		if (OOOGHJHIOOK.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			return;
		}
		CS_0024_003C_003E8__locals5.mRolePublicCmdData = new RolePublicCmdData(OOOGHJHIOOK, 0L);
		CS_0024_003C_003E8__locals5.mRolePublicCmdData.MIFMMLKLHLK(IMGCJBJNGAB);
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(CS_0024_003C_003E8__locals5.mRolePublicCmdData.FMMHLGLPKKM, (int ret) =>
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					CS_0024_003C_003E8__locals5.mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(CS_0024_003C_003E8__locals5.mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		NDKBOALKGPN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunList");
		EMCODOKJOGB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SupportList");
		GHAEDHGIBOG = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Ranking");
		CIFCCPIBCNP = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_RankColorLine");
		CKANCNINGEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankColorLine");
	}

	public CGFPIAFJKKJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int LLHOLOLDGHL, LHNGMPICPAA LLCDEEGILNF)
	{
		bool flag = LLCDEEGILNF == null;
		NFKIDPLLFGA.KJKHOEOBEPE(flag);
		NBDJEHCKODH.KJKHOEOBEPE(!flag);
		GNKBGIIPLIC.IADCEMBKBHK(LLHOLOLDGHL.ToString());
		int num = ((LLHOLOLDGHL >= 1 && LLHOLOLDGHL <= 3) ? (LLHOLOLDGHL - 1) : 3);
		if (GNKBGIIPLIC != null && GHAEDHGIBOG.TextColor.Count > num)
		{
			GNKBGIIPLIC.color = GHAEDHGIBOG.TextColor.get_Item(num);
		}
		if (CKANCNINGEC != null && CIFCCPIBCNP.ImageColor.Count > num)
		{
			CKANCNINGEC.color = CIFCCPIBCNP.ImageColor.get_Item(num);
		}
		if (flag)
		{
			return;
		}
		ACIGEPMNIDC CS_0024_003C_003E8__locals8 = new ACIGEPMNIDC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (AEJFDIDKOAN == null)
		{
			AEJFDIDKOAN = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
		}
		CS_0024_003C_003E8__locals8.userData = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(LLCDEEGILNF.ELNACDAMPEL.MDOEPDEILIN);
		IMGCJBJNGAB = LLCDEEGILNF.ELNACDAMPEL.ILFMAOACBAK;
		AEJFDIDKOAN.PKBKGFGNFBL(CS_0024_003C_003E8__locals8.userData);
		AEJFDIDKOAN.HGLGGKOKINM((CS_0024_003C_003E8__locals8.userData?.EEKPIJAHOFK ?? 0) != Singleton<AccountNetCmdHandler>.Instance.GetUID());
		AEJFDIDKOAN.NHICJPKDHFC(() =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.CLPBAHLDDKC(CS_0024_003C_003E8__locals8.userData);
		});
		KHGHOLHKKCM.IADCEMBKBHK(CS_0024_003C_003E8__locals8.userData.MOLMKCBPIAH);
		JDHONFBEKIM.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(80057, CS_0024_003C_003E8__locals8.userData.CBLHHMLLKCE));
		int num2 = 0;
		foreach (FADGOELMKNG item in LLCDEEGILNF.OCAHJKLPGKK)
		{
			if (num2 >= AIGLECDBOGD.Count)
			{
				AIGLECDBOGD.Add(new EMFNBILIDGO(NDKBOALKGPN.GHHMGPGKEBD()));
			}
			AIGLECDBOGD.get_Item(num2).PKBKGFGNFBL(item.OMPKIALFHKL);
			AIGLECDBOGD.get_Item(num2).ABAGOKIGIEJ(item.CBLHHMLLKCE);
			AIGLECDBOGD.get_Item(num2).FPNPPHIPMGF(ECACABAAFDJ: true);
			num2++;
		}
		for (int num3 = num2; num3 < AIGLECDBOGD.Count; num3++)
		{
			AIGLECDBOGD.get_Item(num3).FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		int num4 = 0;
		for (int num5 = 1; num5 <= 3; num5++)
		{
			uint cABMHIFLLGP = 0u;
			if (num5 <= LLCDEEGILNF.JKBICMBJBNH.Count)
			{
				cABMHIFLLGP = LLCDEEGILNF.JKBICMBJBNH[num5 - 1];
			}
			if (num4 >= NACFBFJIPIC.Count)
			{
				NACFBFJIPIC.Add(new FODCHEGBGHE(EMCODOKJOGB.GHHMGPGKEBD()));
			}
			NACFBFJIPIC.get_Item(num4).JFGGCJKOGFD(num5, cABMHIFLLGP);
			NACFBFJIPIC.get_Item(num4).AGHHMENBCAK(IDJOLHPECMD: true);
			num4++;
		}
		for (int num6 = num4; num6 < NACFBFJIPIC.Count; num6++)
		{
			NACFBFJIPIC.get_Item(num6).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void MHEEICBDOEE()
	{
		foreach (EMFNBILIDGO item in AIGLECDBOGD)
		{
			item.MHEEICBDOEE();
		}
		AIGLECDBOGD.Clear();
		foreach (FODCHEGBGHE item2 in NACFBFJIPIC)
		{
			item2.MHEEICBDOEE();
		}
		NACFBFJIPIC.Clear();
		AEJFDIDKOAN?.MHEEICBDOEE();
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
