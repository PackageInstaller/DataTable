using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ICEDNPPKEOC
{
	private uint PGJGIGJMGEH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text LDIMAGLOLCN;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint CFPDINLKEEA)
	{
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP($"Icon_GuildWarOutsideMap_Rated_{JFDBEBMJNEE + 1}"));
		LDIMAGLOLCN.IADCEMBKBHK(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399496), CFPDINLKEEA));
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public ICEDNPPKEOC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
