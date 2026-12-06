using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPDMEPJCNLA
{
	private Color KMMNBNNKJGE;

	public static readonly Color LPCJICBJDDA = new Color32(byte.MaxValue, 94, 65, byte.MaxValue);

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LMOJAIEHJMC;

	private Text HJLIJCIHNEL;

	private Text JPKIFHNOCDI;

	private GFButton PEKBBEDNNEL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		HJLIJCIHNEL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Before");
		JPKIFHNOCDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_After");
		PEKBBEDNNEL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgIcon");
	}

	public void GFLBMHNJPDB(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public HPDMEPJCNLA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KMMNBNNKJGE = HJLIJCIHNEL.color;
	}

	public void MHEEICBDOEE()
	{
		HJLIJCIHNEL.color = KMMNBNNKJGE;
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, int OAOGNLALFOE)
	{
		LMOJAIEHJMC.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L);
		bool flag = num >= OAOGNLALFOE;
		HJLIJCIHNEL.IADCEMBKBHK(num.ToString());
		JPKIFHNOCDI.IADCEMBKBHK(OAOGNLALFOE.ToString());
		HJLIJCIHNEL.color = (flag ? KMMNBNNKJGE : LPCJICBJDDA);
	}
}
