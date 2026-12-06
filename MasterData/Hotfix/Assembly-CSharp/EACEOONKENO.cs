using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EACEOONKENO
{
	private static Sprite DBMNINFLLGA;

	private int IEECLFPJFEL = -1;

	private int BFIOHCKOHOM = -2;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text FHFMBAGGLDO;

	private UIRichText BALPIFAECBK;

	private Image GCLAMIDCKEG;

	private RectTransform BOHOKCPFIJF;

	private RectTransform JEEFINFNAOJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private static string NFJBNDJKAFF(int IEFLHPNJDMA)
	{
		if (IEFLHPNJDMA >= 60)
		{
			return IEFLHPNJDMA / 60 + "m " + IEFLHPNJDMA % 60 + "s";
		}
		return IEFLHPNJDMA + "s";
	}

	public EACEOONKENO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (DBMNINFLLGA == null && GCLAMIDCKEG != null)
		{
			DBMNINFLLGA = GCLAMIDCKEG.sprite;
		}
	}

	internal void MJKNGBADIBK(HMNNDEOKFCD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		if (DMLAAAJAFLL.PLOJGEPEHHL != IEECLFPJFEL)
		{
			IEECLFPJFEL = DMLAAAJAFLL.PLOJGEPEHHL;
			if (ALECGJNLLNK != null)
			{
				ALECGJNLLNK.text = ((DMLAAAJAFLL.PLOJGEPEHHL > 1) ? DMLAAAJAFLL.PLOJGEPEHHL.ToString() : string.Empty);
			}
			BOHOKCPFIJF.KJKHOEOBEPE(DMLAAAJAFLL.PLOJGEPEHHL > 1);
		}
		int num = ((DMLAAAJAFLL.FHGFCABIMMN > 0f) ? Mathf.Max(0, Mathf.CeilToInt((float)DMLAAAJAFLL.PEKNBPKFMBB / 1000f)) : (-1));
		if (num != BFIOHCKOHOM)
		{
			BFIOHCKOHOM = num;
			if (FHFMBAGGLDO != null)
			{
				FHFMBAGGLDO.text = ((num >= 0) ? NFJBNDJKAFF(num) : string.Empty);
			}
			JEEFINFNAOJ.KJKHOEOBEPE(DMLAAAJAFLL.FHGFCABIMMN > 0f && DMLAAAJAFLL.PEKNBPKFMBB > 0);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FHFMBAGGLDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CDNum");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Des");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BOHOKCPFIJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLayerNum");
		JEEFINFNAOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCDNum");
	}

	internal void PKBKGFGNFBL(HMNNDEOKFCD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = DMLAAAJAFLL.AKFBPHIKGDJ?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty;
		}
		if (BALPIFAECBK != null)
		{
			BALPIFAECBK.text = DMLAAAJAFLL.AKFBPHIKGDJ?.BFMLOLHOLPC?.EFBNCCHMFCE ?? string.Empty;
		}
		if (GCLAMIDCKEG != null)
		{
			Sprite sprite = ((DMLAAAJAFLL.AKFBPHIKGDJ != null) ? APCFNMEIDEM.EDNEPIAHFOO(DMLAAAJAFLL.AKFBPHIKGDJ.HJANMMINPGN) : null);
			GCLAMIDCKEG.sprite = ((sprite != null) ? sprite : DBMNINFLLGA);
		}
		IEECLFPJFEL = -1;
		BFIOHCKOHOM = -2;
		MJKNGBADIBK(DMLAAAJAFLL);
	}
}
