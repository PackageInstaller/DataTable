using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLBHEFKAGNF
{
	private float HAKHMKADMOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator KNLOEPNJDIK;

	public void AKPGFBCHOBE()
	{
		if (!(HAKHMKADMOO > 0f) && IIOABMACGMK.gameObject.activeSelf)
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
			HAKHMKADMOO = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		}
	}

	public void Update()
	{
		if (HAKHMKADMOO != 0f && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - HAKHMKADMOO > 2f)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			HAKHMKADMOO = 0f;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void LJLBLONNGIH(uint MHNEDBJJAJC, int ECAGICKDEEO)
	{
		NHELLOFIBCL dataById = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(MHNEDBJJAJC);
		if (dataById != null)
		{
			switch ((ADMJFBJEAGF)dataById.PAPJDGEPNMB)
			{
			case ADMJFBJEAGF.Elite:
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420006), ECAGICKDEEO);
				break;
			case ADMJFBJEAGF.Boss:
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420008), ECAGICKDEEO);
				break;
			}
			HAKHMKADMOO = 0f;
		}
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	public DLBHEFKAGNF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
