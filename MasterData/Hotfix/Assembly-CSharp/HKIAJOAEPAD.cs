using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HKIAJOAEPAD
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image ILHEMEGJBEA;

	private Text FKONGLFCPGK;

	private Text BCELDEILLMM;

	public HKIAJOAEPAD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ILHEMEGJBEA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Merchant");
		FKONGLFCPGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MerchantName");
		BCELDEILLMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelUpEffect");
	}

	public void PKBKGFGNFBL(PAANJAKFGPN DMLAAAJAFLL)
	{
		OHDGMEALJJP dataById = LKPKEOCIFAI.GBAKKJLPGPN.GetDataById(DMLAAAJAFLL.JDKHJCKFCGL);
		if (dataById != null)
		{
			ILHEMEGJBEA.sprite = dataById.JKPLLHHBFGG();
			FKONGLFCPGK.text = dataById.FKJKNOAMEEP.EFBNCCHMFCE;
		}
	}
}
