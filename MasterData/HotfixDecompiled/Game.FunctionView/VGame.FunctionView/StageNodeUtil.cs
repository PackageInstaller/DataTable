namespace VGame.FunctionView
{
	public static class StageNodeUtil
	{
		public static int GetStoryID(FlowNode node)
		{
			int num = 0;
			Story story = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((Story)(story)).StoryId;
				}
				Story story2 = ((Node)(node)).GraphAgent<Story>();
				if (story2 == null)
				{
					story = story2;
					num = 2;
				}
				else
				{
					story = story2;
					num = 1;
				}
			}
		}

		public static void AddRes(List<string> lstRes, string path)
		{
						goto __obf_state_265_default;
			__obf_state_265_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_265_0;
				}
				return;
			__obf_state_265_2:
				lstRes.Add(path);
				return;
			__obf_state_265_0:
				if (!lstRes.Contains(path))
				{
					goto __obf_state_265_2;
				}
				return;


		}
	}
}
