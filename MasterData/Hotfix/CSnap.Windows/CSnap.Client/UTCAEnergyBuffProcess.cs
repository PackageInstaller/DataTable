using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCAEnergyBuffProcess : IUTCAModelProcess<UTCAEnergyBuffParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAAmmoDataCollection AmmoDataCollection;

	private int frameCount;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAEnergyBuffParam>> monoOperators { get; set; }

	public UTCAEnergyBuffParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		AmmoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		foreach (IUTCAMonoOperator<UTCAEnergyBuffParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void TickProgress()
	{
		frameCount++;
		if (frameCount < 0)
		{
			return;
		}
		foreach (IUTCAMonoOperator<UTCAEnergyBuffParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
		frameCount = 0;
	}

	public void OnUTCAPause()
	{
	}

	public void DisposeProgress()
	{
		AmmoDataCollection = null;
		frameCount = 0;
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
