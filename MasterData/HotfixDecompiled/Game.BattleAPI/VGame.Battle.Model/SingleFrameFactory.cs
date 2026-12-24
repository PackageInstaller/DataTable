namespace VGame.Battle.Model
{
	[LogTrackIgnore]
	public class SingleFrameFactory
	{
		private SyncFrame[] m_framedatas;

		private List<SyncCmd> m_cmdPool;

		public int m_playerId;

		private int m_currentFrameIndex;

		public SingleFrameFactory()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= 2)
					{
						return;
					}
					num = 1;
					continue;
				default:
					m_cmdPool = new List<SyncCmd>();
					base..ctor();
					m_framedatas = new SyncFrame[2];
					num2 = 0;
					break;
				case 1:
				{
					SyncFrame syncFrame = new SyncFrame
					{
						cmdList = new List<SyncCmd>()
					};
					m_framedatas[num2] = syncFrame;
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public void UnBuild()
		{
						goto __obf_state_78_default;
			__obf_state_78_default:
				m_currentFrameIndex = 0;
				m_playerId = ExprUtility.Multiply((-1691519837), (0));
				if (m_framedatas[0].cmdList != null)
				{
					goto __obf_state_78_4;
				}
				goto IL_00fa;
			__obf_state_78_2:
				m_framedatas[ExprUtility.Xor((-2097817526), (-2097817525))].cmdList.Clear();
				goto IL_0083;
			__obf_state_78_4:
				m_framedatas[0].cmdList.Clear();
				goto IL_00fa;
			__obf_state_78_3:
				if (m_framedatas[ExprUtility.Xor((-2097817526), (-2097817525))].cmdList != null)
				{
					goto __obf_state_78_2;
				}
				goto IL_0083;
			__obf_state_78_1:
				{
					m_cmdPool.Clear();
					return;
				}
			IL_00fa:
				goto __obf_state_78_3;
			IL_0083:
				goto __obf_state_78_1;


		}

		public SyncCmd BorrowCmdFromPool()
		{
			int num = 0;
			int count = default;
			SyncCmd result;
			while (true)
			{
				switch (num)
				{
				default:
					result = null;
					count = m_cmdPool.Count;
					if (count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						result = new SyncCmd();
						break;
					}
					goto IL_004d;
				case 1:
					result = m_cmdPool[ExprUtility.Subtract((count), (1))];
					m_cmdPool.RemoveAt(count - ExprUtility.Xor((-2097817526), (-2097817525)));
					break;
				}
				break;
				IL_004d:
				num = 1;
			}
			return result;
		}

		public void ReturnCmdToPool(SyncCmd cmd)
		{
			((VKeyArgPool)(VKeyArgPool.Instance)).ReturnArgs((cmd.args));
			cmd.args = null;
			m_cmdPool.Add(cmd);
		}

		public void InputVkey(int vkey, int[] args)
		{
			((SingleFrameFactory)(this)).InputVkey((vkey), (args), (m_playerId));
		}

		public void InputVkey(int vkey, int[] args, int playerId)
		{
			int num = 2;
			SyncFrame syncFrame4 = default;
			SyncCmd syncCmd4 = default;
			SyncFrame syncFrame2 = default;
			SyncCmd syncCmd = default;
			object args2 = default;
			SyncCmd syncCmd2 = default;
			while (true)
			{
				SyncFrame syncFrame3;
				SyncCmd syncCmd3;
				object obj;
				switch (num)
				{
				case 3:
					syncFrame3 = syncFrame4;
					syncCmd3 = syncCmd4;
					obj = ((VKeyArgPool)(VKeyArgPool.Instance)).GetArgsClone((args));
					goto IL_0080;
				case 1:
					syncFrame3 = syncFrame4;
					syncCmd3 = syncCmd4;
					obj = null;
					goto IL_0080;
				case 0:
					{
						SyncFrame syncFrame = syncFrame2;
						syncCmd.args = (int[])args2;
						syncFrame.cmdList.Add(syncCmd2);
						return;
					}
					IL_0080:
					args2 = obj;
					syncCmd = syncCmd3;
					syncFrame2 = syncFrame3;
					num = 0;
					continue;
				}
				SyncFrame obj2 = m_framedatas[m_currentFrameIndex];
				syncCmd2 = ((SingleFrameFactory)(this)).BorrowCmdFromPool();
				syncCmd2.vkey = vkey;
				syncCmd2.playerId = playerId;
				SyncCmd syncCmd5 = syncCmd2;
				if (args != null)
				{
					syncCmd4 = syncCmd5;
					syncFrame4 = obj2;
					num = 3;
				}
				else
				{
					syncCmd4 = syncCmd5;
					syncFrame4 = obj2;
					num = 1;
				}
			}
		}

		public SyncFrame GetFrameAndTick(int frameIndex)
		{
			int num = 0;
			SyncFrame syncFrame = default;
			SyncFrame result = default;
			int count = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					syncFrame.cmdList.Clear();
					break;
				default:
					result = m_framedatas[m_currentFrameIndex];
					m_currentFrameIndex = ExprUtility.Rem((m_currentFrameIndex = ExprUtility.Add((m_currentFrameIndex), (ExprUtility.Xor((-2097817526), (-2097817525))))), (2));
					syncFrame = m_framedatas[m_currentFrameIndex];
					if (syncFrame.cmdList != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					count = syncFrame.cmdList.Count;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ee;
				case 3:
					num = ((num2 >= count) ? 2 : 4);
					continue;
				case 4:
					{
						((SingleFrameFactory)(this)).ReturnCmdToPool((SyncCmd)(syncFrame.cmdList[num2]));
						num2 += 1;
						goto IL_00ee;
					}
					IL_00ee:
					num = 3;
					continue;
				}
				break;
			}
			return result;
		}

		public int GetTickFrameCount(int frameIndex)
		{
			return 1;
		}
	}
}
