namespace VGame.YIUI
{
	public static class YIUIL10N
	{
		public static string GetText(int id)
		{
			return Lang.GetText((id), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static string GetText<T1>(int id, T1 arg1)
		{
			string text = YIUIL10N.GetText((id));
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return ZString.Format(text, arg1);
		}

		public static string GetText<T1, T2>(int id, T1 arg1, T2 arg2)
		{
			string text = YIUIL10N.GetText((id));
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return ZString.Format(text, arg1, arg2);
		}

		public static string GetText<T1, T2, T3>(int id, T1 arg1, T2 arg2, T3 arg3)
		{
			string text = YIUIL10N.GetText((id));
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return ZString.Format(text, arg1, arg2, arg3);
		}

		public static string GetText<T1, T2, T3, T4>(int id, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			string text = YIUIL10N.GetText((id));
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return ZString.Format(text, arg1, arg2, arg3, arg4);
		}

		public static string GetText<T1, T2, T3, T4, T5>(int id, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			string text = YIUIL10N.GetText((id));
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			return ZString.Format(text, arg1, arg2, arg3, arg4, arg5);
		}
	}
}
