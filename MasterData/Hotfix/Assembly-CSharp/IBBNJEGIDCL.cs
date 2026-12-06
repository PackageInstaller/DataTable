using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBBNJEGIDCL
{
	private JADFKFJJPEG ANPMOCAKOOA;

	private float CBNEDKGBAFE;

	public bool OGNKJJLEODG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator KNLOEPNJDIK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EANFJGHKCNK()
	{
		OGNKJJLEODG = false;
		ANPMOCAKOOA.OHAEBPGPOFC(this);
	}

	public IBBNJEGIDCL(Transform IIHMKDNGOAA, JADFKFJJPEG OENHPMBDGMN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ANPMOCAKOOA = OENHPMBDGMN;
	}

	public void LKOLLIOIEBI()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE > 1f)
		{
			OGNKJJLEODG = true;
		}
	}

	public void LPGHBBNLIFA(Vector3 PLBJLNMMDCI, int LOKMLJIFKIO, bool OAPPFGCJBJJ, bool EOODJGMBMDG)
	{
		CBNEDKGBAFE = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		if (LOKMLJIFKIO > 0)
		{
			ALECGJNLLNK.text = LOKMLJIFKIO.ToString();
		}
		else
		{
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(410514);
		}
		if (!EOODJGMBMDG)
		{
			if (!OAPPFGCJBJJ)
			{
				KNLOEPNJDIK.SetInteger("Switch", 0);
			}
			else
			{
				KNLOEPNJDIK.SetInteger("Switch", 1);
			}
		}
		else if (!OAPPFGCJBJJ)
		{
			KNLOEPNJDIK.SetInteger("Switch", 2);
		}
		else
		{
			KNLOEPNJDIK.SetInteger("Switch", 3);
		}
		if (OAPPFGCJBJJ)
		{
			KNLOEPNJDIK.SetTrigger("Crit");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("Base");
		}
		Camera camera = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera;
		Camera cam = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		Vector3 vector = camera.WorldToScreenPoint(PLBJLNMMDCI);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(IIOABMACGMK.parent.AJCPPGBMDJO(), vector, cam, out var localPoint);
		IIOABMACGMK.AJCPPGBMDJO().anchoredPosition = localPoint + new Vector2(0f, 100f);
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
