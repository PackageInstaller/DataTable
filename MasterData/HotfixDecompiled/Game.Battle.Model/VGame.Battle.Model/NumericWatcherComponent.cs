namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class NumericWatcherComponent : Entity, IAwake, ILoad
	{
		public Dictionary<int, List<NumericWatcherInfo>> allWatchers;

		public static NumericWatcherComponent Instance
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				NumericWatcherComponent numericWatcherComponent = default;
				while (true)
				{
					NumericWatcherComponent numericWatcherComponent2;
					switch (num)
					{
					case 1:
						numericWatcherComponent2 = numericWatcherComponent;
						TraceRt.WO((numericWatcherComponent2), (19174766));
						goto IL_004e;
					default:
						numericWatcherComponent2 = value;
						if (TraceRt.On)
						{
							numericWatcherComponent = numericWatcherComponent2;
							num = 1;
							break;
						}
						goto IL_004e;
					case 0:
						{
							field = numericWatcherComponent;
							return;
						}
						IL_004e:
						numericWatcherComponent = numericWatcherComponent2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
