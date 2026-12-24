namespace RemoteFileExplorer.DbgGw
{
	public static class GwToken
	{
		public const int MaxLen = 4096;

		public const int LocalExpireGrace = 300;

		public static GwTokenInfo Verify(string token, long nowUnix, out string error)
		{
			error = null;
			try
			{
				if (string.IsNullOrEmpty(token) || token.Length > 4096)
				{
					error = "token length";
					return null;
				}
				string[] array = token.Split('.');
				if (array.Length != 3 || array[0] != "v2")
				{
					error = "token format";
					return null;
				}
				Dictionary<string, object> d = GwJson.ParseObject(GwProto.B64uDec(array[1]));
				byte[] rgbSignature = GwProto.B64uDec(array[2]);
				byte[] bytes = Encoding.ASCII.GetBytes(array[0] + "." + array[1]);
				string text = GwJson.Str(d, "kid");
				if (!GwTokenKeys.TryGet(text, out var p))
				{
					error = "no public key for kid=" + text + "（GwTokenKeys 未配置）";
					return null;
				}
				byte[] rgbHash;
				using (SHA256 sHA = SHA256.Create())
				{
					rgbHash = sHA.ComputeHash(bytes);
				}
				using (RSA rSA = RSA.Create())
				{
					rSA.ImportParameters(p);
					RSAPKCS1SignatureDeformatter rSAPKCS1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rSA);
					rSAPKCS1SignatureDeformatter.SetHashAlgorithm("SHA256");
					if (!rSAPKCS1SignatureDeformatter.VerifySignature(rgbHash, rgbSignature))
					{
						error = "token signature invalid";
						return null;
					}
				}
				if (GwJson.Long(d, "v", 0L) != 2 || GwJson.Str(d, "aud") != "vgdbg-gw")
				{
					error = "aud/version";
					return null;
				}
				GwTokenInfo gwTokenInfo = new GwTokenInfo
				{
					Raw = token,
					Kid = text,
					Gw = GwJson.Str(d, "gw"),
					Did = GwJson.Str(d, "did"),
					Jti = GwJson.Str(d, "jti"),
					Iat = GwJson.Long(d, "iat", 0L),
					Exp = GwJson.Long(d, "exp", 0L),
					Perm = GwJson.StrArray(d, "perm")
				};
				if (!GwProto.ValidIdent(gwTokenInfo.Did))
				{
					error = "bad did";
					return null;
				}
				if (!GwProto.ValidJti(gwTokenInfo.Jti))
				{
					error = "bad jti";
					return null;
				}
				if (!GwJson.IsInt(d, "iat") || !GwJson.IsInt(d, "exp"))
				{
					error = "bad iat/exp";
					return null;
				}
				if (gwTokenInfo.Perm == null)
				{
					error = "bad perm";
					return null;
				}
				if (!SplitHostPort(gwTokenInfo.Gw, out gwTokenInfo.Host, out gwTokenInfo.Port))
				{
					error = "bad gw " + gwTokenInfo.Gw;
					return null;
				}
				if (nowUnix > gwTokenInfo.Exp + 300)
				{
					error = "token expired, rescan";
					return null;
				}
				return gwTokenInfo;
			}
			catch (Exception ex)
			{
				error = "token parse: " + ex.Message;
				return null;
			}
		}

		public static bool SplitHostPort(string hp, out string host, out int port)
		{
			host = null;
			port = 0;
			if (string.IsNullOrEmpty(hp))
			{
				return false;
			}
			int num = hp.LastIndexOf(':');
			if (num <= 0 || !int.TryParse(hp.Substring(num + 1), out port) || port <= 0 || port > 65535)
			{
				return false;
			}
			host = hp.Substring(0, num).Trim('[', ']');
			return host.Length > 0;
		}

		public static long NowUnix()
		{
			return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
		}
	}
}
