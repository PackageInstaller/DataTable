using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Lens.Gameplay.Home;

public static class AOIGroupedDebugHelper
{
	public static string ValidateGroupConfig(AOIGroupConfig config)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"=== 检查分组配置：{config.GroupType} ===");
		if (config.Entities == null || config.Entities.Length == 0)
		{
			stringBuilder.AppendLine("⚠ 警告：分组下没有配置任何个体");
			return stringBuilder.ToString();
		}
		int num = 0;
		for (int i = 0; i < config.Entities.Length; i++)
		{
			num += config.Entities[i].MaxCount;
		}
		stringBuilder.AppendLine($"分组总上限：{config.MaxTotalCount}");
		stringBuilder.AppendLine($"个体上限总和：{num}");
		if (num < config.MaxTotalCount)
		{
			stringBuilder.AppendLine($"⚠ 警告：个体上限总和({num})小于分组总上限({config.MaxTotalCount})");
			stringBuilder.AppendLine($"  建议将分组总上限降低至{num}或提高个体上限");
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int j = 0; j < config.Entities.Length; j++)
		{
			int priority = config.Entities[j].Priority;
			if (dictionary.ContainsKey(priority))
			{
				dictionary.get_Item(priority)++;
			}
			else
			{
				dictionary.set_Item(priority, 1);
			}
		}
		stringBuilder.AppendLine("优先级分布：");
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort((int a, int b) => b.CompareTo(a));
		foreach (int item in list)
		{
			stringBuilder.AppendLine($"  优先级{item}：{dictionary.get_Item(item)}个个体");
		}
		HashSet<EAOIEntityType> hashSet = new HashSet<EAOIEntityType>();
		HashSet<EAOIEntityType> hashSet2 = new HashSet<EAOIEntityType>();
		for (int num2 = 0; num2 < config.Entities.Length; num2++)
		{
			if (!hashSet.Add(config.Entities[num2].EntityType))
			{
				hashSet2.Add(config.Entities[num2].EntityType);
			}
		}
		if (hashSet2.Count > 0)
		{
			List<string> list2 = new List<string>();
			foreach (EAOIEntityType item2 in hashSet2)
			{
				list2.Add(item2.ToString());
			}
			stringBuilder.AppendLine("❌ 错误：存在重复的个体类型：" + string.Join(", ", list2));
		}
		else
		{
			stringBuilder.AppendLine("✓ 个体类型无重复");
		}
		return stringBuilder.ToString();
	}

	public static string GetAOIRangeVisualization(Vector2Int playerCell, int cellSize, float maxDistance)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== AOI范围可视化 ===");
		stringBuilder.AppendLine($"玩家格子位置：({playerCell.x}, {playerCell.y})");
		stringBuilder.AppendLine($"网格大小：{cellSize}m");
		stringBuilder.AppendLine($"最大距离：{maxDistance}m");
		int num = Mathf.CeilToInt(maxDistance / (float)cellSize);
		stringBuilder.AppendLine($"最大格子距离：{num}格");
		Vector2Int vector2Int = new Vector2Int(playerCell.x - num, playerCell.y - num);
		Vector2Int vector2Int2 = new Vector2Int(playerCell.x + num, playerCell.y + num);
		stringBuilder.AppendLine("AOI范围（格子）：");
		stringBuilder.AppendLine($"  X: [{vector2Int.x}, {vector2Int2.x}]");
		stringBuilder.AppendLine($"  Y: [{vector2Int.y}, {vector2Int2.y}]");
		stringBuilder.AppendLine($"  总面积：{(vector2Int2.x - vector2Int.x + 1) * (vector2Int2.y - vector2Int.y + 1)}格");
		return stringBuilder.ToString();
	}

	public static string GetPerformanceReport(AOIGroupedCollection collection)
	{
		if (collection == null)
		{
			return "集合为空";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== AOI性能报告 ===");
		stringBuilder.AppendLine($"总对象数：{collection.Count}");
		stringBuilder.AppendLine($"可见对象数：{collection.VisibleCount}");
		stringBuilder.AppendLine($"可见率：{((collection.Count > 0) ? ((float)collection.VisibleCount / (float)collection.Count * 100f) : 0f):F1}%");
		List<IHomeAOI> all = collection.GetAll();
		if (all.Count > 0)
		{
			int num = 0;
			for (int i = 0; i < all.Count; i++)
			{
				if (Mathf.Sqrt(all.get_Item(i).DistanceToPlayer) <= (float)collection.MaxAOIDistance)
				{
					num++;
				}
			}
			stringBuilder.AppendLine($"范围内对象数：{num}");
			stringBuilder.AppendLine($"范围外对象数：{all.Count - num}");
		}
		EAOIGroupType[] array = new EAOIGroupType[4]
		{
			EAOIGroupType.Building,
			EAOIGroupType.Crop,
			EAOIGroupType.NPC,
			EAOIGroupType.Kipo
		};
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("分组使用率：");
		EAOIGroupType[] array2 = array;
		foreach (EAOIGroupType eAOIGroupType in array2)
		{
			AOIGroupData groupData = collection.GetGroupData(eAOIGroupType);
			if (groupData != null)
			{
				float num2 = ((groupData.MaxTotalCount > 0) ? ((float)collection.OnGetGroupVisibleCount(eAOIGroupType) / (float)groupData.MaxTotalCount * 100f) : 0f);
				stringBuilder.AppendLine($"  {eAOIGroupType}: {collection.OnGetGroupVisibleCount(eAOIGroupType)}/{groupData.MaxTotalCount} ({num2:F1}%)");
			}
		}
		return stringBuilder.ToString();
	}
}
