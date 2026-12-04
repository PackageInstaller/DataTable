using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCAPlayerHUDPrefabProcess : IUTCAModelProcess<UTCAPlayerHUDPrefabCreateParam>, IUTCAModelProcessBase, IResetable
{
	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAPlayerHUDPrefabCreateParam>> monoOperators { get; set; }

	public UTCAPlayerHUDPrefabCreateParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		Param.Enable = true;
		foreach (IUTCAMonoOperator<UTCAPlayerHUDPrefabCreateParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void OnUTCAPause()
	{
		Param.Enable = false;
		foreach (IUTCAMonoOperator<UTCAPlayerHUDPrefabCreateParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void DisposeProgress()
	{
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
