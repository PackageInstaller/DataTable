using System;
using System.IO;

namespace Utage;

public class BinaryUtil
{
	public static void BinaryReadFromString(string str, Action<BinaryReader> onRead)
	{
		BinaryRead(Convert.FromBase64String(str), onRead);
	}

	public static void BinaryRead(byte[] bytes, Action<BinaryReader> onRead)
	{
		using MemoryStream input = new MemoryStream(bytes);
		using BinaryReader obj = new BinaryReader(input);
		onRead(obj);
	}

	public static string BinaryWriteToString(Action<BinaryWriter> onWrite)
	{
		return Convert.ToBase64String(BinaryWrite(onWrite));
	}

	public static byte[] BinaryWrite(Action<BinaryWriter> onWrite)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter obj = new BinaryWriter(memoryStream))
		{
			onWrite(obj);
		}
		return memoryStream.ToArray();
	}

	public BinaryUtil()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
