using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LAJIEEJDPAC
{
	private HGCHPJOHMAA GLGGJDFIDFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private ScrollListChild OEOABNGPAHJ;

	public void MHEEICBDOEE()
	{
		if (GLGGJDFIDFB != null)
		{
			GLGGJDFIDFB.MHEEICBDOEE();
			GLGGJDFIDFB = null;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		OEOABNGPAHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReputationTitle");
	}

	public LAJIEEJDPAC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(ABPEMDLFANE OMHKNCEOJCI)
	{
		EGGFMCMCMOK.text = OMHKNCEOJCI.CBKAMNBKFLA.EFBNCCHMFCE;
		if (GLGGJDFIDFB == null)
		{
			GLGGJDFIDFB = new HGCHPJOHMAA(OEOABNGPAHJ.GHHMGPGKEBD());
			string[] array = OMHKNCEOJCI.NLDIEBOKMDP.Split(':');
			LCNDODPFMJK dataById = LKPKEOCIFAI.PGCEGBCHNLE.GetDataById(uint.Parse(array[0]));
			if (dataById != null)
			{
				GLGGJDFIDFB.PKBKGFGNFBL(dataById.IHCHOJFOAAJ);
			}
			GLGGJDFIDFB.AEODKCAPBCM(NMBFAHLNFFF: false);
		}
	}
}
