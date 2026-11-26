using System;
using System.IO;
using System.Text;

namespace Lens.Framework.GCOptimize;

public sealed class StreamBuffer : IDisposable
{
	private MemoryStream m_MemStream;

	private BinaryReader m_BinaryReader;

	private BinaryWriter m_BinaryWriter;

	public int writeIndex;

	public int readIndex;

	public byte[] m_Buffer => m_MemStream.GetBuffer();

	public bool canWrite { get; private set; }

	public bool canRead { get; private set; }

	public MemoryStream memStream
	{
		get
		{
			if (!canRead && !canWrite)
			{
				throw new Exception("The stream buffer can not read and can not write!");
			}
			return m_MemStream;
		}
	}

	public BinaryReader binaryReader
	{
		get
		{
			if (!canRead)
			{
				throw new Exception("The stream buffer can not read!");
			}
			if (m_BinaryReader == null)
			{
				m_BinaryReader = new BinaryReader(memStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), leaveOpen: true);
			}
			return m_BinaryReader;
		}
	}

	public BinaryWriter binaryWriter
	{
		get
		{
			if (!canWrite)
			{
				throw new Exception("The stream buffer can not write!");
			}
			if (m_BinaryWriter == null)
			{
				m_BinaryWriter = new BinaryWriter(memStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), leaveOpen: true);
			}
			return m_BinaryWriter;
		}
	}

	public int size => m_Buffer.Length;

	public long Length
	{
		get
		{
			return memStream.Length;
		}
		set
		{
			memStream.SetLength(value);
		}
	}

	public long Position
	{
		get
		{
			return memStream.Position;
		}
		set
		{
			memStream.Position = value;
		}
	}

	public StreamBuffer(int bufferSize, bool canWrite, bool canRead)
	{
		if (bufferSize <= 0)
		{
			throw new Exception("expectedSize must > 0!");
		}
		m_MemStream = new MemoryStream(bufferSize);
		SetOperate(canWrite, canRead);
	}

	internal void SetOperate(bool canWrite, bool canRead)
	{
		if (!canWrite && size <= 0)
		{
			throw new Exception("bufferSize must > 0 when can not write");
		}
		this.canWrite = canWrite;
		this.canRead = canRead;
	}

	public void Refresh()
	{
		readIndex = (int)memStream.Position;
		writeIndex = (int)memStream.Length;
	}

	public void CopyFrom(byte[] src, int srcOffset, int dstOffest, int length)
	{
		writeIndex += dstOffest;
		Buffer.BlockCopy(src, srcOffset, m_Buffer, writeIndex, length);
		writeIndex += length;
	}

	public void CopyTo(byte[] dst, int srcOffset, int dstOffest, int length)
	{
		Buffer.BlockCopy(m_Buffer, srcOffset, dst, dstOffest, length);
	}

	public byte[] GetBuffer()
	{
		return m_Buffer;
	}

	public void Seek(long offset, SeekOrigin seekOrigin)
	{
		if (memStream != null)
		{
			memStream.Seek(offset, seekOrigin);
		}
	}

	public void Crunch()
	{
		if (readIndex != 0)
		{
			if (readIndex == writeIndex)
			{
				readIndex = 0;
				writeIndex = 0;
			}
			else
			{
				Buffer.BlockCopy(m_Buffer, readIndex, m_Buffer, 0, writeIndex - readIndex);
				writeIndex -= readIndex;
				readIndex = 0;
			}
		}
	}

	public void ClearBuffer()
	{
		for (int i = 0; i < size; i++)
		{
			m_Buffer[i] = 0;
		}
	}

	public void Reset()
	{
		if (m_MemStream != null)
		{
			m_MemStream.Position = 0L;
		}
		writeIndex = 0;
		readIndex = 0;
	}

	public void Dispose()
	{
		writeIndex = 0;
		readIndex = 0;
		if (m_BinaryReader != null)
		{
			m_BinaryReader.Close();
		}
		if (m_BinaryWriter != null)
		{
			m_BinaryWriter.Close();
		}
		m_BinaryReader = null;
		m_BinaryWriter = null;
		if (m_MemStream != null)
		{
			m_MemStream.Dispose();
			m_MemStream = null;
		}
	}

	public ushort ReadUInt16()
	{
		ushort num = 255;
		return (ushort)(((m_Buffer[readIndex++] & num) << 8) | (m_Buffer[readIndex++] & num));
	}

	public byte ReadByte()
	{
		byte b = byte.MaxValue;
		return (byte)(m_Buffer[readIndex++] & b);
	}

	public uint ReadUInt32()
	{
		uint num = 255u;
		return ((m_Buffer[readIndex++] & num) << 24) | ((m_Buffer[readIndex++] & num) << 16) | ((m_Buffer[readIndex++] & num) << 8) | (m_Buffer[readIndex++] & num);
	}

	public ulong ReadUInt64()
	{
		return ((ulong)m_Buffer[readIndex++] << 56) | ((ulong)m_Buffer[readIndex++] << 48) | ((ulong)m_Buffer[readIndex++] << 40) | ((ulong)m_Buffer[readIndex++] << 32) | ((ulong)m_Buffer[readIndex++] << 24) | ((ulong)m_Buffer[readIndex++] << 16) | ((ulong)m_Buffer[readIndex++] << 8) | m_Buffer[readIndex++];
	}

	public int ReadInt32()
	{
		int num = 255;
		return ((m_Buffer[readIndex++] & num) << 24) | ((m_Buffer[readIndex++] & num) << 16) | ((m_Buffer[readIndex++] & num) << 8) | (m_Buffer[readIndex++] & num);
	}

	public byte[] ReadBytes(int len)
	{
		byte[] array = new byte[len];
		Buffer.BlockCopy(m_Buffer, readIndex, array, 0, len);
		readIndex += len;
		return array;
	}

	public void Wirte(int value)
	{
	}
}
