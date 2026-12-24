namespace VGame.Model
{
	public class SyncFrameCodec
	{
		public class SyncFramesCompResult
		{
			public int result;

			public int index1;

			public int index2;

			public SyncFrame frame1;

			public SyncFrame frame2;
		}

		public static byte[] EncodeFrames(List<SyncFrame> lstFrame, int beginIndex, int endIndex)
		{
			if (lstFrame != null)
			{
				int num = 12;
				int num2 = default;
				SyncCmd syncCmd = default;
				SyncFrame syncFrame = default;
				int num4 = default;
				int num3 = default;
				int num12 = default;
				int num11 = default;
				FrameSync.Network.Core.NetBuffer netBuffer = default;
				int num6 = default;
				int num10 = default;
				int num7 = default;
				while (true)
				{
					int num8;
					int num5;
					switch (num)
					{
					case 14:
						num = ((num2 >= endIndex) ? 4 : 9);
						continue;
					case 8:
						syncCmd = syncFrame.cmdList[num4];
						num3 = ExprUtility.Add((num3), (4));
						num = ((syncCmd.args == null) ? 1 : 5);
						continue;
					case 13:
						num12 += num3;
						num2 += 1;
						goto IL_0075;
					case 1:
						num8 = 0;
						goto IL_02a0;
					case 2:
						num = ((num11 < endIndex) ? 10 : 7);
						continue;
					case 16:
						num5 = syncFrame.cmdList.Count;
						goto IL_0292;
					case 11:
						if (endIndex > lstFrame.Count)
						{
							break;
						}
						num = 0;
						continue;
					default:
						if (beginIndex < lstFrame.Count)
						{
							num = 11;
							continue;
						}
						break;
					case 4:
						netBuffer = new FrameSync.Network.Core.NetBuffer(num12);
						num11 = beginIndex;
						goto IL_014e;
					case 0:
						num12 = 0;
						num2 = beginIndex;
						goto IL_0075;
					case 10:
						SyncFrameCodec.WriteToBufferS2C((SyncFrame)(lstFrame[num11]), (FrameSync.Network.Core.NetBuffer)(netBuffer));
						num11 += 1;
						goto IL_014e;
					case 6:
						num = ((num4 >= num6) ? 13 : 8);
						continue;
					case 15:
					{
						int num9 = num10;
						num3 += (4) * num9;
						num4 += 1;
						goto IL_01ae;
					}
					case 5:
						num8 = syncCmd.args.Length;
						goto IL_02a0;
					case 17:
						num6 = num7;
						num4 = 0;
						goto IL_01ae;
					case 3:
						num5 = 0;
						goto IL_0292;
					case 9:
						syncFrame = lstFrame[num2];
						num3 = 5;
						num = ((syncFrame.cmdList != null) ? 16 : 3);
						continue;
					case 7:
						{
							return ((FrameSync.Network.Core.NetBuffer)(netBuffer)).GetBytes();
						}
						IL_01ae:
						num = 6;
						continue;
						IL_02a0:
						num10 = num8;
						num = 15;
						continue;
						IL_014e:
						num = 2;
						continue;
						IL_0075:
						num = 14;
						continue;
						IL_0292:
						num7 = num5;
						num = 17;
						continue;
					}
					break;
				}
			}
			return null;
		}

		public static void WriteToBufferS2C(SyncFrame frame, FrameSync.Network.Core.NetBuffer buffer)
		{
			int num = 4;
			int num2 = default;
			byte b = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					SyncFrameCodec.WriteToBufferS2C((SyncCmd)(frame.cmdList[num2]), (FrameSync.Network.Core.NetBuffer)(buffer));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d9;
				case 2:
					num3 = frame.cmdList.Count;
					break;
				default:
					((FrameSync.Network.Core.NetBuffer)(buffer)).WriteUInt(((uint)frame.frameId), (-1));
					num = ((frame.cmdList != null) ? 2 : 0);
					continue;
				case 1:
					b = (byte)num4;
					((FrameSync.Network.Core.NetBuffer)(buffer)).WriteByte(((b)), (-1));
					num2 = 0;
					goto IL_00d9;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 3:
					{
						if (num2 >= b)
						{
							return;
						}
						num = 5;
						continue;
					}
					IL_00d9:
					num = 3;
					continue;
				}
				num4 = num3;
				num = 1;
			}
		}

		public static void WriteToBufferS2C(SyncCmd cmd, FrameSync.Network.Core.NetBuffer buffer)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 4:
					((FrameSync.Network.Core.NetBuffer)(buffer)).WriteInt((cmd.args[num2]), (-1));
					num2 += 1;
					goto IL_0091;
				case 5:
					if (num2 < num3)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					num5 = cmd.args.Length;
					break;
				case 0:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 3:
					num3 = num4;
					((FrameSync.Network.Core.NetBuffer)(buffer)).WriteByte((((byte)num3)), (-1));
					num2 = 0;
					goto IL_0091;
				default:
					{
						((FrameSync.Network.Core.NetBuffer)(buffer)).WriteUShort((((ushort)cmd.vkey)), (-1));
						((FrameSync.Network.Core.NetBuffer)(buffer)).WriteByte((((byte)cmd.playerId)), (-1));
						num = ((cmd.args == null) ? 0 : 1);
						continue;
					}
					IL_0091:
					num = 5;
					continue;
				}
				num4 = num5;
				num = 3;
			}
		}

		public static SyncFrame[] DecodeFrames(byte[] bytes, int frameCount = 0, int scale = 1)
		{
			FrameSync.Network.Core.NetBufferReader netBufferReader = default;
			SyncFrame[] array = default;
			int num2 = default;
			SyncFrame syncFrame = default;
						goto __obf_state_1222_default;
			__obf_state_1222_default:
				netBufferReader = new FrameSync.Network.Core.NetBufferReader(bytes);
				array = new SyncFrame[frameCount];
				num2 = 0;
				goto IL_00ab;
			__obf_state_1222_3:
				array[num2] = syncFrame;
				num2 += 1;
				goto IL_00ab;
			__obf_state_1222_2:
				syncFrame = new SyncFrame();
				SyncFrameCodec.ReadFromBufferS2C((SyncFrame)(syncFrame), (FrameSync.Network.Core.NetBuffer)(netBufferReader));
				if (scale != 0)
				{
					goto __obf_state_1222_4;
				}
				goto IL_008d;
			__obf_state_1222_4:
				syncFrame.frameId *= scale;
				goto IL_008d;
			__obf_state_1222_1:
				{
					if (num2 < frameCount)
					{
						goto __obf_state_1222_2;
					}
					return array;
				}
			IL_00ab:
				goto __obf_state_1222_1;
			IL_008d:
				goto __obf_state_1222_3;


		}

		private static void MoveBuffData(byte[] buffs, int point1, int point2)
		{
						goto __obf_state_1223_default;
			__obf_state_1223_0:
				buffs[point1] = buffs[point2];
				point1 += 1;
				point2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_001a;
			__obf_state_1223_1:
				if (point2 < buffs.Length)
				{
					goto __obf_state_1223_0;
				}
				return;
			__obf_state_1223_default:
				{
					if (point1 >= point2)
					{
						return;
					}
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1223_1;


		}

		public static void ReadFromBufferS2C(SyncFrame frame, FrameSync.Network.Core.NetBuffer buffer)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 0;
					continue;
				default:
					frame.frameId = (int)((FrameSync.Network.Core.NetBuffer)(buffer)).ReadUInt();
					num3 = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
					frame.cmdList = new List<SyncCmd>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
				{
					SyncCmd syncCmd = new SyncCmd();
					SyncFrameCodec.ReadFromBufferS2C((SyncCmd)(syncCmd), (FrameSync.Network.Core.NetBuffer)(buffer));
					frame.cmdList.Add(syncCmd);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public static void ReadFromBufferS2C(SyncCmd cmd, FrameSync.Network.Core.NetBuffer buffer)
		{
			int num2 = default;
			byte b = default;
						goto __obf_state_1224_default;
			__obf_state_1224_2:
				cmd.args[num2] = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadInt();
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a5;
			__obf_state_1224_default:
				cmd.vkey = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadUShort();
				cmd.playerId = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
				b = ((FrameSync.Network.Core.NetBuffer)(buffer)).ReadByte();
				cmd.args = new int[b];
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a5;
			__obf_state_1224_1:
				{
					if (num2 == b)
					{
						return;
					}
					goto __obf_state_1224_2;
				}
			IL_00a5:
				goto __obf_state_1224_1;


		}

		public static SyncFramesCompResult CompareSyncFrame(IList<SyncFrame> list1, IList<SyncFrame> list2)
		{
			int num = 29;
			int num4 = default;
			int num7 = default;
			int num3 = default;
			int count2 = default;
			bool flag = default;
			SyncFrame syncFrame = default;
			SyncFrame syncFrame2 = default;
			int num8 = default;
			SyncFramesCompResult syncFramesCompResult = default;
			int num2 = default;
			SyncCmd syncCmd = default;
			SyncCmd syncCmd2 = default;
			bool flag2 = default;
			int count = default;
			int num9 = default;
			int num6 = default;
			while (true)
			{
				int num11;
				int num10;
				switch (num)
				{
				case 28:
					if (num4 >= num7)
					{
						goto IL_036b;
					}
					num = 8;
					continue;
				case 24:
					if (num3 >= count2)
					{
						break;
					}
					num = 22;
					continue;
				case 12:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0579;
				case 3:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (syncFrame.frameId == syncFrame2.frameId)
					{
						num = 18;
						continue;
					}
					goto IL_013e;
				case 11:
					if (num8 >= syncFrame.cmdList.Count)
					{
						goto IL_0438;
					}
					num = 5;
					continue;
				case 1:
					flag = (byte)(1) != 0;
					goto IL_036b;
				case 15:
					syncFramesCompResult.result = 1;
					syncFramesCompResult.index1 = num2;
					syncFramesCompResult.index2 = num3;
					syncFramesCompResult.frame1 = syncFrame;
					syncFramesCompResult.frame2 = syncFrame2;
					break;
				case 27:
					flag = (byte)(1) != 0;
					goto IL_036b;
				case 26:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0408;
				case 5:
					syncCmd = syncFrame.cmdList[num8];
					syncCmd2 = syncFrame2.cmdList[num8];
					if (syncCmd.playerId == syncCmd2.playerId)
					{
						num = 19;
						continue;
					}
					goto IL_00e2;
				case 30:
					num = ((syncCmd.args == null) ? 12 : 17);
					continue;
				case 2:
					num3 += 1;
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0097;
				case 6:
					num4 = 0;
					goto IL_03e4;
				case 21:
					if (syncFrame.cmdList.Count == 0)
					{
						goto IL_0174;
					}
					goto IL_02fe;
				case 20:
					num8 = 0;
					goto IL_03ab;
				default:
					syncFramesCompResult = new SyncFramesCompResult();
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					count = list1.Count;
					count2 = list2.Count;
					goto IL_0295;
				case 4:
					num8 += 1;
					goto IL_03ab;
				case 17:
					num11 = syncCmd.args.Length;
					goto IL_0579;
				case 23:
					num10 = 0;
					goto IL_0587;
				case 7:
					if (syncFrame2.cmdList.Count != 0)
					{
						goto IL_0097;
					}
					goto IL_043e;
				case 31:
					num10 = syncCmd2.args.Length;
					goto IL_0587;
				case 19:
					if (syncCmd.vkey != syncCmd2.vkey)
					{
						goto IL_00e2;
					}
					goto IL_0408;
				case 0:
					if (syncFrame2.cmdList != null)
					{
						num = 7;
						continue;
					}
					goto IL_043e;
				case 9:
					flag = (byte)(1) != 0;
					goto IL_0438;
				case 14:
					num4 += 1;
					goto IL_03e4;
				case 16:
					num7 = num9;
					num = ((syncCmd2.args != null) ? 31 : 23);
					continue;
				case 18:
					if (syncFrame.cmdList.Count != syncFrame2.cmdList.Count)
					{
						goto IL_013e;
					}
					num = 20;
					continue;
				case 22:
					syncFrame = list1[num2];
					syncFrame2 = list2[num3];
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (syncFrame.cmdList != null)
					{
						num = 21;
						continue;
					}
					goto IL_0174;
				case 25:
					if (num2 < count)
					{
						num = 24;
						continue;
					}
					break;
				case 32:
				{
					int num5 = num6;
					num = ((num7 != num5) ? 27 : 6);
					continue;
				}
				case 10:
					num2 += 1;
					flag2 = (byte)(1) != 0;
					goto IL_02fe;
				case 8:
					num = ((syncCmd.args[num4] != syncCmd2.args[num4]) ? 1 : 14);
					continue;
				case 13:
					{
						num2 += 1;
						num3 += 1;
						goto IL_0295;
					}
					IL_0408:
					num = 30;
					continue;
					IL_036b:
					if (!flag)
					{
						num = 4;
						continue;
					}
					goto IL_0438;
					IL_013e:
					num = 9;
					continue;
					IL_043e:
					num = 2;
					continue;
					IL_0587:
					num6 = num10;
					num = 32;
					continue;
					IL_03ab:
					num = 11;
					continue;
					IL_0174:
					num = 10;
					continue;
					IL_02fe:
					num = 0;
					continue;
					IL_03e4:
					num = 28;
					continue;
					IL_0097:
					if (!flag2)
					{
						num = 3;
						continue;
					}
					goto IL_0295;
					IL_0295:
					num = 25;
					continue;
					IL_0579:
					num9 = num11;
					num = 16;
					continue;
					IL_0438:
					num = (flag ? 15 : 13);
					continue;
					IL_00e2:
					num = 26;
					continue;
				}
				break;
			}
			return syncFramesCompResult;
		}
	}
}
