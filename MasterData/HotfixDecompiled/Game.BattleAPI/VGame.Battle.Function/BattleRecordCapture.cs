namespace VGame.Battle.Function
{
	internal static class BattleRecordCapture
	{
		public static void InputFrameData(this BattlePlayerComponent self, List<SyncFrame> frames)
		{
			int num;
			if (frames == null)
			{
				num = 2;
				goto IL_0008;
			}
			int num2 = frames.Count;
			goto IL_009e;
			IL_009e:
			int num3 = num2;
			num = 1;
			goto IL_0008;
			IL_0008:
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BattlePlayerComponent)(self)).InputFrameData((SyncFrame)(frames[num5]), (((byte)(0))) != 0);
					num5 += 1;
					goto IL_004d;
				case 0:
					if (num5 >= num4)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					{
						num4 = num3;
						num5 = 0;
						goto IL_004d;
					}
					IL_004d:
					num = 0;
					continue;
				}
				break;
			}
			num2 = ExprUtility.Multiply((-1691519837), (0));
			goto IL_009e;
		}

		public static void InputFrameData(this BattlePlayerComponent self, SyncFrame frame, bool input = false)
		{
			if (frame == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((BattlePlayerComponent)(self)).RecordInputFrame((SyncFrame)(frame), (ExprUtility.Multiply((frame.frameId), (((PVPFrameBuffer)(((BattlePlayerComponent)(self)).FrameBuffer)).frameInterval))));
					((BattlePlayerComponent)(self)).CheckFlowSyncFrame((SyncFrame)(frame), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (((uint)frame.frameId > (uint)ExprUtility.Multiply((-1691519837), (0))) | input)
					{
						break;
					}
					return;
				case 1:
					((PVPFrameBuffer)(((BattlePlayerComponent)(self)).FrameBuffer)).InputServerFrame((SyncFrame)(frame));
					return;
				}
				num = 1;
			}
		}

		public static void RecordInputFrame(this BattlePlayerComponent self, SyncFrame frame, int logicFrameIndex)
		{
			((BattlePlayerComponent)(self)).CaptureInput((SyncFrame)(frame), (logicFrameIndex), (((byte)(0))) != 0);
		}

		public static void RecordPausedInput(this BattlePlayerComponent self, SyncFrame frame)
		{
			((BattlePlayerComponent)(self)).CaptureInput((SyncFrame)(frame), (((BattlePlayerComponent)(self)).FrameIndex), (((byte)(1))) != 0);
		}

		internal static void CaptureInput(this BattlePlayerComponent self, SyncFrame frame, int logicFrameIndex, bool duringPause)
		{
			int[] array = default;
			SyncCmd syncCmd = default;
			int num2 = default;
			SyncFrame syncFrame = default;
			object obj = default;
						goto __obf_state_39_default;
			__obf_state_39_2:
				array = null;
				if (syncCmd.args != null)
				{
					goto __obf_state_39_9;
				}
				goto IL_02a3;
			__obf_state_39_8:
				syncCmd = frame.cmdList[num2];
				if (syncCmd != null)
				{
					goto __obf_state_39_14;
				}
				goto IL_01d2;
			__obf_state_39_5:
				array = new int[syncCmd.args.Length];
				Array.Copy(syncCmd.args, array, syncCmd.args.Length);
				goto IL_02a3;
			__obf_state_39_1:
				syncFrame = new BattleRecordedInputFrame(duringPause)
				{
					frameId = logicFrameIndex,
					cmdList = new List<SyncCmd>(frame.cmdList.Count)
				};
				goto IL_0214;
			__obf_state_39_4:
				syncFrame.cmdList.Add(new SyncCmd
				{
					vkey = syncCmd.vkey,
					playerId = syncCmd.playerId,
					clientFrameId = syncCmd.clientFrameId,
					args = array
				});
				goto IL_01d2;
			__obf_state_39_15:
				if (obj != null)
				{
					goto __obf_state_39_10;
				}
				return;
			__obf_state_39_7:
				if (num2 < frame.cmdList.Count)
				{
					goto __obf_state_39_8;
				}
				if (syncFrame != null)
				{
					goto __obf_state_39_0;
				}
				return;
			__obf_state_39_9:
				if (syncCmd.args.Length != 0)
				{
					goto __obf_state_39_5;
				}
				goto IL_02a3;
			__obf_state_39_14:
				if (!BattleLockstepCommandCatalog.IsReplayInput((syncCmd.vkey)))
				{
					goto IL_01d2;
				}
				if (syncFrame == null)
				{
					goto __obf_state_39_1;
				}
				goto IL_0214;
			__obf_state_39_13:
				num2 += 1;
				goto IL_005c;
			__obf_state_39_12:
				if (((BattlePlayerComponent)(self)).ListRecordFrames == null)
				{
					return;
				}
				obj = frame?.cmdList;
				goto __obf_state_39_15;
			__obf_state_39_default:
				if (!((BattlePlayerComponent)(self)).HasEndHash)
				{
					goto __obf_state_39_3;
				}
				return;
			__obf_state_39_10:
				if (frame.cmdList.Count == 0)
				{
					return;
				}
				goto __obf_state_39_6;
			__obf_state_39_0:
				BattleRecordCapture.AppendRecordFrame((BattlePlayerComponent)(self), (SyncFrame)(syncFrame), ((duringPause ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_39_6:
				syncFrame = null;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_005c;
			__obf_state_39_3:
				{
					if (!((BattlePlayerComponent)(self)).RecordsInputs)
					{
						return;
					}
					goto __obf_state_39_12;
				}
			IL_01d2:
				goto __obf_state_39_13;
			IL_02a3:
				goto __obf_state_39_4;
			IL_005c:
				goto __obf_state_39_7;
			IL_0214:
				goto __obf_state_39_2;


		}

		private static void AppendRecordFrame(this BattlePlayerComponent self, SyncFrame recorded, bool duringPause)
		{
			int num2 = default;
			BattleRecordedInputFrame battleRecordedInputFrame = default;
						goto __obf_state_40_default;
			__obf_state_40_default:
				num2 = ((BattlePlayerComponent)(self)).ListRecordFrames.Count - ExprUtility.Xor((-2097817526), (-2097817525));
				if (!duringPause)
				{
					goto __obf_state_40_1;
				}
				goto IL_008e;
			__obf_state_40_0:
				battleRecordedInputFrame = ((BattlePlayerComponent)(self)).ListRecordFrames[num2] as BattleRecordedInputFrame;
				if (battleRecordedInputFrame != null)
				{
					goto __obf_state_40_4;
				}
				goto IL_00d9;
			__obf_state_40_2:
				((BattlePlayerComponent)(self)).ListRecordFrames.Add(recorded);
				return;
			__obf_state_40_4:
				if (((BattleRecordedInputFrame)(battleRecordedInputFrame)).DuringPause)
				{
					goto IL_008e;
				}
				goto IL_00d9;
			__obf_state_40_6:
				if (((BattlePlayerComponent)(self)).ListRecordFrames[num2].frameId == recorded.frameId)
				{
					goto __obf_state_40_0;
				}
				goto IL_008e;
			__obf_state_40_1:
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_40_6;
				}
				goto IL_008e;
			__obf_state_40_3:
				{
					SyncFrame syncFrame = ((BattlePlayerComponent)(self)).ListRecordFrames[num2];
					SyncFrame syncFrame2 = new SyncFrame
					{
						frameId = recorded.frameId,
						cmdList = new List<SyncCmd>(syncFrame.cmdList.Count + recorded.cmdList.Count)
					};
					syncFrame2.cmdList.AddRange(syncFrame.cmdList);
					syncFrame2.cmdList.AddRange(recorded.cmdList);
					((BattlePlayerComponent)(self)).ListRecordFrames[num2] = syncFrame2;
					return;
				}
			IL_00d9:
				goto __obf_state_40_3;
			IL_008e:
				goto __obf_state_40_2;


		}

		public static BattleRecordSnapshot CaptureRecordSnapshot(this BattlePlayerComponent self, int winGroup)
		{
			switch (0)
			{
			default:
			{
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				try
				{
					int num = 3;
					BattleRecordSnapshot battleRecordSnapshot5 = default;
					BattleRecordSnapshot battleRecordSnapshot7 = default;
					int num2 = default;
					BattleRecordSnapshot battleRecordSnapshot2 = default;
					BattleRecordSnapshot battleRecordSnapshot3 = default;
					int frameIndex = default;
					while (true)
					{
						BattleRecordSnapshot battleRecordSnapshot4;
						BattleRecordSnapshot battleRecordSnapshot6;
						int num3;
						switch (num)
						{
						case 0:
							battleRecordSnapshot4 = battleRecordSnapshot5;
							battleRecordSnapshot6 = battleRecordSnapshot7;
							num3 = num2;
							goto IL_00ba;
						case 1:
							battleRecordSnapshot4 = battleRecordSnapshot5;
							battleRecordSnapshot6 = battleRecordSnapshot7;
							num3 = ((BattlePlayerComponent)(self)).FrameIndex;
							goto IL_00ba;
						case 2:
							{
								BattleRecordSnapshot battleRecordSnapshot = battleRecordSnapshot2;
								battleRecordSnapshot3.frameIndex = frameIndex;
								battleRecordSnapshot.winGroup = winGroup;
								battleRecordSnapshot.hash = ((BattlePlayerComponent)(self)).RecordHash;
								battleRecordSnapshot.frames = ((BattlePlayerComponent)(self)).CopyRecordFrames((num2));
								battleRecordSnapshot.frameHashes = new List<DungeonFrameHash>(((BattlePlayerComponent)(self)).GetFrameHashes());
								return battleRecordSnapshot;
							}
							IL_00ba:
							frameIndex = num3;
							battleRecordSnapshot3 = battleRecordSnapshot6;
							battleRecordSnapshot2 = battleRecordSnapshot4;
							num = 2;
							continue;
						}
						num2 = ((BattlePlayerComponent)(self)).RecordedEndFrame;
						BattleRecordSnapshot battleRecordSnapshot8 = new BattleRecordSnapshot();
						if (num2 < ExprUtility.Multiply((-1691519837), (0)))
						{
							battleRecordSnapshot7 = battleRecordSnapshot8;
							battleRecordSnapshot5 = battleRecordSnapshot8;
							num = 1;
						}
						else
						{
							battleRecordSnapshot7 = battleRecordSnapshot8;
							battleRecordSnapshot5 = battleRecordSnapshot8;
							num = 0;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static List<SyncFrame> CopyRecordFrames(this BattlePlayerComponent self, int endFrame)
		{
			int num = 1;
			List<SyncFrame> list2 = default;
			SyncFrame current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new List<SyncFrame>(list2);
				default:
					list2 = ((BattlePlayerComponent)(self)).ListRecordFrames;
					if (list2 != null)
					{
						num = 0;
						break;
					}
					goto IL_0020;
				case 0:
					if (endFrame >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_0020;
				case 3:
					{
						List<SyncFrame> list = new List<SyncFrame>(list2.Count);
						List<SyncFrame>.Enumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										list.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (current.frameId <= endFrame)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return list;
									}
									break;
								}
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
					IL_0020:
					if (list2 != null)
					{
						num = 2;
						break;
					}
					return null;
				}
			}
		}
	}
}
