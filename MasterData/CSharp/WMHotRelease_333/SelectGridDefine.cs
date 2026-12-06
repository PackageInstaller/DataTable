using System.Collections.Generic;

public class SelectGridDefine
{
	private const string SelectGrid_attackable = "UIPrefabsInMap/SelectGrid/SelectGrid_attackable.prefab";

	private const string SelectGrid_skill = "UIPrefabsInMap/SelectGrid/SelectGrid_skill_2.prefab";

	private const string SelectGrid_skill_green = "UIPrefabsInMap/SelectGrid/SelectGrid_skill_3.prefab";

	private const string SelectGrid_dengerous = "UIPrefabsInMap/SelectGrid/SelectGrid_dengerous.prefab";

	private const string SelectGrid_formation = "UIPrefabsInMap/SelectGrid/SelectGrid_formation.prefab";

	private const string SelectGrid_walkable = "UIPrefabsInMap/SelectGrid/SelectGrid_walkable.prefab";

	private const string SelectGrid_bomb = "UIPrefabsInMap/SelectGrid/SelectGrid_attackable.prefab";

	private const string SelectGrid_DoubleCover = "UIPrefabsInMap/SelectGrid/SelectGrid_DoubleCover.prefab";

	private const string SelectGrid_TargetCombo = "UIPrefabsInMap/SelectGrid/SelectGrid_TargetCombo.prefab";

	public const string SeletGridHotPath = "UIPrefabsInMap/SelectGrid/";

	public static Dictionary<MapGridType, string> GridType2PathMap = new Dictionary<MapGridType, string>
	{
		{
			MapGridType.Attackable,
			"UIPrefabsInMap/SelectGrid/SelectGrid_attackable.prefab"
		},
		{
			MapGridType.Dengerous,
			"UIPrefabsInMap/SelectGrid/SelectGrid_dengerous.prefab"
		},
		{
			MapGridType.Formation,
			"UIPrefabsInMap/SelectGrid/SelectGrid_formation.prefab"
		},
		{
			MapGridType.Repair,
			"UIPrefabsInMap/SelectGrid/SelectGrid_DoubleCover.prefab"
		},
		{
			MapGridType.Walkable,
			"UIPrefabsInMap/SelectGrid/SelectGrid_walkable.prefab"
		},
		{
			MapGridType.Bomb,
			"UIPrefabsInMap/SelectGrid/SelectGrid_attackable.prefab"
		},
		{
			MapGridType.DoubleCover,
			"UIPrefabsInMap/SelectGrid/SelectGrid_DoubleCover.prefab"
		},
		{
			MapGridType.TargetCombo,
			"UIPrefabsInMap/SelectGrid/SelectGrid_TargetCombo.prefab"
		},
		{
			MapGridType.Skill,
			"UIPrefabsInMap/SelectGrid/SelectGrid_skill_2.prefab"
		},
		{
			MapGridType.SkillGreen,
			"UIPrefabsInMap/SelectGrid/SelectGrid_skill_3.prefab"
		}
	};

	public static MapGridType GetValidSkillIndicator(string param)
	{
		if (string.IsNullOrEmpty(param) || param == "0")
		{
			return MapGridType.Skill;
		}
		MapGridType mapGridType = (MapGridType)int.Parse(param);
		if (GridType2PathMap.ContainsKey(mapGridType))
		{
			return mapGridType;
		}
		return MapGridType.Skill;
	}
}
