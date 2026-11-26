using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

public class BlinkEyes : MonoBehaviour
{
	private PlayableAnimator animator;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeAnimatorController ac;

	private RuntimeAnimatorControllerLayer headLayer;

	private RuntimeAnimatorControllerLayer baseLayer;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo baseState;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo headState;

	private float timer;

	public float minBlinkSec = 1f;

	public float maxBlinkSec = 3f;

	private float randomTime;

	private void Start()
	{
		animator = GetComponent<PlayableAnimator>();
		ac = animator.runtimeAnimatorController;
		randomTime = Random.Range(minBlinkSec, maxBlinkSec);
	}

	private void Update()
	{
		int layersCount = ac.layersCount;
		for (int i = 0; i < layersCount; i++)
		{
			RuntimeAnimatorControllerLayer runtimeAnimatorControllerLayer = ac.m_runtimeLayers.get_Item(i);
			if (runtimeAnimatorControllerLayer.layerName.Contains("Base Layer"))
			{
				baseLayer = runtimeAnimatorControllerLayer;
				baseState = baseLayer.GetCurrentStateInfo();
			}
			if (!runtimeAnimatorControllerLayer.layerName.Contains("head"))
			{
				continue;
			}
			headLayer = runtimeAnimatorControllerLayer;
			headState = headLayer.GetCurrentStateInfo();
			if (baseState.name.Contains("Personal"))
			{
				headLayer.SetSpeed(1f);
			}
			else if (baseState.name.Contains("Idle"))
			{
				timer += Time.deltaTime;
				if (timer >= randomTime)
				{
					headLayer.SetSpeed(1f);
				}
				if (headState.normalizedTime >= 0.9900000095367432)
				{
					headLayer.Play(headState.name, 0f);
					headLayer.SetSpeed(0f);
					randomTime = Random.Range(minBlinkSec, maxBlinkSec);
					timer = 0f;
				}
			}
		}
	}
}
