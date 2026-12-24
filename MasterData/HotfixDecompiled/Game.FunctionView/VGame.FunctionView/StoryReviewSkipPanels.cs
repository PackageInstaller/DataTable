namespace VGame.FunctionView
{
	public static class StoryReviewSkipPanels
	{
		private static readonly HashSet<string> Panels;

		public static bool Contains(string panelName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((HashSet<string>)(Panels)).Contains((string)(panelName));
				case 2:
					return (byte)(0) != 0;
				}
				num = (string.IsNullOrEmpty(panelName) ? 2 : 0);
			}
		}

		public static bool ShouldSkip(Story story, string panelName)
		{
			int num;
			if (story != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryReviewSkipPanels.Contains((string)(panelName));
				case 0:
					return (byte)(0) != 0;
				}
				if (!((Story)(story)).IsReviewing)
				{
					break;
				}
				num = 1;
			}
			goto IL_003f;
		}

		static StoryReviewSkipPanels()
		{
			HashSet<string> hashSet = new HashSet<string>();
			((HashSet<string>)(hashSet)).Add((string)("CultivationNightHealingPanel"));
			Panels = hashSet;
		}
	}
}
