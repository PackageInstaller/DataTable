using UnityEngine;

public class PlatesManager
{
	public static string ShowTitlePlate(GameObject parent, string title)
	{
		return TitlePlateCtrl.GetInstance(parent).Show(title);
	}

	public static string ShowRoundPlate(string content)
	{
		return RoundPlateCtrl.GetInstance().Show(content);
	}

	public static string ShowActionPlate(string content)
	{
		return ActionPlateCtrl.GetInstance().Show(content);
	}
}
