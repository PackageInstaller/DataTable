using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class CIGNDCKJLMF
{
	public CIGNDCKJLMF()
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

	public static T OOANHDIFNIF<T>(byte[] IBPHMOGDCDK)
	{
		if (IBPHMOGDCDK == null || IBPHMOGDCDK.Length == 0)
		{
			return default;
		}
		using (MemoryStream memoryStream = new MemoryStream(IBPHMOGDCDK))
		{
			using MemoryStream memoryStream2 = new MemoryStream();
			if (IBPHMOGDCDK[0] == 31 && IBPHMOGDCDK[1] == 139)
			{
				using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
				{
					gZipStream.CopyTo(memoryStream2);
					memoryStream2.Position = 0L;
				}
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				try
				{
					return (T)binaryFormatter.Deserialize(memoryStream2);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message);
				}
			}
			else
			{
				BinaryFormatter binaryFormatter2 = new BinaryFormatter();
				try
				{
					return (T)binaryFormatter2.Deserialize(memoryStream);
				}
				catch (Exception ex2)
				{
					Debug.LogError(ex2.Message);
				}
			}
		}
		return default;
	}

	public static T KAHDGHAEOPC<T>(byte[] CBGJPGEAHKH)
	{
		return (T)KAHDGHAEOPC(CBGJPGEAHKH);
	}

	public static byte[] EEILOPOLBKL<T>(T BPNAMLNEDMJ)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
		{
			byte[] array = NDOOMPLEEBK(BPNAMLNEDMJ);
			gZipStream.Write(array, 0, array.Length);
		}
		return memoryStream.ToArray();
	}

	public static byte[] NDOOMPLEEBK(object BPNAMLNEDMJ)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		byte[] array = null;
		using MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, BPNAMLNEDMJ);
		return memoryStream.GetBuffer();
	}

	public static object KAHDGHAEOPC(byte[] CBGJPGEAHKH)
	{
		object result = null;
		using (MemoryStream serializationStream = new MemoryStream(CBGJPGEAHKH))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			try
			{
				result = binaryFormatter.Deserialize(serializationStream);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
			}
		}
		return result;
	}
}
