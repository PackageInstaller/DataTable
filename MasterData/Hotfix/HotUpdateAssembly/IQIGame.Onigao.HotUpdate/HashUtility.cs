using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace IQIGame.Onigao.HotUpdate;

public static class HashUtility
{
	private static string ToString(byte[] hashBytes)
	{
		return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
	}

	public static string StringSHA1(string str)
	{
		return BytesSHA1(Encoding.UTF8.GetBytes(str));
	}

	public static bool TryFileSHA1(string filePath, out string result)
	{
		try
		{
			using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			result = StreamSHA1(stream);
			return true;
		}
		catch (Exception ex)
		{
			result = ex.ToString();
			return false;
		}
	}

	public static string StreamSHA1(Stream stream)
	{
		using HashAlgorithm hashAlgorithm = HashAlgorithm.Create();
		return ToString(hashAlgorithm.ComputeHash(stream));
	}

	public static string BytesSHA1(byte[] buffer)
	{
		using HashAlgorithm hashAlgorithm = HashAlgorithm.Create();
		return ToString(hashAlgorithm.ComputeHash(buffer));
	}

	public static string StringMD5(string str)
	{
		return BytesMD5(Encoding.UTF8.GetBytes(str));
	}

	public static bool TryFileMD5(string filePath, out string result)
	{
		try
		{
			using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			result = StreamMD5(stream);
			return true;
		}
		catch (Exception ex)
		{
			result = ex.ToString();
			return false;
		}
	}

	public static string StreamMD5(Stream stream)
	{
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		return ToString(mD5CryptoServiceProvider.ComputeHash(stream));
	}

	public static string BytesMD5(byte[] buffer)
	{
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		return ToString(mD5CryptoServiceProvider.ComputeHash(buffer));
	}

	public static string StringCRC32(string str)
	{
		return BytesCRC32(Encoding.UTF8.GetBytes(str));
	}

	public static bool TryFileCRC32(string filePath, out string result)
	{
		try
		{
			using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			result = StreamCRC32(stream);
			return true;
		}
		catch (Exception ex)
		{
			result = ex.ToString();
			return false;
		}
	}

	public static string StreamCRC32(Stream stream)
	{
		return ToString(new CRC32Algorithm().ComputeHash(stream));
	}

	public static string BytesCRC32(byte[] buffer)
	{
		return ToString(new CRC32Algorithm().ComputeHash(buffer));
	}
}
