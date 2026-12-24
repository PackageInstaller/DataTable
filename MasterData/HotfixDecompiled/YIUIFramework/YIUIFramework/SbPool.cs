namespace YIUIFramework
{
	public static class SbPool
	{
		private static Stack<StringBuilder> g_pool = new Stack<StringBuilder>(5);

		public static StringBuilder Get()
		{
			if (WrappersManagerImpl.IsPatched(2354))
			{
				return WrappersManagerImpl.GetPatch(2354).__Gen_Wrap_418();
			}
			lock (g_pool)
			{
				return (g_pool.Count == 0) ? new StringBuilder() : g_pool.Pop();
			}
		}

		public static void Put(StringBuilder sb)
		{
			if (WrappersManagerImpl.IsPatched(2355))
			{
				WrappersManagerImpl.GetPatch(2355).__Gen_Wrap_11(sb);
				return;
			}
			sb.Clear();
			lock (g_pool)
			{
				g_pool.Push(sb);
			}
		}

		public static string PutAndToStr(StringBuilder sb)
		{
			if (WrappersManagerImpl.IsPatched(2356))
			{
				return WrappersManagerImpl.GetPatch(2356).__Gen_Wrap_229(sb);
			}
			string result = sb.ToString();
			Put(sb);
			return result;
		}
	}
}
