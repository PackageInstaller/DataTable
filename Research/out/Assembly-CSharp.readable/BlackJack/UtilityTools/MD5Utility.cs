using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace BlackJack.UtilityTools;

public static class MD5Utility
{
	public static string GetMd5Hash(string p1)
	{
		string text = "";
		FileStream fileStream = null;
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		try
		{
			fileStream = new FileStream(p1, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			byte[] array = mD5CryptoServiceProvider.ComputeHash(fileStream);
			fileStream.Close();
			mD5CryptoServiceProvider.Clear();
			return BitConverter.ToString(array).Replace("-", "").ToLower();
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public static string CreateMD5FromBytes(byte[] p1)
	{
		if (p1 == null || p1.Length == 0)
		{
			return "";
		}
		return BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(p1)).Replace("-", "");
	}

	public static string GetStringMD5(string p1)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(p1);
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static string DES3Encrypt(string p1, string p2)
	{
		ICryptoTransform cryptoTransform = new TripleDESCryptoServiceProvider
		{
			Key = Encoding.ASCII.GetBytes(p2),
			Mode = CipherMode.ECB
		}.CreateEncryptor();
		byte[] bytes = Encoding.UTF8.GetBytes(p1);
		return Convert.ToBase64String(cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length));
	}

	public static string DES3Decrypt(string p1, string p2)
	{
		ICryptoTransform cryptoTransform = new TripleDESCryptoServiceProvider
		{
			Key = Encoding.UTF8.GetBytes(p2),
			Mode = CipherMode.ECB,
			Padding = PaddingMode.PKCS7
		}.CreateDecryptor();
		string result = "";
		try
		{
			byte[] array = Convert.FromBase64String(p1);
			result = Encoding.UTF8.GetString(cryptoTransform.TransformFinalBlock(array, 0, array.Length));
		}
		catch (Exception)
		{
		}
		return result;
	}
}
