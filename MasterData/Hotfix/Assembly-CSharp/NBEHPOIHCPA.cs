using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBEHPOIHCPA
{
	public const string GCOJLGGMEAP = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Pag";

	public const string CNLPOCHLNDK = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Stash";

	public const string EBMLLIKGIGJ = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_QuickSlot";

	public const string GEBEMHLOILC = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Equipment";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	public ScrollListChild KAJIADBBMCL;

	public GFButton CLGCPGOHAND;

	public GFButton HLKMGIMCGGN;

	public Image BCFJFCFJDNP;

	public GFButton HOBOFMAOBED;

	public void LPKBFFKFOMN(bool JLDANEKNAAH)
	{
		HOBOFMAOBED.KJKHOEOBEPE(JLDANEKNAAH);
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		HFNPHAELKID?.IADCEMBKBHK(FGEANDDHBBM ?? string.Empty);
		CLGCPGOHAND.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public static void HACMGHNIMIE(Image BCFJFCFJDNP, AEMMAGNNCEO NAALIKDNMLM)
	{
		switch (NAALIKDNMLM)
		{
		case AEMMAGNNCEO.Equipment:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Equipment", BCFJFCFJDNP);
			break;
		case AEMMAGNNCEO.SafeBox:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Stash", BCFJFCFJDNP);
			break;
		case AEMMAGNNCEO.QuickBar:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_QuickSlot", BCFJFCFJDNP);
			break;
		case AEMMAGNNCEO.MainBag:
			APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_TitleType_Pag", BCFJFCFJDNP);
			break;
		case AEMMAGNNCEO.Weapon:
			break;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelTip");
		HOBOFMAOBED = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Lock");
		BCFJFCFJDNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Title");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NBEHPOIHCPA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
