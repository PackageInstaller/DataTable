using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class LuaLogic : MonoBehaviour
{
	public SplitCurveController controller;

	public GameObject role;

	private void OnEnable()
	{
		controller.AddEvent(null, null, ProcessEvent);
		controller.SetCargo(role);
		controller.StartMove();
	}

	private void OnDisable()
	{
		controller.EndMove();
		controller.SetCargo(null);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void ProcessEvent(int eventType, string value)
	{
		Debug.Log(eventType + " " + value);
		if (eventType == 2)
		{
			controller.SetCartRotationType(Convert.ToInt32(value));
		}
	}
}
