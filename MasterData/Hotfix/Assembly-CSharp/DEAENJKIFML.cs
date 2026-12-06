using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using XLua.LuaUiBind;

public class DEAENJKIFML
{
	private Enemy FDBOFJCOJNC;

	private MotorcycleObstacle OHIJEKBNFEO;

	private RectTransform OOMGHBBPAOJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	public DEAENJKIFML(Transform IIHMKDNGOAA, RectTransform OOMGHBBPAOJ)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.OOMGHBBPAOJ = OOMGHBBPAOJ;
	}

	public void ONCICCOEEMK(bool IDJOLHPECMD)
	{
		if (!(KNLOEPNJDIK == null))
		{
			if (IDJOLHPECMD)
			{
				KNLOEPNJDIK.SetTrigger("FadeIn");
			}
			else
			{
				KNLOEPNJDIK.SetTrigger("FadeOut");
			}
		}
	}

	public void KGGPGNHALPE()
	{
		FDBOFJCOJNC = null;
		OHIJEKBNFEO = null;
	}

	public bool ICCKPNKGKMJ()
	{
		return (FDBOFJCOJNC != null) | (OHIJEKBNFEO != null);
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	public void Update()
	{
		if (FDBOFJCOJNC == null && OHIJEKBNFEO == null)
		{
			ONCICCOEEMK(IDJOLHPECMD: false);
		}
		else if (FDBOFJCOJNC != null)
		{
			if (FDBOFJCOJNC.isDie)
			{
				FDBOFJCOJNC = null;
				ONCICCOEEMK(IDJOLHPECMD: false);
				return;
			}
			ONCICCOEEMK(IDJOLHPECMD: true);
			Vector3 vector = MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.mainCamera.WorldToScreenPoint(FDBOFJCOJNC.characterBindInfo.AKAFGKCGJBK().position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(OOMGHBBPAOJ, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			IIOABMACGMK.localPosition = localPoint;
		}
		else if (OHIJEKBNFEO != null)
		{
			if (!OHIJEKBNFEO.JMPMDLNJKKJ())
			{
				OHIJEKBNFEO = null;
				ONCICCOEEMK(IDJOLHPECMD: false);
				return;
			}
			ONCICCOEEMK(IDJOLHPECMD: true);
			Vector3 vector2 = MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.mainCamera.WorldToScreenPoint(OHIJEKBNFEO.transform.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(OOMGHBBPAOJ, vector2, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint2);
			IIOABMACGMK.localPosition = localPoint2;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KFPGBENBMNM(MotorcycleObstacle HIBEBMKDCCD)
	{
		OHIJEKBNFEO = HIBEBMKDCCD;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void KFPGBENBMNM(Enemy LMCLLHKLKJH)
	{
		FDBOFJCOJNC = LMCLLHKLKJH;
	}
}
