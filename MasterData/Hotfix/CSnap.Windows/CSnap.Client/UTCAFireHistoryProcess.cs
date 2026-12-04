using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCAFireHistoryProcess : IUTCAModelProcess<UTCAFireHistoryParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAWeaponBaseDataCollection weaponDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAFireHistoryParam>> monoOperators { get; set; }

	public UTCAFireHistoryParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		weaponDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void TickProgress()
	{
		UpdateFireHistory();
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
		foreach (IUTCAMonoOperator<UTCAFireHistoryParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void DisposeProgress()
	{
		weaponDataCollection = null;
	}

	protected void UpdateFireHistory()
	{
		if (weaponDataCollection.world == null)
		{
			return;
		}
		_ = weaponDataCollection.fireLogic;
		foreach (IUTCAMonoOperator<UTCAFireHistoryParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
