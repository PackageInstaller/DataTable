using System;
using System.Collections.Generic;
using System.Text;

namespace TcpServer;

public class SimpleProtocolFilter : ProtoFilter
{
	private byte[] buf = new byte[0];

	private int HEADER_SIZE = 4;

	private List<string> msgs = new List<string>();

	public void input(byte[] p1)
	{
		buf = Combine(buf, p1);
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

	public byte[] pack(string p1)
	{
		byte[] bytes = BitConverter.GetBytes(p1.Length);
		if (!BitConverter.IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		byte[] bytes2 = Encoding.Default.GetBytes(p1);
		return Combine(bytes, bytes2);
	}

	private static byte[] Combine(byte[] p1, byte[] p2)
	{
		byte[] array = new byte[p1.Length + p2.Length];
		Buffer.BlockCopy(p1, 0, array, 0, p1.Length);
		Buffer.BlockCopy(p2, 0, array, p1.Length, p2.Length);
		return array;
	}

	public byte[] Slice(byte[] p1, int p2, int p3)
	{
		int num = p3 - p2;
		byte[] array = new byte[num];
		Array.Copy(p1, p2, array, 0, num);
		return array;
	}
}
