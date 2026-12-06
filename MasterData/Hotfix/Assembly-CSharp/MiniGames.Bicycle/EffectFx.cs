using System;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Bicycle;

public class EffectFx : MonoBehaviour
{
	private float OELLPPEOGOG = 2f;

	private float CBNEDKGBAFE;

	private Action PBDCBFBPCBK;

	public void NALMLFBHNBK()
	{
		PBDCBFBPCBK?.Invoke();
		Singleton<FDLFDDACDAN>.Instance.EMJCCHEBJFC(this);
	}

	private void OnEnable()
	{
		CBNEDKGBAFE = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
	}

	public void LEEGGLBECPL(float OABLKEALCBB, Action CHGNFMMNLPP = null)
	{
		OELLPPEOGOG = OABLKEALCBB;
		PBDCBFBPCBK = CHGNFMMNLPP;
	}

	private void Update()
	{
		if (OELLPPEOGOG != 0f && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= OELLPPEOGOG)
		{
			NALMLFBHNBK();
		}
	}
}
