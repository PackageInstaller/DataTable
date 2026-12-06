using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class EffectTime : MonoBehaviour
{
	private float OELLPPEOGOG = 2f;

	private float CBNEDKGBAFE;

	private void Update()
	{
		if (!(OELLPPEOGOG <= 0f) && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= OELLPPEOGOG)
		{
			gameObject.SetActive(value: false);
		}
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		OELLPPEOGOG = 0f;
		gameObject.SetActive(JMIBAFKJDJF);
	}

	public void LEEGGLBECPL(float OABLKEALCBB)
	{
		OELLPPEOGOG = OABLKEALCBB;
		CBNEDKGBAFE = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		gameObject.SetActive(value: true);
	}
}
