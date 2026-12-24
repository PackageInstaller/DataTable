namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class PerformanceTypeUtil
	{
		private static readonly Dictionary<PerformanceType, string> s_descCache = PerformanceTypeUtil.BuildDescriptionCache();

		private static readonly PerformanceType[] s_allValues = (PerformanceType[])Enum.GetValues(typeof(PerformanceType));

		public static IReadOnlyList<PerformanceType> AllValues => s_allValues;

		public static string GetDescription(PerformanceType type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (s_descCache.TryGetValue(type, out var value))
					{
						return value;
					}
					break;
				}
				case 1:
					return type.ToString();
				}
				num = 1;
			}
		}

		public static bool IsDefined(PerformanceType type)
		{
			return Enum.IsDefined(typeof(PerformanceType), type);
		}

		private static Dictionary<PerformanceType, string> BuildDescriptionCache()
		{
			switch (0)
			{
			default:
			{
				Dictionary<PerformanceType, string> dictionary = new Dictionary<PerformanceType, string>();
				System.Type typeFromHandle = typeof(PerformanceType);
				IEnumerator enumerator = Enum.GetValues(typeFromHandle).GetEnumerator();
				try
				{
					System.ComponentModel.DescriptionAttribute customAttribute = default;
					PerformanceType key = default;
					FieldInfo field = default;
					string value = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (!string.IsNullOrEmpty(((System.ComponentModel.DescriptionAttribute)(customAttribute)).Description))
								{
									num = 1;
									continue;
								}
								goto IL_0116;
							case 0:
								break;
							default:
							{
								key = (PerformanceType)enumerator.Current;
								string text = key.ToString();
								field = typeFromHandle.GetField(text);
								value = text;
								if (field != null)
								{
									num = 2;
									continue;
								}
								goto IL_0116;
							}
							case 1:
								value = ((System.ComponentModel.DescriptionAttribute)(customAttribute)).Description;
								goto IL_0116;
							case 2:
								customAttribute = field.GetCustomAttribute<System.ComponentModel.DescriptionAttribute>((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
								if (customAttribute != null)
								{
									num = 5;
									continue;
								}
								goto IL_0116;
							case 4:
								{
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return dictionary;
								}
								IL_0116:
								num = 0;
								continue;
							}
							break;
						}
						dictionary[key] = value;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}
	}
}
