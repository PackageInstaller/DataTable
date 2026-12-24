namespace VGame.FunctionView
{
	public static class ConditionDescResolverRegistry
	{
		public delegate string ResolverFunc(ConditionDescContext ctx, object arg);

		public static string Resolve(string name, ConditionDescContext ctx, object arg)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(name == "scriptName")) ? 0 : 3);
					break;
				case 1:
					return ConditionDescResolverRegistry.ResolveIpName((arg));
				default:
					num = ((!(name == "ipName")) ? 2 : 1);
					break;
				case 3:
					return ConditionDescResolverRegistry.ResolveScriptName((arg));
				case 0:
					Log.LogError((string)("[ConditionDesc] 未注册的解析器: {0}"), (string)(name));
					return null;
				}
			}
		}

		private static string ResolveIpName(object arg)
		{
			int num = 2;
			CIPCharacter cIPCharacter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CIPCharacter)(cIPCharacter)).Name;
				case 0:
					Log.LogWarning((string)("[ConditionDesc] TbIPCharacter 未找到 id={0}"), (num2));
					return num2.ToString();
				}
				num2 = ConditionDescResolverRegistry.ConvertToInt((arg));
				cIPCharacter = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)(num2));
				num = ((cIPCharacter == null) ? 0 : 1);
			}
		}

		private static string ResolveScriptName(object arg)
		{
			int num = 2;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Name), (((byte)(0))) != 0);
				case 0:
					Log.LogWarning((string)("[ConditionDesc] TbCultivationScript 未找到 id={0}"), (num2));
					return num2.ToString();
				}
				num2 = ConditionDescResolverRegistry.ConvertToInt((arg));
				cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num2));
				num = ((cCultivationScript == null) ? 0 : 1);
			}
		}

		private static int ConvertToInt(object value)
		{
			int num = ((value != null) ? 1 : 6);
			Enum obj = default;
			int result3 = default;
			int result = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					obj = value as Enum;
					num = ((obj == null) ? 4 : 3);
					continue;
				case 8:
					num2 = 0;
					break;
				default:
					num = ((value is int) ? 7 : 5);
					continue;
				case 0:
					return result3;
				case 4:
				{
					if (int.TryParse(value.ToString(), out var result2))
					{
						num2 = result2;
						break;
					}
					num = 8;
					continue;
				}
				case 6:
					return 0;
				case 2:
					return result;
				case 3:
					return Convert.ToInt32(obj);
				case 7:
					result = (int)value;
					num = 2;
					continue;
				}
				result3 = num2;
				num = 0;
			}
		}
	}
}
