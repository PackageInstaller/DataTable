using System.Numerics;

namespace CSnap.Client;

public static class XorObfuscator
{
	public static BigInteger Obfuscate(BigInteger data, byte[] key)
	{
		if (key == null || key.Length == 0)
		{
			return data;
		}
		byte[] array = data.ToByteArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= key[i % key.Length];
		}
		return new BigInteger(array);
	}

	public static BigInteger Deobfuscate(BigInteger obfuscatedData, byte[] key)
	{
		return Obfuscate(obfuscatedData, key);
	}
}
