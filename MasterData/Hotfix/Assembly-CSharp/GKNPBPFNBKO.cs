using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKNPBPFNBKO
{
	private uint ONDNLAPFBPC;

	[CompilerGenerated]
	private IHLIMPKMAMA APDLHLFCEPH__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BPNENGBHAAA;

	private Image GCLAMIDCKEG;

	private RectTransform BDCMIKLIDHI;

	private RectTransform GCHDJFJAAKG;

	private Image NIBEGCGBGGO;

	private RectTransform MNIMDPJAEFF;

	private Text ALECGJNLLNK;

	public IHLIMPKMAMA IKFKMEDHPLI
	{
		[CompilerGenerated]
		get
		{
			return APDLHLFCEPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APDLHLFCEPH__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BPNENGBHAAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyEditAppearanceStickersItem");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BDCMIKLIDHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Circle");
		GCHDJFJAAKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rect");
		NIBEGCGBGGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgHL2");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public GKNPBPFNBKO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void LPGHBBNLIFA(IHLIMPKMAMA NKMIPLNKFGC, bool KFKFBMIJCDI = false)
	{
		IIOABMACGMK.PLEEIGGKEIJ<StickerClickDragItem>().LPGHBBNLIFA(NKMIPLNKFGC, KFKFBMIJCDI);
		if (NKMIPLNKFGC.PAPJDGEPNMB == 3)
		{
			MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(NKMIPLNKFGC.CICBJAGANKJ, 0L);
			int num2 = Singleton<EFGLCGLPMEC>.Instance.HGFNDKCDHOL(NKMIPLNKFGC.HGPIFEECAEE);
			ALECGJNLLNK.text = (Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP ? $"{num2}/{num}" : $"--/{num}");
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(NKMIPLNKFGC.CICBJAGANKJ);
			if (dataById != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
				NIBEGCGBGGO.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
			}
		}
		else
		{
			MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDFKLJFDGLD dataById2 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(NKMIPLNKFGC.BACOJOHKJMD);
			if (dataById2 != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById2.GPCAEFFCAME);
				NIBEGCGBGGO.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById2.GPCAEFFCAME);
			}
		}
		if (KFKFBMIJCDI)
		{
			BDCMIKLIDHI.KJKHOEOBEPE(NKMIPLNKFGC.LGANBHGNEGN == 1);
			GCHDJFJAAKG.KJKHOEOBEPE(NKMIPLNKFGC.LGANBHGNEGN == 2);
		}
		else
		{
			BDCMIKLIDHI.KJKHOEOBEPE(JLDANEKNAAH: false);
			GCHDJFJAAKG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}
}
