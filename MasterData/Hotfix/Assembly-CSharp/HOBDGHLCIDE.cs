using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOBDGHLCIDE
{
	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform NDKDJMEBOGA;

	private Image GCLAMIDCKEG;

	private RectTransform DLKGNKNFGEA;

	private RectTransform OEJJFBBMOGN;

	public GFButton NIALENCKBPJ => FFMKONOGMHJ;

	public void CNLCEMGCJGH(bool JMIBAFKJDJF)
	{
		NDKDJMEBOGA.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
	}

	public void PKBKGFGNFBL(PLLDEKBIMMH DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		DLKGNKNFGEA.gameObject.JMHGAPHAOEO(!Singleton<HNODGCDADKL>.Instance.FDHHDCGFNAA(DMLAAAJAFLL.IHCHOJFOAAJ));
	}

	public HOBDGHLCIDE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CHCPAPEHNOG(bool BBIDFCCAKMM)
	{
		NIALENCKBPJ.interactable = !BBIDFCCAKMM;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}
}
