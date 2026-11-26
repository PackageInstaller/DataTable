using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class WorldUnitCheckScanComponent : AzurUnitCheckScanComponent
{
	public override bool CheckCanScan()
	{
		if (belongObject?.belongUnit == null)
		{
			return false;
		}
		if (!(m_Target is WorldUnit worldUnit))
		{
			return false;
		}
		if (belongObject.belongUnit.IsFinish() || belongObject.belongUnit.CanClaimAllReward())
		{
			EWorldObjectType objectType = worldUnit.ObjectType;
			if (objectType != EWorldObjectType.Chest && objectType != EWorldObjectType.ChestWooden && objectType != EWorldObjectType.ChestSilver && objectType != EWorldObjectType.ChestIron && objectType != EWorldObjectType.ChestGold && objectType != EWorldObjectType.PuzzleChestItem)
			{
				return false;
			}
		}
		PlayableScanOverrideConfig playableScanOverrideConfig = belongObject.Cfg?.scanOverrideConfig;
		if (playableScanOverrideConfig != null)
		{
			return !playableScanOverrideConfig.banScan;
		}
		return true;
	}
}
