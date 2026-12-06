using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace SDKExtensionNP;

public static class SDKExtension
{
	private static string CEJMDDDEMHL(byte[] MBLEONBHMJO, byte[] JJHIEGJDPCP)
	{
		using Aes aes = Aes.Create();
		aes.Key = JJHIEGJDPCP;
		aes.Mode = CipherMode.CBC;
		byte[] array = new byte[aes.IV.Length];
		Array.Copy(MBLEONBHMJO, 0, array, 0, aes.IV.Length);
		ICryptoTransform transform = aes.CreateDecryptor(aes.Key, array);
		using MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			cryptoStream.Write(MBLEONBHMJO, aes.IV.Length, MBLEONBHMJO.Length - aes.IV.Length);
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	private static bool EBPGIJFHIEL(byte[] IDBPMKDNFBO, byte[] EDDHAHLCDEB)
	{
		if (IDBPMKDNFBO == null || EDDHAHLCDEB == null)
		{
			return false;
		}
		for (int i = 0; i < IDBPMKDNFBO.Length; i++)
		{
			if (IDBPMKDNFBO[i] != EDDHAHLCDEB[i])
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] FLCNDPNJILN(string EDHNDFBAKKB, byte[] NNPDMNBIMFG, int CGGKIDFEOPB, int GCAJJBFBCCG)
	{
		using Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(EDHNDFBAKKB, NNPDMNBIMFG, CGGKIDFEOPB);
		return rfc2898DeriveBytes.GetBytes(GCAJJBFBCCG / 8);
	}

	private static byte[] AGNLCPMJJAG()
	{
		byte[] bytes = Encoding.UTF8.GetBytes("为散爆卖命");
		int cGGKIDFEOPB = 10000;
		int gCAJJBFBCCG = 256;
		return FLCNDPNJILN("追放大卖", bytes, cGGKIDFEOPB, gCAJJBFBCCG);
	}

	public static string BinTransferToStream(byte[] stream)
	{
		if (!EBPGIJFHIEL(Encoding.UTF8.GetBytes("jjnb"), stream))
		{
			Debug.LogError("解密失败！验证未通过。");
			return "";
		}
		byte[] array = new byte[stream.Length - 4];
		Array.Copy(stream, 4, array, 0, array.Length);
		return CEJMDDDEMHL(array, AGNLCPMJJAG());
	}

	public static string TextTransferToBinFile(string path)
	{
		byte[] array = NHEIGJBMENP(path, AGNLCPMJJAG());
		byte[] bytes = Encoding.UTF8.GetBytes("jjnb");
		byte[] array2 = new byte[array.Length + bytes.Length];
		Array.Copy(array, 0, array2, bytes.Length, array.Length);
		Array.Copy(bytes, 0, array2, 0, bytes.Length);
		return Convert.ToBase64String(array2);
	}

	public static byte[] NHEIGJBMENP(string NCCOFHDAIBD, byte[] JJHIEGJDPCP)
	{
		string s = File.ReadAllText(NCCOFHDAIBD);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		using Aes aes = Aes.Create();
		aes.Key = JJHIEGJDPCP;
		aes.Mode = CipherMode.CBC;
		aes.GenerateIV();
		ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(aes.IV, 0, aes.IV.Length);
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			cryptoStream.Write(bytes, 0, bytes.Length);
		}
		return memoryStream.ToArray();
	}
}
