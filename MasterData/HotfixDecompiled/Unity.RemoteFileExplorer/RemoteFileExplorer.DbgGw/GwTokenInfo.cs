namespace RemoteFileExplorer.DbgGw
{
	public sealed class GwTokenInfo
	{
		public string Raw;

		public string Kid;

		public string Gw;

		public string Host;

		public int Port;

		public string Did;

		public string Jti;

		public long Iat;

		public long Exp;

		public string[] Perm;

		public bool Has(string perm)
		{
			return Array.IndexOf(Perm, perm) >= 0;
		}
	}
}
