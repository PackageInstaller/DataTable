namespace VGame.Mono
{
	public class FastBinaryReader
	{
		private int _length;

		private int _currentOffset;

		private UTF8Encoding _encoding;

		private Decoder _decoder;

		private byte[] _stringBuffer;

		private char[] _decodeStringBuffer;

		private byte[] _rawData;

		public int Length => _length;

		public int CurrentPosition => _currentOffset;

		public FastBinaryReader()
		{
			_length = 0;
			_currentOffset = ExprUtility.Multiply((-1691519837), (0));
			_encoding = new UTF8Encoding();
			_decoder = _encoding.GetDecoder();
			_stringBuffer = new byte[128];
			_decodeStringBuffer = new char[_encoding.GetMaxCharCount(ExprUtility.Multiply((1057169443), (1866974592)))];
		}

		public FastBinaryReader(byte[] data)
		{
			_length = data.Length;
			_rawData = data;
			_encoding = new UTF8Encoding();
			_decoder = _encoding.GetDecoder();
			_stringBuffer = new byte[128];
			_decodeStringBuffer = new char[_encoding.GetMaxCharCount(ExprUtility.Multiply((1057169443), (1866974592)))];
		}

		public FastBinaryReader(byte[] data, int length)
		{
			_length = length;
			_rawData = data;
			_encoding = new UTF8Encoding();
			_decoder = _encoding.GetDecoder();
			_stringBuffer = new byte[128];
			_decodeStringBuffer = new char[_encoding.GetMaxCharCount(128)];
		}

		public void Reset(byte[] data)
		{
			int num = ((data == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					_length = data.Length;
					break;
				default:
					_length = 0;
					break;
				case 0:
					_rawData = data;
					_currentOffset = 0;
					return;
				}
				num = 0;
			}
		}

		public void Reset(byte[] data, int length)
		{
			_length = length;
			_rawData = data;
			_currentOffset = 0;
		}

		public byte ReadByte()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length > _currentOffset) ? 2 : 0);
					break;
				case 0:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 2:
				{
					byte result = _rawData[_currentOffset];
					_currentOffset = ExprUtility.Add((_currentOffset), (1));
					return result;
				}
				}
			}
		}

		public void ReadBytesTo(byte[] bytes, int count)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length <= ExprUtility.Subtract((_currentOffset + count), (1))) ? 2 : 1);
					break;
				case 2:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 1:
					Array.Copy(_rawData, _currentOffset, bytes, 0, count);
					_currentOffset = ExprUtility.Add((_currentOffset), (count));
					return;
				}
			}
		}

		public unsafe void ReadBytesTo(byte* target, int count)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < count) ? 3 : 1);
					break;
				case 5:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 3:
					target[num2] = _rawData[_currentOffset + num2];
					num2 += 1;
					goto IL_0042;
				default:
					num = ((_length <= _currentOffset + count - (1)) ? 5 : 2);
					break;
				case 2:
					num2 = 0;
					goto IL_0042;
				case 1:
					{
						_currentOffset += count;
						return;
					}
					IL_0042:
					num = 4;
					break;
				}
			}
		}

		public void Skip(int count)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length > ExprUtility.Add((_currentOffset), (count)) - (1)) ? 0 : 2);
					break;
				case 2:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 0:
					_currentOffset = ExprUtility.Add((_currentOffset), (count));
					return;
				}
			}
		}

		public short ReadInt16()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length <= _currentOffset + (1)) ? 2 : 0);
					break;
				case 2:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 0:
				{
					byte b = _rawData[_currentOffset];
					byte b2 = _rawData[ExprUtility.Add((_currentOffset), (1))];
					short result = (short)(b | (b2 << 8));
					_currentOffset += 2;
					return result;
				}
				}
			}
		}

		public int ReadInt32()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length <= _currentOffset + 3) ? 0 : 2);
					break;
				case 0:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 2:
				{
					byte b = _rawData[_currentOffset];
					byte b2 = _rawData[_currentOffset + ExprUtility.Xor((-2097817526), (-2097817525))];
					byte b3 = _rawData[ExprUtility.Add((_currentOffset), (2))];
					byte b4 = _rawData[ExprUtility.Add((_currentOffset), (3))];
					int result = b | ExprUtility.ShiftLeft((b2), (8)) | (b3 << 16) | ExprUtility.ShiftLeft((b4), (24));
					_currentOffset += ExprUtility.Add((2018297415), (-2018297411));
					return result;
				}
				}
			}
		}

		public int ReadInt()
		{
			return ((FastBinaryReader)(this)).ReadInt32();
		}

		public uint ReadUInt32()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length <= _currentOffset + 3) ? 0 : 1);
					break;
				case 0:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 1:
				{
					byte b = _rawData[_currentOffset];
					byte b2 = _rawData[_currentOffset + (1)];
					byte b3 = _rawData[_currentOffset + 2];
					byte b4 = _rawData[ExprUtility.Add((_currentOffset), (3))];
					int result = ExprUtility.Or((b), (b2 << 8)) | (b3 << 16) | (b4 << (24));
					_currentOffset = ExprUtility.Add((_currentOffset), (4));
					return (uint)result;
				}
				}
			}
		}

		public string ReadString()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_stringBuffer = null;
					_decodeStringBuffer = null;
					_stringBuffer = new byte[num2 * 2];
					_decodeStringBuffer = new char[_encoding.GetMaxCharCount(_stringBuffer.Length)];
					goto IL_006b;
				case 5:
				{
					byte b = ((FastBinaryReader)(this)).ReadByte();
					num2 |= ExprUtility.ShiftLeft((b & (127)), ((num3 * 7) & (31)));
					num3 += 1;
					if (ExprUtility.And((b), (ExprUtility.Multiply((1057169443), (1866974592)))) == 0)
					{
						num = 0;
						break;
					}
					goto IL_0074;
				}
				case 1:
					if (_stringBuffer.Length < num2)
					{
						num = 3;
						break;
					}
					goto IL_006b;
				case 0:
					flag = (byte)(1) != 0;
					goto IL_0074;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					flag = (byte)(0) != 0;
					goto IL_0074;
				case 2:
					{
						((FastBinaryReader)(this)).ReadBytesTo((_stringBuffer), (num2));
						int chars = _decoder.GetChars(_stringBuffer, 0, num2, _decodeStringBuffer, 0);
						return new string(_decodeStringBuffer, ExprUtility.Multiply((-1691519837), (0)), chars);
					}
					IL_006b:
					num = 2;
					break;
					IL_0074:
					num = ((!flag) ? 5 : 1);
					break;
				}
			}
		}

		public string ReadStringDecryption()
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			byte b = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num3 < num2) ? 8 : 5);
					break;
				case 1:
					if (_stringBuffer.Length < num2)
					{
						num = 0;
						break;
					}
					goto IL_018b;
				case 8:
					_stringBuffer[num3] = (byte)ExprUtility.Xor((_stringBuffer[num3]), (b));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00cb;
				case 7:
					flag = (byte)(1) != 0;
					goto IL_01dc;
				case 6:
				{
					byte b2 = ((FastBinaryReader)(this)).ReadByte();
					num2 |= ExprUtility.ShiftLeft((ExprUtility.And((b2), (127))), (ExprUtility.And((num4 * 7), (31))));
					num4 = ExprUtility.Add((num4), (1));
					if (ExprUtility.And((b2), (128)) == 0)
					{
						num = 7;
						break;
					}
					goto IL_01dc;
				}
				default:
					num2 = 0;
					num4 = 0;
					flag = (byte)(0) != 0;
					goto IL_01dc;
				case 2:
					((FastBinaryReader)(this)).ReadBytesTo((_stringBuffer), (num2));
					b = (byte)ExprUtility.Xor((-1274468328), (-1274468121));
					num3 = 0;
					goto IL_00cb;
				case 0:
					_stringBuffer = null;
					_decodeStringBuffer = null;
					_stringBuffer = new byte[num2 * 2];
					_decodeStringBuffer = new char[_encoding.GetMaxCharCount(_stringBuffer.Length)];
					goto IL_018b;
				case 5:
					{
						int chars = _decoder.GetChars(_stringBuffer, 0, num2, _decodeStringBuffer, 0);
						return new string(_decodeStringBuffer, 0, chars);
					}
					IL_01dc:
					num = (flag ? 1 : 6);
					break;
					IL_018b:
					num = 2;
					break;
					IL_00cb:
					num = 4;
					break;
				}
			}
		}

		public void SkipReadString()
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					goto IL_0073;
				case 2:
				{
					byte b = ((FastBinaryReader)(this)).ReadByte();
					num2 |= ExprUtility.ShiftLeft((ExprUtility.And((b), (ExprUtility.Multiply((272333977), (-1625637673))))), ((num3 * 7) & ExprUtility.Add((-883016648), (883016679))));
					num3 += 1;
					if (ExprUtility.And((b), (128)) == 0)
					{
						num = 3;
						break;
					}
					goto IL_0073;
				}
				case 3:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0073;
				case 0:
					{
						_currentOffset += num2;
						return;
					}
					IL_0073:
					num = ((!flag) ? 2 : 0);
					break;
				}
			}
		}

		public char ReadChar()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				default:
					num = ((_length > _currentOffset) ? 0 : 2);
					break;
				case 0:
				{
					byte result = _rawData[_currentOffset];
					_currentOffset += 1;
					return (char)result;
				}
				}
			}
		}

		public bool ReadBoolean()
		{
			return (uint)((FastBinaryReader)(this)).ReadByte() > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public bool ReadBool()
		{
			return ((FastBinaryReader)(this)).ReadBoolean();
		}

		public long ReadInt64()
		{
			return (long)(((FastBinaryReader)(this)).ReadUInt32() | ((ulong)((FastBinaryReader)(this)).ReadUInt32() << 32));
		}

		public long ReadLong()
		{
			return ((FastBinaryReader)(this)).ReadInt64();
		}

		public unsafe float ReadSingle()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_length <= _currentOffset) ? 0 : 1);
					break;
				case 0:
					throw new Exception("\ufffd\ufffd\ufffdݶ\ufffdȡԽ\ufffd\ufffd\ufffd\ufffd,\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdݻ\ufffd\ufffd\u07fc\ufffd");
				case 1:
				{
					uint num2 = (uint)(ExprUtility.Or((_rawData[_currentOffset] | ExprUtility.ShiftLeft((_rawData[_currentOffset + (1)]), (8))), (_rawData[_currentOffset + 2] << 16)) | (_rawData[ExprUtility.Add((_currentOffset), (3))] << (24)));
					_currentOffset += 4;
					return *(float*)(&num2);
				}
				}
			}
		}
	}
}
