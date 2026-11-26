using System;
using System.IO;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Azur.Gameplay.Core.Net;

internal sealed class GateGcmCipher : IDisposable
{
	private sealed class Direction
	{
		private readonly GcmBlockCipher m_cipher = new GcmBlockCipher(new AesEngine());

		private readonly byte[] m_nonce = new byte[12];

		private readonly AeadParameters m_firstParameters;

		private readonly AeadParameters m_nextParameters;

		private bool m_initialized;

		internal ulong sequence;

		internal ulong blocks;

		internal Direction(byte[] material, int keyOffset, int prefixOffset)
		{
			Buffer.BlockCopy(material, prefixOffset, m_nonce, 0, 4);
			m_firstParameters = new AeadParameters(new KeyParameter(material, keyOffset, 16), 128, m_nonce);
			m_nextParameters = new AeadParameters(null, 128, m_nonce);
		}

		internal void Crypt(bool encrypt, ulong seq, byte[] aad, byte[] input, int offset, int count, byte[] output, int outputOffset)
		{
			WriteUInt64(m_nonce, 4, seq);
			m_cipher.Init(encrypt, m_initialized ? m_nextParameters : m_firstParameters);
			m_initialized = true;
			m_cipher.ProcessAadBytes(aad, 0, 33);
			int num = m_cipher.ProcessBytes(input, offset, count, output, outputOffset);
			m_cipher.DoFinal(output, outputOffset + num);
		}

		internal void Clear()
		{
			Array.Clear(m_nonce, 0, m_nonce.Length);
		}
	}

	internal const int HeaderLength = 25;

	internal const int AadLength = 33;

	internal const int Overhead = 24;

	internal const int MinFrameLength = 49;

	internal const int MaxSendLength = 262144;

	internal const int MaxReceiveLength = 1048576;

	internal const ulong UsageLimit = 4294967296uL;

	private readonly byte[] m_material;

	private readonly Direction m_send;

	private readonly Direction m_receive;

	private byte[] m_sendBuffer = new byte[4096];

	private byte[] m_plaintext = new byte[4096];

	internal GateGcmCipher(byte[] material)
	{
		if (material == null || material.Length != 40)
		{
			throw new InvalidDataException("Invalid Gate GCM key material length.");
		}
		m_material = (byte[])material.Clone();
		m_send = new Direction(m_material, 0, 16);
		m_receive = new Direction(m_material, 20, 36);
	}

	internal bool MatchesKey(byte[] material)
	{
		if (material == null || material.Length != m_material.Length)
		{
			return false;
		}
		for (int i = 0; i < m_material.Length; i++)
		{
			if (material[i] != m_material[i])
			{
				return false;
			}
		}
		return true;
	}

	internal int Seal(byte[] plaintextFrame, int length, out byte[] frame)
	{
		if (length < 25 || length > 262120)
		{
			throw new InvalidDataException("Gate GCM send length out of range.");
		}
		int num = length - 25;
		ulong num2 = BlockCount(num);
		if (m_send.sequence >= 4294967296L || m_send.blocks + num2 > 4294967296L)
		{
			throw new InvalidDataException("Gate GCM send usage exhausted.");
		}
		int num3 = length + 24;
		EnsureCapacity(ref m_sendBuffer, num3);
		frame = m_sendBuffer;
		Buffer.BlockCopy(plaintextFrame, 0, frame, 0, 25);
		WriteInt32(frame, num3);
		frame[4] = (byte)((plaintextFrame[4] & 1) | 4);
		ulong num4 = m_send.sequence++;
		m_send.blocks += num2;
		WriteUInt64(frame, 25, num4);
		try
		{
			m_send.Crypt(encrypt: true, num4, frame, plaintextFrame, 25, num, frame, 33);
			return num3;
		}
		catch
		{
			Array.Clear(frame, 0, num3);
			throw;
		}
	}

	internal void Open(byte[] frame, int length)
	{
		if (length < 49)
		{
			throw new InvalidDataException("Invalid Gate GCM frame.");
		}
		ulong seq = ReadUInt64(frame, 25);
		int num = length - 49;
		EnsureCapacity(ref m_plaintext, num);
		try
		{
			m_receive.Crypt(encrypt: false, seq, frame, frame, 33, num + 16, m_plaintext, 0);
			Buffer.BlockCopy(m_plaintext, 0, frame, 25, num);
		}
		finally
		{
			Array.Clear(m_plaintext, 0, num);
		}
	}

	private static ulong BlockCount(int bodyLength)
	{
		return 3 + (ulong)((long)bodyLength + 15L) / 16uL + 1;
	}

	private static void EnsureCapacity(ref byte[] buffer, int length)
	{
		if (length > buffer.Length)
		{
			buffer = new byte[Math.Max(length, buffer.Length * 2)];
		}
	}

	internal static int ReadInt32(byte[] buffer)
	{
		return (buffer[0] << 24) | (buffer[1] << 16) | (buffer[2] << 8) | buffer[3];
	}

	private static void WriteInt32(byte[] buffer, int value)
	{
		for (int num = 3; num >= 0; num--)
		{
			buffer[num] = (byte)value;
			value >>= 8;
		}
	}

	private static ulong ReadUInt64(byte[] buffer, int offset)
	{
		ulong num = 0uL;
		for (int i = 0; i < 8; i++)
		{
			num = (num << 8) | buffer[offset + i];
		}
		return num;
	}

	private static void WriteUInt64(byte[] buffer, int offset, ulong value)
	{
		for (int num = 7; num >= 0; num--)
		{
			buffer[offset + num] = (byte)value;
			value >>= 8;
		}
	}

	public void Dispose()
	{
		Array.Clear(m_material, 0, m_material.Length);
		Array.Clear(m_sendBuffer, 0, m_sendBuffer.Length);
		Array.Clear(m_plaintext, 0, m_plaintext.Length);
		m_send.Clear();
		m_receive.Clear();
	}
}
