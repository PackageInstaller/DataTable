using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMEGNPLCKGA
{
	private readonly Sprite CMBOFHMEBNB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text MJMIPKLNPOA;

	private Text BALPIFAECBK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HMEGNPLCKGA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CMBOFHMEBNB = GCLAMIDCKEG.sprite;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public void PKBKGFGNFBL(NLMBNNKCAJH KMILAJFPNFC, MKGFCAGOKMA GMIPMGAEFIL)
	{
		DCLHIBHKHKB.text = KMILAJFPNFC?.MOLMKCBPIAH ?? string.Empty;
		MJMIPKLNPOA.text = ((GMIPMGAEFIL == null) ? string.Empty : GMIPMGAEFIL.OOPCDMFNNIE.ToString());
		BALPIFAECBK.text = GMIPMGAEFIL?.EAHIBFKIJCH ?? string.Empty;
		GCLAMIDCKEG.sprite = CMBOFHMEBNB;
		if (KMILAJFPNFC != null && !string.IsNullOrEmpty(KMILAJFPNFC.GPCAEFFCAME))
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(KMILAJFPNFC.GPCAEFFCAME);
			if (sprite != null)
			{
				GCLAMIDCKEG.sprite = sprite;
			}
		}
	}
}
