using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLPKCOEGFHE
{
	[CompilerGenerated]
	private global::PKKCAFOCAAL<KEAOJOAIIPE, BDNMKOMGJCE> JPLBDAENEAA__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private RectTransform FJDGFPKBMCD;

	public global::PKKCAFOCAAL<KEAOJOAIIPE, BDNMKOMGJCE> GKCAIGGFDLA
	{
		[CompilerGenerated]
		get
		{
			return JPLBDAENEAA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JPLBDAENEAA__BackingField = value;
		}
	}

	public GLPKCOEGFHE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GKCAIGGFDLA = new global::PKKCAFOCAAL<KEAOJOAIIPE, BDNMKOMGJCE>(FJDGFPKBMCD);
		GKCAIGGFDLA.NBOIKMMBPBA(KEAOJOAIIPE.CPHAJOBJLKL);
		GKCAIGGFDLA.FOOCFPKFGFJ(KEAOJOAIIPE.GCOIBHGFMOC);
	}

	public void MHEEICBDOEE()
	{
		GKCAIGGFDLA?.MHEEICBDOEE();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		FJDGFPKBMCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target");
	}
}
