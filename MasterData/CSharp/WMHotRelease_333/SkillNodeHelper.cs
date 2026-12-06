public class SkillNodeHelper
{
	public static bool CheckArmyType(string paramStr, BaseUnitCtrl target)
	{
		if (paramStr == "-1")
		{
			return true;
		}
		string[] array = paramStr.Split('_');
		for (int i = 0; i < array.Length; i++)
		{
			ArmyType item = (ArmyType)int.Parse(array[i]);
			if (target.model.ArmyTypes.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckArmySoldier(string paramStr, BaseUnitCtrl target)
	{
		if (paramStr == "-1")
		{
			return true;
		}
		string[] array = paramStr.Split('_');
		for (int i = 0; i < array.Length; i++)
		{
			ArmySoldier armySoldier = (ArmySoldier)int.Parse(array[i]);
			if (target.model.ArmySoldier == armySoldier)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckArmySpecify(string paramStr, BaseUnitCtrl target)
	{
		if (paramStr == "-1")
		{
			return true;
		}
		string[] array = paramStr.Split('_');
		for (int i = 0; i < array.Length; i++)
		{
			ArmySpecify armySpecify = (ArmySpecify)int.Parse(array[i]);
			if (target.model.ArmySpecify == armySpecify)
			{
				return true;
			}
		}
		return false;
	}
}
