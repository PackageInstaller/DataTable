using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

[RequireComponent(typeof(DOTweenAnimation))]
public class GFDOTweenVisualManager : MonoBehaviour
{
	public VisualManagerPreset preset;

	public OnEnableBehaviour onEnableBehaviour;

	public OnDisableBehaviour onDisableBehaviour;

	private bool JCHCBHHJPCO;

	private DOTweenAnimation PLCAJJIIMHI;

	private void Awake()
	{
		PLCAJJIIMHI = GetComponent<DOTweenAnimation>();
	}

	private void Update()
	{
		if (JCHCBHHJPCO && !(PLCAJJIIMHI == null))
		{
			JCHCBHHJPCO = false;
			PLCAJJIIMHI.DORestart(fromHere: true);
		}
	}

	private void OnEnable()
	{
		switch (onEnableBehaviour)
		{
		case OnEnableBehaviour.Play:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.RecreateTweenAndPlay();
			}
			break;
		case OnEnableBehaviour.Restart:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.RecreateTweenAndPlay();
			}
			break;
		case OnEnableBehaviour.RestartFromSpawnPoint:
			JCHCBHHJPCO = true;
			break;
		}
	}

	private void OnDisable()
	{
		JCHCBHHJPCO = false;
		switch (onDisableBehaviour)
		{
		case OnDisableBehaviour.Pause:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.DOPause();
			}
			break;
		case OnDisableBehaviour.Rewind:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.DORewind();
			}
			break;
		case OnDisableBehaviour.Kill:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.DOKill();
			}
			break;
		case OnDisableBehaviour.KillAndComplete:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.DOComplete();
				PLCAJJIIMHI.DOKill();
			}
			break;
		case OnDisableBehaviour.DestroyGameObject:
			if (PLCAJJIIMHI != null)
			{
				PLCAJJIIMHI.DOKill();
			}
			Object.Destroy(gameObject);
			break;
		}
	}
}
