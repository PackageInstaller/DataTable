namespace GCloud
{
	public class ApolloBufferReader
	{
		private byte[] buffer;

		private int bufferLength;

		private int position;

		public int BufferLength => bufferLength;

		public ApolloBufferReader()
		{
		}

		public ApolloBufferReader(byte[] bs)
		{
			buffer = bs;
			bufferLength = bs.Length;
		}

		public void Reset()
		{
			buffer = null;
			bufferLength = 0;
			position = 0;
		}

		public void ResetPosition()
		{
			position = 0;
		}

		public bool Read(ref bool b)
		{
			byte c = (b ? ((byte)1) : ((byte)0));
			b = Read(ref c) != 0;
			return b;
		}

		public byte Read(ref byte c)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0;
			}
			c = buffer[position];
			position++;
			return c;
		}

		public byte[] Read(ref byte[] buf)
		{
			if (buffer == null || position >= BufferLength)
			{
				return null;
			}
			int v = 0;
			Read(ref v);
			if (v > 0)
			{
				buf = new byte[v];
				Array.Copy(buffer, position, buf, 0, v);
				position += v;
				return buf;
			}
			return null;
		}

		public int ReadArray(byte[] buf)
		{
			if (buffer == null || buf.Length == 0)
			{
				return 0;
			}
			int v = 0;
			Read(ref v);
			if (v > 0 && v < buf.Length && v < bufferLength - position)
			{
				Array.Copy(buffer, position, buf, 0, v);
				position += v;
				return v;
			}
			return 0;
		}

		public short Read(ref short v)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0;
			}
			v = BitConverter.ToInt16(buffer, position);
			position += 2;
			v = ByteConverter.ReverseEndian(v);
			return v;
		}

		public ushort Read(ref ushort v)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0;
			}
			v = BitConverter.ToUInt16(buffer, position);
			position += 2;
			v = ByteConverter.ReverseEndian(v);
			return v;
		}

		public int Read(ref int v)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0;
			}
			v = BitConverter.ToInt32(buffer, position);
			position += 4;
			v = ByteConverter.ReverseEndian(v);
			return v;
		}

		public uint Read(ref uint v)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0u;
			}
			v = BitConverter.ToUInt32(buffer, position);
			position += 4;
			v = ByteConverter.ReverseEndian(v);
			return v;
		}

		public long Read(ref long v)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0L;
			}
			v = BitConverter.ToInt64(buffer, position);
			position += 8;
			v = ByteConverter.ReverseEndian(v);
			return v;
		}

		public ulong Read(ref ulong v)
		{
			if (buffer == null || position >= BufferLength)
			{
				return 0uL;
			}
			v = BitConverter.ToUInt64(buffer, position);
			position += 8;
			v = ByteConverter.ReverseEndian(v);
			return v;
		}

		public string Read(ref string s)
		{
			if (buffer == null || position >= BufferLength)
			{
				return null;
			}
			byte[] buf = null;
			buf = Read(ref buf);
			if (buf != null)
			{
				s = Encoding.UTF8.GetString(buf);
				return s;
			}
			return null;
		}

		public IList<T> Read<T>(ref IList<T> v)
		{
			return Read(ref v);
		}

		public IList ReadList<T>(ref T l)
		{
			int v = 0;
			Read(ref v);
			if (!(l is IList list))
			{
				return null;
			}
			list.Clear();
			for (int i = 0; i < v; i++)
			{
				object o = BasicClassTypeUtil.CreateListItem(list.GetType());
				Read(ref o);
				list.Add(o);
			}
			return list;
		}

		public int ReadList(IList list)
		{
			if (list == null)
			{
				return 0;
			}
			int v = 0;
			Read(ref v);
			int i;
			for (i = 0; i < v && i < list.Count; i++)
			{
				object o = list[i];
				Read(ref o);
			}
			return i;
		}

		public int ReadList(IList list, int count)
		{
			if (list == null)
			{
				return 0;
			}
			int i;
			for (i = 0; i < count && i < list.Count; i++)
			{
				object o = list[i];
				Read(ref o);
			}
			return i;
		}

		public IDictionary<K, V> Read<K, V>(ref IDictionary<K, V> map)
		{
			return ReadMap(ref map) as IDictionary<K, V>;
		}

		public IDictionary ReadMap<T>(ref T map)
		{
			if (!(BasicClassTypeUtil.CreateObject(map.GetType()) is IDictionary dictionary))
			{
				return null;
			}
			dictionary.Clear();
			int v = 0;
			Read(ref v);
			if (v > 0)
			{
				Type[] genericArguments = dictionary.GetType().GetGenericArguments();
				if (genericArguments == null || genericArguments.Length < 2)
				{
					return null;
				}
				for (int i = 0; i < v; i++)
				{
					object o = BasicClassTypeUtil.CreateObject(genericArguments[0]);
					object o2 = BasicClassTypeUtil.CreateObject(genericArguments[1]);
					o = Read(ref o);
					o2 = Read(ref o2);
					dictionary.Add(o, o2);
				}
				map = (T)dictionary;
				return dictionary;
			}
			return null;
		}

		public ApolloBufferBase Read(ref ApolloBufferBase ab)
		{
			if (ab != null)
			{
				ab.Decode(this);
			}
			return ab;
		}

		public object Read<T>(ref T o)
		{
			if (o == null)
			{
				o = (T)BasicClassTypeUtil.CreateObject<T>();
			}
			if (o is byte || o is char)
			{
				byte c = 0;
				o = (T)(object)Read(ref c);
			}
			else if (o is char)
			{
				byte c2 = 0;
				o = (T)(object)Read(ref c2);
			}
			else if (o is bool)
			{
				bool b = false;
				o = (T)(object)Read(ref b);
			}
			else if (o is short)
			{
				short v = 0;
				o = (T)(object)Read(ref v);
			}
			else if (o is ushort)
			{
				ushort v2 = 0;
				o = (T)(object)Read(ref v2);
			}
			else if (o is int)
			{
				int v3 = 0;
				o = (T)(object)Read(ref v3);
			}
			else
			{
				if (o is uint)
				{
					uint v4 = 0u;
					o = (T)(object)Read(ref v4);
					return o;
				}
				if (o is long)
				{
					long v5 = 0L;
					o = (T)(object)Read(ref v5);
					return o;
				}
				if (o is Enum)
				{
					int v6 = 0;
					o = (T)(object)Read(ref v6);
					return o;
				}
				if (o is ulong)
				{
					ulong v7 = 0uL;
					object obj = Read(ref v7);
					o = (T)obj;
					return obj;
				}
				if (o is string)
				{
					string s = "";
					o = (T)(object)Read(ref s);
				}
				else if (o is ApolloBufferBase)
				{
					ApolloBufferBase ab = o as ApolloBufferBase;
					o = (T)(object)Read(ref ab);
				}
				else if (o == null || !o.GetType().IsArray)
				{
					if (o is IList)
					{
						return ReadList(ref o);
					}
					if (o is IDictionary)
					{
						return ReadMap(ref o);
					}
					throw new Exception("read object error: unsupport type:" + o.GetType()?.ToString() + " value:" + o.ToString());
				}
			}
			return o;
		}

		public bool IsEof()
		{
			return position >= BufferLength;
		}

		public void ResetBuffer(byte[] buf, int bufLen)
		{
			buffer = buf;
			bufferLength = bufLen;
			position = 0;
		}
	}
}
