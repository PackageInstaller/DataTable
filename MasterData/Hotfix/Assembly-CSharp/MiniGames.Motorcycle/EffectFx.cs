using System;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class EffectFx : MonoBehaviour
{
	private float OELLPPEOGOG = 2f;

	private float CBNEDKGBAFE;

	private Action PBDCBFBPCBK;

	public void LEEGGLBECPL(float OABLKEALCBB, Action CHGNFMMNLPP = null)
	{
		OELLPPEOGOG = OABLKEALCBB;
		PBDCBFBPCBK = CHGNFMMNLPP;
	}

	private void Update()
	{
		if (OELLPPEOGOG != 0f && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= OELLPPEOGOG)
		{
			NALMLFBHNBK();
		}
	}

	private void OnEnable()
	{
		CBNEDKGBAFE = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
	}

	public void NALMLFBHNBK()
	{
		PBDCBFBPCBK?.Invoke();
		Singleton<DPONOAHHMCK>.Instance.EMJCCHEBJFC(this);
	}
}
