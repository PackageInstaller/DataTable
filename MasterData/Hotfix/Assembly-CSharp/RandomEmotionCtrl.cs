using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RandomEmotionCtrl : MonoBehaviour
{
	public float maxInterval = 10f;

	public float minInterval = 5f;

	private Animator OKFLJFIDGIM;

	private float DEPDHNIBCJB;

	private int HJPADAKHDIK;

	public void EKELMLFAEFL()
	{
		if (HJPADAKHDIK > 0)
		{
			HJPADAKHDIK--;
			enabled = HJPADAKHDIK == 0;
		}
	}

	private void Update()
	{
		if (HJPADAKHDIK <= 0)
		{
			DEPDHNIBCJB -= Time.deltaTime;
			if (DEPDHNIBCJB <= 0f)
			{
				DEPDHNIBCJB = Random.Range(minInterval, maxInterval);
				OKFLJFIDGIM.SetTrigger("RandomEmotion");
			}
		}
	}

	private void OnDisable()
	{
		if (OKFLJFIDGIM != null)
		{
			OKFLJFIDGIM.ResetTrigger("RandomEmotion");
			OKFLJFIDGIM.SetTrigger("EmotionStop");
		}
	}

	private void OnEnable()
	{
		OKFLJFIDGIM = GetComponent<Animator>();
		DEPDHNIBCJB = Random.Range(minInterval, maxInterval);
	}

	public void FANBMNGPLKC()
	{
		HJPADAKHDIK++;
		enabled = false;
		OnDisable();
	}
}
