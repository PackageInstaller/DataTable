namespace Game.Core
{
	public static class LaunchToken
	{
		public sealed class Result
		{
			public readonly Dictionary<string, string> Options = new Dictionary<string, string>();

			public string DbgToken;

			public string DbgMk;

			public readonly List<string> DroppedGuarded = new List<string>();

			public string Approver;

			public string Error;

			public bool Ok
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(35))
					{
						return WrappersManagerImpl.GetPatch(35).__Gen_Wrap_22(this);
					}
					return Error == null;
				}
			}
		}

		public const string LaunchAudience = "vglaunch";

		public const string DeviceAudience = "vgdbg-gw";

		private const string TokenPrefix = "v2";

		private const int LaunchVersion = 1;

		private const int DeviceVersion = 2;

		public const int MaxLen = 4096;

		public const long ClockGraceSeconds = 300L;

		private const string TrustedKid = "k1";

		private const string PublicKeyPem = "-----BEGIN PUBLIC KEY-----\r\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAufT/Rx0SXw3yuVU6FBMs\r\n0i4ouFENWHCgLrxK5yGieLCO4KsQ2P6wRP/dFimPwHEaCwb1YlChUH+To7HrpLU6\r\nSLrXsx/ZLdhIsZG4foQbvVBARtzKIbWG5D7CMHP4J3J8dQrHXDvKKc/zHquVX2n1\r\nryB00F4YF1LTJiy2DPV41N9fmwSysrylTHMaepuTn45KNX3OKMpWy4zt4zBLx0S8\r\nEShP+HBDIRP8ez0HHSGe0MAFNKPOO460VvFO5o+5jFMruaRcA7xd7yhcaHW44lTW\r\nudlwHl60rkPQRrie/g940jO8KAnv5wXLBazYsxMKgaVE1CSyLQm3dp4RkF6IfziM\r\ngwIDAQAB\r\n-----END PUBLIC KEY-----\r\n";

		public static readonly string[] BoolKeys = new string[12]
		{
			"enableDebug", "skipPatch", "isPatchGray", "clearPatch", "loadLog", "resLoadRepair", "auto_connect_hotupdate_debug_server", "autoConnectRelay", "Enable_AALoadDll", "EnableWegame",
			"EnableMSDKChangeEnvKey", "msdkEnv"
		};

		private static readonly Dictionary<string, string> ScalarKeys = new Dictionary<string, string>
		{
			{ "lv", "logLevel" },
			{ "gu", "grayUserName" },
			{ "env", "gameEnv" },
			{ "pe", "patchEnv" },
			{ "pc", "patchChannel" },
			{ "pid", "pufferId" },
			{ "rs", "relayServers" },
			{ "ru", "relayUser" }
		};

		private static readonly HashSet<string> GuardedKeys = new HashSet<string>
		{
			"enableDebug", "skipPatch", "auto_connect_hotupdate_debug_server", "autoConnectRelay", "EnableWegame", "EnableMSDKChangeEnvKey", "gameEnv", "patchEnv", "msdkEnv", "patchChannel",
			"pufferId", "relayServers"
		};

		private static string ActiveKid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(28))
				{
					return WrappersManagerImpl.GetPatch(28).__Gen_Wrap_9();
				}
				return "k1";
			}
		}

		private static string ActivePem
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(20))
				{
					return WrappersManagerImpl.GetPatch(20).__Gen_Wrap_9();
				}
				return "-----BEGIN PUBLIC KEY-----\r\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAufT/Rx0SXw3yuVU6FBMs\r\n0i4ouFENWHCgLrxK5yGieLCO4KsQ2P6wRP/dFimPwHEaCwb1YlChUH+To7HrpLU6\r\nSLrXsx/ZLdhIsZG4foQbvVBARtzKIbWG5D7CMHP4J3J8dQrHXDvKKc/zHquVX2n1\r\nryB00F4YF1LTJiy2DPV41N9fmwSysrylTHMaepuTn45KNX3OKMpWy4zt4zBLx0S8\r\nEShP+HBDIRP8ez0HHSGe0MAFNKPOO460VvFO5o+5jFMruaRcA7xd7yhcaHW44lTW\r\nudlwHl60rkPQRrie/g940jO8KAnv5wXLBazYsxMKgaVE1CSyLQm3dp4RkF6IfziM\r\ngwIDAQAB\r\n-----END PUBLIC KEY-----\r\n";
			}
		}

		public static bool IsGuarded(string key)
		{
			if (WrappersManagerImpl.IsPatched(56))
			{
				return WrappersManagerImpl.GetPatch(56).__Gen_Wrap_22(key);
			}
			if (key != null)
			{
				return GuardedKeys.Contains(key);
			}
			return false;
		}

		public static Result Decode(string launchToken, string queryDbgToken, long nowUnix)
		{
			if (WrappersManagerImpl.IsPatched(16))
			{
				return WrappersManagerImpl.GetPatch(16).__Gen_Wrap_20(launchToken, queryDbgToken, nowUnix);
			}
			Result result = new Result();
			if (!TryVerify(launchToken, "vglaunch", 1, nowUnix, out var payload, out var error))
			{
				result.Error = error;
				return result;
			}
			result.Approver = GetString(payload, "by");
			string text = GetString(payload, "dt");
			if (!string.IsNullOrEmpty(text))
			{
				result.DbgToken = text;
				result.DbgMk = GetString(payload, "dm");
			}
			string text2 = ((!string.IsNullOrEmpty(text)) ? text : queryDbgToken);
			string text3 = GetString(payload, "did");
			bool guardOk = false;
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && TryGetVerifiedDeviceId(text2, nowUnix, out var did, out var _))
			{
				guardOk = string.Equals(did, text3, StringComparison.Ordinal);
			}
			if (!payload.TryGetValue("o", out var value))
			{
				result.Error = "启动参数token缺少o段";
				return result;
			}
			if (!(value is Dictionary<string, object> dictionary))
			{
				result.Error = "启动参数token的o段格式非法";
				return result;
			}
			long num = GetLong(dictionary, "b", 0L);
			long num2 = GetLong(dictionary, "bs", 0L);
			for (int i = 0; i < BoolKeys.Length; i++)
			{
				long num3 = 1L << i;
				if ((num2 & num3) != 0L)
				{
					Put(result, BoolKeys[i], ((num & num3) != 0L) ? "true" : "false", guardOk);
				}
			}
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				if (!(item.Key == "b") && !(item.Key == "bs") && ScalarKeys.TryGetValue(item.Key, out var value2))
				{
					string text4 = Stringify(item.Value);
					if (text4 != null)
					{
						Put(result, value2, text4, guardOk);
					}
				}
			}
			return result;
		}

		private static void Put(Result r, string key, string value, bool guardOk)
		{
			if (WrappersManagerImpl.IsPatched(30))
			{
				WrappersManagerImpl.GetPatch(30).__Gen_Wrap_19(r, key, value, guardOk);
			}
			else if (!guardOk && GuardedKeys.Contains(key))
			{
				r.DroppedGuarded.Add(key);
			}
			else
			{
				r.Options[key] = value;
			}
		}

		public static bool TryGetVerifiedDeviceId(string deviceToken, long nowUnix, out string did, out string error)
		{
			if (WrappersManagerImpl.IsPatched(29))
			{
				return WrappersManagerImpl.GetPatch(29).__Gen_Wrap_18(deviceToken, nowUnix, out did, out error);
			}
			did = null;
			if (!TryVerify(deviceToken, "vgdbg-gw", 2, nowUnix, out var payload, out error))
			{
				return false;
			}
			did = GetString(payload, "did");
			if (string.IsNullOrEmpty(did))
			{
				error = "真机凭证缺少did";
				return false;
			}
			return true;
		}

		public static bool TryVerify(string token, string expectAud, int expectVer, long nowUnix, out Dictionary<string, object> payload, out string error)
		{
			if (WrappersManagerImpl.IsPatched(17))
			{
				return WrappersManagerImpl.GetPatch(17).__Gen_Wrap_17(token, expectAud, expectVer, nowUnix, out payload, out error);
			}
			payload = null;
			error = null;
			if (string.IsNullOrEmpty(token))
			{
				error = "token为空";
				return false;
			}
			if (token.Length > 4096)
			{
				error = "token超长: " + token.Length.ToString(CultureInfo.InvariantCulture);
				return false;
			}
			string[] array = token.Split('.');
			if (array.Length != 3 || array[0] != "v2" || array[1].Length == 0 || array[2].Length == 0)
			{
				error = "token结构非法";
				return false;
			}
			string s = array[0] + "." + array[1];
			byte[] sig;
			byte[] bytes;
			try
			{
				sig = Base64UrlDecode(array[2]);
				bytes = Base64UrlDecode(array[1]);
			}
			catch (Exception ex)
			{
				error = "token不是合法base64url: " + ex.Message;
				return false;
			}
			try
			{
				if (!VerifyRsaSha256(Encoding.ASCII.GetBytes(s), sig))
				{
					error = "签名校验失败";
					return false;
				}
			}
			catch (Exception ex2)
			{
				error = "验签异常: " + ex2.GetType().Name + " | " + ex2.Message;
				return false;
			}
			object obj;
			try
			{
				obj = Json.Deserialize(Encoding.UTF8.GetString(bytes));
			}
			catch (Exception ex3)
			{
				error = "payload不是合法json: " + ex3.Message;
				return false;
			}
			if (!(obj is Dictionary<string, object> dictionary))
			{
				error = "payload不是json对象";
				return false;
			}
			if (GetLong(dictionary, "v", -1L) != expectVer)
			{
				error = "token版本不符";
				return false;
			}
			if (!string.Equals(GetString(dictionary, "aud"), expectAud, StringComparison.Ordinal))
			{
				error = "token用途(aud)不符";
				return false;
			}
			if (!string.Equals(GetString(dictionary, "kid"), ActiveKid, StringComparison.Ordinal))
			{
				error = "token签名密钥(kid)不受信任";
				return false;
			}
			long num = GetLong(dictionary, "iat", -1L);
			long num2 = GetLong(dictionary, "exp", -1L);
			if (num < 0 || num2 < 0)
			{
				error = "token缺少iat/exp";
				return false;
			}
			if (num > nowUnix + 300)
			{
				error = "token签发时间在未来";
				return false;
			}
			if (nowUnix > num2 + 300)
			{
				error = "token已过期(" + (nowUnix - num2).ToString(CultureInfo.InvariantCulture) + "秒前)";
				return false;
			}
			payload = dictionary;
			return true;
		}

		public static byte[] Base64UrlDecode(string s)
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				return WrappersManagerImpl.GetPatch(18).__Gen_Wrap_8(s);
			}
			string text = s.Replace('-', '+').Replace('_', '/');
			switch (text.Length % 4)
			{
			case 2:
				text += "==";
				break;
			case 3:
				text += "=";
				break;
			default:
				throw new FormatException("base64url长度非法");
			case 0:
				break;
			}
			return Convert.FromBase64String(text);
		}

		private static string GetString(Dictionary<string, object> d, string key)
		{
			if (WrappersManagerImpl.IsPatched(27))
			{
				return WrappersManagerImpl.GetPatch(27).__Gen_Wrap_16(d, key);
			}
			if (!d.TryGetValue(key, out var value))
			{
				return null;
			}
			return value as string;
		}

		private static long GetLong(Dictionary<string, object> d, string key, long def)
		{
			if (WrappersManagerImpl.IsPatched(26))
			{
				return WrappersManagerImpl.GetPatch(26).__Gen_Wrap_15(d, key, def);
			}
			if (!d.TryGetValue(key, out var value) || value == null)
			{
				return def;
			}
			if (value is long)
			{
				return (long)value;
			}
			if (value is double)
			{
				return (long)(double)value;
			}
			return def;
		}

		private static string Stringify(object v)
		{
			if (WrappersManagerImpl.IsPatched(31))
			{
				return WrappersManagerImpl.GetPatch(31).__Gen_Wrap_7(v);
			}
			if (v == null)
			{
				return null;
			}
			if (v is string)
			{
				return (string)v;
			}
			if (v is bool)
			{
				if (!(bool)v)
				{
					return "false";
				}
				return "true";
			}
			if (v is long num)
			{
				return num.ToString(CultureInfo.InvariantCulture);
			}
			if (v is double num2)
			{
				if (num2 != Math.Floor(num2))
				{
					return num2.ToString(CultureInfo.InvariantCulture);
				}
				return ((long)num2).ToString(CultureInfo.InvariantCulture);
			}
			return null;
		}

		private static bool VerifyRsaSha256(byte[] data, byte[] sig)
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				return WrappersManagerImpl.GetPatch(19).__Gen_Wrap_14(data, sig);
			}
			RSAParameters parameters = ParseSubjectPublicKeyInfo(ParsePemPublicKey(ActivePem));
			byte[] rgbHash;
			using (SHA256 sHA = SHA256.Create())
			{
				rgbHash = sHA.ComputeHash(data);
			}
			using RSA rSA = RSA.Create();
			rSA.ImportParameters(parameters);
			RSAPKCS1SignatureDeformatter rSAPKCS1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rSA);
			rSAPKCS1SignatureDeformatter.SetHashAlgorithm("SHA256");
			return rSAPKCS1SignatureDeformatter.VerifySignature(rgbHash, sig);
		}

		private static byte[] ParsePemPublicKey(string pem)
		{
			if (WrappersManagerImpl.IsPatched(21))
			{
				return WrappersManagerImpl.GetPatch(21).__Gen_Wrap_8(pem);
			}
			int num = pem.IndexOf("-----BEGIN PUBLIC KEY-----", StringComparison.Ordinal);
			int num2 = pem.IndexOf("-----END PUBLIC KEY-----", StringComparison.Ordinal);
			if (num < 0 || num2 < 0 || num2 <= num)
			{
				throw new InvalidOperationException("PEM公钥格式不合法");
			}
			num += "-----BEGIN PUBLIC KEY-----".Length;
			return Convert.FromBase64String(pem.Substring(num, num2 - num).Replace("\r", string.Empty).Replace("\n", string.Empty)
				.Replace(" ", string.Empty)
				.Replace("\t", string.Empty));
		}

		private static RSAParameters ParseSubjectPublicKeyInfo(byte[] spki)
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				return WrappersManagerImpl.GetPatch(22).__Gen_Wrap_13(spki);
			}
			int pos = 0;
			ExpectTag(spki, ref pos, 48);
			ReadLength(spki, ref pos);
			ExpectTag(spki, ref pos, 48);
			int num = ReadLength(spki, ref pos);
			pos += num;
			ExpectTag(spki, ref pos, 3);
			ReadLength(spki, ref pos);
			pos++;
			ExpectTag(spki, ref pos, 48);
			ReadLength(spki, ref pos);
			byte[] modulus = ReadIntegerStripLeadingZero(spki, ref pos);
			byte[] exponent = ReadIntegerStripLeadingZero(spki, ref pos);
			return new RSAParameters
			{
				Modulus = modulus,
				Exponent = exponent
			};
		}

		private static void ExpectTag(byte[] data, ref int pos, byte expectedTag)
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				WrappersManagerImpl.GetPatch(23).__Gen_Wrap_10(data, ref pos, expectedTag);
				return;
			}
			if (pos >= data.Length)
			{
				throw new InvalidOperationException("DER解析越界");
			}
			if (data[pos] != expectedTag)
			{
				throw new InvalidOperationException("DER解析: 期望tag 0x" + expectedTag.ToString("X2") + ", 实际 0x" + data[pos].ToString("X2"));
			}
			pos++;
		}

		private static int ReadLength(byte[] data, ref int pos)
		{
			if (WrappersManagerImpl.IsPatched(24))
			{
				return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_11(data, ref pos);
			}
			byte b = data[pos++];
			if ((b & 0x80) == 0)
			{
				return b;
			}
			int num = b & 0x7F;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				num2 = (num2 << 8) | data[pos++];
			}
			return num2;
		}

		private static byte[] ReadIntegerStripLeadingZero(byte[] data, ref int pos)
		{
			if (WrappersManagerImpl.IsPatched(25))
			{
				return WrappersManagerImpl.GetPatch(25).__Gen_Wrap_12(data, ref pos);
			}
			ExpectTag(data, ref pos, 2);
			int num = ReadLength(data, ref pos);
			int num2 = pos;
			int num3 = pos + num;
			if (num > 1 && data[num2] == 0)
			{
				num2++;
			}
			pos = num3;
			int num4 = num3 - num2;
			byte[] array = new byte[num4];
			Array.Copy(data, num2, array, 0, num4);
			return array;
		}
	}
}
