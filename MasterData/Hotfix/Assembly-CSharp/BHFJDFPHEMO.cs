using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHFJDFPHEMO
{
	private List<CKFOPAAOKGI> NKMHACOBDKB = new List<CKFOPAAOKGI>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GBPKIOJKBPO;

	private Text DCLHIBHKHKB;

	private ScrollListChild AHPCFMLILKC;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AHPCFMLILKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Avg");
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			for (int i = 0; i < NKMHACOBDKB.Count; i++)
			{
				NKMHACOBDKB.get_Item(i).MHEEICBDOEE();
			}
			NKMHACOBDKB.Clear();
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(OKFPIILDHKJ DMLAAAJAFLL)
	{
		DCLHIBHKHKB.text = DMLAAAJAFLL.KMPJGFBIHNN.EFBNCCHMFCE;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("ArchivesCenter", DMLAAAJAFLL.HIBFHPKDCLF);
		List<LEDCKKAJJIN> list = Singleton<DMDCDBLCFBL>.Instance.PMAOPADPPOJ(DMLAAAJAFLL.NMHECGKLEKN);
		for (int i = 0; i < list.Count; i++)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(list.get_Item(i).KOPEKKOAHAD, HOMJKCMHFCE.AMIMOHLAOML.CharacterAvg))
			{
				CKFOPAAOKGI cKFOPAAOKGI;
				if (NKMHACOBDKB.Count > i)
				{
					cKFOPAAOKGI = NKMHACOBDKB.get_Item(i);
				}
				else
				{
					cKFOPAAOKGI = new CKFOPAAOKGI(AHPCFMLILKC.GHHMGPGKEBD());
					NKMHACOBDKB.Add(cKFOPAAOKGI);
				}
				cKFOPAAOKGI.PKBKGFGNFBL(list.get_Item(i));
			}
		}
		AGHHMENBCAK(NKMHACOBDKB.Count > 0);
	}

	public BHFJDFPHEMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
