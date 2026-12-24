namespace VGame.Model.Network
{
	public class NetBuffer
	{
		protected int m_pos;

		protected int m_len;

		protected int m_capacity;

		protected byte[] m_buff;

		protected byte[] m_16b;

		protected byte[] m_32b;

		protected byte[] m_64b;

		public static string PrintBytes(byte[] bytes, string splitstr = " ")
		{
			int num = 5;
			int num4 = default;
			string text = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					text += "\n";
					goto IL_002c;
				default:
					text = "";
					num3 = bytes.Length;
					num4 = 0;
					num2 = 0;
					goto IL_0140;
				case 0:
					num4 = ExprUtility.Add((num4), (1));
					if (num4 == 16)
					{
						num = 4;
						break;
					}
					goto IL_002c;
				case 2:
					text = ZString.Concat((string)(text), (string)(splitstr), (string)(bytes[num2].ToString("X2")));
					goto IL_0097;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0140;
				case 6:
					text += bytes[num2].ToString("X2");
					goto IL_0097;
				case 3:
					{
						if (num2 >= num3)
						{
							return text;
						}
						num = ((num4 != 0) ? 2 : 6);
						break;
					}
					IL_002c:
					num = 1;
					break;
					IL_0140:
					num = 3;
					break;
					IL_0097:
					num = 0;
					break;
				}
			}
		}

		public NetBuffer(int capacity)
		{
			m_16b = new byte[2];
			m_32b = new byte[4];
			m_64b = new byte[8];
			base..ctor();
			m_capacity = capacity;
			m_buff = new byte[capacity];
			m_pos = 0;
			m_len = ExprUtility.Multiply((-1691519837), (0));
		}

		public NetBuffer(byte[] buff = null)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					m_16b = new byte[2];
					m_32b = new byte[4];
					m_64b = new byte[8];
					base..ctor();
					m_capacity = ExprUtility.Multiply((-1691519837), (0));
					m_pos = 0;
					m_len = 0;
					m_buff = buff;
					if (buff != null)
					{
						break;
					}
					return;
				case 0:
					m_capacity = buff.Length;
					return;
				}
				num = 0;
			}
		}

		public static byte[] ReverseOrder(byte[] dt)
		{
			if (BitConverter.IsLittleEndian)
			{
				int num = 3;
				int num5 = default;
				int num4 = default;
				int num3 = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						byte b = dt[num5];
						int num6 = num4 - num5;
						dt[num5] = dt[num6];
						dt[num6] = b;
						num5 += 1;
						goto IL_0022;
					}
					default:
						num3 = dt.Length;
						if (num3 > (1))
						{
							num = 1;
							continue;
						}
						break;
					case 0:
						if (num5 >= num2)
						{
							break;
						}
						num = 2;
						continue;
					case 1:
						{
							num2 = ExprUtility.Divide((num3), (2));
							num4 = num3 - ExprUtility.Xor((-2097817526), (-2097817525));
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0022;
						}
						IL_0022:
						num = 0;
						continue;
					}
					break;
				}
				return dt;
			}
			return dt;
		}

		public void Attach(byte[] buff, int len)
		{
			switch ((buff == null) ? 1 : 0)
			{
			default:
				throw new Exception("NetBuffer Attach A Null Buffer!");
			case 0:
				m_pos = 0;
				m_buff = buff;
				m_len = Math.Min(len, buff.Length);
				m_capacity = buff.Length;
				break;
			}
		}

		private int UpdateLenAndGetWritePos(int writePos, int writeLen)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 7:
					m_len = ExprUtility.Add((m_len), (writeLen));
					break;
				case 3:
					writePos = m_len;
					m_len += writeLen;
					break;
				default:
					num = ((writePos != -1) ? 1 : 4);
					continue;
				case 2:
					if (writePos + writeLen > m_len)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					throw new Exception("SGFBuffer out of capacity.");
				case 1:
					num = ((writePos + writeLen <= m_capacity) ? 2 : 6);
					continue;
				case 4:
					num = ((m_len + writeLen > m_capacity) ? 5 : 3);
					continue;
				case 5:
					throw new Exception("SGFBuffer out of capacity.");
				}
				break;
			}
			return writePos;
		}

		public int WriteByte(byte value, int writePos = -1)
		{
			int num = ((VGame.Model.Network.NetBuffer)(this)).UpdateLenAndGetWritePos((writePos), (ExprUtility.Xor((-2097817526), (-2097817525))));
			m_buff[num] = value;
			return num + (1);
		}

		public int WriteShort(short value, int writePos = -1)
		{
			int num = ((VGame.Model.Network.NetBuffer)(this)).UpdateLenAndGetWritePos((writePos), (2));
			m_buff[num] = (byte)((value >> 8) & ExprUtility.Xor((-1274468328), (-1274468121)));
			m_buff[ExprUtility.Add((num), (1))] = (byte)(value & ExprUtility.Xor((-1274468328), (-1274468121)));
			return num + 2;
		}

		public int WriteInt(int value, int writePos = -1)
		{
			int num = ((VGame.Model.Network.NetBuffer)(this)).UpdateLenAndGetWritePos((writePos), (4));
			m_buff[num] = (byte)((value >> (24)) & ExprUtility.Xor((-1274468328), (-1274468121)));
			m_buff[ExprUtility.Add((num), (1))] = (byte)((value >> 16) & (255));
			m_buff[num + 2] = (byte)((value >> 8) & (255));
			m_buff[ExprUtility.Add((num), (3))] = (byte)(value & (255));
			return num + ExprUtility.Add((2018297415), (-2018297411));
		}

		public int WriteUShort(ushort value, int writePos = -1)
		{
			return ((VGame.Model.Network.NetBuffer)(this)).WriteShort((((short)value)), (writePos));
		}

		public int WriteUInt(uint value, int writePos = -1)
		{
			return ((VGame.Model.Network.NetBuffer)(this)).WriteInt(((int)value), (writePos));
		}

		public int WriteBytes(byte[] src, int srcOffset, int count, int writePos = -1)
		{
			int num = ((VGame.Model.Network.NetBuffer)(this)).UpdateLenAndGetWritePos((writePos), (count));
			Buffer.BlockCopy(src, srcOffset, m_buff, num, count);
			return num + count;
		}

		public int WriteBytes(byte[] value, int writePos = -1)
		{
			return ((VGame.Model.Network.NetBuffer)(this)).WriteBytes((value), (ExprUtility.Multiply((-1691519837), (0))), (value.Length), (writePos));
		}

		public int WriteDouble(double value, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			return ((VGame.Model.Network.NetBuffer)(this)).WriteBytes((VGame.Model.Network.NetBuffer.ReverseOrder((bytes))), (writePos));
		}

		public int WriteFloat(float value, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			return ((VGame.Model.Network.NetBuffer)(this)).WriteBytes((VGame.Model.Network.NetBuffer.ReverseOrder((bytes))), (writePos));
		}

		public void WriteLong(long l, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(l);
			((VGame.Model.Network.NetBuffer)(this)).WriteBytes((VGame.Model.Network.NetBuffer.ReverseOrder((bytes))), (writePos));
		}

		public void WriteULong(ulong l, int writePos = -1)
		{
			byte[] bytes = BitConverter.GetBytes(l);
			((VGame.Model.Network.NetBuffer)(this)).WriteBytes((VGame.Model.Network.NetBuffer.ReverseOrder((bytes))), (writePos));
		}

		public int WriteUTF8(string value, int writePos = -1)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			int num = ((VGame.Model.Network.NetBuffer)(this)).WriteInt((bytes.Length), (writePos));
			return ((VGame.Model.Network.NetBuffer)(this)).WriteBytes((bytes), (num));
		}

		public void ReadBytes(byte[] dst, int dstOffset, int count)
		{
			Buffer.BlockCopy(m_buff, m_pos, dst, dstOffset, count);
			m_pos += count;
		}

		public byte[] ReadBytes(int count)
		{
			byte[] array = new byte[count];
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((array), (0), (count));
			return array;
		}

		public bool ReadBool()
		{
			byte[] buff = m_buff;
			int pos = m_pos;
			m_pos = ExprUtility.Add((pos), (1));
			return buff[pos] == (1);
		}

		public byte ReadByte()
		{
			byte[] buff = m_buff;
			int pos = m_pos;
			m_pos = pos + (1);
			return buff[pos];
		}

		public double ReadDouble()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_64b), (0), (8));
			return BitConverter.ToDouble(VGame.Model.Network.NetBuffer.ReverseOrder((m_64b)), ExprUtility.Multiply((-1691519837), (0)));
		}

		public float ReadFloat()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_32b), (0), (4));
			return BitConverter.ToSingle(VGame.Model.Network.NetBuffer.ReverseOrder((m_32b)), 0);
		}

		public int ReadInt()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_32b), (0), (4));
			return BitConverter.ToInt32(VGame.Model.Network.NetBuffer.ReverseOrder((m_32b)), 0);
		}

		public uint ReadUInt()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_32b), (0), (4));
			return BitConverter.ToUInt32(VGame.Model.Network.NetBuffer.ReverseOrder((m_32b)), ExprUtility.Multiply((-1691519837), (0)));
		}

		public long ReadLong()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_64b), (ExprUtility.Multiply((-1691519837), (0))), (8));
			return BitConverter.ToInt64(VGame.Model.Network.NetBuffer.ReverseOrder((m_64b)), 0);
		}

		public ulong ReadULong()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_64b), (0), (8));
			return BitConverter.ToUInt64(VGame.Model.Network.NetBuffer.ReverseOrder((m_64b)), ExprUtility.Multiply((-1691519837), (0)));
		}

		public short ReadShort()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_16b), (0), (2));
			return BitConverter.ToInt16(VGame.Model.Network.NetBuffer.ReverseOrder((m_16b)), ExprUtility.Multiply((-1691519837), (0)));
		}

		public ushort ReadUShort()
		{
			((VGame.Model.Network.NetBuffer)(this)).ReadBytes((m_16b), (0), (2));
			return BitConverter.ToUInt16(VGame.Model.Network.NetBuffer.ReverseOrder((m_16b)), ExprUtility.Multiply((-1691519837), (0)));
		}

		public string ReadUTF()
		{
			int num = ((VGame.Model.Network.NetBuffer)(this)).ReadInt();
			string result = Encoding.UTF8.GetString(m_buff, m_pos, num);
			m_pos += num;
			return result;
		}
	}
}
