using System;
using System.Collections.Generic;
using System.Text;

namespace TcpServer;

public class SimpleProtocolFilter : ProtoFilter
{
	private byte[] buf = new byte[0];

	private int HEADER_SIZE = 4;

	private List<string> msgs = new List<string>();

	public void input(byte[] _1)
	{
		buf = Combine(buf, _1);
		while (buf.Length > HEADER_SIZE)
		{
			int num = BitConverter.ToInt32(buf, 0);
			if (buf.Length >= num + HEADER_SIZE)
			{
				byte[] bytes = Slice(buf, HEADER_SIZE, num + HEADER_SIZE);
				string item = Encoding.Default.GetString(bytes);
				msgs.Add(item);
				buf = Slice(buf, num + HEADER_SIZE, buf.Length);
				continue;
			}
			break;
		}
	}

	public List<string> swap_msgs()
	{
		List<string> result = msgs;
		msgs = new List<string>();
		return result;
	}

	public byte[] pack(string _1)
	{
		byte[] bytes = BitConverter.GetBytes(_1.Length);
		if (!BitConverter.IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		byte[] bytes2 = Encoding.Default.GetBytes(_1);
		return Combine(bytes, bytes2);
	}

	private static byte[] Combine(byte[] _1, byte[] _1)
	{
		byte[] array = new byte[_1.Length + _1.Length];
		Buffer.BlockCopy(_1, 0, array, 0, _1.Length);
		Buffer.BlockCopy(_1, 0, array, _1.Length, _1.Length);
		return array;
	}

	public byte[] Slice(byte[] _1, int _1, int _1)
	{
		int num = _1 - _1;
		byte[] array = new byte[num];
		Array.Copy(_1, _1, array, 0, num);
		return array;
	}
}
