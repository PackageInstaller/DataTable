using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class EnemyCustomizationUtility
{
	public static bool GetGroupCustomAppearanceData(int groupId, out EnemyGroupCustomAppearanceData customData)
	{
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(groupId);
		if (data == null)
		{
			customData = default;
			return false;
		}
		List<int> enemyList = data.GetEnemyList();
		if (enemyList == null)
		{
			customData = default;
			return false;
		}
		for (int i = 0; i < enemyList.Count; i++)
		{
			TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyList.get_Item(i));
			if (data2 == null)
			{
				continue;
			}
			TDEnemy data3 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data2.enemyId);
			if (data3 == null)
			{
				continue;
			}
			int petId = data3.petId;
			if (!(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(petId) == null))
			{
				var (num, num2, num3) = TDPetCustomizedTable.ResolvePetCustomizedVariant(petId);
				if (num > 0)
				{
					customData.specialType = ((num3 <= 0) ? 1 : 3);
				}
				else if (num2 > 0)
				{
					customData.specialType = ((num3 > 0) ? 5 : 4);
				}
				else
				{
					customData.specialType = ((num3 > 0) ? 2 : 0);
				}
				if (customData.specialType > 0)
				{
					customData.specialIndex = i;
					customData.color = num;
					customData.colorful = num2;
					return true;
				}
			}
		}
		customData = default;
		return false;
	}
}
