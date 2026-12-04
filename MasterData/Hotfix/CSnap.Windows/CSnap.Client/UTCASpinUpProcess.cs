using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCASpinUpProcess : IUTCAModelProcess<UTCASpinUpParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	private int frameCount;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCASpinUpParam>> monoOperators { get; set; }

	public UTCASpinUpParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		Param.lerp = false;
		foreach (IUTCAMonoOperator<UTCASpinUpParam> monoOperator in monoOperators)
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
		foreach (IUTCAMonoOperator<UTCASpinUpParam> monoOperator in monoOperators)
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
		frameCount = 0;
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
