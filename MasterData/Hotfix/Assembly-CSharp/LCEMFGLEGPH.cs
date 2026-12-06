using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCEMFGLEGPH
{
	private uint KOKKEMABOMA;

	private Action<uint> LFPKAMKDNLC;

	private static readonly int BFNMHCFDELN = Animator.StringToHash("State");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text DCLHIBHKHKB;

	private Text GHKFPDKJFFK;

	private Image MFKJAPBBBAB;

	private Text HOPPPGNNMCK;

	private RectTransform OPMCAHNMBJD;

	private Text AEAANHJJKCO;

	private RectTransform CLIOJHJHCFG;

	private RectTransform HNGPCDBALEO;

	private RectTransform OJAOFBFJJEP;

	private Text ALAEMLNKMGO;

	private RectTransform PGIAEOOIPAO;

	private Text KDDMPKBCGIE;

	private RectTransform GFGDCPCNGHD;

	private RectTransform NBGNMHGKIBI;

	private RectTransform KGCMLMCLAHB;

	private Image GBAMFAAOPBD;

	private Image NEPKOANJDLB;

	private RectTransform HDNOCBKKKCH;

	private Animator IIELBLPBLKC;

	private RectTransform PMDODLIHCME;

	public void BIAOPJMJOEO(Action<uint> JJKNCOLEFOO)
	{
		LFPKAMKDNLC = JJKNCOLEFOO;
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA)
	{
		this.KOKKEMABOMA = KOKKEMABOMA;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.PAPJDGEPNMB == 171)
		{
			FAMCKGAHCLA();
			return;
		}
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		bool flag = !Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(KOKKEMABOMA);
		HDNOCBKKKCH.KJKHOEOBEPE(Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)dataById.PAPJDGEPNMB, PLNOKHGIEKN.HFKGKBDACPP(LGKMAACCKOO.Costume, KOKKEMABOMA)) || KFFABGLBALF.LMIAFCKKOEA(PLNOKHGIEKN.HFKGKBDACPP(LGKMAACCKOO.Costume, KOKKEMABOMA)));
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		PMDODLIHCME.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (dataById.FJOHFBDLKDH.Count <= 0)
		{
			return;
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(PLNOKHGIEKN.HFKGKBDACPP(LGKMAACCKOO.Costume, KOKKEMABOMA));
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById2.AHIMLLJCLLP);
		if (dataById3 != null)
		{
			GHKFPDKJFFK.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
		}
		Image gBAMFAAOPBD = GBAMFAAOPBD;
		Sprite sprite = (NEPKOANJDLB.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + dataById2.CLPIBAHMDDP));
		gBAMFAAOPBD.sprite = sprite;
		NBGNMHGKIBI.KJKHOEOBEPE(dataById2.FLDHOOJKOOH == 1);
		GFGDCPCNGHD.KJKHOEOBEPE(dataById2.FLDHOOJKOOH == 2);
		bool flag2 = Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById2);
		KGCMLMCLAHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		uint num = ((!flag) ? dataById.GOLBJICPKEE : 0u);
		uint num2 = dataById.GOLBJICPKEE;
		if (flag2)
		{
			int num3 = KFFABGLBALF.HFBJBFKCFMM(dataById2.IHCHOJFOAAJ);
			int num4 = KFFABGLBALF.FJDFJCGBDKM(dataById2.IHCHOJFOAAJ);
			if (num3 < num4)
			{
				KDDMPKBCGIE.text = HOMJKCMHFCE.OEFJKLGKDEC(590003, num3, num4);
				PGIAEOOIPAO.KJKHOEOBEPE(JLDANEKNAAH: true);
				OJAOFBFJJEP.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				ALAEMLNKMGO.text = HOMJKCMHFCE.OEFJKLGKDEC(590003, num3, num4);
				PGIAEOOIPAO.KJKHOEOBEPE(JLDANEKNAAH: false);
				OJAOFBFJJEP.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			num += KFFABGLBALF.BDGMDIKFNGD(dataById2.IHCHOJFOAAJ);
			num2 += KFFABGLBALF.CLCLJAJELHB(dataById2.IHCHOJFOAAJ);
		}
		else
		{
			PGIAEOOIPAO.KJKHOEOBEPE(JLDANEKNAAH: false);
			OJAOFBFJJEP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Text aEAANHJJKCO = AEAANHJJKCO;
		string text = (HOPPPGNNMCK.text = HOMJKCMHFCE.OEFJKLGKDEC(590003, num, num2));
		aEAANHJJKCO.text = text;
		if (flag)
		{
			if (dataById2.KHOLIIGEACD)
			{
				OFNENPIJLOO();
			}
			else
			{
				OMHENDNMMJL();
			}
		}
		else
		{
			MCLJAJLDLNG();
		}
	}

	private void OFNENPIJLOO()
	{
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.SetInteger(BFNMHCFDELN, 1);
		}
	}

	private void OMHENDNMMJL()
	{
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.SetInteger(BFNMHCFDELN, 2);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		HOPPPGNNMCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointNumUnlock");
		OPMCAHNMBJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnlockInfo");
		AEAANHJJKCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointNumLock");
		CLIOJHJHCFG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockInfo");
		HNGPCDBALEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockState");
		OJAOFBFJJEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartInfoFull");
		ALAEMLNKMGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PartInfoFull");
		PGIAEOOIPAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartInfo");
		KDDMPKBCGIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PartInfo");
		GFGDCPCNGHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinTypeAll");
		NBGNMHGKIBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinTypeSeveral");
		KGCMLMCLAHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinTypePart");
		GBAMFAAOPBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinIcon");
		NEPKOANJDLB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinLock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		PMDODLIHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
	}

	private void MCLJAJLDLNG()
	{
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.SetInteger(BFNMHCFDELN, 0);
		}
	}

	private void CFHIPHDPNFF(GameObject ILBHDFODPJI)
	{
		LFPKAMKDNLC?.Invoke(KOKKEMABOMA);
	}

	private void FAMCKGAHCLA()
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		bool flag = !Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(KOKKEMABOMA);
		HDNOCBKKKCH.KJKHOEOBEPE(Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)dataById.PAPJDGEPNMB, PLNOKHGIEKN.HFKGKBDACPP(LGKMAACCKOO.LobbyCommanderClothes, KOKKEMABOMA)));
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		if (dataById.FJOHFBDLKDH.Count > 0)
		{
			GHKFPDKJFFK.text = HOMJKCMHFCE.OEFJKLGKDEC(590039);
			AFLDDPJFLJD dataById2 = LKPKEOCIFAI.MINKPNHIEAA.GetDataById(dataById.FJOHFBDLKDH[0]);
			switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
			{
			case CKAPHICAFCE.Male:
			{
				Image gBAMFAAOPBD2 = GBAMFAAOPBD;
				Sprite sprite = (NEPKOANJDLB.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + dataById2.CJJEJFLDNPN));
				gBAMFAAOPBD2.sprite = sprite;
				break;
			}
			case CKAPHICAFCE.Female:
			{
				Image gBAMFAAOPBD = GBAMFAAOPBD;
				Sprite sprite = (NEPKOANJDLB.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + dataById2.OKCGNFOGGDO));
				gBAMFAAOPBD.sprite = sprite;
				break;
			}
			}
			KGCMLMCLAHB.KJKHOEOBEPE(JLDANEKNAAH: false);
			uint num = ((!flag) ? dataById.GOLBJICPKEE : 0u);
			uint num2 = dataById.GOLBJICPKEE;
			Text aEAANHJJKCO = AEAANHJJKCO;
			string text = (HOPPPGNNMCK.text = HOMJKCMHFCE.OEFJKLGKDEC(590003, num, num2));
			aEAANHJJKCO.text = text;
			PMDODLIHCME.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (flag)
			{
				OMHENDNMMJL();
			}
			else
			{
				MCLJAJLDLNG();
			}
		}
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = null;
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public LCEMFGLEGPH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CFHIPHDPNFF;
	}
}
