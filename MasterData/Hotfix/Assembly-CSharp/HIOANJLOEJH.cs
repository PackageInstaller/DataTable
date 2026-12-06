using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HIOANJLOEJH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text IOJBJAMMPDH;

	private Text AMFPGGLMNAH;

	private RectTransform LBJAMBJGDIO;

	public static void GCOIBHGFMOC(HIOANJLOEJH OIAPNLFMIFI)
	{
		UnityEngine.Object.DestroyImmediate(OIAPNLFMIFI.IIOABMACGMK.gameObject);
	}

	public static HIOANJLOEJH CPHAJOBJLKL(Transform IIHMKDNGOAA)
	{
		ScrollListChild component = IIHMKDNGOAA.GetComponent<ScrollListChild>();
		if (null == component)
		{
			return null;
		}
		return new HIOANJLOEJH(AGAKLCLLJEN.KELFAFLJCMA(component.childItem.gameObject, IIHMKDNGOAA).transform);
	}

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
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	public HIOANJLOEJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
	}

	public void GFLBMHNJPDB(BDNMKOMGJCE OIAPNLFMIFI)
	{
		try
		{
			PEOJLDELLEO pEOJLDELLEO = OIAPNLFMIFI.ICELJPLCFOI<PEOJLDELLEO>();
			string jLKAINFLEEA = OIAPNLFMIFI.OMIBMHHMEMM.CKDEHPPKOEB;
			if (pEOJLDELLEO != null)
			{
				jLKAINFLEEA = pEOJLDELLEO.GDBGPKAELPN();
			}
			jLKAINFLEEA = MHCKECCEIAH.GEFJENOHGNG(jLKAINFLEEA);
			IOJBJAMMPDH.text = jLKAINFLEEA;
			AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), OIAPNLFMIFI.OMIBMHHMEMM.GPBFNMIBNGM, OIAPNLFMIFI.OMIBMHHMEMM.GEHEJEKGCGI);
			KNLOEPNJDIK.SetBool("Bool", OIAPNLFMIFI.BFNMHCFDELN == BAICNJEFMEH.Complete);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			IOJBJAMMPDH.text = string.Empty;
			AMFPGGLMNAH.text = string.Empty;
		}
	}
}
