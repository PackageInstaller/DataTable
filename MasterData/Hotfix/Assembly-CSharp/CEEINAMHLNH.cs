using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEEINAMHLNH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image IFJAPIDJFEP;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text DCMBJCNLOPN;

	private Text MKAFMLDAKKO;

	private Animator IIELBLPBLKC;

	public void PKBKGFGNFBL(uint PAPJDGEPNMB, uint PLBJLNMMDCI, bool OMLFDMBPECE)
	{
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(PAPJDGEPNMB);
		AGAKLCLLJEN.JCDBOJLIDBB(IFJAPIDJFEP, APCFNMEIDEM.INFDKHBCLGO(dataById.HJANMMINPGN));
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, dataById.FGEANDDHBBM.EFBNCCHMFCE);
		AGAKLCLLJEN.MEGBENKDIPG(DCMBJCNLOPN, HOMJKCMHFCE.OEFJKLGKDEC(382145));
		uint num = 0u;
		int count = dataById.KAPIAFCKDFL.Count;
		int num2 = 0;
		for (int i = 0; i < count; i++)
		{
			uint num3 = dataById.KAPIAFCKDFL[i];
			if (PLBJLNMMDCI < num3)
			{
				num = num3;
				break;
			}
			num2++;
			if (i == count - 1)
			{
				num = num3;
			}
		}
		AGAKLCLLJEN.MEGBENKDIPG(ALECGJNLLNK, $"<color=#a8402b>{PLBJLNMMDCI}</color>/{num}");
		AGAKLCLLJEN.MEGBENKDIPG(MKAFMLDAKKO, $"{num2}/{count}");
		AGAKLCLLJEN.HOFNHGOGACB(IIELBLPBLKC, "Bool", !OMLFDMBPECE);
	}

	public void MHEEICBDOEE()
	{
		IIELBLPBLKC.keepAnimatorControllerStateOnDisable = false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IFJAPIDJFEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Buff");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		MKAFMLDAKKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Phase");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public CEEINAMHLNH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IIELBLPBLKC.keepAnimatorControllerStateOnDisable = true;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
