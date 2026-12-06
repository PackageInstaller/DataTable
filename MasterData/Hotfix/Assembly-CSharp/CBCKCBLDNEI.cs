using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBCKCBLDNEI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NDKDJMEBOGA;

	private Image GCLAMIDCKEG;

	private RectTransform OEJJFBBMOGN;

	public GFButton NIALENCKBPJ => FFMKONOGMHJ;

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void PKBKGFGNFBL(PLLDEKBIMMH DMLAAAJAFLL)
	{
		DLKGNKNFGEA.gameObject.SetActive(!Singleton<HNODGCDADKL>.Instance.NEMFIMFAEHL(DMLAAAJAFLL.IHCHOJFOAAJ));
	}

	public CBCKCBLDNEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
	}

	public void CHCPAPEHNOG(bool BBIDFCCAKMM)
	{
		NIALENCKBPJ.interactable = !BBIDFCCAKMM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CNLCEMGCJGH(bool JMIBAFKJDJF)
	{
		NDKDJMEBOGA.gameObject.SetActive(JMIBAFKJDJF);
	}
}
