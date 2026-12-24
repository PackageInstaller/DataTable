namespace FrameSync.Network.FSP.Data
{
	public class SyncFrame
	{
		public const int MAX_FRAME_ID = 2147482647;

		public int frameId;

		public List<SyncCmd> cmdList;

		public float CreateTime;

		public float LagTime;

		public void WriteToBufferS2C(NetBuffer buffer)
		{
			buffer.WriteUShort((ushort)frameId);
			byte b = (byte)((cmdList != null) ? ((uint)cmdList.Count) : 0u);
			buffer.WriteByte(b);
			for (int i = 0; i < b; i++)
			{
				SyncCmd syncCmd = cmdList[i];
				syncCmd.WriteToBufferS2C(buffer);
			}
		}

		public void ReadFromBufferS2C(NetBuffer buffer)
		{
			frameId = buffer.ReadUShort();
			int num = buffer.ReadByte();
			cmdList = new List<SyncCmd>();
			for (int i = 0; i < num; i++)
			{
				SyncCmd syncCmd = new SyncCmd();
				syncCmd.ReadFromBufferS2C(buffer);
				cmdList.Add(syncCmd);
			}
		}

		public int GetMaxSize()
		{
			if (cmdList != null)
			{
				return 3 + 17 * cmdList.Count;
			}
			return 3;
		}

		public bool IsEquals(SyncFrame obj)
		{
			if (obj == null)
			{
				return false;
			}
			return obj.ToString() == ToString();
		}

		public bool IsEmpty()
		{
			if (cmdList == null || cmdList.Count == 0)
			{
				return true;
			}
			return false;
		}

		public bool ContainsVKey(int vkey)
		{
			if (!IsEmpty())
			{
				for (int i = 0; i < cmdList.Count; i++)
				{
					if (cmdList[i].vkey == vkey)
					{
						return true;
					}
				}
			}
			return false;
		}

		public SyncCmd GetFirstCmd(int vkey)
		{
			if (!IsEmpty())
			{
				for (int i = 0; i < cmdList.Count; i++)
				{
					if (cmdList[i].vkey == vkey)
					{
						return cmdList[i];
					}
				}
			}
			return null;
		}

		public List<SyncCmd> GetCmdList(int vkey)
		{
			if (!IsEmpty())
			{
				List<SyncCmd> list = new List<SyncCmd>();
				for (int i = 0; i < cmdList.Count; i++)
				{
					if (cmdList[i].vkey == vkey)
					{
						list.Add(cmdList[i]);
					}
				}
				return list;
			}
			return null;
		}

		public override string ToString()
		{
			string text = "";
			if (cmdList != null && cmdList.Count > 0)
			{
				for (int i = 0; i < cmdList.Count - 1; i++)
				{
					text = text + cmdList[i].ToString() + ",";
				}
				text += cmdList[cmdList.Count - 1].ToString();
			}
			return "{frameId:" + frameId + ", cmdList:[" + text + "]}";
		}
	}
}
