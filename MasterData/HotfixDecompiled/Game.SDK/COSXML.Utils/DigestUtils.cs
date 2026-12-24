namespace COSXML.Utils
{
	public sealed class DigestUtils
	{
		public static string GetSha1ToHexString(string content, Encoding encode)
		{
			return GetSha1ToHexString(encode.GetBytes(content));
		}

		public static string GetSha1ToHexString(byte[] content)
		{
			SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
			byte[] array = sHA1CryptoServiceProvider.ComputeHash(content);
			sHA1CryptoServiceProvider.Clear();
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		public static string GetHamcSha1ToHexString(string content, Encoding contentEncoding, string key, Encoding keyEncoding)
		{
			HMACSHA1 hMACSHA = new HMACSHA1(keyEncoding.GetBytes(key));
			byte[] array = hMACSHA.ComputeHash(contentEncoding.GetBytes(content));
			hMACSHA.Clear();
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		public static string GetHamcSha1ToBase64(string content, Encoding contentEncoding, string key, Encoding keyEncoding)
		{
			HMACSHA1 hMACSHA = new HMACSHA1(keyEncoding.GetBytes(key));
			byte[] inArray = hMACSHA.ComputeHash(contentEncoding.GetBytes(content));
			hMACSHA.Clear();
			return Convert.ToBase64String(inArray);
		}

		public static string GetMd5ToBase64(string content, Encoding encoding)
		{
			return GetMd5ToBase64(encoding.GetBytes(content));
		}

		public static string GetMd5ToBase64(byte[] content)
		{
			MD5 mD = MD5.Create();
			byte[] inArray = mD.ComputeHash(content);
			mD.Clear();
			return Convert.ToBase64String(inArray);
		}

		public static string GetMd5ToBase64(Stream inStream)
		{
			MD5 mD = MD5.Create();
			byte[] inArray = mD.ComputeHash(inStream);
			mD.Clear();
			return Convert.ToBase64String(inArray);
		}

		public static string GetMd5ToBase64(Stream inStream, long size)
		{
			byte[] array = new byte[16384];
			int num = 0;
			long num2 = 0L;
			byte[] outputBuffer = new byte[16384];
			MD5 mD = MD5.Create();
			int num3 = (int)(size - num2);
			while ((num = inStream.Read(array, 0, (num3 > array.Length) ? array.Length : num3)) > 0)
			{
				mD.TransformBlock(array, 0, num, outputBuffer, 0);
				num2 += num;
				num3 = (int)(size - num2);
				if (num3 <= 0)
				{
					break;
				}
			}
			mD.TransformFinalBlock(array, 0, 0);
			string result = Convert.ToBase64String(mD.Hash);
			mD.Clear();
			return result;
		}

		public static string GetMD5HexString(Stream inStream, long size)
		{
			byte[] array = new byte[16384];
			int num = 0;
			long num2 = 0L;
			byte[] outputBuffer = new byte[16384];
			MD5 mD = MD5.Create();
			int num3 = (int)(size - num2);
			while ((num = inStream.Read(array, 0, (num3 > array.Length) ? array.Length : num3)) > 0)
			{
				mD.TransformBlock(array, 0, num, outputBuffer, 0);
				num2 += num;
				num3 = (int)(size - num2);
				if (num3 <= 0)
				{
					break;
				}
			}
			mD.TransformFinalBlock(array, 0, 0);
			string result = ByteArrayToHex(mD.Hash).ToLower();
			mD.Clear();
			return result;
		}

		public static string ByteArrayToHex(byte[] barray)
		{
			char[] array = new char[barray.Length * 2];
			for (int i = 0; i < barray.Length; i++)
			{
				byte b = (byte)(barray[i] >> 4);
				array[i * 2] = (char)((b > 9) ? (b + 55) : (b + 48));
				b = (byte)(barray[i] & 0xF);
				array[i * 2 + 1] = (char)((b > 9) ? (b + 55) : (b + 48));
			}
			return new string(array);
		}

		public static string GetBase64(string content, Encoding encoding)
		{
			return Convert.ToBase64String(encoding.GetBytes(content));
		}
	}
}
