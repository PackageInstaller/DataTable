using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBAKGJBNJOG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text IOJBJAMMPDH;

	private Text MJMIPKLNPOA;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NBAKGJBNJOG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void HACMGHNIMIE(Sprite IFECOKPIPNB)
	{
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
	}

	public void MLCBIPNBJLE(string IEELGIJIDAL)
	{
		IOJBJAMMPDH.text = IEELGIJIDAL;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
	}

	public void LFNCHMAJOPH(string CFPDINLKEEA)
	{
		MJMIPKLNPOA.text = CFPDINLKEEA;
	}
}
