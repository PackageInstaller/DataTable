using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOFNPIFOCII
{
	public enum FBMEOLNLHJM
	{
		Gold,
		Silver,
		Copper,
		Iron,
		Plastics
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	public BOFNPIFOCII()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	public void BIPHEMFGAFD(Transform JOKHGFMKLHL, Transform NMMILDIJDLE)
	{
		GameObject gameObject = Object.Instantiate(JOKHGFMKLHL.gameObject, NMMILDIJDLE);
		CABFAEFNFJI(gameObject.transform);
	}

	public void PKBKGFGNFBL(int CNNMHCHBOMC, string HJANMMINPGN)
	{
		GCLAMIDCKEG.sprite = APCFNMEIDEM.DPGNFDFPKEM(HJANMMINPGN, JDBNPOCDIAA: true);
		ALECGJNLLNK.text = CNNMHCHBOMC.ToString();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void JFMPBAPKJHD(RectTransform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA.transform);
	}
}
