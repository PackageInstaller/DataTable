using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBLJMBNHDHM
{
	public AHMNLNECPJL ANOPDDEAJEP;

	public const string GCOJLGGMEAP = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Pag";

	public const string CNLPOCHLNDK = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Stash";

	public const string EBMLLIKGIGJ = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_QuickSlot";

	public const string GEBEMHLOILC = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Equipment";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KAJIADBBMCL;

	private Text HFNPHAELKID;

	private Button HLKMGIMCGGN;

	private TextImgColorList KIOLLLEIBEM;

	private RectTransform EMLPHFCIFHD;

	private RectTransform PGFLPCNADIH;

	private Image BCFJFCFJDNP;

	private GFButton HOBOFMAOBED;

	private GFButton CLGCPGOHAND;

	public GFButton BLCKKNMJNIA => HOBOFMAOBED;

	public void PKBKGFGNFBL(HJIDLMLOJGF PAPJDGEPNMB)
	{
		int num = 0;
		int num2 = 0;
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Bag:
		{
			BCFJFCFJDNP.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Pag"));
			RepeatedField<JIBNNNKHFIB> dBHFPEFLLHG = Singleton<MHJIIPMGNOD>.Instance.DBHFPEFLLHG;
			num = dBHFPEFLLHG.Count;
			foreach (JIBNNNKHFIB item in dBHFPEFLLHG)
			{
				if (item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA != 0)
				{
					num2++;
				}
			}
			break;
		}
		case HJIDLMLOJGF.Equip:
		{
			BCFJFCFJDNP.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Equipment"));
			RepeatedField<NJEDNGHNLKB> cDLJNFDMLKC = Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC;
			num = cDLJNFDMLKC.Count;
			foreach (NJEDNGHNLKB item2 in cDLJNFDMLKC)
			{
				if (item2.LPPNHNIELOA != 0)
				{
					num2++;
				}
			}
			break;
		}
		case HJIDLMLOJGF.Safe:
		{
			BCFJFCFJDNP.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Stash"));
			RepeatedField<JIBNNNKHFIB> bIJLBGOACGE = Singleton<MHJIIPMGNOD>.Instance.BIJLBGOACGE;
			num = bIJLBGOACGE.Count;
			foreach (JIBNNNKHFIB item3 in bIJLBGOACGE)
			{
				if (item3.BBIPLPPPFFN != null && item3.BBIPLPPPFFN.LPPNHNIELOA != 0)
				{
					num2++;
				}
			}
			break;
		}
		case HJIDLMLOJGF.Fast:
		{
			BCFJFCFJDNP.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_QuickSlot"));
			RepeatedField<uint> fPGCLNKFNBB = Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB;
			num = fPGCLNKFNBB.Count;
			foreach (uint item4 in fPGCLNKFNBB)
			{
				if (item4 != 0)
				{
					num2++;
				}
			}
			break;
		}
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Equip)
		{
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2001018) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019035), num2, num);
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Safe)
		{
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2001021);
			}
			else
			{
				HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2001021) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019035), num2, num);
			}
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Bag)
		{
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2001020) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019035), num2, num);
		}
		if (PAPJDGEPNMB == HJIDLMLOJGF.Fast)
		{
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2001019) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019035), num2, num);
		}
		ANOPDDEAJEP.PKBKGFGNFBL(PAPJDGEPNMB);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		KIOLLLEIBEM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ESSelTipMask");
		EMLPHFCIFHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ESSelTipBlack");
		PGFLPCNADIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgGlass");
		BCFJFCFJDNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Title");
		HOBOFMAOBED = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Lock");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public OBLJMBNHDHM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GFButton cLGCPGOHAND = CLGCPGOHAND;
		if ((object)cLGCPGOHAND != null)
		{
			cLGCPGOHAND.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		HLKMGIMCGGN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		ANOPDDEAJEP = new AHMNLNECPJL(KAJIADBBMCL, HLKMGIMCGGN.GetComponent<RectTransform>());
		PGFLPCNADIH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
