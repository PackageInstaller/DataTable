using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNKAAFONPEH
{
	private readonly Sprite FBLDLBCAAKD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text GAJLPFPHIAM;

	private Text BALPIFAECBK;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(NLMBNNKCAJH KMILAJFPNFC, MKGFCAGOKMA GMIPMGAEFIL)
	{
		DCLHIBHKHKB.text = KMILAJFPNFC?.MOLMKCBPIAH ?? string.Empty;
		GAJLPFPHIAM.text = ((GMIPMGAEFIL == null) ? string.Empty : GMIPMGAEFIL.OOPCDMFNNIE.ToString());
		BALPIFAECBK.text = GMIPMGAEFIL?.EAHIBFKIJCH ?? string.Empty;
		GCLAMIDCKEG.sprite = FBLDLBCAAKD;
		if (KMILAJFPNFC != null && !string.IsNullOrEmpty(KMILAJFPNFC.GPCAEFFCAME))
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(KMILAJFPNFC.GPCAEFFCAME);
			if (sprite != null)
			{
				GCLAMIDCKEG.sprite = sprite;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAJLPFPHIAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExLv");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public DNKAAFONPEH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FBLDLBCAAKD = GCLAMIDCKEG.sprite;
	}
}
