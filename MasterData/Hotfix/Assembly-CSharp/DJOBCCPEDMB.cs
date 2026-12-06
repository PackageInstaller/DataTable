using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using XLua.LuaUiBind;

public class DJOBCCPEDMB
{
	private Enemy FDBOFJCOJNC;

	private RectTransform DFNEBELGMDI;

	private float DKNFOKGBJOJ = 1f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	public DJOBCCPEDMB(Transform IIHMKDNGOAA, RectTransform DFNEBELGMDI)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.DFNEBELGMDI = DFNEBELGMDI;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void Update()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState == PDHODOACMJP.Pause)
		{
			if (KNLOEPNJDIK != null)
			{
				KNLOEPNJDIK.enabled = false;
			}
		}
		else if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.enabled = true;
		}
		KNLOEPNJDIK.speed = DKNFOKGBJOJ * MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemyTimeScale;
		if (!(FDBOFJCOJNC == null))
		{
			Vector3 vector = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.WorldToScreenPoint(FDBOFJCOJNC.bindInfo.earlyWarning.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(DFNEBELGMDI, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			IIOABMACGMK.localPosition = localPoint;
		}
	}

	public void KFPGBENBMNM(Enemy LMCLLHKLKJH)
	{
		FDBOFJCOJNC = LMCLLHKLKJH;
		DKNFOKGBJOJ = 1f;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OFDDDGIHLCJ(float INGOEDLKKIC)
	{
		KNLOEPNJDIK.SetInteger("Color", 0);
		DKNFOKGBJOJ = 2f / INGOEDLKKIC;
	}
}
