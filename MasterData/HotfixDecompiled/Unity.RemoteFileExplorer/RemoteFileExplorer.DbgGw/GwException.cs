namespace RemoteFileExplorer.DbgGw
{
	public class GwException : Exception
	{
		public readonly int Code;

		public GwException(int code, string msg)
			: base(GwClose.Name(code) + ": " + msg)
		{
			Code = code;
		}
	}
}
