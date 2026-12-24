namespace VGame.YIUI.ActivityCenter
{
	internal static class ActivityName
	{
		private const string DefaultRuleTitle = "规则说明";

		public static string Get(ActivityData data)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ActivityName.ResolveTextId((ActivityData)(data));
					if (num2 <= 0)
					{
						return string.Empty;
					}
					break;
				case 0:
					return Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				num = 0;
			}
		}

		public static string GetRuleTitle(ActivityData data)
		{
			return ActivityName.GetRuleTitle((string)(ActivityName.Get((ActivityData)(data))));
		}

		public static string GetRuleTitle(string name)
		{
			switch (0)
			{
			default:
				if (!string.IsNullOrEmpty(name))
				{
					return name;
				}
				return "规则说明";
			}
		}

		private static int ResolveTextId(ActivityData data)
		{
			int num = ((data != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					if (data.Cfg != null)
					{
						num = 7;
						break;
					}
					goto IL_0085;
				case 9:
					return ExprUtility.Multiply((-1691519837), (0));
				case 8:
					if (data.Skin != null)
					{
						num = 3;
						break;
					}
					goto IL_003e;
				case 2:
					num = ((data.Cfg == null) ? 9 : 1);
					break;
				case 3:
					if (data.Skin.NameId > 0)
					{
						num = 5;
						break;
					}
					goto IL_003e;
				default:
					return ExprUtility.Multiply((-1691519837), (0));
				case 7:
					if (((CActConfig)(data.Cfg)).ShortName > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0085;
				case 5:
					return data.Skin.NameId;
				case 6:
					return ((CActConfig)(data.Cfg)).ShortName;
				case 1:
					{
						return ((CActConfig)(data.Cfg)).Name;
					}
					IL_0085:
					num = 8;
					break;
					IL_003e:
					num = 2;
					break;
				}
			}
		}
	}
}
