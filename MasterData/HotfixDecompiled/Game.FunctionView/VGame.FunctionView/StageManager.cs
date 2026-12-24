namespace VGame.FunctionView
{
	public static class StageManager
	{
		private static readonly Dictionary<int, Stage> s_stages = new Dictionary<int, Stage>();

		private static readonly Dictionary<int, StageContext> s_pendingContexts = new Dictionary<int, StageContext>();

		public static int PreloadStoryID { get; private set; }

		public static void SetContext(int storyID, StageContext context)
		{
			int num = 0;
			Stage stage = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGame.FunctionView.Stage)(stage)).SetContext((StageContext)(context));
					return;
				case 2:
					s_pendingContexts[storyID] = context;
					return;
				}
				StageManager.PreloadStoryID = (storyID);
				stage = StageManager.Get((storyID));
				num = ((stage != null) ? 1 : 2);
			}
		}

		public static Stage GetOrCreate(int storyID)
		{
			int num = ((storyID == 0) ? 3 : 1);
			Stage value = default;
			StageContext value2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					value = new Stage(storyID);
					if (s_pendingContexts.TryGetValue(storyID, out value2))
					{
						num = 0;
						continue;
					}
					goto IL_0057;
				case 0:
					((VGame.FunctionView.Stage)(value)).SetContext((StageContext)(value2));
					s_pendingContexts.Remove(storyID);
					goto IL_0057;
				case 2:
					s_stages[storyID] = value;
					break;
				default:
					Log.LogError((string)("[Stage] StoryID 为 0，无法创建舞台（Graph 未绑定 Story 或剧情缺失）"));
					return null;
				case 1:
					{
						if (!s_stages.TryGetValue(storyID, out value))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0057:
					num = 2;
					continue;
				}
				break;
			}
			return value;
		}

		public static Stage Get(int storyID)
		{
			if (storyID == 0)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				if (!s_stages.TryGetValue(storyID, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static StageContext GetPreloadContext(int storyID)
		{
			int num;
			if (storyID == 0)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			Stage stage = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					if (!s_pendingContexts.TryGetValue(storyID, out var value))
					{
						goto IL_0071;
					}
					return value;
				}
				case 1:
					return ((VGame.FunctionView.Stage)(stage)).Context;
				case 0:
					{
						stage = StageManager.Get((storyID));
						if (stage != null)
						{
							num = 1;
							continue;
						}
						if (storyID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0071;
					}
					IL_0071:
					return null;
				}
				break;
			}
			storyID = StageManager.PreloadStoryID;
			goto IL_0031;
		}

		public static void Release(int storyID)
		{
			if (storyID == 0)
			{
				return;
			}
			int num = 0;
			Stage value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!s_stages.TryGetValue(storyID, out value))
					{
						return;
					}
					break;
				case 1:
					s_stages.Remove(storyID);
					s_pendingContexts.Remove(storyID);
					((VGame.FunctionView.Stage)(value)).Dispose();
					return;
				}
				num = 1;
			}
		}
	}
}
