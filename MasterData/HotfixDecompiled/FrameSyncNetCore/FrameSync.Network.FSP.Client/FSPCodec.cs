namespace FrameSync.Network.FSP.Client
{
	public class FSPCodec : ILogTag
	{
		public const int SEND_BUFFER_SIZE = 512;

		public const int SEND_HEAD_LEN = 7;

		public const int MAX_ARG_COUNT = 3;

		public const int SEND_HEAD_SEQ_POS = 0;

		public const int SEND_HEAD_ACK_POS = 2;

		public const int SEND_HEAD_SID_POS = 4;

		public const int SEND_HEAD_CMD_LEN_POS = 6;

		private ushort SEQ_ID = 0;

		private ushort m_LastRecvSeq = 0;

		private ushort m_LastRecvFrameId = 0;

		private ushort m_LastRecvAck = 0;

		private bool m_MustSendAck = false;

		private List<SyncFrame> m_RecvFrameQueue = new List<SyncFrame>();

		private List<SyncFrame> m_RecvFrameTemp = new List<SyncFrame>();

		private NetBuffer m_SendCmdQueue = new NetBuffer(505);

		private NetBuffer m_SendBufferTemp = new NetBuffer(512);

		private List<int> m_SendCmdLength = new List<int>();

		private bool m_IsSendBufferDirty = false;

		private bool m_IsRoundBegin = false;

		private bool m_UseEmptyFrameAckAvoid = false;

		private int[] m_AuthArgs = new int[1];

		private ushort m_LastAuthSeq;

		private ushort m_SeqTemp_InRecv = 0;

		private ushort m_AckTemp_InRecv = 0;

		private int m_SeqDiffTemp_InRecv = 0;

		private int m_AckDiffTemp_InRecv = 0;

		private int m_FrameCntTemp_InRecv = 0;

		private byte m_CmdCntTemp_InSend = 0;

		private int m_RealCmdCntTemp_InSend = 0;

		public string LOG_TAG { get; private set; }

		public ushort LastRecvAck => m_LastRecvAck;

		public ushort ConfirmSEQ => m_LastRecvAck;

		public ushort CurrentSEQ => SEQ_ID;

		public FSPCodec()
		{
			LOG_TAG = "FSPCodec<?>";
		}

		public void SetSessionId(ushort sid)
		{
			LOG_TAG = "FSPCodec<" + sid.ToString("d4") + ">";
			m_SendBufferTemp.WriteUShort(sid, 4);
		}

		public void SetAuthInfo(short authId)
		{
			m_AuthArgs[0] = authId;
			m_LastAuthSeq = 0;
		}

		public void SetEmptyFrameAckAvoid(bool enable)
		{
			m_UseEmptyFrameAckAvoid = enable;
		}

		public List<SyncFrame> ReadFromRecvQueue()
		{
			lock (m_RecvFrameQueue)
			{
				if (m_RecvFrameQueue.Count > 0)
				{
					m_RecvFrameTemp.Clear();
					m_RecvFrameTemp.AddRange(m_RecvFrameQueue);
					m_RecvFrameQueue.Clear();
					return m_RecvFrameTemp;
				}
			}
			return null;
		}

		public void WriteToRecvQueue(NetBuffer buffer)
		{
			buffer.Position = 0;
			m_SeqTemp_InRecv = buffer.ReadUShort();
			m_AckTemp_InRecv = buffer.ReadUShort();
			if (NetDebuger.EnableLog)
			{
				this.Log("Seq={0}, Ack={1}, LastSeq={2}, LastAck={3}", m_SeqTemp_InRecv, m_AckTemp_InRecv, m_LastRecvSeq, m_LastRecvAck);
			}
			m_SeqDiffTemp_InRecv = LoopNumber.LoopUshortSub(m_SeqTemp_InRecv, m_LastRecvSeq);
			if (m_SeqDiffTemp_InRecv > 30)
			{
				this.LogWarning("有可能断线重连太久: RecvSEQ = {0}, m_LastRecvSeq = {1}, RecvAck = {2}, m_LastRecvAck = {3}", m_SeqTemp_InRecv, m_LastRecvSeq, m_AckTemp_InRecv, m_LastRecvAck);
			}
			m_AckDiffTemp_InRecv = LoopNumber.LoopUshortSub(SEQ_ID, m_AckTemp_InRecv);
			if (m_AckDiffTemp_InRecv > 3)
			{
				this.Log("收到的Ack与发出的Seq相差超过3个: ack={0}, SEQ_ID={1}", m_AckTemp_InRecv, SEQ_ID);
			}
			if (LoopNumber.LoopUshortMoreThan(m_LastRecvSeq, m_SeqTemp_InRecv) || m_LastRecvSeq == m_SeqTemp_InRecv)
			{
				this.Log("重复收到包： RecvSEQ = {0}, m_LastRecvSeq = {1}, RecvAck = {2}, m_LastRecvAck = {3}", m_SeqTemp_InRecv, m_LastRecvSeq, m_AckTemp_InRecv, m_LastRecvAck);
				buffer.Position = 0;
				return;
			}
			if (LoopNumber.LoopUshortMoreThan(m_AckTemp_InRecv, m_LastRecvAck))
			{
				lock (m_SendCmdQueue)
				{
					m_LastRecvAck = m_AckTemp_InRecv;
					int count = m_SendCmdLength.Count;
					int num = count - LoopNumber.LoopUshortSub(CurrentSEQ, ConfirmSEQ);
					if (num < 0)
					{
						this.LogError("需要删除Cmd个数为负: ack={0}, SEQ_ID={1}, totalCmdCnt={2}", m_AckTemp_InRecv, SEQ_ID, count);
					}
					m_SendCmdQueue.Arrangement(GetSendBufferLengthByCmdCount(num));
					m_SendCmdLength.RemoveRange(0, num);
					m_IsSendBufferDirty = true;
				}
			}
			m_FrameCntTemp_InRecv = buffer.ReadByte();
			if (NetDebuger.EnableLog)
			{
				this.Log("CurrentSEQ = {0}, ConfirmSEQ = {1}", CurrentSEQ, ConfirmSEQ);
			}
			if (m_FrameCntTemp_InRecv <= 0 || !LoopNumber.LoopUshortMoreThan(m_SeqTemp_InRecv, m_LastRecvSeq))
			{
				return;
			}
			m_LastRecvSeq = m_SeqTemp_InRecv;
			if (!m_UseEmptyFrameAckAvoid)
			{
				m_MustSendAck = true;
			}
			for (int i = 0; i < m_FrameCntTemp_InRecv; i++)
			{
				ushort num2 = buffer.ReadUShort();
				byte b = buffer.ReadByte();
				if (num2 == 0 || LoopNumber.LoopUshortMoreThan(num2, m_LastRecvFrameId))
				{
					SyncFrame syncFrame = new SyncFrame();
					syncFrame.frameId = num2;
					if (b > 0)
					{
						m_MustSendAck = true;
						syncFrame.cmdList = new List<SyncCmd>();
						for (int j = 0; j < b; j++)
						{
							SyncCmd syncCmd = new SyncCmd();
							syncCmd.ReadFromBufferS2C(buffer);
							syncFrame.cmdList.Add(syncCmd);
							if (syncCmd.vkey == 402)
							{
								if (!m_IsRoundBegin)
								{
									this.Log("Set BoundBegin");
									m_IsRoundBegin = true;
									m_LastRecvFrameId = 0;
								}
							}
							else if (syncCmd.vkey == 403 && m_IsRoundBegin)
							{
								this.Log("Set BoundEnd");
								m_IsRoundBegin = false;
							}
						}
					}
					if (NetDebuger.EnableLog)
					{
						this.Log("Frame:{0}", syncFrame.ToString());
					}
					lock (m_RecvFrameQueue)
					{
						m_RecvFrameQueue.Add(syncFrame);
					}
					if (num2 > 0)
					{
						m_LastRecvFrameId = num2;
					}
				}
				else
				{
					buffer.Skip(GetFrameBytesLentgh(buffer, buffer.Position - 3) - 3);
				}
			}
		}

		private int GetFrameBytesLentgh(NetBuffer buffer, int position)
		{
			byte[] bytes = buffer.GetBytes();
			int num = 3;
			int num2 = bytes[position + 2];
			position += 3;
			for (int i = 0; i != num2; i++)
			{
				int num3 = bytes[position + 3];
				num += 4 + 4 * num3;
				position += 4 + 4 * num3;
			}
			return num;
		}

		public NetBuffer ReadFromSendQueue(out bool isSendBufferChanged)
		{
			isSendBufferChanged = false;
			lock (m_SendCmdQueue)
			{
				if (m_SendCmdQueue.BytesAvailable == 0 && !m_MustSendAck)
				{
					return null;
				}
				m_MustSendAck = false;
				if (m_IsSendBufferDirty)
				{
					m_IsSendBufferDirty = false;
					m_CmdCntTemp_InSend = (byte)LoopNumber.LoopUshortSub(CurrentSEQ, ConfirmSEQ);
					m_SendBufferTemp.WriteUShort(SEQ_ID, 0);
					m_SendBufferTemp.WriteByte(m_CmdCntTemp_InSend, 6);
					m_SendBufferTemp.CopyWith(m_SendCmdQueue, 7, bResetLen: true);
					isSendBufferChanged = true;
					m_RealCmdCntTemp_InSend = m_SendCmdLength.Count;
					if (m_RealCmdCntTemp_InSend != m_CmdCntTemp_InSend)
					{
						this.LogError(" 计算出的Cmd个数与实际个数不一致：SEQ_ID={0},m_LastRecvAck={1},realCmdCnt={2},m_LastRecvSeq={3}", SEQ_ID, m_LastRecvAck, m_RealCmdCntTemp_InSend, m_LastRecvSeq);
					}
				}
				m_SendBufferTemp.WriteUShort(m_LastRecvSeq, 2);
			}
			if (NetDebuger.EnableLog)
			{
				this.Log(" Size={0}, Seq={1}, Ack={2}", m_SendBufferTemp.Length, CurrentSEQ, m_LastRecvAck);
			}
			return m_SendBufferTemp;
		}

		public bool WriteToSendQueue(short frameId, short vkey, int[] arg)
		{
			lock (m_SendCmdQueue)
			{
				if (arg.Length == 0)
				{
					arg = SyncCmd.DefaultArg;
				}
				int num = arg.Length;
				num = ((num > 3) ? 3 : num);
				int num2 = 5 + 4 * num;
				if (m_SendCmdQueue.Length + num2 > m_SendCmdQueue.Capacity)
				{
					this.LogError("超出了m_SendCmdQueue的容量！ Vkey={0},Arg={1}", vkey, arg);
					return false;
				}
				SEQ_ID++;
				m_IsSendBufferDirty = true;
				m_SendCmdQueue.WriteShort(vkey);
				m_SendCmdQueue.WriteShort(frameId);
				m_SendCmdQueue.WriteByte((byte)num);
				for (int i = 0; i < num; i++)
				{
					m_SendCmdQueue.WriteInt(arg[i]);
				}
				m_SendCmdLength.Add(num2);
			}
			return true;
		}

		public bool IsAuthInfoInSendQueue()
		{
			if (m_LastRecvAck < m_LastAuthSeq)
			{
				return true;
			}
			return false;
		}

		public void VerifyAuth()
		{
			if (!IsAuthInfoInSendQueue())
			{
				if (WriteToSendQueue(0, 405, m_AuthArgs))
				{
					this.Log("SEQ_ID = {0}, m_LastAuthSeq = {1}", SEQ_ID, m_LastAuthSeq);
					m_LastAuthSeq = SEQ_ID;
				}
				else
				{
					this.LogError("Error!");
				}
			}
			else
			{
				this.Log("队列中已经有AuthInfo! SEQ_ID = {0}, m_LastAuthSeq = {1}", SEQ_ID, m_LastAuthSeq);
			}
		}

		private int GetSendBufferLengthByCmdCount(int cmdCount)
		{
			if (cmdCount > m_SendCmdLength.Count)
			{
				this.Log("请求计算长度的Cmd数量大于Cmd总数！");
			}
			int num = 0;
			for (int i = 0; i != cmdCount && i != m_SendCmdLength.Count; i++)
			{
				num += m_SendCmdLength[i];
			}
			return num;
		}
	}
}
