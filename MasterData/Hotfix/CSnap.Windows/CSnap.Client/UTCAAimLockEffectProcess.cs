using System;
using System.Collections.Generic;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAAimLockEffectProcess : IUTCAModelProcess<UTCAAimLockEffectParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAWeaponBaseDataCollection weaponDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAAimLockEffectParam>> monoOperators { get; set; }

	public UTCAAimLockEffectParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		weaponDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void TickProgress()
	{
		UpdateCrosshairHitEnemyEtc();
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
		Param.ChangeCrossHairState = true;
		foreach (IUTCAMonoOperator<UTCAAimLockEffectParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void DisposeProgress()
	{
		weaponDataCollection = null;
	}

	protected void UpdateCrosshairHitEnemyEtc()
	{
		if (weaponDataCollection.world == null)
		{
			return;
		}
		AimHelperDataComponent singletonComponent = weaponDataCollection.world.GetSingletonComponent<AimHelperDataComponent>();
		Param.ChangeCrossHairState = false;
		Param.Component = singletonComponent;
		Param.World = weaponDataCollection.world;
		foreach (IUTCAMonoOperator<UTCAAimLockEffectParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
