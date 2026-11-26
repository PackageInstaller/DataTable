using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_EnemySearchType : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		LockUtility.ETargetSelectionManualPreference eTargetSelectionManualPreference = LockUtility.ETargetSelectionManualPreference.None;
		if (value == 1)
		{
			eTargetSelectionManualPreference = LockUtility.ETargetSelectionManualPreference.MovementDirection;
		}
		else if (value == 2)
		{
			eTargetSelectionManualPreference = LockUtility.ETargetSelectionManualPreference.CameraDirection;
		}
		else if (value == 3)
		{
			eTargetSelectionManualPreference = LockUtility.ETargetSelectionManualPreference.Distance;
		}
		if (eTargetSelectionManualPreference != LockUtility.ETargetSelectionManualPreference.None)
		{
			LockUtility.TargetSelectionManualPreference = eTargetSelectionManualPreference;
		}
	}
}
