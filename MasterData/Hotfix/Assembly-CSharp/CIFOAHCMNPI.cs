using System;
using System.Security.Cryptography;
using System.Text;

public static class CIFOAHCMNPI
{
	public static string KOEPKIANPDJ(string NJLELAOLJLP)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(NJLELAOLJLP);
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(Convert.ToString(array[i], 16).PadLeft(2, '0'));
		}
		return stringBuilder.ToString();
	}

	public static string GPPADECFEFH(string MLGKMFOMFLP)
	{
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(MLGKMFOMFLP));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("X2"));
		}
		return stringBuilder.ToString();
	}
}
