namespace cfg
{
	public static class DataExport
	{
		public static string CharacterEditorKey(this int id)
		{
			int num = 3;
			cfg.unit.CUnit cUnit = default;
			object value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					cUnit = ((TbPuppet)(((Tables)(CfgManager.tables)).TbPuppet)).GetOrDefault((id));
					goto IL_00a5;
				case 5:
					if (!string.IsNullOrEmpty((string)value))
					{
						num = 0;
						break;
					}
					return "CharacterCommon";
				case 4:
					obj = ((cfg.unit.CUnit)(cUnit)).EditorName;
					goto IL_00f9;
				default:
					cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((id));
					if (cUnit == null)
					{
						num = 1;
						break;
					}
					goto IL_00a5;
				case 2:
					cUnit = ((TbBattleItem)(((Tables)(CfgManager.tables)).TbBattleItem)).GetOrDefault((id));
					goto IL_002e;
				case 0:
					{
						return ((cfg.unit.CUnit)(cUnit)).EditorName;
					}
					IL_00a5:
					if (cUnit == null)
					{
						num = 2;
						break;
					}
					goto IL_002e;
					IL_00f9:
					value = obj;
					num = 5;
					break;
					IL_002e:
					if (cUnit == null)
					{
						obj = null;
						goto IL_00f9;
					}
					num = 4;
					break;
				}
			}
		}
	}
}
