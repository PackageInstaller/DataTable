using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class RandomEvtLocalData : IClass
{
	public enum StepState
	{
		None,
		FirstOrLastTwo,
		Zero,
		InMiddleStep,
		Last
	}

	public int cfgId;

	public AssetOperation operation;

	public List<CheckPosData> checkPosDataList = new List<CheckPosData>();

	public List<List<int>> checkCond;

	public int beginTime;

	public int lastCheckTime;

	public int checkCD;

	public int overTimeInterval;

	public int curStep;

	public int stepCount;

	public int overTimeStep;

	public List<int> reward;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool IsOvertime()
	{
		return TimeUtility.NowServer - (double)beginTime >= (double)overTimeInterval;
	}

	public void ResetEvtState()
	{
		beginTime = int.MaxValue;
		lastCheckTime = 0;
		curStep = 0;
	}

	public StepState GetStepState()
	{
		if (curStep <= 0)
		{
			return StepState.Zero;
		}
		if (curStep >= stepCount)
		{
			return StepState.Last;
		}
		if (reward == null || reward.Count == 0)
		{
			if (curStep > 1 && curStep < stepCount)
			{
				return StepState.InMiddleStep;
			}
		}
		else if (curStep > 1 && curStep < stepCount - 1)
		{
			return StepState.InMiddleStep;
		}
		return StepState.FirstOrLastTwo;
	}

	public void OnReset()
	{
		cfgId = 0;
		operation.Dispose();
		operation = default;
		checkPosDataList.Clear();
		curStep = 0;
		stepCount = 0;
		lastCheckTime = 0;
		checkCD = 0;
		overTimeInterval = 0;
		overTimeStep = 0;
		if (checkCond != null)
		{
			checkCond.Clear();
		}
		reward = null;
	}
}
