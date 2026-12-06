using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class HitFx : MonoBehaviour
{
	private float OELLPPEOGOG = 1f;

	private float CBNEDKGBAFE;

	private void OnEnable()
	{
		CBNEDKGBAFE = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
	}

	private void Update()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CBNEDKGBAFE >= OELLPPEOGOG)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IOLEOBBADCE(this);
		}
	}
}
