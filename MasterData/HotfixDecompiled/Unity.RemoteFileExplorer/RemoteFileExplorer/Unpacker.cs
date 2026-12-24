namespace RemoteFileExplorer
{
	public class Unpacker
	{
		private static int m_Pos;

		private static byte[] m_Data;

		private Unpacker()
		{
		}

		public static void Bind(Octets octets)
		{
			Bind(octets.Buffer, 0);
		}

		public static void Bind(byte[] data)
		{
			m_Data = data;
			m_Pos = 0;
		}

		public static void Bind(Octets octets, int pos)
		{
			Bind(octets.Buffer, pos);
		}

		public static void Bind(byte[] data, int pos)
		{
			m_Data = data;
			m_Pos = pos;
		}

		public static int Unbind()
		{
			int pos = m_Pos;
			m_Data = null;
			m_Pos = 0;
			return pos;
		}

		public static byte ReadByte()
		{
			return m_Data[m_Pos++];
		}

		public static bool ReadBool()
		{
			bool result = BitConverter.ToBoolean(m_Data, m_Pos);
			m_Pos++;
			return result;
		}

		public static int ReadInt()
		{
			int result = BitConverter.ToInt32(m_Data, m_Pos);
			m_Pos += 4;
			return result;
		}

		public static uint ReadUInt()
		{
			uint result = BitConverter.ToUInt32(m_Data, m_Pos);
			m_Pos += 4;
			return result;
		}

		public static string ReadString()
		{
			int num = ReadInt();
			string result = Encoding.UTF8.GetString(m_Data, m_Pos, num);
			m_Pos += num;
			return result;
		}

		public static byte[] ReadByteArray()
		{
			int num = ReadInt();
			byte[] array = new byte[num];
			Array.Copy(m_Data, m_Pos, array, 0, num);
			m_Pos += num;
			return array;
		}

		public static int[] ReadIntArray()
		{
			int num = ReadInt();
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = ReadInt();
			}
			return array;
		}

		public static uint[] ReadUIntArray()
		{
			int num = ReadInt();
			uint[] array = new uint[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = ReadUInt();
			}
			return array;
		}

		public static string[] ReadStringArray()
		{
			int num = ReadInt();
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = ReadString();
			}
			return array;
		}
	}
}
