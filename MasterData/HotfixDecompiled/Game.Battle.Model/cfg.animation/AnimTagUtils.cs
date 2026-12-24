namespace cfg.animation
{
	public static class AnimTagUtils
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<EAnimTag, ValueDropdownItem> <>9__6_1;

			internal ValueDropdownItem <TagDropDown>b__6_1(EAnimTag x)
			{
				return new ValueDropdownItem(x.ToString(), x);
			}
		}

		private static Dictionary<EAnimTag, EAnimTagType> TypeMap;

		private static Dictionary<EAnimTag, AnimTag> MainTag;

		public static void TryInit()
		{
			if (TypeMap != null && MainTag != null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				TypeMap = new Dictionary<EAnimTag, EAnimTagType>();
				MainTag = new Dictionary<EAnimTag, AnimTag>();
				IEnumerator enumerator = Enum.GetValues(typeof(EAnimTag)).GetEnumerator();
				try
				{
					EAnimTag eAnimTag = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								MainTag[eAnimTag] = new AnimTag((FP)(ExprUtility.Multiply((-1691519837), (0))), (FP)(ExprUtility.Multiply((-1691519837), (0))), eAnimTag, (FP)(ExprUtility.Multiply((-1691519837), (0))));
								break;
							default:
								eAnimTag = (EAnimTag)enumerator.Current;
								TypeMap[eAnimTag] = (EAnimTagType)((int)eAnimTag / 10000);
								if (((EAnimTag)((int)eAnimTag)).IsType((EAnimTagType)(71)))
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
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

		public static AnimTag GetMainTag(this EAnimTag tag)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					AnimTagUtils.TryInit();
					if (!((EAnimTag)((int)tag)).IsType((EAnimTagType)(71)))
					{
						return null;
					}
					break;
				case 0:
					return MainTag[tag];
				}
				num = 0;
			}
		}

		public static EAnimTagType GetTagType(this EAnimTag tag)
		{
			AnimTagUtils.TryInit();
			return TypeMap[tag];
		}

		public static bool IsType(this EAnimTag tag, EAnimTagType type)
		{
			AnimTagUtils.TryInit();
			return TypeMap[tag] == type;
		}

		public static IEnumerable TagDropDown(EAnimTagType type)
		{
			int num = 2;
			IEnumerable<EAnimTag> enumerable = default;
			Func<EAnimTag, ValueDropdownItem> func = default;
			while (true)
			{
				IEnumerable<EAnimTag> enumerable2;
				Func<EAnimTag, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__6_1 = (EAnimTag x) => new ValueDropdownItem(x.ToString(), x));
					goto IL_0090;
				default:
					enumerable2 = ((IEnumerable<EAnimTag>)(((IEnumerable)(Enum.GetValues(typeof(EAnimTag)))).Cast<EAnimTag>())).Where((Func<EAnimTag, bool>)((Func<EAnimTag, bool>)((EAnimTag x) => ((EAnimTag)((int)x)).IsType((EAnimTagType)((int)type)))));
					func2 = <>c.<>9__6_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 1;
						break;
					}
					goto IL_0090;
				case 0:
					{
						return ((IEnumerable<EAnimTag>)(enumerable)).Select((Func<EAnimTag, ValueDropdownItem>)(func));
					}
					IL_0090:
					func = func2;
					enumerable = enumerable2;
					num = 0;
					break;
				}
			}
		}
	}
}
