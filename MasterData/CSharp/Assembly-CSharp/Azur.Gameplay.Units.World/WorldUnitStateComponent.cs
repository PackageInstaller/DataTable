using System;
using Azur.Gameplay.World.Service.Map;

namespace Azur.Gameplay.Units.World;

public class WorldUnitStateComponent : AzurUnitComponent, ICommonStateBinder
{
	public WorldUnit TargetUnit;

	public int StateStep { get; protected set; }

	public bool StateComplete { get; protected set; }

	public int WorldBlood { get; protected set; }

	public event Action<bool, int, int> EventOnStateCompleteChange;

	public event Action<int> EventOnStateStepChange;

	public void ResetStateData()
	{
		SetStep(0);
		SetWorldBlood(0);
		SetStateComplete(complete: false);
	}

	public void SetStep(int step)
	{
		StateStep = step;
		EventOnStateStepChange?.Invoke(step);
	}

	public void TriggerNextStep()
	{
		StateStep++;
		EventOnStateStepChange?.Invoke(StateStep);
	}

	public void SetWorldBlood(int blood)
	{
		WorldBlood = blood;
	}

	public void SetStateComplete(bool complete)
	{
		StateComplete = complete;
		EventOnStateCompleteChange?.Invoke(complete, WorldBlood, StateStep);
	}

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
	}

	protected override void OnDispose()
	{
		StateStep = 0;
		WorldBlood = 0;
		StateComplete = false;
		TargetUnit = null;
		EventOnStateCompleteChange = null;
		EventOnStateStepChange = null;
	}
}
