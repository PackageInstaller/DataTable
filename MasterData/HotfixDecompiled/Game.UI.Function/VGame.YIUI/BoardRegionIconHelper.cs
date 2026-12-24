namespace VGame.YIUI
{
	internal static class BoardRegionIconHelper
	{
		internal static Sprite LoadIcon(string iconName)
		{
			int num = 5;
			Icon icon = default;
			string text2 = default;
			string text3 = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
				{
					Icon icon2 = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(iconName));
					if (icon2 == null)
					{
						icon = icon2;
						num = 7;
					}
					else
					{
						icon = icon2;
						num = 6;
					}
					continue;
				}
				default:
					if (!string.IsNullOrWhiteSpace(iconName))
					{
						num = 0;
						continue;
					}
					return null;
				case 3:
					if (!string.IsNullOrWhiteSpace(text2))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					(text3, text2) = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(text));
					if (!string.IsNullOrWhiteSpace(text3))
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					return SpriteLoader.LoadSpriteByAtlas((string)(text3), (string)(text2), (string)(null));
				case 7:
					obj = null;
					goto IL_010f;
				case 1:
					text = (string)obj2;
					if (string.IsNullOrWhiteSpace(text))
					{
						return null;
					}
					num = 2;
					continue;
				case 6:
					{
						obj = ((Icon)(icon)).Path;
						goto IL_010f;
					}
					IL_010f:
					obj2 = obj;
					num = 1;
					continue;
				}
				break;
			}
			return null;
		}
	}
}
