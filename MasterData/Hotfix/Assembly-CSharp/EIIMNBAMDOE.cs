using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIIMNBAMDOE
{
	private List<NJJHAPNDMOH> MCIHMMKHABM = new List<NJJHAPNDMOH>();

	private RectTransform ECKKFNNPDFE;

	private RectTransform ODOADBIHDBI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private RectTransform OLJJPJIEADF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EIIMNBAMDOE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ECKKFNNPDFE = OLJJPJIEADF.parent.GetComponent<RectTransform>();
		ODOADBIHDBI = IIOABMACGMK.GetComponent<RectTransform>();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		OLJJPJIEADF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpUpdates");
	}

	public void PKBKGFGNFBL(GPPFEPEJFKH DILDJBONAPE)
	{
		AEAEMNGPIFA.text = DILDJBONAPE.DKENEFLAICB;
		OLJJPJIEADF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		for (int i = 0; i < MCIHMMKHABM.Count; i++)
		{
			MCIHMMKHABM.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < DILDJBONAPE.GOCDFGIIOJO.Count; j++)
		{
			NJJHAPNDMOH nJJHAPNDMOH;
			if (MCIHMMKHABM.Count <= j)
			{
				nJJHAPNDMOH = new NJJHAPNDMOH(Object.Instantiate(OLJJPJIEADF, OLJJPJIEADF.parent));
				MCIHMMKHABM.Add(nJJHAPNDMOH);
			}
			else
			{
				nJJHAPNDMOH = MCIHMMKHABM.get_Item(j);
			}
			nJJHAPNDMOH.AGHHMENBCAK(IDJOLHPECMD: true);
			nJJHAPNDMOH.PKBKGFGNFBL(DILDJBONAPE.GOCDFGIIOJO.get_Item(j), j == DILDJBONAPE.GOCDFGIIOJO.Count - 1);
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
