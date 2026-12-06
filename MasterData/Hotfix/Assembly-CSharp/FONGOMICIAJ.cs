using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FONGOMICIAJ
{
	public int FBLOLLOFEGM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	public GFButton NILJJOGEGOD;

	private RectTransform HDNOCBKKKCH;

	private Animator PHLNMPFJHDJ;

	private RectTransform FOAMHCANCNA;

	public void PKBKGFGNFBL(FKDNMALGPJJ DMLAAAJAFLL, int JFDBEBMJNEE, CLHFHGJABNF AMNLAPCHKLM)
	{
		LDIMAGLOLCN.text = "0" + JFDBEBMJNEE;
		FBLOLLOFEGM = JFDBEBMJNEE;
		HDNOCBKKKCH.gameObject.SetActive(value: false);
		FOAMHCANCNA.gameObject.SetActive(value: false);
	}

	public void BIEEOMKECLI(bool JMIBAFKJDJF)
	{
		IIOABMACGMK.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public FONGOMICIAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		PHLNMPFJHDJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterChrPlotItemV2");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
	}
}
