namespace VGame.Battle.Function
{
	internal sealed class BattleWorkerPump
	{
		private readonly IBattleThreadHost host;

		private readonly bool countRoundTick;

		private readonly long sessionId;

		private BattleWorkerCommand pending;

		private bool hasPending;

		private long commandSequence;

		public int NextFrame { get; private set; }

		public BattleWorkerPump(IBattleThreadHost host, int nextFrame, bool countRoundTick, long sessionId)
		{
			this.host = host;
			this.countRoundTick = countRoundTick;
			this.sessionId = sessionId;
			((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame = (nextFrame);
		}

		public int LeadRoom(BattleExecutionContext context)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleWorldChannel)(battleWorldChannel)).FramesUntilLeadLimit((((IBattleThreadHost)(host)).QueuedInputCount));
				case 1:
					return ExprUtility.Multiply((1818923289), (1456587991));
				}
				battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
				num = ((battleWorldChannel != null) ? 0 : 1);
			}
		}

		public unsafe int Submit(IBattleFrameSource source, int budget, int maxAttempts, bool roundTickWhenIdle, int? lastRecordedFrame = null)
		{
			int num = 19;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			BattleWorkerPump battleWorkerPump10 = default;
			BattleWorkerPump battleWorkerPump12 = default;
			int num15 = default;
			SyncFrame syncFrame7 = default;
			BattleWorkerPump battleWorkerPump8 = default;
			BattleWorkerPump battleWorkerPump7 = default;
			int num12 = default;
			SyncFrame syncFrame5 = default;
			int num11 = default;
			SyncFrame syncFrame2 = default;
			BattleWorkerPump battleWorkerPump4 = default;
			BattleWorkerPump battleWorkerPump6 = default;
			int num8 = default;
			SyncFrame syncFrame4 = default;
			int num10 = default;
			BattleWorkerPump battleWorkerPump = default;
			BattleWorkerPump battleWorkerPump2 = default;
			int num4 = default;
			SyncFrame syncFrame = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				BattleWorkerPump battleWorkerPump9;
				BattleWorkerPump battleWorkerPump11;
				int num14;
				SyncFrame syncFrame6;
				int num16;
				BattleWorkerPump battleWorkerPump13;
				BattleWorkerPump battleWorkerPump14;
				int num18;
				SyncFrame syncFrame9;
				int num19;
				int num20;
				switch (num)
				{
				case 5:
					num2 += 1;
					num3 += 1;
					goto IL_01d6;
				case 10:
					if (!((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref pending)))->AdvanceFrame)
					{
						num = 3;
						continue;
					}
					goto IL_01a1;
				case 13:
					flag = (byte)(1) != 0;
					goto IL_0360;
				case 3:
					if (((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame == lastRecordedFrame)
					{
						goto IL_01a1;
					}
					goto IL_027b;
				case 4:
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref pending)))->CountRoundTick)
					{
						break;
					}
					goto IL_0303;
				case 7:
					if (num2 < budget)
					{
						num = 8;
						continue;
					}
					goto IL_0114;
				case 20:
					battleWorkerPump9 = battleWorkerPump10;
					battleWorkerPump11 = battleWorkerPump12;
					num14 = num15;
					syncFrame6 = syncFrame7;
					num16 = 0;
					goto IL_044d;
				case 2:
					battleWorkerPump13 = battleWorkerPump8;
					battleWorkerPump14 = battleWorkerPump7;
					num18 = num12;
					syncFrame9 = syncFrame5;
					num19 = num11;
					num20 = (BattleLockstepExecutor.Advances((SyncFrame)(syncFrame2)) ? 1 : 0);
					goto IL_048f;
				case 1:
					if (num3 >= maxAttempts)
					{
						goto IL_0114;
					}
					num = 9;
					continue;
				case 18:
					battleWorkerPump13 = battleWorkerPump8;
					battleWorkerPump14 = battleWorkerPump7;
					num18 = num12;
					syncFrame9 = syncFrame5;
					num19 = num11;
					num20 = 0;
					goto IL_048f;
				case 17:
					if (((IBattleThreadHost)(host)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref pending))))
					{
						num = 12;
						continue;
					}
					goto IL_0114;
				case 15:
				{
					IBattleThreadHost battleThreadHost = host;
					BattleWorkerCommand battleWorkerCommand = ((VGame.Battle.Function.BattleWorkerPump)(this)).Build((((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame), (SyncFrame)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					((IBattleThreadHost)(battleThreadHost)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand)));
					break;
				}
				case 22:
					if ((countRoundTick & roundTickWhenIdle) && !flag)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
				{
					int num17 = ((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame;
					SyncFrame syncFrame8 = syncFrame2;
					if (countRoundTick)
					{
						syncFrame7 = syncFrame8;
						num15 = num17;
						battleWorkerPump12 = this;
						battleWorkerPump10 = this;
						num = 14;
					}
					else
					{
						syncFrame7 = syncFrame8;
						num15 = num17;
						battleWorkerPump12 = this;
						battleWorkerPump10 = this;
						num = 20;
					}
					continue;
				}
				case 14:
					battleWorkerPump9 = battleWorkerPump10;
					battleWorkerPump11 = battleWorkerPump12;
					num14 = num15;
					syncFrame6 = syncFrame7;
					num16 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_044d;
				case 16:
				{
					int num13 = ((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame;
					((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame = (ExprUtility.Add((num13), (1)));
					goto IL_027b;
				}
				case 0:
				{
					BattleWorkerPump battleWorkerPump3 = battleWorkerPump4;
					BattleWorkerPump battleWorkerPump5 = battleWorkerPump6;
					int num7 = num8;
					SyncFrame syncFrame3 = syncFrame4;
					int num9 = num10;
					if (((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame != lastRecordedFrame)
					{
						num11 = num9;
						syncFrame5 = syncFrame3;
						num12 = num7;
						battleWorkerPump7 = battleWorkerPump5;
						battleWorkerPump8 = battleWorkerPump3;
						num = 2;
					}
					else
					{
						num11 = num9;
						syncFrame5 = syncFrame3;
						num12 = num7;
						battleWorkerPump7 = battleWorkerPump5;
						battleWorkerPump8 = battleWorkerPump3;
						num = 18;
					}
					continue;
				}
				case 9:
					if (!hasPending)
					{
						num = 7;
						continue;
					}
					goto IL_0245;
				case 11:
					if (hasPending)
					{
						num = 4;
						continue;
					}
					goto IL_0303;
				case 8:
					if (((IBattleFrameSource)(source)).TryTake((((VGame.Battle.Function.BattleWorkerPump)(this)).NextFrame), out *(SyncFrame*)((UIntPtr)(&syncFrame2))))
					{
						num = 6;
						continue;
					}
					goto IL_0114;
				case 21:
					battleWorkerPump.pending = ((VGame.Battle.Function.BattleWorkerPump)(battleWorkerPump2)).Build((num4), (SyncFrame)(syncFrame), (((byte)num5)) != 0, (((byte)num6)) != 0);
					hasPending = (byte)(1) != 0;
					goto IL_0245;
				case 12:
					hasPending = (byte)(0) != 0;
					if (((BattleWorkerCommand*)((nint)Unsafe.AsPointer(ref pending)))->CountRoundTick)
					{
						num = 13;
						continue;
					}
					goto IL_0360;
				default:
					{
						num2 = 0;
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01d6;
					}
					IL_0114:
					num = 22;
					continue;
					IL_0245:
					num = 17;
					continue;
					IL_0303:
					num = 15;
					continue;
					IL_027b:
					num = 5;
					continue;
					IL_0360:
					num = 10;
					continue;
					IL_01d6:
					num = 1;
					continue;
					IL_01a1:
					num = 16;
					continue;
					IL_048f:
					num6 = num20;
					num5 = num19;
					syncFrame = syncFrame9;
					num4 = num18;
					battleWorkerPump2 = battleWorkerPump14;
					battleWorkerPump = battleWorkerPump13;
					num = 21;
					continue;
					IL_044d:
					num10 = num16;
					syncFrame4 = syncFrame6;
					num8 = num14;
					battleWorkerPump6 = battleWorkerPump11;
					battleWorkerPump4 = battleWorkerPump9;
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		public unsafe bool TrySubmitComplete(int frameIndex)
		{
			int num = 1;
			long sequence = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					commandSequence = sequence;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				sequence = commandSequence + (1);
				BattleWorkerCommand battleWorkerCommand = new BattleWorkerCommand(sequence, (BattleWorkerCommandKind)2, frameIndex, default, (byte)(0) != 0, sessionId, ExprUtility.Xor((-1777630766), (-9010057660333325870L)), (byte)(1) != 0);
				num = (((IBattleThreadHost)(host)).TrySubmit(in *(BattleWorkerCommand*)((UIntPtr)(&battleWorkerCommand))) ? 2 : 0);
			}
		}

		private unsafe BattleWorkerCommand Build(int frameIndex, SyncFrame frame, bool countRound, bool advance)
		{
			BattleInputCommand[] commands = VGame.Battle.Function.BattleWorkerPump.CopyCommands((SyncFrame)(frame), (frameIndex), ref *(long*)((UIntPtr)Unsafe.AsPointer(ref commandSequence)));
			return new BattleWorkerCommand(inputFrame: new BattleInputFrame(commandSequence = ExprUtility.Add((commandSequence), (1)), frameIndex, commands), sequence: commandSequence = ExprUtility.Add((commandSequence), (1)), kind: (BattleWorkerCommandKind)ExprUtility.Xor((-2097817526), (-2097817525)), frameIndex: frameIndex, advanceFrame: advance, sessionId: sessionId, externalTimeScaleRaw: ((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue, countRoundTick: countRound);
		}

		private static BattleInputCommand[] CopyCommands(SyncFrame frame, int frameIndex, ref long sequence)
		{
			object obj = frame?.cmdList;
			int num = 2;
			int[] array3 = default;
			SyncCmd syncCmd = default;
			int num2 = default;
			int count = default;
			BattleInputCommand[] array2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					array3 = null;
					if (syncCmd.args != null)
					{
						num = 6;
						break;
					}
					goto IL_00d3;
				case 7:
					if (num2 == count)
					{
						return array2;
					}
					if (num2 != 0)
					{
						num = 1;
						break;
					}
					return Array.Empty<BattleInputCommand>();
				case 5:
					if (frame.cmdList.Count != 0)
					{
						num = 9;
						break;
					}
					goto IL_00df;
				default:
					if (obj != null)
					{
						num = 5;
						break;
					}
					goto IL_00df;
				case 6:
					array3 = new int[syncCmd.args.Length];
					Array.Copy(syncCmd.args, array3, syncCmd.args.Length);
					goto IL_00d3;
				case 10:
					syncCmd = frame.cmdList[num3];
					if (syncCmd != null)
					{
						num = 0;
						break;
					}
					goto IL_0075;
				case 9:
					count = frame.cmdList.Count;
					array2 = new BattleInputCommand[count];
					num2 = 0;
					num3 = 0;
					goto IL_0080;
				case 4:
					num = ((num3 < count) ? 10 : 7);
					break;
				case 8:
					array2[num2] = new BattleInputCommand(sequence += ExprUtility.Xor((-2097817526), (-2097817525)), frameIndex, num2, syncCmd.vkey, syncCmd.playerId, syncCmd.clientFrameId, array3);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0075;
				case 3:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0080;
				case 1:
					{
						BattleInputCommand[] array = new BattleInputCommand[num2];
						Array.Copy(array2, array, num2);
						return array;
					}
					IL_00df:
					return Array.Empty<BattleInputCommand>();
					IL_00d3:
					num = 8;
					break;
					IL_0080:
					num = 4;
					break;
					IL_0075:
					num = 3;
					break;
				}
			}
		}
	}
}
