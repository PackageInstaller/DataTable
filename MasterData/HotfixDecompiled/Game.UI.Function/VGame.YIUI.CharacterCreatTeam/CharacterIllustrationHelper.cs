namespace VGame.YIUI.CharacterCreatTeam
{
	public static class CharacterIllustrationHelper
	{
		public static string GetPath(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 3;
			string text2 = default;
			cfg.common.Texture texture = default;
			object obj3 = default;
			object obj4 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_0115;
				case 5:
				{
					cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(text2));
					if (texture2 == null)
					{
						texture = texture2;
						num = 4;
					}
					else
					{
						texture = texture2;
						num = 6;
					}
					break;
				}
				case 7:
				{
					string text = (string)obj3;
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text;
					}
					return null;
				}
				case 0:
					text2 = (string)obj4;
					if (string.IsNullOrWhiteSpace(text2))
					{
						return null;
					}
					num = 5;
					break;
				case 1:
					obj2 = null;
					goto IL_00ee;
				default:
				{
					cfg.ip_character.CIPCharacter cIPCharacter2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cIPCharacter2 == null)
					{
						cIPCharacter = cIPCharacter2;
						num = 1;
					}
					else
					{
						cIPCharacter = cIPCharacter2;
						num = 2;
					}
					break;
				}
				case 2:
					obj2 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Illustration;
					goto IL_00ee;
				case 6:
					{
						obj = ((cfg.common.Texture)(texture)).Path;
						goto IL_0115;
					}
					IL_00ee:
					obj4 = obj2;
					num = 0;
					break;
					IL_0115:
					obj3 = obj;
					num = 7;
					break;
				}
			}
		}

		public static void AddPath(List<string> lstRes, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!lstRes.Contains(text))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					lstRes.Add(text);
					return;
				}
				text = CharacterIllustrationHelper.GetPath((cfg.ip_character.IPCharacterEnum)((int)ip));
				if (text != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
