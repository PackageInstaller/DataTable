namespace VGame.Battle.Function
{
	public sealed class BattleRecordedInputFrame : SyncFrame
	{
		public bool DuringPause { get; }

		internal BattleRecordedInputFrame(bool duringPause)
		{
			DuringPause = duringPause;
		}

		public static DungeonSyncFrame ToRecord(SyncFrame frame)
		{
			int num = 2;
			BattleRecordedInputFrame battleRecordedInputFrame = default;
			DungeonSyncFrame dungeonSyncFrame8 = default;
			DungeonSyncFrame dungeonSyncFrame6 = default;
			DungeonSyncFrame dungeonSyncFrame2 = default;
			DungeonSyncFrame dungeonSyncFrame3 = default;
			int duringPause = default;
			DungeonSyncCmd dungeonSyncCmd = default;
			SyncCmd current = default;
			while (true)
			{
				DungeonSyncFrame dungeonSyncFrame5;
				DungeonSyncFrame dungeonSyncFrame7;
				int num2;
				switch (num)
				{
				default:
				{
					DungeonSyncFrame dungeonSyncFrame9 = new DungeonSyncFrame
					{
						frameId = frame.frameId
					};
					battleRecordedInputFrame = frame as BattleRecordedInputFrame;
					if (battleRecordedInputFrame != null)
					{
						dungeonSyncFrame8 = dungeonSyncFrame9;
						dungeonSyncFrame6 = dungeonSyncFrame9;
						num = 1;
					}
					else
					{
						dungeonSyncFrame8 = dungeonSyncFrame9;
						dungeonSyncFrame6 = dungeonSyncFrame9;
						num = 3;
					}
					break;
				}
				case 3:
					dungeonSyncFrame5 = dungeonSyncFrame6;
					dungeonSyncFrame7 = dungeonSyncFrame8;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008f;
				case 1:
					dungeonSyncFrame5 = dungeonSyncFrame6;
					dungeonSyncFrame7 = dungeonSyncFrame8;
					num2 = (((BattleRecordedInputFrame)(battleRecordedInputFrame)).DuringPause ? 1 : 0);
					goto IL_008f;
				case 0:
					{
						DungeonSyncFrame dungeonSyncFrame = dungeonSyncFrame2;
						dungeonSyncFrame3.duringPause = (byte)duringPause != 0;
						DungeonSyncFrame dungeonSyncFrame4 = dungeonSyncFrame;
						List<SyncCmd>.Enumerator enumerator = frame.cmdList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return dungeonSyncFrame4;
									case 1:
										dungeonSyncCmd.args.AddRange(current.args);
										break;
									default:
										current = enumerator.Current;
										dungeonSyncCmd = new DungeonSyncCmd
										{
											vkey = current.vkey,
											playerId = current.playerId,
											clientFrameId = current.clientFrameId
										};
										if (current.args != null)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										goto end_IL_00c2;
									}
									num = 0;
									continue;
									end_IL_00c2:
									break;
								}
								dungeonSyncFrame4.cmdlst.Add(dungeonSyncCmd);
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
					IL_008f:
					duringPause = num2;
					dungeonSyncFrame3 = dungeonSyncFrame7;
					dungeonSyncFrame2 = dungeonSyncFrame5;
					num = 0;
					break;
				}
			}
		}
	}
}
