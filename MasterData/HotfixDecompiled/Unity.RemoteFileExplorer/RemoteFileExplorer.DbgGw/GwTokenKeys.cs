namespace RemoteFileExplorer.DbgGw
{
	public static class GwTokenKeys
	{
		private static readonly Dictionary<string, string[]> s_Keys = new Dictionary<string, string[]> { 
		{
			"k1",
			new string[2] { "ufT_Rx0SXw3yuVU6FBMs0i4ouFENWHCgLrxK5yGieLCO4KsQ2P6wRP_dFimPwHEaCwb1YlChUH-To7HrpLU6SLrXsx_ZLdhIsZG4foQbvVBARtzKIbWG5D7CMHP4J3J8dQrHXDvKKc_zHquVX2n1ryB00F4YF1LTJiy2DPV41N9fmwSysrylTHMaepuTn45KNX3OKMpWy4zt4zBLx0S8EShP-HBDIRP8ez0HHSGe0MAFNKPOO460VvFO5o-5jFMruaRcA7xd7yhcaHW44lTWudlwHl60rkPQRrie_g940jO8KAnv5wXLBazYsxMKgaVE1CSyLQm3dp4RkF6IfziMgw", "AQAB" }
		} };

		public static bool TryGet(string kid, out RSAParameters p)
		{
			p = default;
			string[] value;
			lock (s_Keys)
			{
				if (kid == null || !s_Keys.TryGetValue(kid, out value) || string.IsNullOrEmpty(value[0]))
				{
					return false;
				}
			}
			p = new RSAParameters
			{
				Modulus = GwProto.B64uDec(value[0]),
				Exponent = GwProto.B64uDec(value[1])
			};
			return true;
		}
	}
}
