using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EABDBIIIKEA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private Text DCMBJCNLOPN;

	private Image HKHBGEKCJPH;

	private Animator KNLOEPNJDIK;

	private Text ALECGJNLLNK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		HKHBGEKCJPH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Hook");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IHCHOJFOAAJ, uint ALILHFIFOGH = 0u)
	{
		EKGHIEDEMBA dataById = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(IHCHOJFOAAJ);
		JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), dataById.JJDBINEHHEK);
		DCMBJCNLOPN.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		uint num = 0u;
		if (ALILHFIFOGH != 0)
		{
			num = Singleton<DJPFBGFCPHG>.Instance.KNENEGNKHEB(ALILHFIFOGH);
		}
		else
		{
			ALILHFIFOGH = Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG();
			num = Singleton<DJPFBGFCPHG>.Instance.EDJOGLDMKIF;
		}
		int num2 = ((dataById.JJDBINEHHEK < num) ? 1 : ((dataById.JJDBINEHHEK == num) ? 2 : 0));
		KNLOEPNJDIK.SetInteger("Swicth", num2);
		ALECGJNLLNK.KJKHOEOBEPE(num2 == 0);
		uint num3 = Singleton<DJPFBGFCPHG>.Instance.OOEBCAOKHLM(dataById.JJDBINEHHEK, Singleton<DJPFBGFCPHG>.Instance.MGHAHEAOMCA);
		if (ALILHFIFOGH == Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG())
		{
			ALECGJNLLNK.text = $"{Singleton<DJPFBGFCPHG>.Instance.DOHNOKOAENJ}/{num3}";
		}
		else
		{
			ALECGJNLLNK.text = $"{Singleton<DJPFBGFCPHG>.Instance.MPCJLPPIEDK(ALILHFIFOGH)}/{num3}";
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public EABDBIIIKEA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
