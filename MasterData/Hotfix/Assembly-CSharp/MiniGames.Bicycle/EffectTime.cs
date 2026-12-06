using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Bicycle;

public class EffectTime : MonoBehaviour
{
	private float OELLPPEOGOG = 2f;

	private float CBNEDKGBAFE;

	private void Update()
	{
		if (!(OELLPPEOGOG <= 0f) && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= OELLPPEOGOG)
		{
			gameObject.SetActive(value: false);
		}
	}

	public void LEEGGLBECPL(float OABLKEALCBB)
	{
		OELLPPEOGOG = OABLKEALCBB;
		CBNEDKGBAFE = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
		gameObject.SetActive(value: true);
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		OELLPPEOGOG = 0f;
		gameObject.SetActive(JMIBAFKJDJF);
	}
}
