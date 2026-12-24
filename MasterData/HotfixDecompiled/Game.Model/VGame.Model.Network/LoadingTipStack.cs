namespace VGame.Model.Network
{
	public abstract class LoadingTipStack
	{
		public enum TipFlag
		{
			Net = 1
		}

		private static int num;

		public static bool HasLoadingTip => num > 0;

		public static void Show(string tip)
		{
			num = ExprUtility.Add((num), (1));
			Log.LogInfo((string)("LoadingTipsStack.Show:{0}, currentTotalNum:{1}"), (string)(tip), (num));
		}

		public static void Hide()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					LoadingTipStack.num = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				LoadingTipStack.num -= ExprUtility.Xor((-2097817526), (-2097817525));
				Log.LogInfo((string)("LoadingTipsStack.Hide, currentTotalNum:{0}"), (LoadingTipStack.num));
				if (LoadingTipStack.num <= 0)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void Clear()
		{
			Log.LogInfo((string)("LoadingTipsStack.Clear, num:{0}"), (num));
			num = ExprUtility.Multiply((-1691519837), (0));
		}

		public static void ErrorClear(string lastTips)
		{
			Log.Error((string)(ZString.Concat((string)("[LoadingTipStack] error happen when tips can't hide, last txt is "), (string)(lastTips), (string)(", num is "), (num))));
			LoadingTipStack.Clear();
		}
	}
}
