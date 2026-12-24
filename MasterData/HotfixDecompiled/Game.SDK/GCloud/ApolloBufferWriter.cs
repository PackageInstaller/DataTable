namespace GCloud
{
	public class ApolloBufferWriter
	{
		private MemoryStream stream;

		private BinaryWriter writer;

		public ApolloBufferWriter()
		{
			stream = new MemoryStream(128);
			writer = new BinaryWriter(stream, Encoding.BigEndianUnicode);
		}

		public ApolloBufferWriter(int capacity)
		{
			stream = new MemoryStream(capacity);
			writer = new BinaryWriter(stream, Encoding.BigEndianUnicode);
		}

		public ApolloBufferWriter(MemoryStream ms)
		{
			stream = ms;
			writer = new BinaryWriter(stream, Encoding.BigEndianUnicode);
		}

		public void Write(bool b)
		{
			Write((byte)(b ? 1u : 0u));
		}

		public void Write(byte c)
		{
			Reserve(1);
			writer.Write(c);
		}

		public void Write(short s)
		{
			Reserve(2);
			writer.Write(ByteConverter.ReverseEndian(s));
		}

		public void Write(ushort s)
		{
			Reserve(2);
			writer.Write(ByteConverter.ReverseEndian((short)s));
		}

		public void Write(int i)
		{
			Reserve(4);
			writer.Write(ByteConverter.ReverseEndian(i));
		}

		public void Write(uint i)
		{
			Reserve(4);
			writer.Write(ByteConverter.ReverseEndian(i));
		}

		public void Write(long l)
		{
			Reserve(8);
			writer.Write(ByteConverter.ReverseEndian(l));
		}

		public void Write(ulong l)
		{
			Reserve(8);
			writer.Write(ByteConverter.ReverseEndian(l));
		}

		public void Write(byte[] buffer)
		{
			Write(buffer, -1);
		}

		public void Write(byte[] buffer, int len)
		{
			if (buffer != null)
			{
				if (len == -1)
				{
					len = buffer.Length;
				}
				Write(len);
				writer.Write(buffer, 0, len);
			}
			else
			{
				Write(0);
			}
		}

		public void Write(string s)
		{
			byte[] array = ByteConverter.String2Bytes(s);
			if (array == null)
			{
				array = new byte[0];
			}
			int num = array.Length;
			Reserve(num + 4);
			Write(num);
			if (array.Length != 0)
			{
				writer.Write(array);
			}
		}

		public void Write<T>(List<T> v)
		{
			int i = v?.Count ?? 0;
			Write(i);
			if (v != null)
			{
				for (int j = 0; j < v.Count; j++)
				{
					Write(v[j]);
				}
			}
		}

		public void Write<T>(List<T> v, int count)
		{
			int num = v?.Count ?? 0;
			num = ((num < count) ? num : count);
			Write(count);
			if (v != null)
			{
				for (int i = 0; i < count; i++)
				{
					Write(v[i]);
				}
			}
		}

		public void Write<K, V>(Dictionary<K, V> d)
		{
			if (d != null)
			{
				int count = d.Count;
				Write(count);
				{
					foreach (KeyValuePair<K, V> item in d)
					{
						Write(item.Key);
						Write(item.Value);
					}
					return;
				}
			}
			Write(0);
		}

		public void Write(ApolloBufferBase ab)
		{
			ab?.Encode(this);
		}

		public byte[] GetBufferData()
		{
			byte[] array = new byte[stream.Position];
			Array.Copy(stream.GetBuffer(), 0L, array, 0L, stream.Position);
			return array;
		}

		public void Write(object o)
		{
			if (o is byte)
			{
				Write((byte)o);
				return;
			}
			if (o is bool)
			{
				Write((bool)o);
				return;
			}
			if (o is short)
			{
				Write((short)o);
				return;
			}
			if (o is ushort)
			{
				Write((int)(ushort)o);
				return;
			}
			if (o is int)
			{
				Write((int)o);
				return;
			}
			if (o is uint)
			{
				Write((long)(uint)o);
				return;
			}
			if (o is long)
			{
				Write((long)o);
				return;
			}
			if (o is ulong)
			{
				Write((long)(ulong)o);
				return;
			}
			if (o is float)
			{
				Write((float)o);
				return;
			}
			if (o is double)
			{
				Write((double)o);
				return;
			}
			if (o is string)
			{
				string s = o as string;
				Write(s);
				return;
			}
			if (o is ApolloBufferBase)
			{
				Write((ApolloBufferBase)o);
				return;
			}
			if (o is byte[])
			{
				Write((byte[])o);
				return;
			}
			if (o is bool[])
			{
				Write((bool[])o);
				return;
			}
			if (o is short[])
			{
				Write((short[])o);
				return;
			}
			if (o is int[])
			{
				Write((int[])o);
				return;
			}
			if (o is long[])
			{
				Write((long[])o);
				return;
			}
			if (o is float[])
			{
				Write((float[])o);
				return;
			}
			if (o is double[])
			{
				Write((double[])o);
				return;
			}
			if (o.GetType().IsArray)
			{
				Write((object[])o);
				return;
			}
			if (o is IList)
			{
				Write((IList)o);
				return;
			}
			if (o is IDictionary)
			{
				Write((IDictionary)o);
				return;
			}
			if (o is Enum)
			{
				Write((int)o);
				return;
			}
			throw new Exception("write object error: unsupport type. " + o.ToString() + "\n");
		}

		private void Reserve(int len)
		{
			if (stream.Capacity - (int)stream.Length < len)
			{
				stream.Capacity = stream.Capacity + len << 1;
			}
		}
	}
}
