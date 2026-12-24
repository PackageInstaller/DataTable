namespace YIUIFramework
{
	public static class EmptyValue<T> where T : new()
	{
		private static T g_value;

		public static T Value
		{
			get
			{
				if (g_value == null)
				{
					g_value = new T();
				}
				return g_value;
			}
		}
	}
}
