namespace RemoteFileExplorer.DbgGw
{
	public sealed class GwFrame
	{
		public ushort Type;

		public uint Seq;

		public uint Stream;

		public byte[] Body;

		public Dictionary<string, object> Json()
		{
			return GwJson.ParseObject(Body);
		}
	}
}
