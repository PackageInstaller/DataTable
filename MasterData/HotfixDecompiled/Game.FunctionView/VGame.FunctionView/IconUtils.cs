namespace VGame.FunctionView
{
	public static class IconUtils
	{
		public const string CultivationStatusAtlas = "CultivationStatusBrief";

		public const int StatusIconScale = 1000;

		public static string GetStatusIconPath(string iconName)
		{
			int num = 1;
			Icon icon = default;
			while (true)
			{
				switch (num)
				{
				default:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(iconName));
					if (icon != null)
					{
						break;
					}
					return null;
				case 0:
					return ((Icon)(icon)).Path;
				}
				num = 0;
			}
		}
	}
}
