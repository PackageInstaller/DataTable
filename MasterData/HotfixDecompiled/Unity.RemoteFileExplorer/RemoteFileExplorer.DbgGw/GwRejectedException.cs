namespace RemoteFileExplorer.DbgGw
{
	public sealed class GwRejectedException : GwException
	{
		public GwRejectedException(int code, string msg)
			: base(code, msg)
		{
		}
	}
}
