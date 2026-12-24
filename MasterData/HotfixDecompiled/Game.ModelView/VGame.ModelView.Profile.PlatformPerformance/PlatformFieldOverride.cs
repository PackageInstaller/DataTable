namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class PlatformFieldOverride
	{
		public PerformanceLevel level;

		public string path;

		public bool enabled;

		public PlatformOverrideValue android;

		public PlatformOverrideValue ios;

		public PlatformOverrideValue pc;

		public PlatformOverrideValue Get(PlatformKind platform)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((platform != (PlatformKind)2) ? 1 : 2);
					break;
				case 2:
					return ios;
				default:
					num = ((platform != (PlatformKind)(1)) ? 0 : 3);
					break;
				case 3:
					return android;
				case 1:
					return pc;
				}
			}
		}
	}
}
