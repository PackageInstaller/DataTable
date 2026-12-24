namespace FrameSync.Network.Core
{
	public class NetBuffer
	{
		protected int m_pos = 0;

		protected int m_len = 0;

		protected int m_capacity = 0;

		protected byte[] m_buff = null;

		protected byte[] m_16b = new byte[2];

		protected byte[] m_32b = new byte[4];

		protected byte[] m_64b = new byte[8];

		public int Capacity => m_capacity;

		public int Position
		{
			get
			{
				return m_pos;
			}
			set
			{
				m_pos = value;
			}
		}

		public int Length => m_len;

		public int BytesAvailable => m_len - m_pos;

		public static byte[] ReverseOrder(byte[] dt)
		{
			if (!BitConverter.IsLittleEndian)
			{
				return dt;
			}
			int num = dt.Length;
			if (num > 1)
			{
				int num2 = num / 2;
				int num3 = num - 1;
				for (int i = 0; i < num2; i++)
				{
					byte b = dt[i];
					int num4 = num3 - i;
					dt[i] = dt[num4];
					dt[num4] = b;
				}
			}
			return dt;
		}

		public NetBuffer(int capacity)
		{
			m_capacity = capacity;
			m_buff = new byte[capacity];
			m_pos = 0;
			m_len = 0;
		}

		public NetBuffer(byte[] buff = null)
		{
			m_capacity = 0;
			m_pos = 0;
			m_len = 0;
			m_buff = buff;
			if (buff != null)
			{
				m_capacity = buff.Length;
			}
		}

		public NetBuffer Attach(byte[] buff, int len)
		{
			if (buff == null)
			{
				throw new Exception("NetBuffer Attach A Null Buffer!");
			}
			m_pos = 0;
			m_buff = buff;
			m_len = Math.Min(len, buff.Length);
			m_capacity = buff.Length;
			return this;
		}

		public void Clear()
		{
			m_len = 0;
			m_pos = 0;
		}

		public void AdjustCapacity(int newCapacity)
		{
			if (newCapacity < m_len)
			{
				m_len = newCapacity;
				if (m_pos > m_len)
				{
					m_pos = m_len;
				}
			}
			byte[] array = new byte[newCapacity];
			Buffer.BlockCopy(m_buff, 0, array, 0, m_len);
			m_capacity = newCapacity;
			m_buff = array;
		}

		public byte[] GetBytes()
		{
			return m_buff;
		}

		public void SetPositionToLength()
		{
			m_pos = m_len;
		}

		public string ToHexString()
		{
			return FrameSyncEncoding.BytesToHex(m_buff, m_len);
		}

		public override string ToString()
		{
			return ToHexString();
		}

		public void Arrangement(int pos = -1)
		{
			pos = ((pos == -1) ? m_pos : pos);
			if (pos > m_len)
			{
				pos = m_len;
			}
			if (pos < 0)
			{
				pos = 0;
			}
			int num = 0;
			if (pos < m_len)
			{
				num = m_len - pos;
			}
			Buffer.BlockCopy(m_buff, pos, m_buff, 0, num);
			m_len = num;
			m_pos = 0;
		}

		private int UpdateLenAndGetWritePos(int writePos, int writeLen)
		{
			if (writePos == -1)
			{
				if (m_len + writeLen > m_capacity)
				{
					throw new Exception("SGFBuffer out of capacity.");
				}
				writePos = m_len;
				m_len = writePos + writeLen;
			}
			else
			{
				if (writePos + writeLen > m_capacity)
				{
					throw new Exception("SGFBuffer out of capacity.");
				}
				if (writePos + writeLen > m_len)
				{
					m_len = writePos + writeLen;
				}
			}
			return writePos;
		}

		public int AddBytes(byte[] src, int srcOffset = 0, int count = 0)
		{
			if (count <= 0)
			{
				count = src.Length - srcOffset;
			}
			if (m_len + count > m_capacity)
			{
				throw new Exception("SGFBuffer(" + m_len + "+" + count + ") Out of Capacity(" + m_capacity + ").");
			}
			Buffer.BlockCopy(src, srcOffset, m_buff, m_len, count);
			m_len += count;
			return m_len;
		}

		public int AddBuffer(NetBuffer src)
		{
			return AddBytes(src.m_buff, 0, src.m_len);
		}

		public int CopyWith(NetBuffer src, int dstOffset = 0, bool bResetLen = false)
		{
			return CopyWith(src, 0, dstOffset, bResetLen);
		}

		public int CopyWith(NetBuffer src, int srcOffset, int dstOffset = 0, bool bResetLen = false)
		{
			Buffer.BlockCopy(src.m_buff, srcOffset, m_buff, dstOffset, src.m_len);
			int num = dstOffset + src.m_len - srcOffset;
			if ((num > m_len) | bResetLen)
			{
				m_len = num;
			}
			return m_len;
		}

		public void AddLength(int len, int writePos = -1)
		{
			UpdateLenAndGetWritePos(writePos, len);
			if (writePos == 0)
			{
				m_len = len;
			}
		}

		public int WriteByte(byte value, int writePos = -1)
		{
			int num = UpdateLenAndGetWritePos(writePos, 1);
			m_buff[num] = value;
			return num + 1;
		}

		public int WriteShort(short value, int writePos = -1)
		{
			int num = UpdateLenAndGetWritePos(writePos, 2);
			m_buff[num] = (byte)((value >> 8) & 0xFF);
			m_buff[num + 1] = (byte)(value & 0xFF);
			return num + 2;
		}

		public int WriteInt(int value, int writePos = -1)
		{
			int num = UpdateLenAndGetWritePos(writePos, 4);
			m_buff[num] = (byte)((value >> 24) & 0xFF);
			m_buff[num + 1] = (byte)((value >> 16) & 0xFF);
			m_buff[num + 2] = (byte)((value >> 8) & 0xFF);
			m_buff[num + 3] = (byte)(value & 0xFF);
			return num + 4;
		}

		public int WriteUShort(ushort value, int writePos = -1)
		{
			return WriteShort((short)value, writePos);
		}

		public int WriteUInt(uint value, int writePos = -1)
		{
			return WriteInt((int)value, writePos);
		}

		public int WriteBytes(byte[] src, int srcOffset, int count, int writePos = -1)
		{
			int num = UpdateLenAndGetWritePos(writePos, count);
			Buffer.BlockCopy(src, srcOffset, m_buff, num, count);
			return num + count;
		}

		public int WriteBytes(byte[] value, int writePos = -1)
		{
			return WriteBytes(value, 0, value.Length, writePos);
		}

		public int WriteDouble(double value, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			return WriteBytes(ReverseOrder(bytes), writePos);
		}

		public int WriteFloat(float value, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			return WriteBytes(ReverseOrder(bytes), writePos);
		}

		public void WriteLong(long l, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(l);
			WriteBytes(ReverseOrder(bytes), writePos);
		}

		public void WriteULong(ulong l, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(l);
			WriteBytes(ReverseOrder(bytes), writePos);
		}

		public int WriteUTF8(string value, int writePos = -1)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			int writePos2 = WriteInt(bytes.Length, writePos);
			return WriteBytes(bytes, writePos2);
		}

		public int Skip(int count)
		{
			m_pos += count;
			return m_pos;
		}

		public void ReadBytes(byte[] dst, int dstOffset, int count)
		{
			Buffer.BlockCopy(m_buff, m_pos, dst, dstOffset, count);
			m_pos += count;
		}

		public byte[] ReadBytes(int count)
		{
			byte[] array = new byte[count];
			ReadBytes(array, 0, count);
			return array;
		}

		public bool ReadBool()
		{
			return m_buff[m_pos++] == 1;
		}

		public byte ReadByte()
		{
			return m_buff[m_pos++];
		}

		public double ReadDouble()
		{
			ReadBytes(m_64b, 0, 8);
			return BitConverter.ToDouble(ReverseOrder(m_64b), 0);
		}

		public float ReadFloat()
		{
			ReadBytes(m_32b, 0, 4);
			return BitConverter.ToSingle(ReverseOrder(m_32b), 0);
		}

		public int ReadInt()
		{
			ReadBytes(m_32b, 0, 4);
			return BitConverter.ToInt32(ReverseOrder(m_32b), 0);
		}

		public uint ReadUInt()
		{
			ReadBytes(m_32b, 0, 4);
			return BitConverter.ToUInt32(ReverseOrder(m_32b), 0);
		}

		public long ReadLong()
		{
			ReadBytes(m_64b, 0, 8);
			return BitConverter.ToInt64(ReverseOrder(m_64b), 0);
		}

		public ulong ReadULong()
		{
			ReadBytes(m_64b, 0, 8);
			return BitConverter.ToUInt64(ReverseOrder(m_64b), 0);
		}

		public short ReadShort()
		{
			ReadBytes(m_16b, 0, 2);
			return BitConverter.ToInt16(ReverseOrder(m_16b), 0);
		}

		public ushort ReadUShort()
		{
			ReadBytes(m_16b, 0, 2);
			return BitConverter.ToUInt16(ReverseOrder(m_16b), 0);
		}

		public string ReadUTF()
		{
			int num = ReadInt();
			string result = Encoding.UTF8.GetString(m_buff, m_pos, num);
			m_pos += num;
			return result;
		}
	}
}
