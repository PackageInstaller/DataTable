using System;
using System.Collections.Generic;
using System.Linq;

namespace Azur.Core.MMap;

public class SOBytesPool : IDisposable
{
	private LittleEndianStream m_Stream;

	private Dictionary<VString, int> m_Map = new Dictionary<VString, int>();

	private Dictionary<VString, byte[]> m_Cache = new Dictionary<VString, byte[]>();

	public SOBytesPool(string path)
	{
		m_Stream = MemoryMapHelper.CreateFlatternStream(path);
	}

	public void BeginAdd()
	{
	}

	public void EndAdd()
	{
		VString[] array = m_Cache.Keys.ToArray();
		Array.Sort(array, (VString a, VString b) => a.key - b.key);
		m_Stream.BeginWrite(0L);
		m_Stream.Write(array.Length);
		int num = (int)m_Stream.Position;
		num += 8 * array.Length;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			VString key = array[num2];
			byte[] array2 = m_Cache.get_Item(key);
			m_Stream.Write(key.key);
			m_Stream.Write(num);
			num += array2.Length + 4;
		}
		foreach (VString key2 in array)
		{
			byte[] array3 = m_Cache.get_Item(key2);
			m_Stream.Write(array3.Length);
			m_Stream.Write((Span<byte>)array3);
		}
		m_Stream.EndWrite();
	}

	public void BeginRead()
	{
		m_Stream.BeginRead();
		int num = m_Stream.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			VString key = new VString(m_Stream.ReadInt32());
			int value = m_Stream.ReadInt32();
			m_Map.Add(key, value);
		}
	}

	public void EndRead()
	{
		m_Stream.EndRead();
	}

	public void AddSODataBytes(VString path, byte[] bytes)
	{
		m_Cache.set_Item(path, bytes);
	}

	public int ReadBytes(VString path, BytesBuffer buffer)
	{
		if (!m_Map.TryGetValue(path, out var value))
		{
			return 0;
		}
		m_Stream.SeekBegin(value);
		int num = m_Stream.ReadInt32();
		Span<byte> buffer2 = buffer.GetBuffer(num);
		m_Stream.ReadBytes(buffer2);
		return num;
	}

	public SubMapStream CreateSubMapStream()
	{
		return new SubMapStream(m_Stream);
	}

	public int ReadBytes(VString path, SubMapStream subStream)
	{
		if (!m_Map.TryGetValue(path, out var value))
		{
			return 0;
		}
		m_Stream.SeekBegin(value);
		int num = m_Stream.ReadInt32();
		subStream.SetOffsetOfParent(value + 4);
		subStream.SetLength(num);
		return num;
	}

	public void Dispose()
	{
		m_Stream?.Dispose();
	}
}
