using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOGGPMENLJP
{
	private uint LNELHJPOFHG;

	private NLNMEPMDFGH JHFCFAONMAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text KPMLNHOGNHN;

	private ScrollListChild PKEPNPFENMG;

	private RectTransform BLBDNHOLMAK;

	private TextImgColorList JGCCIAGFIFF;

	private TextImgColorList JDDPKIDBDLJ;

	private Image GEJDEBKKECA;

	public HOGGPMENLJP(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JHFCFAONMAC = new NLNMEPMDFGH(PKEPNPFENMG.GHHMGPGKEBD());
		LNELHJPOFHG = BBADBPKMNDA;
	}

	public void MHEEICBDOEE()
	{
		GNKBGIIPLIC.color = JGCCIAGFIFF.TextColor.get_Item(0);
		GEJDEBKKECA.color = JDDPKIDBDLJ.ImageColor.get_Item(0);
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KPMLNHOGNHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportNum");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		BLBDNHOLMAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpOwn");
		JGCCIAGFIFF = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Text_Ranking");
		JDDPKIDBDLJ = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Line");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
	}

	public HOGGPMENLJP(Transform NMMILDIJDLE, ScrollListChild IIFNEBFEMAN, uint BBADBPKMNDA)
	{
		Transform iIHMKDNGOAA = Object.Instantiate(IIFNEBFEMAN.childItem, NMMILDIJDLE);
		CABFAEFNFJI(iIHMKDNGOAA);
		JHFCFAONMAC = new NLNMEPMDFGH(PKEPNPFENMG.GHHMGPGKEBD());
		LNELHJPOFHG = BBADBPKMNDA;
	}

	public void PKBKGFGNFBL(ENFCILEAHFC DMLAAAJAFLL, bool NFPLPKGNGFH = false)
	{
		if (DMLAAAJAFLL == null || DMLAAAJAFLL.IILPPJKCLIO == 0)
		{
			if ((bool)GNKBGIIPLIC)
			{
				GNKBGIIPLIC.text = BNDNAEHHCIL.CMIOHCNIDFP();
				TextImgColorList jGCCIAGFIFF = JGCCIAGFIFF;
				if ((object)jGCCIAGFIFF != null && jGCCIAGFIFF.TextColor?.Count > 0)
				{
					GNKBGIIPLIC.color = JGCCIAGFIFF.TextColor.get_Item(0);
				}
			}
			if ((bool)GEJDEBKKECA)
			{
				TextImgColorList jDDPKIDBDLJ = JDDPKIDBDLJ;
				if ((object)jDDPKIDBDLJ != null && jDDPKIDBDLJ.ImageColor?.Count > 0)
				{
					GEJDEBKKECA.color = JDDPKIDBDLJ.ImageColor.get_Item(0);
				}
			}
			JHFCFAONMAC?.PKBKGFGNFBL(null);
			if ((bool)DCLHIBHKHKB)
			{
				DCLHIBHKHKB.text = BNDNAEHHCIL.FFHNAOGDKJL();
			}
			if ((bool)KPMLNHOGNHN)
			{
				KPMLNHOGNHN.text = BNDNAEHHCIL.CMIOHCNIDFP();
			}
		}
		else
		{
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(DMLAAAJAFLL.OMPKIALFHKL);
			BNDNAEHHCIL bNDNAEHHCIL = Singleton<BNDNAEHHCIL>.Instance;
			if (bNDNAEHHCIL != null && bNDNAEHHCIL.GOECLLAIGAP)
			{
				uint jGCHJNDCACB = BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG);
				int num = DMLAAAJAFLL.IILPPJKCLIO;
				GNKBGIIPLIC.text = $"{num:D2}";
				if ((uint)(num - 1) <= 2u)
				{
					TextImgColorList jGCCIAGFIFF2 = JGCCIAGFIFF;
					if ((object)jGCCIAGFIFF2 != null && jGCCIAGFIFF2.TextColor?.Count > 0)
					{
						Color color = HFKAEGCLGKO.JHHGFFKLCLA(jGCHJNDCACB, (uint)num, JGCCIAGFIFF.TextColor.get_Item(0));
						if ((bool)GNKBGIIPLIC)
						{
							GNKBGIIPLIC.color = color;
						}
						if ((bool)GEJDEBKKECA)
						{
							GEJDEBKKECA.color = color;
						}
					}
				}
				else
				{
					TextImgColorList jGCCIAGFIFF3 = JGCCIAGFIFF;
					if ((object)jGCCIAGFIFF3 != null && jGCCIAGFIFF3.TextColor?.Count > 0)
					{
						if ((bool)GNKBGIIPLIC)
						{
							GNKBGIIPLIC.color = JGCCIAGFIFF.TextColor.get_Item(0);
						}
						if ((bool)GEJDEBKKECA)
						{
							GEJDEBKKECA.color = JDDPKIDBDLJ.ImageColor.get_Item(0);
						}
					}
				}
			}
			else
			{
				if ((bool)GNKBGIIPLIC)
				{
					GNKBGIIPLIC.text = BNDNAEHHCIL.CMIOHCNIDFP();
					TextImgColorList jGCCIAGFIFF4 = JGCCIAGFIFF;
					if ((object)jGCCIAGFIFF4 != null && jGCCIAGFIFF4.TextColor?.Count > 0)
					{
						GNKBGIIPLIC.color = JGCCIAGFIFF.TextColor.get_Item(0);
					}
				}
				TextImgColorList jDDPKIDBDLJ2 = JDDPKIDBDLJ;
				if ((object)jDDPKIDBDLJ2 != null && jDDPKIDBDLJ2.ImageColor?.Count > 0 && (bool)GEJDEBKKECA)
				{
					GEJDEBKKECA.color = JDDPKIDBDLJ.ImageColor.get_Item(0);
				}
			}
			JHFCFAONMAC.PKBKGFGNFBL(dataById);
			DCLHIBHKHKB.text = dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
			if (Singleton<BNDNAEHHCIL>.Instance.GOECLLAIGAP)
			{
				KPMLNHOGNHN.text = DMLAAAJAFLL.FMGBEOFMIDM.ToString();
			}
			else
			{
				KPMLNHOGNHN.text = BNDNAEHHCIL.CMIOHCNIDFP();
			}
		}
		BLBDNHOLMAK.KJKHOEOBEPE(NFPLPKGNGFH);
	}
}
