namespace VGame.Function
{
	public static class ActivityLifecycleRules
	{
		private sealed class DefaultRule : IActivityLifecycleRule
		{
			public bool IsCompleted(ActivityData data)
			{
				int num = 4;
				int num2 = default;
				ZoneActClientDetailInfo zoneActClientDetailInfo = default;
				RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 9:
						num2 = 0;
						goto IL_00f5;
					case 1:
						obj2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
						goto IL_019b;
					default:
						num = (data.ServerCompleted ? 2 : 7);
						break;
					case 13:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 5:
						repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj;
						if (repeatedField != null)
						{
							num = 6;
							break;
						}
						goto IL_0100;
					case 3:
						num = ((num2 < ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count) ? 10 : 12);
						break;
					case 11:
						num2 += 1;
						goto IL_00f5;
					case 0:
						obj2 = null;
						goto IL_019b;
					case 7:
					{
						ZoneActClientDetailInfo detail = data.Detail;
						if (detail == null)
						{
							zoneActClientDetailInfo = detail;
							num = 0;
						}
						else
						{
							zoneActClientDetailInfo = detail;
							num = 1;
						}
						break;
					}
					case 6:
						if (((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count == 0)
						{
							goto IL_0100;
						}
						num = 9;
						break;
					case 8:
						return (byte)(0) != 0;
					case 10:
						num = ((((ZoneActTaskDataItemMsg)(((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField))[(num2)])).Status == 2) ? 11 : 8);
						break;
					case 2:
						return (byte)(1) != 0;
					case 12:
						{
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						IL_019b:
						obj = obj2;
						num = 5;
						break;
						IL_0100:
						num = 13;
						break;
						IL_00f5:
						num = 3;
						break;
					}
				}
			}

			public bool IsVisibleWhenCompleted(ActivityData data)
			{
				return (uint)data.DisappearMode > (uint)(0);
			}
		}

		private static readonly DefaultRule s_Default = new DefaultRule();

		private static readonly Dictionary<EActShowType, IActivityLifecycleRule> s_Rules = new Dictionary<EActShowType, IActivityLifecycleRule>();

		public static void Register(EActShowType type, IActivityLifecycleRule rule)
		{
			switch ((rule != null) ? 1 : 0)
			{
			default:
				s_Rules.Remove(type);
				break;
			case 1:
				s_Rules[type] = rule;
				break;
			}
		}

		public static IActivityLifecycleRule Get(ActivityData data)
		{
			if (data != null)
			{
				switch (0)
				{
				}
				if (s_Rules.TryGetValue(data.Type, out var value))
				{
					return value;
				}
			}
			return s_Default;
		}
	}
}
