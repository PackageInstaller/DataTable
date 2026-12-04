namespace IQIGame.Onigao.GamePlay;

public static class APIUIInteractOption
{
	public static string GetOptionIcon(UIInteractOption.ResultType type, int questType)
	{
		switch (questType)
		{
		case 1:
			return "UILevelMain_OpitionIcon_11";
		case 2:
			return "UILevelMain_OpitionIcon_13";
		case 3:
			return "UILevelMain_OpitionIcon_12";
		case 4:
			return "UILevelMain_OpitionIcon_01";
		case 5:
			return "UILevelMain_OpitionIcon_01";
		case 6:
			return "UILevelMain_OpitionIcon_01";
		case 7:
			return "UILevelMain_OpitionIcon_14";
		case 8:
			return "UILevelMain_OpitionIcon_09";
		case 9:
			return "UILevelMain_OpitionIcon_06";
		case 10:
			return "UILevelMain_OpitionIcon_01";
		case 11:
			return "UILevelMain_OpitionIcon_15";
		default:
			return "UILevelMain_OpitionIcon_01";
		case 0:
			if (type == UIInteractOption.ResultType.StoryDialog)
			{
				return "UILevelMain_OpitionIcon_07";
			}
			return null;
		}
	}
}
