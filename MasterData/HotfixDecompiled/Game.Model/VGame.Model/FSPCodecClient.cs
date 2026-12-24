namespace VGame.Model
{
	public class FSPCodecClient
	{
		public const int MAX_ARG_COUNT = 6;

		public const int SEND_BUFFER_SIZE = 102400;

		public const int SEND_CMD_FIX_LEN = 7;

		public const int SEND_CMD_BODY_LEN = 31;

		public const int SEND_HEAD_LEN = 11;

		public const int SEND_HEAD_SEQ_POS = 0;

		public const int SEND_HEAD_ACK_POS = 4;

		public const int SEND_HEAD_SID_POS = 8;

		public const int SEND_HEAD_CMD_LEN_POS = 10;

		public static int SEND_MAX_BODY_LEN = 389;

		private uint m_LastRecvSeq;

		private int m_LastRecvFrameId;

		private uint m_LastRecvAck;

		private bool m_MustSendAck;

		private List<SyncFrame> m_RecvFrameQueue = new List<SyncFrame>();

		private List<SyncFrame> m_RecvFrameTemp = new List<SyncFrame>();

		private uint SEQ_ID;

		private ushort _sessionID;

		private FrameSync.Network.Core.NetBuffer m_SendCmdQueue = new FrameSync.Network.Core.NetBuffer(102400);

		private FrameSync.Network.Core.NetBuffer m_SendBufferTemp = new FrameSync.Network.Core.NetBuffer(512);

		private uint m_WaitRecvCmdSeq;

		private bool m_IsSendBufferDirty;

		private bool m_UseEmptyFrameAckAvoid;

		private int m_RoundBeginKey;

		private int m_RoundEndKey;

		private bool m_IsRoundBegin;

		private int[] m_AuthArgs = new int[1];

		private int m_AuthKey;

		private uint m_LastAuthSeq;

		private FSPComponent m_pvpClient;

		public uint ConfirmSEQ => m_LastRecvAck;

		public uint LastRecvSeq => m_LastRecvSeq;

		public int LastRecvFrameId => m_LastRecvFrameId;

		public uint CurrentSEQ => SEQ_ID;

		public uint WaitRecvCmdSEQ => m_WaitRecvCmdSeq;

		public FSPCodecClient(FSPComponent client)
		{
			m_pvpClient = client;
		}

		public void SetSessionId(ushort sid)
		{
			_sessionID = sid;
			((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteUShort(((sid)), (8));
		}

		public void SetAuthInfo(int authKey, uint authId)
		{
			m_AuthKey = authKey;
			m_AuthArgs[0] = (int)authId;
			m_LastAuthSeq = (uint)(0);
		}

		public void SetEmptyFrameAckAvoid(bool enable)
		{
			m_UseEmptyFrameAckAvoid = enable;
		}

		public void SetRoundControlCommand(int beginKey, int endKey)
		{
			m_RoundBeginKey = beginKey;
			m_RoundEndKey = endKey;
		}

		public int GetWaitForSendDataLen()
		{
			return ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Length;
		}

		public List<SyncFrame> ReadFromRecvQueue()
		{
			switch (0)
			{
			default:
			{
				List<SyncFrame> recvFrameQueue = m_RecvFrameQueue;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							m_RecvFrameTemp.Clear();
							m_RecvFrameTemp.AddRange(m_RecvFrameQueue);
							m_RecvFrameQueue.Clear();
							return m_RecvFrameTemp;
						default:
							Monitor.Enter(recvFrameQueue, ref lockTaken);
							if (m_RecvFrameQueue.Count > 0)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(recvFrameQueue);
					}
				}
				return null;
			}
			}
		}

		public void WriteToRecvQueue(FrameSync.Network.Core.NetBuffer buffer, int recvid)
		{
			int num = 3;
			uint num5 = default;
			uint num2 = default;
			int num3 = default;
			int num4 = default;
			uint lastRecvAck = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((FrameSync.Network.Core.NetBuffer)(buffer)).Position = (ExprUtility.Multiply((-1691519837), (0)));
					return;
				default:
					((FrameSync.Network.Core.NetBuffer)(buffer)).Position = (0);
					num5 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadUInt();
					num2 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadUInt();
					num = ((m_LastRecvSeq < num5) ? 1 : 2);
					continue;
				case 1:
					if (num2 > m_LastRecvAck)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					FrameSync.Network.Core.NetBuffer sendCmdQueue = m_SendCmdQueue;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((FSPComponent)(m_pvpClient)).AddLog((string)(ZString.Format((string)("[PVP][FSPCodecClient.WriteToRecvQueue] recvid={0}, avaliable={1}, totalCmdCnt={2}, ackCmdCnt={3}, lastAck={4}, ack:{5}"), (recvid), (((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).BytesAvailable), (num3), (num4), (lastRecvAck), (num2))));
								break;
							default:
								Monitor.Enter(sendCmdQueue, ref lockTaken);
								lastRecvAck = m_LastRecvAck;
								m_LastRecvAck = num2;
								num3 = ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Length / (31);
								num4 = num3 - (int)(((FSPCodecClient)(this)).CurrentSEQ - ((FSPCodecClient)(this)).ConfirmSEQ);
								((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Arrangement((num4 * ExprUtility.Add((-883016648), (883016679))));
								m_IsSendBufferDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								if (NetDebuger.EnableLog)
								{
									num = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(sendCmdQueue);
						}
					}
					break;
				}
				}
				break;
			}
			num = 14;
			int num8 = default;
			int num7 = default;
			byte b = default;
			byte b2 = default;
			SyncCmd syncCmd = default;
			int num6 = default;
			SyncFrame syncFrame = default;
			int num9 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num8 += 1;
					goto IL_03da;
				case 17:
					num7 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadInt();
					b = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
					if (num7 != 0)
					{
						num = 0;
						break;
					}
					goto IL_0299;
				case 5:
					((FSPComponent)(m_pvpClient)).AddLog((string)(ZString.Format((string)("[PVP][FSPCodecClient.WriteToRecvQueue] recvid={0}, seq={1}, ack={2}, lastRecvSeq={3}, lastRecvAck={4}, frameCnt:{5}"), (recvid), (num5), (num2), (m_LastRecvSeq), (m_LastRecvAck), ((b2)))));
					goto IL_0408;
				case 7:
					if (syncCmd.vkey == m_RoundEndKey)
					{
						num = 8;
						break;
					}
					goto IL_026a;
				case 15:
					if (!m_IsRoundBegin)
					{
						num = 12;
						break;
					}
					goto IL_026a;
				case 3:
					if (b2 > 0)
					{
						num = 1;
						break;
					}
					return;
				case 11:
					m_LastRecvSeq = num5;
					m_MustSendAck = (byte)(1) != 0;
					num6 = 0;
					goto IL_0717;
				case 13:
					syncFrame.cmdList = new List<SyncCmd>(b);
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03da;
				case 16:
					syncFrame = new SyncFrame();
					syncFrame.frameId = num7;
					if (b > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						break;
					}
					goto IL_0457;
				case 10:
					if (num8 < b)
					{
						num = 9;
						break;
					}
					goto IL_0457;
				case 2:
					m_LastRecvFrameId = num7;
					goto IL_042c;
				default:
					b2 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
					if (NetDebuger.EnableLog)
					{
						num = 5;
						break;
					}
					goto IL_0408;
				case 19:
					m_IsRoundBegin = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_026a;
				case 8:
					if (m_IsRoundBegin)
					{
						num = 19;
						break;
					}
					goto IL_026a;
				case 1:
					if (num5 > m_LastRecvSeq)
					{
						num = 11;
						break;
					}
					return;
				case 18:
					if (num7 > 0)
					{
						num = 2;
						break;
					}
					goto IL_042c;
				case 0:
					if (num7 > m_LastRecvFrameId)
					{
						goto IL_0299;
					}
					num = 4;
					goto IL_05fa;
				case 9:
					syncCmd = ((FSPCodecClient)(this)).ReadAMultiArgCommand((FrameSync.Network.Core.NetBuffer)(buffer));
					syncFrame.cmdList.Add(syncCmd);
					num = ((syncCmd.vkey == m_RoundBeginKey) ? 15 : 7);
					break;
				case 12:
					m_IsRoundBegin = (byte)(1) != 0;
					m_LastRecvFrameId = 0;
					goto IL_026a;
				case 4:
					{
						List<SyncFrame> recvFrameQueue = m_RecvFrameQueue;
						bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									Monitor.Enter(recvFrameQueue, ref lockTaken);
									m_RecvFrameQueue.Add(syncFrame);
									if (NetDebuger.EnableLog)
									{
										goto IL_0592;
									}
									break;
								case 0:
									((FSPComponent)(m_pvpClient)).AddLog((string)(ZString.Format((string)("[PVP][FSPCodecClient.WriteToRecvQueue] add frame, recvid={0}, seq={1}, ack={2}, lastRecvSeq={3}, lastRecvAck={4}, lastRF:{5}, idx:{6}, frame:{7}"), (recvid), (num5), (num2), (m_LastRecvSeq), (m_LastRecvAck), (m_LastRecvFrameId), (num6), (SyncFrame)(syncFrame))));
									break;
								}
								break;
								IL_0592:
								num = 0;
							}
						}
						finally
						{
							if (lockTaken)
							{
								Monitor.Exit(recvFrameQueue);
							}
						}
						goto IL_0723;
					}
					IL_03da:
					num = 10;
					break;
					IL_0299:
					num = 16;
					break;
					IL_042c:
					num = 4;
					break;
					IL_026a:
					num = 6;
					break;
					IL_0457:
					num = 18;
					break;
					IL_0717:
					num = 1;
					goto IL_05fa;
					IL_05fa:
					while (true)
					{
						switch (num)
						{
						case 0:
						{
							((FrameSync.Network.Core.NetBuffer)(buffer)).Skip((3));
							int num10 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
							((FrameSync.Network.Core.NetBuffer)(buffer)).Skip((ExprUtility.Multiply((ExprUtility.Add((2018297415), (-2018297411))), (num10))));
							num9 += 1;
							goto IL_074c;
						}
						case 5:
							break;
						default:
							num9 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_074c;
						case 1:
							goto end_IL_05fa;
						case 3:
							goto IL_072f;
						case 2:
							goto IL_0758;
							IL_074c:
							num = 3;
							continue;
						}
						int num11 = ((FrameSync.Network.Core.NetBuffer)(buffer)).Position;
						ushort num12 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadUShort();
						((FrameSync.Network.Core.NetBuffer)(buffer)).Position = (num11);
						((FSPComponent)(m_pvpClient)).AddLog((string)(ZString.Format((string)("[PVP][FSPCodecClient.WriteToRecvQueue] skip frame, recvid={0}, seq={1}, ack={2}, lastRecvSeq={3}, lastRecvAck={4}, lastRF:{5}, idx:{6}, frameId:{7}, vkey:{8}"), (recvid), (num5), (num2), (m_LastRecvSeq), (m_LastRecvAck), (m_LastRecvFrameId), (num6), (num7), ((num12)))));
						goto IL_0737;
						IL_072f:
						if (num9 >= b)
						{
							goto IL_0723;
						}
						if (NetDebuger.EnableLog)
						{
							num = 5;
							continue;
						}
						goto IL_0737;
						IL_0737:
						num = 0;
						continue;
						end_IL_05fa:
						break;
					}
					if (num6 < b2)
					{
						num = 17;
						break;
					}
					return;
					IL_0758:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0717;
					IL_0723:
					num = 2;
					goto IL_05fa;
					IL_0408:
					num = 3;
					break;
				}
			}
		}

		public SyncCmd ReadAMultiArgCommand(FrameSync.Network.Core.NetBuffer buffer)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			SyncCmd syncCmd = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return syncCmd;
				default:
					syncCmd = new SyncCmd();
					syncCmd.vkey = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadUShort();
					syncCmd.playerId = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
					num3 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
					syncCmd.args = new int[num3];
					num2 = 0;
					break;
				case 2:
					syncCmd.args[num2] = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadInt();
					num2 += 1;
					break;
				}
				num = 0;
			}
		}

		public void ResetSendQueuePosition()
		{
			((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Position = (0);
		}

		public FrameSync.Network.Core.NetBuffer ReadFromSendQueue(out bool isSendBufferChanged)
		{
			switch (0)
			{
			default:
			{
				isSendBufferChanged = (byte)(0) != 0;
				FrameSync.Network.Core.NetBuffer sendCmdQueue = m_SendCmdQueue;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num = 2;
					short num9 = default;
					int num10 = default;
					int num5 = default;
					bool flag = default;
					bool flag2 = default;
					uint num8 = default;
					uint num6 = default;
					uint num7 = default;
					int num4 = default;
					uint num2 = default;
					int num3 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteShort(((num9)), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteInt((num10), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteByte((((byte)num5)), (-1));
							if (num9 == m_AuthKey)
							{
								num = 6;
								continue;
							}
							goto IL_021c;
						default:
							Monitor.Enter(sendCmdQueue, ref lockTaken);
							if (((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).BytesAvailable == 0)
							{
								num = 20;
								continue;
							}
							goto IL_0515;
						case 3:
							m_IsSendBufferDirty = (byte)(0) != 0;
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).Clear();
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteByte((((byte)(0))), (ExprUtility.Add((-201418147), (201418157))));
							m_WaitRecvCmdSeq = (uint)(0);
							flag = (byte)(0) != 0;
							flag2 = ((FSPCodecClient)(this)).IsAuthInfoInSendQueue();
							num8 = (uint)(0);
							num6 = (uint)ExprUtility.Divide((((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Length), (31));
							((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Position = (0);
							num7 = (uint)(0);
							num7 = (uint)(0);
							goto IL_02d2;
						case 18:
							num = ((num4 < 6) ? 8 : 4);
							continue;
						case 20:
							if (!m_MustSendAck)
							{
								num = 13;
								continue;
							}
							goto IL_0515;
						case 7:
							if (num7 >= num6)
							{
								goto IL_036d;
							}
							num = 9;
							continue;
						case 14:
							((FSPComponent)(m_pvpClient)).AddLog((string)(ZString.Format((string)("[PVP][FSPCodecClient.ReadFromSendQueue] buffer={0}, CurrentSEQ={1}, ConfirmSEQ={2}, sendSeq={3}, ACK={4}, needAuth:{5}, sendAuth:{6}, m_LastRecvAck:{7}, m_LastAuthSeq:{8}"), (((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).Length), (((FSPCodecClient)(this)).CurrentSEQ), (((FSPCodecClient)(this)).ConfirmSEQ), (num2), (m_LastRecvSeq), ((((FSPCodecClient)(this)).IsAuthInfoInSendQueue() ? ((byte)1) : ((byte)0))) != 0, (num8), (m_LastRecvAck), (m_LastAuthSeq))));
							goto IL_0397;
						case 16:
							num4 = 0;
							goto IL_038b;
						case 6:
							flag2 = (byte)(0) != 0;
							goto IL_021c;
						case 5:
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteInt((num3), (-1));
							goto IL_0258;
						case 12:
							m_MustSendAck = (byte)(0) != 0;
							if (m_IsSendBufferDirty)
							{
								num = 3;
								continue;
							}
							goto IL_0397;
						case 19:
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteShort((((short)m_AuthKey)), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteInt((ExprUtility.Multiply((-1691519837), (0))), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteByte((((byte)(1))), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteInt((m_AuthArgs[ExprUtility.Multiply((-1691519837), (0))]), (-1));
							num8 = (uint)ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0234;
						case 9:
						{
							num9 = ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).ReadShort();
							num10 = ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).ReadInt();
							num5 = ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).ReadByte();
							int num11 = 7 + num5 * (4);
							if (ExprUtility.Subtract((SEND_MAX_BODY_LEN), (((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).Length)) > num11)
							{
								num = 0;
								continue;
							}
							goto IL_036d;
						}
						case 1:
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteUInt((num2), (0));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteUShort(((_sessionID)), (8));
							((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteByte((((byte)(num7 + num8))), (10));
							((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).SetPositionToLength();
							isSendBufferChanged = (byte)(1) != 0;
							if (NetDebuger.EnableLog)
							{
								num = 14;
								continue;
							}
							goto IL_0397;
						case 11:
							num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_038b;
						case 13:
							return null;
						case 4:
							num7 = (uint)ExprUtility.Add(((int)num7), (1));
							goto IL_02d2;
						case 17:
							num2 = (uint)ExprUtility.Subtract(((int)((FSPCodecClient)(this)).CurrentSEQ), ((int)(num6 - num7)));
							if (flag)
							{
								num = 10;
								continue;
							}
							goto IL_0346;
						case 8:
							num3 = ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).ReadInt();
							if (num4 < num5)
							{
								num = 5;
								continue;
							}
							goto IL_0258;
						case 10:
							m_WaitRecvCmdSeq = num2;
							goto IL_0346;
						case 15:
							{
								((FrameSync.Network.Core.NetBuffer)(m_SendBufferTemp)).WriteUInt((m_LastRecvSeq), (4));
								break;
							}
							IL_021c:
							num = 16;
							continue;
							IL_0346:
							num = 1;
							continue;
							IL_0515:
							num = 12;
							continue;
							IL_0258:
							num = 11;
							continue;
							IL_038b:
							num = 18;
							continue;
							IL_0397:
							num = 15;
							continue;
							IL_036d:
							if (flag2)
							{
								num = 19;
								continue;
							}
							goto IL_0234;
							IL_0234:
							num = 17;
							continue;
							IL_02d2:
							num = 7;
							continue;
						}
						break;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(sendCmdQueue);
					}
				}
				return 0 switch
				{
					_ => m_SendBufferTemp, 
				};
			}
			}
		}

		public bool WriteToSendQueue(short vkey, int[] args, int frameId)
		{
			switch (0)
			{
			default:
			{
				FrameSync.Network.Core.NetBuffer sendCmdQueue = m_SendCmdQueue;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 6;
					int[] array = default;
					int[] array3 = default;
					int num4 = default;
					byte b = default;
					FrameSync.Network.Core.NetBuffer netBuffer3 = default;
					int num6 = default;
					FrameSync.Network.Core.NetBuffer netBuffer = default;
					int num3 = default;
					while (true)
					{
						int[] array2;
						int num2;
						FrameSync.Network.Core.NetBuffer netBuffer2;
						int num5;
						switch (num)
						{
						case 8:
							array2 = Array.Empty<int>();
							goto IL_030e;
						case 4:
							array = array3;
							if (array.Length <= 6)
							{
								num = 10;
								continue;
							}
							num2 = 6;
							goto IL_031c;
						case 1:
						{
							FrameSync.Network.Core.NetBuffer sendCmdQueue2 = m_SendCmdQueue;
							if (num4 >= b)
							{
								netBuffer3 = sendCmdQueue2;
								num = 0;
							}
							else
							{
								netBuffer3 = sendCmdQueue2;
								num = 3;
							}
							continue;
						}
						default:
							Monitor.Enter(sendCmdQueue, ref lockTaken);
							if (((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Length + (31) > ((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Capacity)
							{
								if (NetDebuger.EnableLog)
								{
									num = 5;
									continue;
								}
								goto IL_029e;
							}
							if (NetDebuger.EnableLog)
							{
								num = 13;
								continue;
							}
							goto IL_0085;
						case 5:
							Log.Info((string)(ZString.Format((string)("[PVP][FSPCodecClient.WriteToSendQueue] buff已满，vkey将被丢弃，vkey:{0}, frame:{1}, curSeq:{2}, confirmSeq:{3}"), ((vkey)), (frameId), (((FSPCodecClient)(this)).CurrentSEQ), (((FSPCodecClient)(this)).ConfirmSEQ))));
							goto IL_029e;
						case 2:
							b = (byte)num6;
							((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).WriteShort(((vkey)), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).WriteInt((frameId), (-1));
							((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).WriteByte(((b)), (-1));
							num4 = 0;
							goto IL_01de;
						case 0:
							netBuffer2 = netBuffer3;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 7:
							SEQ_ID += (uint)(1);
							m_IsSendBufferDirty = (byte)(1) != 0;
							array2 = args;
							if (array2 == null)
							{
								array3 = array2;
								num = 8;
								continue;
							}
							goto IL_030e;
						case 13:
							Log.Info((string)(ZString.Format((string)("[PVP][FSPCodecClient.WriteToSendQueue] write, vkey:{0}, frame:{1}, curSeq:{2}, confirmSeq:{3}, buffLength:{4}, cmdCount:{5}"), ((vkey)), (frameId), (((FSPCodecClient)(this)).CurrentSEQ), (((FSPCodecClient)(this)).ConfirmSEQ), (((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Length), (((FrameSync.Network.Core.NetBuffer)(m_SendCmdQueue)).Length / (31)))));
							goto IL_0085;
						case 3:
							netBuffer2 = netBuffer3;
							num5 = array[num4];
							break;
						case 12:
							if (num4 < 6)
							{
								num = 1;
								continue;
							}
							goto end_IL_0037;
						case 9:
							return (byte)(0) != 0;
						case 11:
							((FrameSync.Network.Core.NetBuffer)(netBuffer)).WriteInt((num3), (-1));
							num4 += 1;
							goto IL_01de;
						case 10:
							{
								num2 = array.Length;
								goto IL_031c;
							}
							IL_0085:
							num = 7;
							continue;
							IL_01de:
							num = 12;
							continue;
							IL_030e:
							array3 = array2;
							num = 4;
							continue;
							IL_029e:
							num = 9;
							continue;
							IL_031c:
							num6 = num2;
							num = 2;
							continue;
						}
						num3 = num5;
						netBuffer = netBuffer2;
						num = 11;
						continue;
						end_IL_0037:
						break;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(sendCmdQueue);
					}
				}
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		public bool IsAuthInfoInSendQueue()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((m_LastRecvAck >= m_LastAuthSeq) ? 2 : 0);
			}
		}

		public void VerifyAuth()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Info((string)(ZString.Format((string)("[PVP][FSPCodecClient.VerifyAuth] SEQ_ID = {0}, m_LastAuthSeq = {1}"), (SEQ_ID), (m_LastAuthSeq))));
					m_LastAuthSeq = SEQ_ID;
					return;
				default:
					num = (((FSPCodecClient)(this)).IsAuthInfoInSendQueue() ? 1 : 3);
					break;
				case 3:
					num = ((!((FSPCodecClient)(this)).WriteToSendQueue((((short)m_AuthKey)), (m_AuthArgs), (0))) ? 2 : 0);
					break;
				case 2:
					Log.Info((string)("[PVP][FSPCodecClient.VerifyAuth] SendQueue已经满了，无法写入Auth信息！可能服务器已经不再确认你的发包！"));
					return;
				case 1:
					Log.Info((string)(ZString.Format((string)("[PVP][FSPCodecClient.VerifyAuth] 队列中已经有AuthInfo! SEQ_ID = {0}, m_LastAuthSeq = {1}"), (SEQ_ID), (m_LastAuthSeq))));
					return;
				}
			}
		}
	}
}
