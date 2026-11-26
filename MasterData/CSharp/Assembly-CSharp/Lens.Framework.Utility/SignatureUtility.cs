using System;
using System.Security.Cryptography;
using UnityEngine;

namespace Lens.Framework.Utility;

public class SignatureUtility
{
	public const string KEY = "BgIAAACkAABSU0ExAAQAAAEAAQCPW2f86y+8DUfEbmgnX9j9y2spXfrbRhYC9Zg2lHlWvfuAyPSwVYp9PW2evL/EZMRvZHzrVhR+n8ypDVoxenxqRMhxjroRJmlp7ZojwGHQ7fl6vra0tPkRMnuHW21cLqtdaDznTamKPCkavkSiPXz/egN6GZxM8X/5wGpaz8Dbng==";

	private static RSACryptoServiceProvider m_rsa;

	private static SHA1 m_sha;

	public static byte[] SignatureFile(byte[] bytes)
	{
		Init();
		byte[] array = m_rsa.SignData(bytes, m_sha);
		byte[] array2 = new byte[bytes.Length + array.Length];
		Array.Copy(array, 0, array2, 0, array.Length);
		Array.Copy(bytes, 0, array2, array.Length, bytes.Length);
		return array2;
	}

	public static byte[] Unsignature(byte[] data)
	{
		Init();
		if (data == null)
		{
			return null;
		}
		if (data.Length < 128)
		{
			throw new InvalidProgramException(" length less than 128!");
		}
		byte[] array = new byte[128];
		byte[] array2 = new byte[data.Length - array.Length];
		Array.Copy(data, array, array.Length);
		Array.Copy(data, array.Length, array2, 0, array2.Length);
		if (m_rsa.VerifyData(array2, m_sha, array))
		{
			return array2;
		}
		Debug.LogError(" has invalid signature!");
		return data;
	}

	public static void ResetKey()
	{
		m_rsa = null;
		Init();
	}

	public static void ResetKey(string publicKey)
	{
		m_rsa = new RSACryptoServiceProvider();
		m_rsa.ImportCspBlob(Convert.FromBase64String(publicKey));
		m_sha = new SHA1CryptoServiceProvider();
	}

	private static void Init()
	{
		if (m_rsa == null)
		{
			m_rsa = new RSACryptoServiceProvider();
			m_rsa.ImportCspBlob(Convert.FromBase64String("BgIAAACkAABSU0ExAAQAAAEAAQCPW2f86y+8DUfEbmgnX9j9y2spXfrbRhYC9Zg2lHlWvfuAyPSwVYp9PW2evL/EZMRvZHzrVhR+n8ypDVoxenxqRMhxjroRJmlp7ZojwGHQ7fl6vra0tPkRMnuHW21cLqtdaDznTamKPCkavkSiPXz/egN6GZxM8X/5wGpaz8Dbng=="));
			m_sha = new SHA1CryptoServiceProvider();
		}
	}
}
