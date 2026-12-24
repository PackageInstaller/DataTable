namespace VGame.Battle.Function
{
	internal sealed class BattlePlaybackGate
	{
		private sealed class Hold : IDisposable
		{
			internal BattlePlaybackGate Owner;

			internal long Deadline;

			public void Dispose()
			{
				int num = 1;
				BattlePlaybackGate battlePlaybackGate = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						((BattlePlaybackGate)(battlePlaybackGate)).Release((BattlePlaybackGate.Hold)(this), (Stopwatch.GetTimestamp()));
						return;
					}
					BattlePlaybackGate owner = Owner;
					if (owner == null)
					{
						battlePlaybackGate = owner;
						num = 2;
					}
					else
					{
						battlePlaybackGate = owner;
						num = 0;
					}
				}
			}
		}

		private readonly BattleWorldChannel channel;

		private List<Hold> holds;

		private long holdSince;

		private long heldTicks;

		internal bool WaitingForPresentation => ((BattleWorldChannel)(channel)).BlockedBatch != null;

		internal bool Holding
		{
			get
			{
				int num = 0;
				List<Hold> list = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return list.Count > 0;
					case 2:
						return (byte)(0) != 0;
					}
					list = holds;
					num = ((list == null) ? 2 : 1);
				}
			}
		}

		internal int HoldSessions { get; private set; }

		internal int HoldTimeouts { get; private set; }

		internal long HoldMilliseconds
		{
			get
			{
				int num = 2;
				long num5 = default;
				long num2 = default;
				long num3 = default;
				while (true)
				{
					long num4;
					long num6;
					switch (num)
					{
					case 3:
						num4 = num5;
						num6 = 0;
						goto IL_0079;
					case 1:
						num4 = num5;
						num6 = ExprUtility.Subtract((Stopwatch.GetTimestamp()), (holdSince));
						goto IL_0079;
					case 0:
						{
							return ExprUtility.Multiply((num2 + num3), (1000)) / Stopwatch.Frequency;
						}
						IL_0079:
						num3 = num6;
						num2 = num4;
						num = 0;
						continue;
					}
					long num7 = heldTicks;
					if (!((BattlePlaybackGate)(this)).Holding)
					{
						num5 = num7;
						num = 3;
					}
					else
					{
						num5 = num7;
						num = 1;
					}
				}
			}
		}

		internal BattlePlaybackGate(BattleWorldChannel channel)
		{
			this.channel = channel;
		}

		internal static bool IsFrozen(BattleFrameMode mode, BattleExecutionContext context, bool externalPaused)
		{
			int num = 5;
			int num6 = default;
			int num8 = default;
			int num15 = default;
			int num17 = default;
			BattleWorldChannel battleWorldChannel = default;
			int num10 = default;
			int num12 = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				int num7;
				object obj;
				int num9;
				int num11;
				int num13;
				switch (num)
				{
				case 0:
					num5 = num6;
					num7 = num8;
					obj = null;
					goto IL_00c5;
				case 6:
					num9 = num15;
					num11 = num17;
					num13 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00e3;
				default:
				{
					bool flag = externalPaused;
					if (!((BattleExecutionContext)(context)).IsPaused)
					{
						num17 = (flag ? 1 : 0);
						num15 = (int)mode;
						num = 1;
					}
					else
					{
						num17 = (flag ? 1 : 0);
						num15 = (int)mode;
						num = 6;
					}
					break;
				}
				case 1:
				{
					int num14 = num15;
					int num16 = num17;
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num8 = num16;
						num6 = num14;
						num = 0;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num8 = num16;
						num6 = num14;
						num = 4;
					}
					break;
				}
				case 2:
					num9 = num10;
					num11 = num12;
					num13 = ((obj2 != null) ? 1 : 0);
					goto IL_00e3;
				case 4:
					num5 = num6;
					num7 = num8;
					obj = ((BattleWorldChannel)(battleWorldChannel)).BlockedBatch;
					goto IL_00c5;
				case 3:
					{
						return ((BattleFrameMode)(num2)).Frozen((((byte)num3)) != 0, (((byte)num4)) != 0);
					}
					IL_00e3:
					num4 = num13;
					num3 = num11;
					num2 = num9;
					num = 3;
					break;
					IL_00c5:
					obj2 = obj;
					num12 = num7;
					num10 = num5;
					num = 2;
					break;
				}
			}
		}

		internal static void NotifyViewPause(Scene scene, bool paused, bool pauseCamera = false)
		{
			switch ((!paused) ? 0 : 1)
			{
			default:
				((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_PauseBattle
				{
					PauseCamera = pauseCamera
				}));
				break;
			case 0:
				((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (default));
				break;
			}
		}

		internal void Block(BattleWorldEventBatch batch, IBattlePresentationBlock task)
		{
			((BattleWorldEventBatch)(batch)).Block = (IBattlePresentationBlock)(task);
			((BattleWorldChannel)(channel)).BlockedBatch = (BattleWorldEventBatch)(batch);
		}

		internal bool WaitForReplay(BattleWorldEventBatch batch, Scene scene, IBattleLogService log)
		{
			try
			{
				return 0 switch
				{
					_ => ((IBattlePresentationBlock)(((BattleWorldEventBatch)(batch)).Block)).WaitForReplay((Scene)(scene)), 
				};
			}
			catch (Exception ex)
			{
				Exception ex2 = default;
								goto __obf_state_48_default;
				__obf_state_48_default:
					ex2 = ex;
					if (log != null)
					{
						goto __obf_state_48_1;
					}
					goto IL_005e;
				__obf_state_48_1:
					((IBattleLogService)(log)).Error((string)(ZString.Concat((string)("Battle presentation wait failed: "), (Exception)(ex2))));
					goto IL_005e;
				__obf_state_48_2:
					{
						return (byte)(0) != 0;
					}
				IL_005e:
					goto __obf_state_48_2;


			}
		}

		internal void Replay(BattleWorldEventBatch batch, Scene scene, IBattleLogService log)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorldEventBatch)(batch)).Block == null)
					{
						break;
					}
					try
					{
						switch (0)
						{
						}
						((IBattlePresentationBlock)(((BattleWorldEventBatch)(batch)).Block)).BeforeReplay();
						((BattleWorldEventBatch)(batch)).Replay((Scene)(scene), (IBattleLogService)(log));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((BattlePlaybackGate)(this)).ReleaseBlock((IBattleLogService)(log));
							break;
						}
					}
				case 0:
					((BattleWorldEventBatch)(batch)).Replay((Scene)(scene), (IBattleLogService)(log));
					return;
				}
				num = 0;
			}
		}

		internal void ReleaseBlock(IBattleLogService log)
		{
			switch (0)
			{
			}
			BattleWorldEventBatch battleWorldEventBatch = ((BattleWorldChannel)(channel)).BlockedBatch;
			if (battleWorldEventBatch == null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				((IBattlePresentationBlock)(((BattleWorldEventBatch)(battleWorldEventBatch)).Block)).Release();
			}
			catch (Exception ex)
			{
				int num = 1;
				Exception ex2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						ex2 = ex;
						if (log != null)
						{
							break;
						}
						return;
					case 0:
						((IBattleLogService)(log)).Error((string)(ZString.Concat((string)("Battle presentation release failed: "), (Exception)(ex2))));
						return;
					}
					num = 0;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((BattleWorldEventBatch)(battleWorldEventBatch)).Block = (IBattlePresentationBlock)(null);
					((BattleWorldChannel)(channel)).BlockedBatch = (BattleWorldEventBatch)(null);
					break;
				}
			}
		}

		internal IDisposable HoldPresentation(int timeoutMilliseconds)
		{
			int num = 1;
			long num3 = default;
			Hold hold = default;
			List<Hold> list = default;
			while (true)
			{
				List<Hold> list2;
				switch (num)
				{
				case 2:
					holdSince = num3;
					goto IL_007d;
				case 3:
					hold = new Hold
					{
						Owner = this,
						Deadline = num3 + timeoutMilliseconds * Stopwatch.Frequency / ExprUtility.Multiply((654786763), (-1431824712))
					};
					list2 = holds;
					if (list2 == null)
					{
						list = list2;
						num = 4;
						break;
					}
					goto IL_00c9;
				case 4:
					list2 = (holds = new List<Hold>(2));
					goto IL_00c9;
				default:
					num3 = Stopwatch.GetTimestamp();
					if (!((BattlePlaybackGate)(this)).Holding)
					{
						num = 2;
						break;
					}
					goto IL_007d;
				case 0:
					{
						list.Add(hold);
						int num2 = ((BattlePlaybackGate)(this)).HoldSessions;
						((BattlePlaybackGate)(this)).HoldSessions = (num2 + (1));
						return hold;
					}
					IL_007d:
					num = 3;
					break;
					IL_00c9:
					list = list2;
					num = 0;
					break;
				}
			}
		}

		private void Release(Hold hold, long now)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					hold.Owner = null;
					holds.Remove(hold);
					if (!((BattlePlaybackGate)(this)).Holding)
					{
						break;
					}
					return;
				case 1:
					heldTicks += now - holdSince;
					return;
				}
				num = 1;
			}
		}

		internal void ExpireHolds(long now, IBattleLogService log)
		{
			Hold hold = default;
			int num2 = default;
						goto __obf_state_49_default;
			__obf_state_49_2:
				hold = holds[num2];
				if (now >= hold.Deadline)
				{
					goto __obf_state_49_0;
				}
				goto IL_00db;
			__obf_state_49_default:
				if (!((BattlePlaybackGate)(this)).Holding)
				{
					return;
				}
				goto __obf_state_49_5;
			__obf_state_49_5:
				num2 = holds.Count - ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_007b;
			__obf_state_49_6:
				((IBattleLogService)(log)).Warning((string)(ZString.Concat((string)("[PresentationLead] hold timed out. timeouts="), (((BattlePlaybackGate)(this)).HoldTimeouts))));
				goto IL_00db;
			__obf_state_49_1:
				if (num2 >= 0)
				{
					goto __obf_state_49_2;
				}
				return;
			__obf_state_49_0:
				{
					((BattlePlaybackGate)(this)).Release((BattlePlaybackGate.Hold)(hold), (now));
					int num3 = ((BattlePlaybackGate)(this)).HoldTimeouts;
					((BattlePlaybackGate)(this)).HoldTimeouts = (num3 + (1));
					if (log != null)
					{
						goto __obf_state_49_6;
					}
					goto IL_00db;
				}
			__obf_state_49_4:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_007b;
				}
			IL_00db:
				goto __obf_state_49_4;
			IL_007b:
				goto __obf_state_49_1;


		}

		internal void ResetHolds()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (holds != null)
					{
						num = 1;
						break;
					}
					goto IL_00c3;
				case 1:
					{
						List<Hold>.Enumerator enumerator = holds.GetEnumerator();
						try
						{
							while (true)
							{
								IL_007b:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0047;
									}
									enumerator.Current.Owner = null;
									goto IL_007b;
									continue;
									end_IL_0047:
									break;
								}
								break;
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
						num = 1;
						goto IL_00b3;
					}
					IL_00c3:
					num = 0;
					goto IL_00b3;
					IL_00b3:
					switch (num)
					{
					case 0:
						heldTicks = 0;
						((BattlePlaybackGate)(this)).HoldSessions = (0);
						((BattlePlaybackGate)(this)).HoldTimeouts = (0);
						return;
					}
					holds.Clear();
					goto IL_00c3;
				}
			}
		}
	}
}
