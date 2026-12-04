using System;
using System.Collections.Generic;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAAimCenterColorProcess : IUTCAModelProcess<UTCAAimCenterColorParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAWeaponBaseDataCollection weaponDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAAimCenterColorParam>> monoOperators { get; set; }

	public UTCAAimCenterColorParam Param { get; set; }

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
	}

	public void DisposeProgress()
	{
		weaponDataCollection = null;
	}

	protected void UpdateCrosshairHitEnemyEtc()
	{
		if (weaponDataCollection.fireLogic == null)
		{
			return;
		}
		bool crosshairHitEnemyEtc = Param.crosshairHitEnemyEtc;
		bool crosshairHitEnemyEtc2 = weaponDataCollection.fireLogic.m_CrosshairHitEnemyEtc;
		if (weaponDataCollection.world != null && !weaponDataCollection.world.IsStandalone && !LevelUtils.CheckLevelState(weaponDataCollection.world, LevelState.Playing))
		{
			Param.crosshairHitEnemyEtc = false;
			{
				foreach (IUTCAMonoOperator<UTCAAimCenterColorParam> monoOperator in monoOperators)
				{
					monoOperator.OperateMono(Param);
				}
				return;
			}
		}
		if (crosshairHitEnemyEtc == crosshairHitEnemyEtc2)
		{
			return;
		}
		Param.crosshairHitEnemyEtc = crosshairHitEnemyEtc2;
		foreach (IUTCAMonoOperator<UTCAAimCenterColorParam> monoOperator2 in monoOperators)
		{
			monoOperator2.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
