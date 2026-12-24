namespace FrameSync.Network.FSP.Server
{
	internal class FSPCodecServer : ILogTag
	{
		public const int SEND_BUFFER_SIZE = 4096;

		public const int SEND_HEAD_LEN = 5;

		public const int SEND_HEAD_SEQ_POS = 0;

		public const int SEND_HEAD_ACK_POS = 2;

		public const int SEND_HEAD_FRAME_LEN_POS = 4;

		public static int MAX_SYNC_FRAME_SIZE = 100;

		public ushort SEQ_ID = 0;

		private ushort m_LastRecvSeq = 0;

		private ushort m_LastRecvAck = 0;

		private List<SyncFrame> m_SendFrameMapSeq = new List<SyncFrame>();

		private List<SyncFrame> m_SendFrameQueue = new List<SyncFrame>();

		private NetBuffer m_SendBufferTemp = new NetBuffer(4096);

		private bool m_IsSendBufferDirty = false;

		private List<ClientOperation> m_RecvClientOpsQueue = new List<ClientOperation>();

		private List<ClientOperation> m_RecvClientOpsTemp = new List<ClientOperation>();

		private bool m_TickToSend = false;

		public string LOG_TAG { get; private set; }

		public ushort CurrentSEQ => SEQ_ID;

		public ushort LastRecvSeq => m_LastRecvSeq;

		public ushort LastRecvAck => m_LastRecvAck;

		public ushort ConfirmSEQ => m_LastRecvAck;

		public FSPCodecServer()
		{
			LOG_TAG = "FSPCodecServer<?>";
		}

		public void SetSID(uint sid)
		{
			LOG_TAG = "FSPCodecServer<" + sid + ">";
		}

		public void ClearRound()
		{
			m_LastRecvAck = 0;
			m_SendFrameMapSeq.Clear();
		}

		public List<ClientOperation> ReadFromRecvQueue()
		{
			lock (m_RecvClientOpsQueue)
			{
				if (m_RecvClientOpsQueue.Count > 0)
				{
					m_RecvClientOpsTemp.Clear();
					m_RecvClientOpsTemp.AddRange(m_RecvClientOpsQueue);
					m_RecvClientOpsQueue.Clear();
					return m_RecvClientOpsTemp;
				}
			}
			return null;
		}

		public void WriteToRecvQueue(NetBuffer buffer)
		{
			buffer.Position = 0;
			ushort num = buffer.ReadUShort();
			ushort num2 = buffer.ReadUShort();
			int num3 = LoopNumber.LoopUshortSub(num, m_LastRecvSeq);
			if (num3 < 0)
			{
				this.Log("重复收到包");
				buffer.Position = 0;
				return;
			}
			if (num3 == 0)
			{
			}
			m_LastRecvSeq = num;
			if (LoopNumber.LoopUshortMoreThan(num2, m_LastRecvAck))
			{
				m_LastRecvAck = num2;
				SyncFrame syncFrame = null;
				lock (m_SendFrameQueue)
				{
					if (m_SendFrameMapSeq.Count > 0)
					{
						int num4 = LoopNumber.LoopUshortSub(CurrentSEQ, ConfirmSEQ);
						int num5 = m_SendFrameMapSeq.Count - num4;
						if (num5 > 0 && num5 <= m_SendFrameMapSeq.Count)
						{
							m_SendFrameMapSeq.RemoveRange(0, num5);
						}
						else
						{
							this.LogError(" delCnt = {0}, m_SendFrameMapSeq.Count = {1}！", num5, m_SendFrameMapSeq.Count);
						}
					}
					if (m_SendFrameMapSeq.Count > 0)
					{
						syncFrame = m_SendFrameMapSeq[0];
					}
					while (m_SendFrameQueue.Count > 0 && (syncFrame == null || syncFrame != m_SendFrameQueue[0]))
					{
						m_IsSendBufferDirty = true;
						m_SendFrameQueue.RemoveAt(0);
					}
				}
			}
			ushort num6 = buffer.ReadUShort();
			byte b = buffer.ReadByte();
			if (b <= 0)
			{
				return;
			}
			ClientOperation clientOperation = null;
			int num7 = b - num3;
			buffer.Skip(GetCmdBytesLength(buffer, buffer.Position, num7));
			for (int i = num7; i < b; i++)
			{
				if (clientOperation == null)
				{
					clientOperation = new ClientOperation();
					clientOperation.cmdList = new List<SyncCmd>();
				}
				SyncCmd syncCmd = new SyncCmd();
				syncCmd.ReadFromBufferC2S(buffer);
				clientOperation.cmdList.Add(syncCmd);
			}
			if (clientOperation == null)
			{
				return;
			}
			if (NetDebuger.EnableLog)
			{
				this.Log("New Operation, RecvSEQ = {0}, RecvAck = {1}, CurrentSEQ = {2}", num, num2, CurrentSEQ);
			}
			lock (m_RecvClientOpsQueue)
			{
				m_RecvClientOpsQueue.Add(clientOperation);
			}
		}

		private int GetCmdBytesLength(NetBuffer buffer, int position, int cmdCnt)
		{
			byte[] bytes = buffer.GetBytes();
			int num = 0;
			for (int i = 0; i < cmdCnt; i++)
			{
				int num2 = bytes[position + 4];
				num += 5 + 4 * num2;
				position += 5 + 4 * num2;
			}
			return num;
		}

		public NetBuffer ReadFromSendQueue()
		{
			lock (m_SendFrameQueue)
			{
				if (!m_TickToSend)
				{
					return null;
				}
				m_TickToSend = false;
				if (m_IsSendBufferDirty)
				{
					m_IsSendBufferDirty = false;
					m_SendBufferTemp.Clear();
					m_SendBufferTemp.WriteUShort(SEQ_ID);
					m_SendBufferTemp.WriteUShort(m_LastRecvSeq);
					int num = 0;
					num = m_SendFrameQueue.Count;
					m_SendBufferTemp.WriteByte((byte)num);
					if (NetDebuger.EnableLog)
					{
						this.Log("新数据 SEQ_ID = {0}, m_LastRecvSeq = {1}, frameCnt = {2}", SEQ_ID, m_LastRecvSeq, num);
					}
					for (int i = 0; i < num; i++)
					{
						SyncFrame syncFrame = m_SendFrameQueue[i];
						syncFrame.WriteToBufferS2C(m_SendBufferTemp);
					}
				}
				else if (NetDebuger.EnableLog)
				{
					this.Log("旧数据 SEQ_ID = {0}, m_LastRecvSeq = {1}, m_IsSendBufferDirty = {2}", SEQ_ID, m_LastRecvSeq, m_IsSendBufferDirty);
				}
				m_SendBufferTemp.WriteUShort(m_LastRecvSeq, 2);
			}
			return m_SendBufferTemp;
		}

		public bool WriteToSendQueue(SyncFrame frame)
		{
			lock (m_SendFrameQueue)
			{
				int count = m_SendFrameMapSeq.Count;
				if (count >= MAX_SYNC_FRAME_SIZE)
				{
					this.LogWarning(" 超出了m_SendFrameCache的容量！");
					return false;
				}
				if (m_SendFrameQueue.Count > 0)
				{
					SyncFrame syncFrame = m_SendFrameQueue[m_SendFrameQueue.Count - 1];
					if (syncFrame != frame)
					{
						m_SendFrameQueue.Add(frame);
					}
					else
					{
						this.Log("压缩相同的帧！");
					}
				}
				else
				{
					m_SendFrameQueue.Add(frame);
				}
				SEQ_ID++;
				m_IsSendBufferDirty = true;
				m_SendFrameMapSeq.Add(frame);
				m_TickToSend = true;
			}
			return true;
		}
	}
}
