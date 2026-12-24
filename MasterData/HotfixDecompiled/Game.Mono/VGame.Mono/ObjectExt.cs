namespace VGame.Mono
{
	public static class ObjectExt
	{
		public static void ThrowIfNull(this object o, string message)
		{
			if (o == null)
			{
				switch (0)
				{
				default:
					throw new NullReferenceException(message);
				}
			}
		}
	}
}
