namespace VGame.FunctionView.Biz.Story
{
	internal static class StoryPlaybackGuard
	{
		private static readonly HashSet<int> activeLogicIds = new HashSet<int>();

		public static bool TryBegin(int logicId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					num = (((HashSet<int>)(activeLogicIds)).Add((logicId)) ? 0 : 2);
					break;
				case 2:
					Log.LogError((string)("[Story] 忽略重复播放请求，同 ID 的播放请求尚未处理完毕，LogicID：{0}"), (logicId));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static void End(int logicId)
		{
			((HashSet<int>)(activeLogicIds)).Remove((logicId));
		}
	}
}
