namespace FrameSync.Codec
{
	public class PBSerializer
	{
		public static T Clone<T>(T data)
		{
			byte[] buffer = NSerialize(data);
			return NDeserialize<T>(buffer);
		}

		public static byte[] NSerialize<T>(T t)
		{
			byte[] array = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Serializer.Serialize(memoryStream, t);
				memoryStream.Position = 0L;
				int num = (int)memoryStream.Length;
				array = new byte[num];
				memoryStream.Read(array, 0, num);
			}
			return array;
		}

		public static byte[] NSerialize(object t)
		{
			byte[] array = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				if (t != null)
				{
					RuntimeTypeModel.Default.Serialize(memoryStream, t);
				}
				memoryStream.Position = 0L;
				int num = (int)memoryStream.Length;
				array = new byte[num];
				memoryStream.Read(array, 0, num);
			}
			return array;
		}

		public static int NSerialize(object t, byte[] buffer)
		{
			using MemoryStream memoryStream = new MemoryStream();
			if (t != null)
			{
				RuntimeTypeModel.Default.Serialize(memoryStream, t);
			}
			memoryStream.Position = 0L;
			int num = (int)memoryStream.Length;
			memoryStream.Read(buffer, 0, num);
			return num;
		}

		public static T NDeserialize<T>(byte[] buffer)
		{
			T val = default;
			using MemoryStream source = new MemoryStream(buffer);
			return Serializer.Deserialize<T>(source);
		}

		public static object NDeserialize(byte[] buffer, Type type)
		{
			object result = null;
			using (MemoryStream source = new MemoryStream(buffer))
			{
				result = RuntimeTypeModel.Default.Deserialize(source, null, type);
			}
			return result;
		}

		public static object NDeserialize(MemoryStream buffer, Type type)
		{
			object obj = null;
			return RuntimeTypeModel.Default.Deserialize(buffer, null, type);
		}

		public static object NDeserialize(byte[] buffer, int len, Type type)
		{
			object result = null;
			using (MemoryStream source = new MemoryStream(buffer))
			{
				result = RuntimeTypeModel.Default.Deserialize(source, null, type, len);
			}
			return result;
		}

		public static T NDeserialize<T>(Stream stream)
		{
			T val = default;
			return Serializer.Deserialize<T>(stream);
		}
	}
}
