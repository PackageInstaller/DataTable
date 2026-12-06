using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IPEFELPJGGB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MOEDAPCIJMG;

	private Text DCMBJCNLOPN;

	private Image GDIAIEMCAPJ;

	public void MHEEICBDOEE()
	{
	}

	public IPEFELPJGGB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		GDIAIEMCAPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Skill");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
