namespace RemoteFileExplorer
{
	public static class ExtendDataType
	{
		public static byte ToByte(this DataType t)
		{
			return (byte)t.GetHashCode();
		}
	}
}
