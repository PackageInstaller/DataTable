using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class HomeInfoParams : UIModuleOptions
{
	private static readonly Dictionary<int, DataConst.HomeLevelUnlockModuleType> ItemTypeToModuleType = new Dictionary<int, DataConst.HomeLevelUnlockModuleType>
	{
		[0] = DataConst.HomeLevelUnlockModuleType.None,
		[3] = DataConst.HomeLevelUnlockModuleType.CommonItem,
		[13] = DataConst.HomeLevelUnlockModuleType.Building,
		[25] = DataConst.HomeLevelUnlockModuleType.MountSaddle,
		[10] = DataConst.HomeLevelUnlockModuleType.Currency
	};

	public int itemType;

	public DataConst.HomeLevelUnlockModuleType moduleType;

	public int id;

	public override void OnReset()
	{
		itemType = 0;
		id = 0;
		moduleType = DataConst.HomeLevelUnlockModuleType.None;
	}

	public int GetModuleType()
	{
		if (moduleType != DataConst.HomeLevelUnlockModuleType.None)
		{
			return (int)moduleType;
		}
		if (ItemTypeToModuleType.TryGetValue(itemType, out var value))
		{
			return (int)value;
		}
		return 0;
	}
}
