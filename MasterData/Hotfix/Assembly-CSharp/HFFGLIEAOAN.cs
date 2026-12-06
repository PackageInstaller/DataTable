using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HFFGLIEAOAN
{
	private KCLHJMIBIGJ NEEBPPIPBBP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image EFEGNMHMMLE;

	private Image IADDNLIPBAC;

	private Image HLOIHNDBNBI;

	private RectTransform CMNNANFDCBN;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	private RectTransform ICNPIAEKMDK;

	private Image FFDOOFADBAL;

	private TextImgColorList CEDDKLOBLCM;

	private Text KCDGAIEEALN;

	private GFButton FFMKONOGMHJ;

	public void OOBMAFNFHCM()
	{
		CMNNANFDCBN.KJKHOEOBEPE(Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG() == NEEBPPIPBBP.IHCHOJFOAAJ);
		BGDEGEFKNLC(Singleton<DJPFBGFCPHG>.Instance.AJOGFGIEFFP(NEEBPPIPBBP.IHCHOJFOAAJ));
		bool flag = Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH();
		ODDAPEMABAE.KJKHOEOBEPE(flag);
		if (flag)
		{
			ALECGJNLLNK.text = Singleton<DJPFBGFCPHG>.Instance.KIEIJBJEPEM(NEEBPPIPBBP.IHCHOJFOAAJ).ToString();
		}
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject BPHHALPPCME)
	{
		if (NEEBPPIPBBP != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionDetailsPanel, new FPFNFMPMKPD.NBBDOKMFLMC
			{
				EBOCEHBNGFE = NEEBPPIPBBP.IHCHOJFOAAJ
			});
		}
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void FCLDNOJIIKM(bool JBHFAFPAANJ)
	{
		FFMKONOGMHJ.enabled = JBHFAFPAANJ;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		IADDNLIPBAC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DecoText");
		HLOIHNDBNBI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LogoBg");
		CMNNANFDCBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCurrent");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ICNPIAEKMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank");
		FFDOOFADBAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorBg");
		CEDDKLOBLCM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_ColorBg");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	private void BGDEGEFKNLC(uint LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL == 0)
		{
			LoggerHelper.Error($"rank错误:{LLHOLOLDGHL}");
			KCDGAIEEALN.text = "";
			FFDOOFADBAL.color = CEDDKLOBLCM.ImageColor.get_Item(0);
			return;
		}
		KCDGAIEEALN.text = LLHOLOLDGHL.ToString();
		int num = (int)(LLHOLOLDGHL - 1);
		if (num < 0 || num >= 3)
		{
			FFDOOFADBAL.color = CEDDKLOBLCM.ImageColor.get_Item(0);
			LoggerHelper.Error($"错误索引，请检查数据逻辑 rank:[{LLHOLOLDGHL}] index:[{num}]");
		}
		else
		{
			FFDOOFADBAL.color = CEDDKLOBLCM.ImageColor.get_Item(num);
		}
	}

	public void PKBKGFGNFBL(KCLHJMIBIGJ OOGDAJHEDIO)
	{
		NEEBPPIPBBP = OOGDAJHEDIO;
		DCLHIBHKHKB.text = NEEBPPIPBBP.LOFOELMBDBM.EFBNCCHMFCE;
		EFEGNMHMMLE.sprite = APCFNMEIDEM.GNJPECGNGKP(OOGDAJHEDIO.HJANMMINPGN);
		HLOIHNDBNBI.sprite = APCFNMEIDEM.GNJPECGNGKP(OOGDAJHEDIO.GMMOMGEMNBG);
		IADDNLIPBAC.sprite = APCFNMEIDEM.GNJPECGNGKP(OOGDAJHEDIO.IBNFOBKLLHF);
		IADDNLIPBAC.SetNativeSize();
		OOBMAFNFHCM();
	}

	public HFFGLIEAOAN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (NEEBPPIPBBP != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionDetailsPanel, new FPFNFMPMKPD.NBBDOKMFLMC
				{
					EBOCEHBNGFE = NEEBPPIPBBP.IHCHOJFOAAJ
				});
			}
		};
		FCLDNOJIIKM(JBHFAFPAANJ: false);
	}
}
