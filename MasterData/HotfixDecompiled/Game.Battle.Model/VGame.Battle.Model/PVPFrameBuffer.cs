namespace VGame.Battle.Model
{
	public class PVPFrameBuffer : IBattleFrameSource
	{
		public static bool timescaleRunning = (byte)(0) != 0;

		public static bool AUTO_ACCELERATE = (byte)(1) != 0;

		public static int FRAME_BUFFING_LIMITED = ExprUtility.Multiply((-875938825), (1760768908));

		public static int MAX_FRAME_BUFFERING_COUNT = 5;

		public static int FRAME_BUFFING_UPSPEED_ALWAYS = 8;

		public static int MAX_FRAME_RUN_PER_TICKS = 2;

		private int _frameInterval;

		private int _currentMaxFrameIndex;

		private int _currentServerFrameIndex;

		private List<SyncFrame> _frames;

		private int _latest_upspeed_frameindex;

		private const int UPSPEED_INTERVAL = 2;

		public int frameInterval => _frameInterval;

		public PVPFrameBuffer(int frameInterval)
		{
			PVPFrameBuffer.ResetParam();
			_frameInterval = frameInterval;
			_frames = new List<SyncFrame>(MAX_FRAME_BUFFERING_COUNT);
		}

		public static void ResetParam()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00dd;
			IL_00dd:
			num = 10;
			goto IL_000b;
			IL_000b:
			int num8 = default;
			int num2 = default;
			int num11 = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				int num3;
				int num9;
				int num7;
				int num10;
				int num4;
				switch (num)
				{
				case 3:
					FRAME_BUFFING_UPSPEED_ALWAYS = num8;
					num3 = 2;
					if (TraceRt.On)
					{
						num2 = num3;
						num = 9;
						continue;
					}
					goto IL_01e6;
				case 8:
					FRAME_BUFFING_LIMITED = num11;
					num9 = 5;
					if (TraceRt.On)
					{
						num6 = num9;
						num = 7;
						continue;
					}
					goto IL_01b3;
				case 5:
					num7 = TraceRt.WI((num8), (404931007));
					goto IL_01cc;
				case 4:
					num10 = TraceRt.WI((num11), (338111359));
					goto IL_019b;
				case 11:
					AUTO_ACCELERATE = (byte)num5 != 0;
					num10 = 20;
					if (TraceRt.On)
					{
						num11 = num10;
						num = 4;
						continue;
					}
					goto IL_019b;
				case 7:
					num9 = TraceRt.WI((num6), (ExprUtility.Xor((-1779255262), (-2009757637))));
					goto IL_01b3;
				case 2:
					num4 = TraceRt.WI((num5), (207826075));
					goto IL_0183;
				case 6:
					MAX_FRAME_BUFFERING_COUNT = num6;
					num7 = 8;
					if (TraceRt.On)
					{
						num8 = num7;
						num = 5;
						continue;
					}
					goto IL_01cc;
				case 10:
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						num = 2;
						continue;
					}
					goto IL_0183;
				case 9:
					num3 = TraceRt.WI((num2), (138949173));
					goto IL_01e6;
				case 0:
					{
						MAX_FRAME_RUN_PER_TICKS = num2;
						return;
					}
					IL_01e6:
					num2 = num3;
					num = 0;
					continue;
					IL_01b3:
					num6 = num9;
					num = 6;
					continue;
					IL_0183:
					num5 = num4;
					num = 11;
					continue;
					IL_019b:
					num11 = num10;
					num = 8;
					continue;
					IL_01cc:
					num8 = num7;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((381638989));
			goto IL_00dd;
		}

		public void Reset(int frameInterval = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00d4;
			IL_00d4:
			num = 3;
			goto IL_000b;
			IL_000b:
			PVPFrameBuffer pVPFrameBuffer4 = default;
			int num5 = default;
			List<SyncFrame> list = default;
			int num2 = default;
			PVPFrameBuffer pVPFrameBuffer = default;
			while (true)
			{
				List<SyncFrame> list2;
				PVPFrameBuffer pVPFrameBuffer3;
				int num4;
				PVPFrameBuffer pVPFrameBuffer2;
				int num3;
				switch (num)
				{
				case 0:
					pVPFrameBuffer4._frameInterval = num5;
					goto IL_0047;
				case 4:
					list2 = list;
					TraceRt.WS((84253479));
					goto IL_0156;
				case 1:
					pVPFrameBuffer3 = this;
					num4 = frameInterval;
					if (TraceRt.On)
					{
						num5 = num4;
						pVPFrameBuffer4 = pVPFrameBuffer3;
						num = 8;
						continue;
					}
					goto IL_013d;
				case 3:
					if (frameInterval != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 7:
					list2 = _frames;
					if (TraceRt.On)
					{
						list = list2;
						num = 4;
						continue;
					}
					goto IL_0156;
				case 8:
					pVPFrameBuffer3 = pVPFrameBuffer4;
					num4 = TraceRt.WI((num5), (ExprUtility.Add((1905625266), (-1755000489))));
					goto IL_013d;
				case 9:
					list.Clear();
					pVPFrameBuffer2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						pVPFrameBuffer = pVPFrameBuffer2;
						num = 2;
						continue;
					}
					goto IL_0171;
				case 2:
					pVPFrameBuffer2 = pVPFrameBuffer;
					num3 = TraceRt.WI((num2), (452337039));
					goto IL_0171;
				case 6:
					{
						pVPFrameBuffer._currentMaxFrameIndex = num2;
						return;
					}
					IL_0171:
					num2 = num3;
					pVPFrameBuffer = pVPFrameBuffer2;
					num = 6;
					continue;
					IL_0156:
					list = list2;
					num = 9;
					continue;
					IL_0047:
					num = 7;
					continue;
					IL_013d:
					num5 = num4;
					pVPFrameBuffer4 = pVPFrameBuffer3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((184270783), (frameInterval));
			goto IL_00d4;
		}

		public int GetCurrentServerFrameIndex()
		{
			return _currentServerFrameIndex;
		}

		public int GetMaxClientFrameIndex()
		{
			return _currentMaxFrameIndex;
		}

		public void SetMaxClientFrameIndex(int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			PVPFrameBuffer pVPFrameBuffer = default;
			while (true)
			{
				PVPFrameBuffer pVPFrameBuffer2;
				int num3;
				switch (num)
				{
				case 2:
					pVPFrameBuffer2 = this;
					num3 = value;
					if (TraceRt.On)
					{
						num2 = num3;
						pVPFrameBuffer = pVPFrameBuffer2;
						num = 3;
						continue;
					}
					goto IL_007a;
				case 3:
					pVPFrameBuffer2 = pVPFrameBuffer;
					num3 = TraceRt.WI((num2), (409069959));
					goto IL_007a;
				case 0:
					{
						pVPFrameBuffer._currentMaxFrameIndex = num2;
						return;
					}
					IL_007a:
					num2 = num3;
					pVPFrameBuffer = pVPFrameBuffer2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((21540062), (value));
			goto IL_0020;
		}

		public void InputServerFrame(SyncFrame serverFrame)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0122;
			IL_0122:
			num = 9;
			goto IL_0008;
			IL_0008:
			PVPFrameBuffer pVPFrameBuffer4 = default;
			int num6 = default;
			List<SyncFrame> list3 = default;
			SyncFrame syncFrame3 = default;
			SyncFrame syncFrame5 = default;
			int num8 = default;
			List<SyncFrame> list = default;
			SyncFrame syncFrame = default;
			PVPFrameBuffer pVPFrameBuffer2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				PVPFrameBuffer pVPFrameBuffer3;
				int num5;
				List<SyncFrame> list2;
				SyncFrame syncFrame2;
				List<SyncFrame> list4;
				SyncFrame syncFrame6;
				SyncFrame syncFrame4;
				int num7;
				PVPFrameBuffer pVPFrameBuffer;
				int num2;
				switch (num)
				{
				case 10:
					pVPFrameBuffer3 = pVPFrameBuffer4;
					num5 = TraceRt.WI((num6), (65935002));
					goto IL_01e1;
				case 0:
					list2 = list3;
					syncFrame2 = syncFrame3;
					TraceRt.WS((360757764));
					goto IL_021b;
				case 7:
					pVPFrameBuffer3 = this;
					num5 = serverFrame.frameId;
					if (TraceRt.On)
					{
						num6 = num5;
						pVPFrameBuffer4 = pVPFrameBuffer3;
						num = 10;
						continue;
					}
					goto IL_01e1;
				case 13:
					syncFrame5.frameId = num8;
					num = ((serverFrame.frameId != 0) ? 8 : 11);
					continue;
				case 1:
					list4 = list;
					syncFrame6 = syncFrame;
					TraceRt.WS((102819909));
					goto IL_0257;
				case 4:
					pVPFrameBuffer2._currentMaxFrameIndex = num4;
					list4 = _frames;
					syncFrame6 = serverFrame;
					if (TraceRt.On)
					{
						syncFrame = syncFrame6;
						list = list4;
						num = 1;
						continue;
					}
					goto IL_0257;
				case 12:
					syncFrame4 = syncFrame5;
					num7 = TraceRt.WI((num8), (534566424));
					goto IL_01fd;
				case 3:
					list3.Add(syncFrame3);
					return;
				case 9:
					if (serverFrame == null)
					{
						return;
					}
					num = 7;
					continue;
				case 14:
					pVPFrameBuffer = pVPFrameBuffer2;
					num2 = TraceRt.WI((num4), (324655468));
					goto IL_0239;
				case 2:
					pVPFrameBuffer4._currentServerFrameIndex = num6;
					num3 = serverFrame.frameId * _frameInterval;
					syncFrame4 = serverFrame;
					num7 = num3;
					if (TraceRt.On)
					{
						num8 = num7;
						syncFrame5 = syncFrame4;
						num = 12;
						continue;
					}
					goto IL_01fd;
				case 8:
					pVPFrameBuffer = this;
					num2 = ExprUtility.Add((num3), (1));
					if (TraceRt.On)
					{
						num4 = num2;
						pVPFrameBuffer2 = pVPFrameBuffer;
						num = 14;
						continue;
					}
					goto IL_0239;
				case 11:
					list2 = _frames;
					syncFrame2 = serverFrame;
					if (TraceRt.On)
					{
						syncFrame3 = syncFrame2;
						list3 = list2;
						num = 0;
						continue;
					}
					goto IL_021b;
				case 6:
					{
						list.Add(syncFrame);
						return;
					}
					IL_021b:
					syncFrame3 = syncFrame2;
					list3 = list2;
					num = 3;
					continue;
					IL_0239:
					num4 = num2;
					pVPFrameBuffer2 = pVPFrameBuffer;
					num = 4;
					continue;
					IL_01e1:
					num6 = num5;
					pVPFrameBuffer4 = pVPFrameBuffer3;
					num = 2;
					continue;
					IL_01fd:
					num8 = num7;
					syncFrame5 = syncFrame4;
					num = 13;
					continue;
					IL_0257:
					syncFrame = syncFrame6;
					list = list4;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((225562060));
			goto IL_0122;
		}

		public bool IsEmpty()
		{
			return _frames.Count == 0;
		}

		public SyncFrame GetFrameAndTick(int frameIndex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0093;
			IL_0093:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			SyncFrame result = default;
			int num3 = default;
			List<SyncFrame> list = default;
			int count = default;
			while (true)
			{
				List<SyncFrame> list2;
				int num4;
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_0088;
				case 2:
					result = _frames[num2];
					list2 = _frames;
					num4 = num2;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_0131;
				case 1:
					list2 = list;
					num4 = num3;
					TraceRt.WS((385254284));
					goto IL_0131;
				case 4:
					if (num2 < count)
					{
						num = 0;
						continue;
					}
					goto IL_0140;
				case 5:
					result = null;
					count = _frames.Count;
					num2 = 0;
					goto IL_0088;
				case 7:
					list.RemoveAt(num3);
					goto IL_0140;
				case 0:
					{
						num = ((_frames[num2].frameId == frameIndex) ? 2 : 3);
						continue;
					}
					IL_0088:
					num = 4;
					continue;
					IL_0131:
					num3 = num4;
					list = list2;
					num = 7;
					continue;
					IL_0140:
					return result;
				}
				break;
			}
			TraceRt.E1((132255537), (frameIndex));
			goto IL_0093;
		}

		public bool TryTake(int frameIndex, out SyncFrame frame)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				frame = ((PVPFrameBuffer)(this)).GetFrameAndTick((frameIndex));
				return (byte)(1) != 0;
			}
			TraceRt.E1((365503433), (frameIndex));
			goto IL_0030;
		}

		public int GetFrameCountOnEnterframe(int frameIndex)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((frameIndex < _currentMaxFrameIndex) ? 3 : 1);
					break;
				case 3:
					num2 = _currentMaxFrameIndex - frameIndex;
					if (AUTO_ACCELERATE)
					{
						num = 4;
						break;
					}
					goto IL_0073;
				case 4:
					if (num2 > FRAME_BUFFING_LIMITED)
					{
						num = 7;
						break;
					}
					goto IL_0073;
				case 2:
					return 1;
				case 5:
					if (num2 > FRAME_BUFFING_UPSPEED_ALWAYS)
					{
						num = 6;
						break;
					}
					goto IL_005b;
				case 1:
					return 0;
				case 7:
					return MAX_FRAME_BUFFERING_COUNT;
				case 6:
					{
						return MAX_FRAME_RUN_PER_TICKS;
					}
					IL_0073:
					if (AUTO_ACCELERATE)
					{
						num = 5;
						break;
					}
					goto IL_005b;
					IL_005b:
					num = 2;
					break;
				}
			}
		}
	}
}
