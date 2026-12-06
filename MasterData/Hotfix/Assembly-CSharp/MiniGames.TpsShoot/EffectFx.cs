using System;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class EffectFx : MonoBehaviour
{
	public float lifeTime = 2f;

	private float CBNEDKGBAFE;

	private Action PBDCBFBPCBK;

	private void OnEnable()
	{
		CBNEDKGBAFE = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
	}

	public void LEEGGLBECPL(float OABLKEALCBB, Action CHGNFMMNLPP = null)
	{
		lifeTime = OABLKEALCBB;
		PBDCBFBPCBK = CHGNFMMNLPP;
	}

	private void Update()
	{
		if (lifeTime != 0f && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= lifeTime)
		{
			NALMLFBHNBK();
		}
	}

	public void NALMLFBHNBK()
	{
		PBDCBFBPCBK?.Invoke();
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.EMJCCHEBJFC(this);
	}
}
