namespace VGame.YIUI.ActivityCenter
{
	internal static class ActivitySkinSlots
	{
		public const string Title = "u_ComActTitleTextMeshProUGUI";

		public const string SubTitle = "u_ComActSubTitleTextMeshProUGUI";

		public const string Desc = "u_ComActDescTextMeshProUGUI";

		private const int MaxCount = 4;

		public static readonly string[] TitleNames = ActivitySkinSlots.Expand((string)("u_ComActTitleTextMeshProUGUI"));

		public static readonly string[] SubTitleNames = ActivitySkinSlots.Expand((string)("u_ComActSubTitleTextMeshProUGUI"));

		public static readonly string[] DescNames = ActivitySkinSlots.Expand((string)("u_ComActDescTextMeshProUGUI"));

		private static string[] Expand(string slot)
		{
			int num = 1;
			int num2 = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						continue;
					}
					return array;
				default:
					array = new string[ExprUtility.Add((2018297415), (-2018297411))];
					array[0] = slot;
					num2 = 1;
					break;
				case 0:
					array[num2] = ZString.Concat((string)(slot), (string)("_"), (num2 + (1)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				num = 2;
			}
		}
	}
}
