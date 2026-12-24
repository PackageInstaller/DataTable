namespace VGame.Battle.Function
{
	internal sealed class BattleRecordFrameSource : IBattleFrameSource
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<DungeonSyncFrame> <>9__6_0;

			internal bool <.ctor>b__6_0(DungeonSyncFrame input)
			{
				return input.duringPause;
			}
		}

		private readonly List<DungeonSyncFrame> frames;

		private readonly int lastRecordedFrame;

		private readonly SyncFrame scratch;

		private int cursor;

		private readonly List<DungeonSyncFrame> pausedBatches;

		private int nextPausedBatch;

		public BattleRecordFrameSource(List<DungeonSyncFrame> frames, int lastRecordedFrame)
		{
			int num = 0;
			BattleRecordFrameSource battleRecordFrameSource = default;
			List<DungeonSyncFrame> list = default;
			Predicate<DungeonSyncFrame> match = default;
			while (true)
			{
				BattleRecordFrameSource battleRecordFrameSource2;
				List<DungeonSyncFrame> list2;
				Predicate<DungeonSyncFrame> predicate;
				switch (num)
				{
				case 2:
					battleRecordFrameSource2 = battleRecordFrameSource;
					list2 = list;
					predicate = (<>c.<>9__6_0 = (DungeonSyncFrame input) => input.duringPause);
					goto IL_007f;
				default:
					scratch = new SyncFrame
					{
						cmdList = new List<SyncCmd>()
					};
					base..ctor();
					this.frames = frames;
					this.lastRecordedFrame = lastRecordedFrame;
					battleRecordFrameSource2 = this;
					list2 = frames;
					predicate = <>c.<>9__6_0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						battleRecordFrameSource = battleRecordFrameSource2;
						num = 2;
						break;
					}
					goto IL_007f;
				case 1:
					{
						battleRecordFrameSource.pausedBatches = list.FindAll(match);
						return;
					}
					IL_007f:
					match = predicate;
					list = list2;
					battleRecordFrameSource = battleRecordFrameSource2;
					num = 1;
					break;
				}
			}
		}

		public void ApplyPausedInputs(BattlePlayerComponent player)
		{
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (pausedBatches[nextPausedBatch].frameId != ((BattlePlayerComponent)(player)).FrameIndex)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						if (nextPausedBatch < pausedBatches.Count)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				List<DungeonSyncFrame> list = pausedBatches;
				int num2 = nextPausedBatch;
				nextPausedBatch = num2 + (1);
				SyncFrame syncFrame = BattleRecordFrameSource.Restore((DungeonSyncFrame)(list[num2]));
				BattleSessionLoop.ApplyPausedInput((BattlePlayerComponent)(player), (SyncFrame)(syncFrame));
			}
		}

		internal static void ApplyOpening(BattlePlayerComponent player, DungeonRecord record)
		{
			int num2 = default;
						goto __obf_state_76_default;
			__obf_state_76_3:
				if (num2 < record.framelst.Count)
				{
					goto __obf_state_76_0;
				}
				return;
			__obf_state_76_2:
				{
					SyncFrame syncFrame = BattleRecordFrameSource.Restore((DungeonSyncFrame)(record.framelst[num2]));
					BattleLockstepExecutor.Apply((BattlePlayerComponent)(player), (SyncFrame)(syncFrame));
					goto IL_003c;
				}
			__obf_state_76_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a5;
			__obf_state_76_0:
				if (record.framelst[num2].frameId == 0)
				{
					goto __obf_state_76_5;
				}
				return;
			__obf_state_76_5:
				if (!record.framelst[num2].duringPause)
				{
					goto __obf_state_76_2;
				}
				goto IL_003c;
			__obf_state_76_default:
				{
					num2 = 0;
					goto IL_00a5;
				}
			IL_003c:
				goto __obf_state_76_1;
			IL_00a5:
				goto __obf_state_76_3;


		}

		internal static SyncFrame Restore(DungeonSyncFrame frame)
		{
			SyncFrame syncFrame = new SyncFrame
			{
				frameId = frame.frameId,
				cmdList = new List<SyncCmd>(frame.cmdlst.Count)
			};
			BattleRecordFrameSource.Append((DungeonSyncFrame)(frame), (List<SyncCmd>)(syncFrame.cmdList));
			return syncFrame;
		}

		private static void Append(DungeonSyncFrame frame, List<SyncCmd> cmds)
		{
			switch (0)
			{
			default:
			{
				List<DungeonSyncCmd>.Enumerator enumerator = frame.cmdlst.GetEnumerator();
				try
				{
					List<SyncCmd> list2 = default;
					SyncCmd syncCmd2 = default;
					SyncCmd syncCmd4 = default;
					List<int> list3 = default;
					object args2 = default;
					SyncCmd syncCmd6 = default;
					SyncCmd syncCmd7 = default;
					List<SyncCmd> list4 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							List<SyncCmd> list;
							SyncCmd syncCmd;
							SyncCmd syncCmd3;
							object obj;
							switch (num)
							{
							case 0:
								goto end_IL_002e;
							case 1:
								list = list2;
								syncCmd = syncCmd2;
								syncCmd3 = syncCmd4;
								obj = list3.ToArray();
								break;
							default:
							{
								DungeonSyncCmd current = enumerator.Current;
								SyncCmd syncCmd5 = new SyncCmd
								{
									vkey = current.vkey,
									playerId = current.playerId,
									clientFrameId = current.clientFrameId
								};
								List<int> args = current.args;
								if (args == null)
								{
									list3 = args;
									syncCmd4 = syncCmd5;
									syncCmd2 = syncCmd5;
									list2 = cmds;
									num = 3;
								}
								else
								{
									list3 = args;
									syncCmd4 = syncCmd5;
									syncCmd2 = syncCmd5;
									list2 = cmds;
									num = 1;
								}
								continue;
							}
							case 3:
								list = list2;
								syncCmd = syncCmd2;
								syncCmd3 = syncCmd4;
								obj = null;
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								return;
							}
							args2 = obj;
							syncCmd6 = syncCmd3;
							syncCmd7 = syncCmd;
							list4 = list;
							num = 0;
							continue;
							end_IL_002e:
							break;
						}
						List<SyncCmd> list5 = list4;
						SyncCmd item = syncCmd7;
						syncCmd6.args = (int[])args2;
						list5.Add(item);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public bool TryTake(int frameIndex, out SyncFrame frame)
		{
			List<SyncCmd> cmdList = default;
						goto __obf_state_77_default;
			__obf_state_77_3:
				return (byte)(1) != 0;
			__obf_state_77_4:
				if (cmdList.Count > 0)
				{
					goto __obf_state_77_0;
				}
				goto IL_01b1;
			__obf_state_77_5:
				cursor += 1;
				goto IL_00f2;
			__obf_state_77_9:
				cursor += 1;
				goto IL_021a;
			__obf_state_77_7:
				if (frames[cursor].frameId != frameIndex)
				{
					goto IL_01e6;
				}
				goto __obf_state_77_14;
			__obf_state_77_13:
				if (cursor < frames.Count)
				{
					goto __obf_state_77_6;
				}
				goto IL_01bc;
			__obf_state_77_1:
				if (cursor < frames.Count)
				{
					goto __obf_state_77_7;
				}
				goto IL_01e6;
			__obf_state_77_6:
				if (frames[cursor].frameId < frameIndex)
				{
					goto __obf_state_77_5;
				}
				goto IL_01bc;
			__obf_state_77_12:
				cmdList = scratch.cmdList;
				cmdList.Clear();
				goto IL_021a;
			__obf_state_77_14:
				if (!frames[cursor].duringPause)
				{
					goto __obf_state_77_8;
				}
				goto IL_01f1;
			__obf_state_77_default:
				frame = null;
				if (frameIndex <= lastRecordedFrame)
				{
					if (frameIndex == 0)
					{
						goto __obf_state_77_3;
					}
					goto IL_00f2;
				}
				goto __obf_state_77_11;
			__obf_state_77_8:
				BattleRecordFrameSource.Append((DungeonSyncFrame)(frames[cursor]), (List<SyncCmd>)(cmdList));
				goto IL_01f1;
			__obf_state_77_11:
				return (byte)(0) != 0;
			__obf_state_77_0:
				scratch.frameId = frameIndex;
				frame = scratch;
				goto IL_01b1;
			__obf_state_77_2:
				{
					return (byte)(1) != 0;
				}
			IL_01b1:
				goto __obf_state_77_2;
			IL_021a:
				goto __obf_state_77_1;
			IL_01f1:
				goto __obf_state_77_9;
			IL_00f2:
				goto __obf_state_77_13;
			IL_01bc:
				goto __obf_state_77_12;
			IL_01e6:
				goto __obf_state_77_4;


		}
	}
}
