using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_WayPointEventFinished)]
public class GuideConditionWayPointEventFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		string param = GetParam<string>(0);
		if (int.TryParse(param, out var result))
		{
			return gamePlayer._0024LrD(result);
		}
		string[] array = param.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out result) && gamePlayer._0024LrD(result))
			{
				return true;
			}
		}
		return false;
	}
}
