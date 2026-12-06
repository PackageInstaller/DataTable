using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCCGPPLPPEK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private GFButton MPKOHBAKKFK;

	public NCCGPPLPPEK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		MPKOHBAKKFK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Go");
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(KJFMPCDFPCC ACMBMMEGJAF)
	{
		BALPIFAECBK.text = ACMBMMEGJAF.EFAOABPGIJN.EFBNCCHMFCE;
		MPKOHBAKKFK.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESPlayerRepositoryPanel);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
