using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCAOverHotProcess : IUTCAModelProcess<UTCAOverHotParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAAmmoDataCollection AmmoDataCollection;

	private int frameCount;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAOverHotParam>> monoOperators { get; set; }

	public UTCAOverHotParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		AmmoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		Param.lerp = false;
		foreach (IUTCAMonoOperator<UTCAOverHotParam> monoOperator in monoOperators)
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
		Param.lerp = true;
		foreach (IUTCAMonoOperator<UTCAOverHotParam> monoOperator in monoOperators)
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
