using System;
using System.Collections.Generic;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAShowDistanceProcess : IUTCAModelProcess<UTCAShowDistanceParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAWeaponBaseDataCollection weaponDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAShowDistanceParam>> monoOperators { get; set; }

	public UTCAShowDistanceParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		weaponDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
	}

	public void TickProgress()
	{
		UpdateCurrentWeaponParam();
	}

	private void UpdateCurrentWeaponParam()
	{
		AimHelperDataComponent aimHelperDataComponent = weaponDataCollection.world?.GetSingletonComponent<AimHelperDataComponent>();
		if (aimHelperDataComponent == null)
		{
			return;
		}
		Param.distance = aimHelperDataComponent.distance;
		foreach (IUTCAMonoOperator<UTCAShowDistanceParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void DisposeProgress()
	{
		weaponDataCollection = null;
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
