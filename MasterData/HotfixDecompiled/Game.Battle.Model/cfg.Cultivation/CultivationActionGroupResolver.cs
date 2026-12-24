namespace cfg.Cultivation
{
	public static class CultivationActionGroupResolver
	{
		public const int DefaultStateID = 0;

		public unsafe static CCultivationActionGroup Resolve(Tables tables, IReadOnlyList<int> stateIDs, cfg.ip_character.IPCharacterEnum character, int camTemplateID, int positionID)
		{
			int num = 9;
			CCultivationActionGroup cCultivationActionGroup2 = default;
			CCultivationActionGroup cCultivationActionGroup3 = default;
			int num2 = default;
			CCultivationActionRule cCultivationActionRule = default;
			CCultivationActionGroup result = default;
			TbCultivationActionRule tbCultivationActionRule = default;
			int num3 = default;
			while (true)
			{
				CCultivationActionGroup cCultivationActionGroup;
				switch (num)
				{
				case 0:
					cCultivationActionGroup2 = cCultivationActionGroup3;
					num2 = ((CCultivationActionRule)(cCultivationActionRule)).ActionPriority;
					goto IL_004a;
				case 4:
					cCultivationActionGroup = cCultivationActionGroup2;
					if (cCultivationActionGroup == null)
					{
						result = cCultivationActionGroup;
						num = 6;
						break;
					}
					goto IL_0171;
				default:
					tbCultivationActionRule = ((Tables)(tables)).TbCultivationActionRule;
					cCultivationActionGroup2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (stateIDs != null)
					{
						num = 7;
						break;
					}
					goto IL_0132;
				case 6:
					cCultivationActionGroup = ((TbCultivationActionRule)(tbCultivationActionRule)).GetActionGroup((0), (camTemplateID), (cfg.ip_character.IPCharacterEnum)((int)character), (positionID));
					goto IL_0171;
				case 2:
					num3 += 1;
					goto IL_010c;
				case 1:
					if (!((TbCultivationActionRule)(tbCultivationActionRule)).TryGetActionGroup((stateIDs[num3]), (camTemplateID), (cfg.ip_character.IPCharacterEnum)((int)character), (positionID), out cCultivationActionRule, out cCultivationActionGroup3))
					{
						goto IL_004a;
					}
					if (cCultivationActionGroup2 != null)
					{
						num = 8;
						break;
					}
					goto IL_0143;
				case 5:
					if (num3 < stateIDs.Count)
					{
						num = 1;
						break;
					}
					goto IL_0132;
				case 7:
					num3 = 0;
					goto IL_010c;
				case 8:
					if (((CCultivationActionRule)(cCultivationActionRule)).ActionPriority < num2)
					{
						goto IL_004a;
					}
					goto IL_0143;
				case 3:
					{
						return result;
					}
					IL_004a:
					num = 2;
					break;
					IL_0171:
					result = cCultivationActionGroup;
					num = 3;
					break;
					IL_0143:
					num = 0;
					break;
					IL_010c:
					num = 5;
					break;
					IL_0132:
					num = 4;
					break;
				}
			}
		}
	}
}
