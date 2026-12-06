using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CKFOPAAOKGI
{
	private uint GLMHFKJLMDP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GENMHKJFOHG;

	private Text DCLHIBHKHKB;

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject MDLJCPCEJCM)
	{
		CLHFHGJABNF lCHDHKPOFMB = Singleton<CBKFICBBIIB>.Instance.JBMPKKPDEFD(GLMHFKJLMDP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterAvgPanel, lCHDHKPOFMB);
	}

	public CKFOPAAOKGI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(GENMHKJFOHG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			CLHFHGJABNF lCHDHKPOFMB = Singleton<CBKFICBBIIB>.Instance.JBMPKKPDEFD(GLMHFKJLMDP);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterAvgPanel, lCHDHKPOFMB);
		};
	}

	public void PKBKGFGNFBL(LEDCKKAJJIN DMLAAAJAFLL)
	{
		GLMHFKJLMDP = DMLAAAJAFLL.KOPEKKOAHAD;
		DCLHIBHKHKB.text = DMLAAAJAFLL.KCMOFNBPBLH.EFBNCCHMFCE;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GENMHKJFOHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenterAvgListItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}
}
