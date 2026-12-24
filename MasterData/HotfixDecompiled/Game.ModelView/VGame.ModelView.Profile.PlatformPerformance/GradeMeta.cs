namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class GradeMeta
	{
		public EGMGrade grade;

		public string cnName = string.Empty;

		public TextIdInfo textId = new TextIdInfo(string.Empty);

		public bool hideOnPC;

		public bool hideOnAndroid;

		public bool hideOnIOS;

		public bool IsHiddenOn(ETCPlatform platform)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return hideOnPC;
				case 3:
					return hideOnIOS;
				case 4:
					return hideOnAndroid;
				case 0:
					return (byte)(0) != 0;
				}
				num = (platform - (1)) switch
				{
					(ETCPlatform)0 => 1, 
					ETCPlatform.Android => 3, 
					ETCPlatform.PC => 4, 
					_ => 0, 
				};
			}
		}
	}
}
