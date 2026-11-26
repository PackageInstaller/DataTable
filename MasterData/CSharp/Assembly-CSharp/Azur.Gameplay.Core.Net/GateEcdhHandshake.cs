using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Azur.Gameplay.Core.Net;

internal sealed class GateEcdhHandshake
{
	internal const uint Version = 3u;

	private static readonly byte[] s_domain = Encoding.ASCII.GetBytes("manjuu/gate-handshake/v3");

	private static readonly byte[] s_c2sInfo = Encoding.ASCII.GetBytes("manjuu/gate/v3/c2s");

	private static readonly byte[] s_s2cInfo = Encoding.ASCII.GetBytes("manjuu/gate/v3/s2c");

	private X25519PrivateKeyParameters m_privateKey;

	private byte[] m_serverPublicKey;

	internal byte[] ClientPublicKey { get; }

	internal bool IsPending => m_privateKey != null;

	internal GateEcdhHandshake()
	{
		m_privateKey = new X25519PrivateKeyParameters(new SecureRandom());
		ClientPublicKey = m_privateKey.GeneratePublicKey().GetEncoded();
	}

	internal void ReleasePrivateKey()
	{
		m_privateKey = null;
	}

	internal byte[] DeriveKey(uint version, byte[] serverPublicKey)
	{
		if (version != 3 || serverPublicKey == null || serverPublicKey.Length != 32)
		{
			throw new InvalidDataException("Invalid Gate ECDH version or public key length.");
		}
		if (m_serverPublicKey != null)
		{
			for (int i = 0; i < m_serverPublicKey.Length; i++)
			{
				if (m_serverPublicKey[i] != serverPublicKey[i])
				{
					throw new InvalidDataException("Gate ECDH key cannot change on this connection.");
				}
			}
			return null;
		}
		X25519PrivateKeyParameters privateKey = m_privateKey;
		ReleasePrivateKey();
		if (privateKey == null)
		{
			throw new InvalidDataException("Gate ECDH hello is missing or already consumed.");
		}
		byte[] array = new byte[32];
		byte[] array2 = new byte[40];
		try
		{
			privateKey.GenerateSecret(new X25519PublicKeyParameters(serverPublicKey, 0), array, 0);
			byte[] array3 = new byte[94];
			array3[1] = (byte)s_domain.Length;
			Buffer.BlockCopy(s_domain, 0, array3, 2, s_domain.Length);
			array3[29] = 3;
			Buffer.BlockCopy(ClientPublicKey, 0, array3, 30, 32);
			Buffer.BlockCopy(serverPublicKey, 0, array3, 62, 32);
			Sha256Digest sha256Digest = new Sha256Digest();
			byte[] array4 = new byte[32];
			sha256Digest.BlockUpdate(array3, 0, array3.Length);
			sha256Digest.DoFinal(array4, 0);
			HkdfBytesGenerator hkdfBytesGenerator = new HkdfBytesGenerator(new Sha256Digest());
			hkdfBytesGenerator.Init(new HkdfParameters(array, array4, s_c2sInfo));
			hkdfBytesGenerator.GenerateBytes(array2, 0, 20);
			hkdfBytesGenerator.Init(new HkdfParameters(array, array4, s_s2cInfo));
			hkdfBytesGenerator.GenerateBytes(array2, 20, 20);
			m_serverPublicKey = (byte[])serverPublicKey.Clone();
			return array2;
		}
		catch
		{
			Array.Clear(array2, 0, array2.Length);
			throw;
		}
		finally
		{
			Array.Clear(array, 0, array.Length);
		}
	}
}
