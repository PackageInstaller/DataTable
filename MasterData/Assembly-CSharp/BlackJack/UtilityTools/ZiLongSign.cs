using System.Security.Cryptography;
using System.Text;

namespace BlackJack.UtilityTools;

public static class ZiLongSign
{
	public static string GenerateMD5Signature(string p1)
	{
		using MD5 mD = new MD5CryptoServiceProvider();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(p1));
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("X2"));
		}
		return stringBuilder.ToString();
	}
}
