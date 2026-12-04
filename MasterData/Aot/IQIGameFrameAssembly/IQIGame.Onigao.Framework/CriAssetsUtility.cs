using System;
using System.Security.Cryptography;
using System.Text;

namespace IQIGame.Onigao.Framework;

public static class CriAssetsUtility
{
	private static readonly byte[] abKey = Encoding.ASCII.GetBytes("8Yy7p8uiq9yF7XmyxRyl3");

	public static string GenerateCryptKey()
	{
		byte[] array = new byte[abKey.Length];
		Array.Copy(abKey, array, abKey.Length);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= array[i];
			array[i] ^= (byte)(abKey[i] ^ array[i]);
			array[i] ^= (byte)i;
		}
		byte[] array2 = MD5.Create().ComputeHash(array);
		string text = "";
		for (int j = 0; j < 6; j++)
		{
			text += array2[j].ToString("D");
		}
		return text;
	}
}
