using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHMAPPFLDKC
{
	private List<APBJFEJCGIM> BFPOFNNHPPH = new List<APBJFEJCGIM>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild AHPCFMLILKC;

	public CHMAPPFLDKC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AHPCFMLILKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Avg");
	}

	public void PKBKGFGNFBL(LEDCKKAJJIN DMLAAAJAFLL)
	{
		DCLHIBHKHKB.text = DMLAAAJAFLL.GEOOFOBMFBF.EFBNCCHMFCE;
		List<BGHLHDGGANB> list = Singleton<DMDCDBLCFBL>.Instance.AEPEPHDEEJC(DMLAAAJAFLL.OMPKIALFHKL);
		for (int i = 0; i < list.Count; i++)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(list.get_Item(i).IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.CharacterDaily))
			{
				APBJFEJCGIM aPBJFEJCGIM;
				if (BFPOFNNHPPH.Count > i)
				{
					aPBJFEJCGIM = BFPOFNNHPPH.get_Item(i);
				}
				else
				{
					aPBJFEJCGIM = new APBJFEJCGIM(AHPCFMLILKC.GHHMGPGKEBD());
					BFPOFNNHPPH.Add(aPBJFEJCGIM);
				}
				aPBJFEJCGIM.PKBKGFGNFBL(list.get_Item(i));
			}
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			for (int i = 0; i < BFPOFNNHPPH.Count; i++)
			{
				BFPOFNNHPPH.get_Item(i).MHEEICBDOEE();
			}
			BFPOFNNHPPH.Clear();
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
