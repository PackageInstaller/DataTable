namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct PerformanceLevelOption
	{
		public PerformanceLevel level;

		public string desc;

		public PerformanceLevelOption(PerformanceLevel lv, string d)
		{
			int num = 1;
			object obj = default;
			ref PerformanceLevelOption reference = default;
			while (true)
			{
				ref PerformanceLevelOption reference2;
				string text;
				switch (num)
				{
				default:
					level = lv;
					reference2 = ref this;
					text = d;
					if (text == null)
					{
						obj = text;
						reference = ref reference2;
						num = 0;
						break;
					}
					goto IL_0044;
				case 0:
					reference2 = ref reference;
					text = string.Empty;
					goto IL_0044;
				case 2:
					{
						reference.desc = (string)obj;
						return;
					}
					IL_0044:
					obj = text;
					reference = ref reference2;
					num = 2;
					break;
				}
			}
		}
	}
}
