using System;
using System.Collections.Generic;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAShowAutoFireProcess : IUTCAModelProcess<UTCAShowAutoFireParam>, IUTCAModelProcessBase, IResetable
{
	public UTCAWeaponBaseDataCollection WeaponDataCollection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAShowAutoFireParam>> monoOperators { get; set; }

	public UTCAShowAutoFireParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		WeaponDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		UpdateCurrentWeaponParam();
		Signals.Get<SettingChangeSignal>().AddListener(UpdateCurrentWeaponParam);
	}

	public void OnUTCAPause()
	{
		UpdateCurrentWeaponParam();
		Signals.Get<SettingChangeSignal>().RemoveListener(UpdateCurrentWeaponParam);
	}

	public void DisposeProgress()
	{
		WeaponDataCollection = null;
	}

	private void UpdateCurrentWeaponParam()
	{
		controller?.SendProcessCallBack(() =>
		{
			if (WeaponDataCollection != null)
			{
				AimHelperDataComponent aimHelperDataComponent = WeaponDataCollection.world?.GetSingletonComponent<AimHelperDataComponent>();
				if (aimHelperDataComponent != null)
				{
					EAutoFireType autoFireTypeFinal = aimHelperDataComponent.GetAutoFireTypeFinal();
					Param.isAutoFire = autoFireTypeFinal;
					foreach (IUTCAMonoOperator<UTCAShowAutoFireParam> monoOperator in monoOperators)
					{
						monoOperator.OperateMono(Param);
					}
				}
			}
		});
	}

	public void Reset()
	{
	}
}
