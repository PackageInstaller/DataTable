using System;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class RangeItemEventDispatcher : MonoBehaviour
{
	public Action onEnable;

	public Action onDisable;

	public Action onDestroy;

	private void Awake()
	{
	}

	private void OnEnable()
	{
		onEnable?.Invoke();
	}

	private void OnDisable()
	{
		onDisable?.Invoke();
	}

	private void OnDestroy()
	{
		onDestroy?.Invoke();
	}
}
