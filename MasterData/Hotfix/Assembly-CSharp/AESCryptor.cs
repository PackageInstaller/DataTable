using System;
using System.IO;
using System.Security.Cryptography;
using Framework.Network;
using UnityEngine;

public class AESCryptor : IDisposable
{
	private AesManaged _rijndael;

	public AESCryptor()
	{
		_rijndael = new AesManaged();
		_rijndael.KeySize = 128;
		_rijndael.BlockSize = 128;
	}

	public void Dispose()
	{
	}

	public void ResetKey(byte[] key, byte[] IV)
	{
		if (key.Length == _rijndael.Key.Length && IV.Length == _rijndael.IV.Length)
		{
			_rijndael.Key = key;
			_rijndael.IV = IV;
		}
		else
		{
			UnityEngine.Debug.LogError("crypt key length error.");
		}
	}

	public byte[] Encrypting(byte[] source, int sourceStartIndex, int length)
	{
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, _rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		byte[] array = new byte[length];
		ArrayHelper.Copy(source, (uint)sourceStartIndex, array, 0u, (uint)length);
		byte[] result = null;
		try
		{
			cryptoStream.Write(array, 0, length);
			cryptoStream.FlushFinalBlock();
			result = memoryStream.ToArray();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Encrypt error: " + ex.Message);
		}
		finally
		{
			cryptoStream.Close();
			memoryStream.Close();
		}
		return result;
	}

	public int Encrypting(byte[] source, int sourceStartIndex, byte[] target, int targetStartIndex, int length)
	{
		byte[] array = Encrypting(source, sourceStartIndex, length);
		if (array != null)
		{
			if (ArrayHelper.Copy(array, 0u, target, (uint)targetStartIndex, (uint)array.Length))
			{
				return array.Length;
			}
			UnityEngine.Debug.LogError("Copying encrypted data error.");
		}
		return 0;
	}

	public byte[] Decrypting(byte[] source, int sourceStartIndex, int length)
	{
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, _rijndael.CreateDecryptor(), CryptoStreamMode.Write);
		byte[] target = new byte[length];
		ArrayHelper.Copy(source, (uint)sourceStartIndex, target, 0u, (uint)length);
		byte[] result = null;
		try
		{
			cryptoStream.Write(source, sourceStartIndex, length);
			cryptoStream.FlushFinalBlock();
			result = memoryStream.ToArray();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Decrypt error: " + ex.Message);
		}
		finally
		{
			cryptoStream.Close();
			memoryStream.Close();
		}
		return result;
	}

	public int Decrypting(byte[] source, int sourceStartIndex, byte[] target, int targetStartIndex, int length)
	{
		byte[] array = Decrypting(source, sourceStartIndex, length);
		if (array != null)
		{
			if (ArrayHelper.Copy(array, 0u, target, (uint)targetStartIndex, (uint)array.Length))
			{
				return array.Length;
			}
			UnityEngine.Debug.Log("Copying decrypted data error.");
		}
		return 0;
	}
}
