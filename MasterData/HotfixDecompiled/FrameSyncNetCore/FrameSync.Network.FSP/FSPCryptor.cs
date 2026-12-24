namespace FrameSync.Network.FSP
{
	public class FSPCryptor
	{
		public const string TAG = "FSPCryptor";

		public static bool Enabled = true;

		private byte[] _key = null;

		private static ushort m_CheckSumTemp1 = 0;

		private static ushort m_CheckSumTemp2 = 0;

		private static ushort m_CheckSumTemp = 0;

		public FSPCryptor(byte[] key)
		{
			_key = new byte[key.Length];
			Array.Copy(key, _key, key.Length);
		}

		public void Encrypt(byte[] buffer, int len)
		{
			if (Enabled)
			{
				FrameSyncEncoding.XORCodec(buffer, 6, len - 6, _key);
			}
		}

		public void Decrypt(byte[] buffer, int len)
		{
			if (Enabled)
			{
				FrameSyncEncoding.XORCodec(buffer, 0, len, _key);
			}
		}

		public static bool ValidCheckSum(NetBuffer buffer)
		{
			if (buffer.Length <= 2)
			{
				Debuger.LogWarning("FSPCryptor", "Decrypt", " CheckSum 失败，字节数<=2！");
				return false;
			}
			m_CheckSumTemp1 = FrameSyncEncoding.CheckSum(buffer.GetBytes(), buffer.Length - 2);
			buffer.Position = buffer.Length - 2;
			m_CheckSumTemp2 = buffer.ReadUShort();
			if (m_CheckSumTemp1 != m_CheckSumTemp2)
			{
				if (NetDebuger.EnableLog)
				{
					Debuger.LogWarning("FSPCryptor", "Decrypt", " CheckSum 失败！ sum1 = {0}, sum2 = {1}, buffer = {2}", m_CheckSumTemp1, m_CheckSumTemp2, buffer.ToHexString());
				}
				else
				{
					Debuger.LogWarning("FSPCryptor", "Decrypt", " CheckSum 失败！ sum1 = {0}, sum2 = {1}", m_CheckSumTemp1, m_CheckSumTemp2);
				}
				return false;
			}
			return true;
		}

		public static void AddCheckSum(NetBuffer buffer)
		{
			m_CheckSumTemp = FrameSyncEncoding.CheckSum(buffer.GetBytes(), buffer.Length);
			buffer.WriteUShort(m_CheckSumTemp);
		}

		public static void ModifyCheckSum(NetBuffer buffer)
		{
			if (buffer.Length > 2)
			{
				m_CheckSumTemp = FrameSyncEncoding.CheckSum(buffer.GetBytes(), buffer.Length - 2);
				buffer.WriteUShort(m_CheckSumTemp, buffer.Length - 2);
			}
		}
	}
}
