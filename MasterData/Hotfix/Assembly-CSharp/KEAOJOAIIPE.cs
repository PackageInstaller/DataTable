using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEAOJOAIIPE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text IOJBJAMMPDH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
	}

	public KEAOJOAIIPE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public static void GCOIBHGFMOC(KEAOJOAIIPE OIAPNLFMIFI)
	{
		UnityEngine.Object.DestroyImmediate(OIAPNLFMIFI.IIOABMACGMK.gameObject);
	}

	public static KEAOJOAIIPE CPHAJOBJLKL(Transform IIHMKDNGOAA)
	{
		ScrollListChild component = IIHMKDNGOAA.GetComponent<ScrollListChild>();
		if (null == component)
		{
			return null;
		}
		return new KEAOJOAIIPE(AGAKLCLLJEN.KELFAFLJCMA(component.childItem.gameObject, IIHMKDNGOAA).transform);
	}

	public void GFLBMHNJPDB(BDNMKOMGJCE OIAPNLFMIFI)
	{
		try
		{
			string cKDEHPPKOEB = OIAPNLFMIFI.OMIBMHHMEMM.CKDEHPPKOEB;
			cKDEHPPKOEB = MHCKECCEIAH.GEFJENOHGNG(cKDEHPPKOEB);
			IOJBJAMMPDH.text = cKDEHPPKOEB;
			KNLOEPNJDIK.SetBool("Bool", OIAPNLFMIFI.BFNMHCFDELN == BAICNJEFMEH.Complete);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			IOJBJAMMPDH.text = string.Empty;
		}
	}
}
