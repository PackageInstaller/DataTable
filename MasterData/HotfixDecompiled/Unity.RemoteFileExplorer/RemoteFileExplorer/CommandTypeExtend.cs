namespace RemoteFileExplorer
{
	public static class CommandTypeExtend
	{
		public static uint ToUInt(this CommandType t)
		{
			return (uint)t.GetHashCode();
		}
	}
}
