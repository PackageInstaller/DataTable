namespace Game.Base.Serialize
{
	public static class MemoryPackSerializeHelper
	{
		public static void Clone<T>(T from, T to, bool release = true) where T : class
		{
			DeserializeFromBytesOverride(SerializeToBytes(from, release), to, release);
		}

		public static T Clone<T>(T obj, bool release = true)
		{
			return DeserializeFromBytes<T>(SerializeToBytes(obj, release), release);
		}

		public static byte[] SerializeToBytes<T>(T obj, bool release = true)
		{
			bool release2 = MemoryPackSerializer.release;
			try
			{
				using BrotliCompressor bufferWriter = new BrotliCompressor(1, ExprUtility.Multiply((-1705688535), (-2088206810)));
				MemoryPackSerializer.release = release;
				MemoryPackSerializer.Serialize(in bufferWriter, in obj);
				return ((BrotliCompressor)(bufferWriter)).ToArray();
			}
			finally
			{
				MemoryPackSerializer.release = release2;
			}
		}

		public unsafe static byte[] SerializeToBytes(Type type, object obj, bool release = true)
		{
			bool release2 = MemoryPackSerializer.release;
			try
			{
				switch (0)
				{
				default:
				{
					BrotliCompressor brotliCompressor = new BrotliCompressor(1, 22);
					try
					{
						switch (0)
						{
						default:
							MemoryPackSerializer.release = release;
							MemoryPackSerializer.Serialize((Type)(type), in *(BrotliCompressor*)((UIntPtr)(&brotliCompressor)), (obj), (MemoryPackSerializerOptions?)(null));
							return ((BrotliCompressor)(brotliCompressor)).ToArray();
						}
					}
					finally
					{
						((IDisposable)brotliCompressor)?.Dispose();
					}
				}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					MemoryPackSerializer.release = release2;
					break;
				}
			}
		}

		public unsafe static T DeserializeFromBytes<T>(byte[] bytes, bool release = true)
		{
			bool release2 = MemoryPackSerializer.release;
			BrotliDecompressor brotliDecompressor = default;
			try
			{
				ReadOnlySequence<byte> buffer = ((BrotliDecompressor*)((nint)(&brotliDecompressor)))->Decompress((bytes));
				MemoryPackSerializer.release = release;
				T? result = MemoryPackSerializer.Deserialize<T>(in buffer);
				MemoryPackSerializer.release = release2;
				return result;
			}
			finally
			{
				((IDisposable)brotliDecompressor/*cast due to constrained. prefix*/).Dispose();
			}
		}

		public unsafe static object DeserializeFromBytes(Type type, byte[] bytes, bool release = true)
		{
			switch (0)
			{
			default:
			{
				bool release2 = MemoryPackSerializer.release;
				BrotliDecompressor brotliDecompressor = default;
				try
				{
					switch (0)
					{
					default:
					{
						ReadOnlySequence<byte> readOnlySequence = ((BrotliDecompressor*)((nint)(&brotliDecompressor)))->Decompress((bytes));
						MemoryPackSerializer.release = release;
						object result = MemoryPackSerializer.Deserialize((Type)(type), in *(ReadOnlySequence<byte>*)((UIntPtr)(&readOnlySequence)), (MemoryPackSerializerOptions?)(null));
						MemoryPackSerializer.release = release2;
						return result;
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)brotliDecompressor/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe static void DeserializeFromBytesOverride<T>(byte[] bytes, T obj, bool release = true) where T : class
		{
			bool release2 = MemoryPackSerializer.release;
			BrotliDecompressor brotliDecompressor = default;
			try
			{
				ReadOnlySequence<byte> buffer = ((BrotliDecompressor*)((nint)(&brotliDecompressor)))->Decompress((bytes));
				MemoryPackSerializer.release = release;
				MemoryPackSerializer.Deserialize(in buffer, ref obj);
				MemoryPackSerializer.release = release2;
			}
			finally
			{
				((IDisposable)brotliDecompressor/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}
}
