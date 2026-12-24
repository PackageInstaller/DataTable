namespace VGame.Mono
{
	public class StringCrypto
	{
		private static UTF8Encoding _encoding = new UTF8Encoding();

		private static Encoder _encoder = Encoding.UTF8.GetEncoder();

		private static byte[] _largeByteBuffer;

		private static int _maxChars;

		private static Dictionary<int, List<byte>> _threadTempList = new Dictionary<int, List<byte>>();

		public static string ConfuseFileName(string str)
		{
			int num = 7;
			int num2 = default;
			byte b = default;
			int byteCount = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_largeByteBuffer[num2] = (byte)(219 - _largeByteBuffer[num2]);
					goto IL_019b;
				case 2:
					b = _largeByteBuffer[num2];
					if (b >= 65)
					{
						num = 10;
						break;
					}
					goto IL_0275;
				case 11:
					_largeByteBuffer = new byte[_largeByteBuffer.Length * 2];
					_maxChars = ExprUtility.Divide((_largeByteBuffer.Length), (Encoding.UTF8.GetMaxByteCount(1)));
					goto IL_0088;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02a4;
				case 6:
					Encoding.UTF8.GetBytes(str, ExprUtility.Multiply((-1691519837), (0)), str.Length, _largeByteBuffer, 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a4;
				case 8:
					if (byteCount > _largeByteBuffer.Length)
					{
						num = 11;
						break;
					}
					goto IL_0088;
				case 12:
					_largeByteBuffer[num2] = (byte)(155 - _largeByteBuffer[num2]);
					goto IL_019b;
				case 10:
					if (b <= 90)
					{
						num = 12;
						break;
					}
					goto IL_0275;
				case 9:
					if (b <= 122)
					{
						num = 1;
						break;
					}
					goto IL_019b;
				case 0:
					_largeByteBuffer = new byte[ExprUtility.Multiply((-1546547293), (589040384))];
					_maxChars = _largeByteBuffer.Length / Encoding.UTF8.GetMaxByteCount(ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_01ca;
				case 13:
					if (b >= 97)
					{
						num = 9;
						break;
					}
					goto IL_019b;
				case 3:
					num = ((num2 >= byteCount) ? 5 : 2);
					break;
				default:
					str = str.ToLower();
					byteCount = Encoding.UTF8.GetByteCount(str);
					if (_largeByteBuffer == null)
					{
						num = 0;
						break;
					}
					goto IL_01ca;
				case 5:
					{
						char[] array = new char[_encoding.GetMaxCharCount(_largeByteBuffer.Length)];
						int chars = _encoding.GetDecoder().GetChars(_largeByteBuffer, 0, byteCount, array, ExprUtility.Multiply((-1691519837), (0)));
						return new string(array, 0, chars);
					}
					IL_02a4:
					num = 3;
					break;
					IL_0088:
					num = 6;
					break;
					IL_01ca:
					num = 8;
					break;
					IL_019b:
					num = 4;
					break;
					IL_0275:
					num = 13;
					break;
				}
			}
		}

		public static List<byte> EncryptionString(string str)
		{
			int num = 2;
			int num2 = default;
			int byteCount = default;
			List<byte> list = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < byteCount)
					{
						num = 5;
						continue;
					}
					return list;
				case 5:
					list.Add((byte)(_largeByteBuffer[num2] ^ b));
					num2 += 1;
					break;
				case 4:
					if (byteCount > _largeByteBuffer.Length)
					{
						num = 6;
						continue;
					}
					goto IL_00f0;
				case 3:
					_largeByteBuffer = new byte[256];
					_maxChars = _largeByteBuffer.Length / Encoding.UTF8.GetMaxByteCount(1);
					goto IL_00d8;
				default:
					list = StringCrypto.GetTempList();
					list.Clear();
					byteCount = Encoding.UTF8.GetByteCount(str);
					StringCrypto.Get7BitEncodedInt((List<byte>)(list), (byteCount));
					if (_largeByteBuffer == null)
					{
						num = 3;
						continue;
					}
					goto IL_00d8;
				case 6:
					_largeByteBuffer = new byte[byteCount];
					_maxChars = _largeByteBuffer.Length / Encoding.UTF8.GetMaxByteCount(1);
					goto IL_00f0;
				case 1:
					{
						Encoding.UTF8.GetBytes(str, ExprUtility.Multiply((-1691519837), (0)), str.Length, _largeByteBuffer, ExprUtility.Multiply((-1691519837), (0)));
						b = (byte)ExprUtility.Xor((-1274468328), (-1274468121));
						num2 = 0;
						break;
					}
					IL_00d8:
					num = 4;
					continue;
					IL_00f0:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		private static void Get7BitEncodedInt(List<byte> list, int value)
		{
			int num = 1;
			uint num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = (uint)value;
					goto IL_006a;
				case 3:
					list.Add((byte)ExprUtility.Or(((int)num2), (128)));
					num2 = (uint)ExprUtility.ShiftRightUn(((int)num2), (7));
					goto IL_006a;
				case 2:
					num = ((num2 < (uint)(128)) ? 0 : 3);
					break;
				case 0:
					{
						list.Add((byte)num2);
						return;
					}
					IL_006a:
					num = 2;
					break;
				}
			}
		}

		private static List<byte> GetTempList()
		{
			int num = 1;
			List<byte> value;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_threadTempList.TryGetValue(Thread.CurrentThread.ManagedThreadId, out value))
					{
						goto IL_0055;
					}
					break;
				case 0:
					value = new List<byte>();
					_threadTempList[Thread.CurrentThread.ManagedThreadId] = value;
					break;
				}
				break;
				IL_0055:
				num = 0;
			}
			return value;
		}
	}
}
