using Azur.Core.Collection;

namespace Azur.Core.MMap;

public static class AzurConfigReadHelper
{
	private static IMemoryReader _stream;

	private static SimpleMemoryStream _memoryStream;

	private static LittleEndianStream _mmapStream;

	public static void InitStream(IMemoryReader stream)
	{
		_stream = stream;
		_memoryStream = stream as SimpleMemoryStream;
		_mmapStream = stream as LittleEndianStream;
	}

	public static ConfigArray<T> ReadArray<T>(int pointer, int offset) where T : unmanaged
	{
		return new ConfigArray<T>(ReadPointer(pointer, offset));
	}

	public static ConfigDictionary<TKey, TValue> ReadDictionary<TKey, TValue>(int pointer, int offset) where TKey : unmanaged where TValue : unmanaged
	{
		return new ConfigDictionary<TKey, TValue>(ReadPointer(pointer, offset));
	}

	public static int ReadPointer(int pointer, int offset)
	{
		return Read<int>(pointer, offset);
	}

	public static VType ReadVType(int pointer, int offset)
	{
		return Read<VType>(pointer, offset);
	}

	public static VString ReadVString(int pointer, int offset)
	{
		return Read<VString>(pointer, offset);
	}

	public static VString4 ReadVString4(int pointer, int offset)
	{
		return Read<VString4>(pointer, offset);
	}

	public static UObjectId ReadUObjectId(int offset)
	{
		return Read<UObjectId>(offset);
	}

	public static UObjectId ReadUObjectId(int pointer, int offset)
	{
		return Read<UObjectId>(pointer, offset);
	}

	public static ConfigKeyframe ReadKeyframe(int pointer, int offset)
	{
		return Read<ConfigKeyframe>(pointer, offset);
	}

	public static ConfigObject GetConfigObject(UObjectId uid)
	{
		return ConfigUObjectTable.GetConfigObject(uid);
	}

	public static TConfig ReadSOConfig<TConfig>(int pointer, int offset) where TConfig : unmanaged, IAzurConfig
	{
		if (pointer <= 0)
		{
			return default;
		}
		UObjectId key = ReadUObjectId(pointer, offset);
		return AzurConfigManager.Instance.GetConfig<TConfig, UObjectId>(key);
	}

	public static T Read<T>(int offset) where T : unmanaged
	{
		if (_mmapStream != null)
		{
			_mmapStream.Position = offset;
			return _mmapStream.Read<T>();
		}
		if (_memoryStream != null)
		{
			_memoryStream.Position = offset;
			return _memoryStream.Read<T>();
		}
		_stream.Position = offset;
		return _stream.Read<T>();
	}

	public static T Read<T>(int pointer, int offset) where T : unmanaged
	{
		if (pointer <= 0)
		{
			return default;
		}
		if (_mmapStream != null)
		{
			_mmapStream.Position = pointer + offset;
			return _mmapStream.Read<T>();
		}
		if (_memoryStream != null)
		{
			_memoryStream.Position = pointer + offset;
			return _memoryStream.Read<T>();
		}
		_stream.Position = pointer + offset;
		return _stream.Read<T>();
	}

	public static byte ReadByte(int offset)
	{
		return Read<byte>(offset);
	}

	public static byte ReadByte(int pointer, int offset)
	{
		return Read<byte>(pointer, offset);
	}

	public static sbyte ReadSByte(int offset)
	{
		return Read<sbyte>(offset);
	}

	public static sbyte ReadSByte(int pointer, int offset)
	{
		return Read<sbyte>(pointer, offset);
	}

	public static bool ReadBoolean(int offset)
	{
		return Read<bool>(offset);
	}

	public static bool ReadBoolean(int pointer, int offset)
	{
		return Read<bool>(pointer, offset);
	}

	public static short ReadInt16(int offset)
	{
		return Read<short>(offset);
	}

	public static short ReadInt16(int pointer, int offset)
	{
		return Read<short>(pointer, offset);
	}

	public static ushort ReadUInt16(int offset)
	{
		return Read<ushort>(offset);
	}

	public static ushort ReadUInt16(int pointer, int offset)
	{
		return Read<ushort>(pointer, offset);
	}

	public static char ReadChar(int offset)
	{
		return Read<char>(offset);
	}

	public static char ReadChar(int pointer, int offset)
	{
		return Read<char>(pointer, offset);
	}

	public static int ReadInt32(int offset)
	{
		return Read<int>(offset);
	}

	public static int ReadInt32(int pointer, int offset)
	{
		return Read<int>(pointer, offset);
	}

	public static uint ReadUInt32(int offset)
	{
		return Read<uint>(offset);
	}

	public static uint ReadUInt32(int pointer, int offset)
	{
		return Read<uint>(pointer, offset);
	}

	public static long ReadInt64(int offset)
	{
		return Read<long>(offset);
	}

	public static long ReadInt64(int pointer, int offset)
	{
		return Read<long>(pointer, offset);
	}

	public static ulong ReadUInt64(int offset)
	{
		return Read<ulong>(offset);
	}

	public static ulong ReadUInt64(int pointer, int offset)
	{
		return Read<ulong>(pointer, offset);
	}

	public static float ReadSingle(int offset)
	{
		return Read<float>(offset);
	}

	public static float ReadSingle(int pointer, int offset)
	{
		return Read<float>(pointer, offset);
	}

	public static double ReadDouble(int offset)
	{
		return Read<double>(offset);
	}

	public static double ReadDouble(int pointer, int offset)
	{
		return Read<double>(pointer, offset);
	}

	public static decimal ReadDecimal(int offset)
	{
		return Read<decimal>(offset);
	}

	public static decimal ReadDecimal(int pointer, int offset)
	{
		return Read<decimal>(pointer, offset);
	}
}
