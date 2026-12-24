namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattlePlayerComponent))]
	public static class BattleEventTrace
	{
		public static void InitializeProtocolRuntime(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleProtocolRuntime)(((BattlePlayerComponent)(player)).Protocol)).Reset();
				return;
			}
			TraceRt.E0((60000677));
			goto IL_0029;
		}

		public static bool ConfigureReplayVerification(this BattlePlayerComponent player, BattleReplayRunOptions options)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0225;
			IL_0225:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleProtocolRuntime battleProtocolRuntime2 = default;
			BattleProtocolSettings battleProtocolSettings2 = default;
			int num3 = default;
			int num5 = default;
			BattleExecutionContext battleExecutionContext = default;
			int num6 = default;
			BattleProtocolSettings battleProtocolSettings3 = default;
			while (true)
			{
				BattleProtocolRuntime battleProtocolRuntime;
				BattleProtocolSettings battleProtocolSettings;
				int num2;
				BattleProtocolSettings battleProtocolSettings4;
				int num7;
				int num4;
				switch (num)
				{
				case 10:
					battleProtocolRuntime = battleProtocolRuntime2;
					battleProtocolSettings = battleProtocolSettings2;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((373453634), (483112827))));
					goto IL_0269;
				case 6:
					if (((BattlePlayerComponent)(player)).RoundBegin)
					{
						goto IL_00ee;
					}
					num = 5;
					continue;
				case 3:
					if (num5 != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00c2;
				case 11:
				{
					BattleExecutionContext battleExecutionContext2 = ((BattlePlayerComponent)(player)).Context;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 15;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 9;
					}
					continue;
				}
				case 8:
				{
					BattleProtocolRuntime battleProtocolRuntime3 = battleProtocolRuntime2;
					battleProtocolSettings2.WorkerThreadRequested = (byte)num3 != 0;
					battleProtocolSettings4 = battleProtocolRuntime3.Settings;
					num7 = (options.RequireWorkerThread ? 1 : 0);
					if (TraceRt.On)
					{
						num6 = num7;
						battleProtocolSettings3 = battleProtocolSettings4;
						num = 14;
						continue;
					}
					goto IL_0286;
				}
				case 0:
					if (options != null)
					{
						num = 2;
						continue;
					}
					goto IL_00ee;
				case 14:
					battleProtocolSettings4 = battleProtocolSettings3;
					num7 = TraceRt.WI((num6), (48748417));
					goto IL_0286;
				case 4:
					battleProtocolSettings3.WorkerThreadRequired = (byte)num6 != 0;
					if (options.EnableWorkerThread)
					{
						num = 7;
						continue;
					}
					goto IL_00c2;
				case 9:
					num4 = (((uint)((BattleExecutionContext)(battleExecutionContext)).EnabledLegacyServices > (uint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_02af;
				case 12:
					((BattlePlayerComponent)(player)).InitializeExecutionContextWithLegacy((BattleLegacyService)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_00c2;
				case 2:
					if (((BattlePlayerComponent)(player)).FrameIndex == 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ee;
				case 7:
					if (options.RequireNoLegacyServices)
					{
						num = 11;
						continue;
					}
					goto IL_00c2;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num4 = 1;
					goto IL_02af;
				case 5:
					battleProtocolRuntime = ((BattlePlayerComponent)(player)).Protocol;
					((BattleProtocolRuntime)(battleProtocolRuntime)).Reset();
					battleProtocolSettings = battleProtocolRuntime.Settings;
					num2 = (options.EnableWorkerThread ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						battleProtocolSettings2 = battleProtocolSettings;
						battleProtocolRuntime2 = battleProtocolRuntime;
						num = 10;
						continue;
					}
					goto IL_0269;
				case 13:
					{
						return (byte)(1) != 0;
					}
					IL_00ee:
					num = 16;
					continue;
					IL_0269:
					num3 = num2;
					battleProtocolSettings2 = battleProtocolSettings;
					battleProtocolRuntime2 = battleProtocolRuntime;
					num = 8;
					continue;
					IL_02af:
					num5 = num4;
					num = 3;
					continue;
					IL_00c2:
					num = 13;
					continue;
					IL_0286:
					num6 = num7;
					battleProtocolSettings3 = battleProtocolSettings4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((460981168));
			goto IL_0225;
		}

		public static bool TryConfigureLivePveWorker(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 9;
			goto IL_0008;
			IL_0008:
			BattleReplayRunOptions battleReplayRunOptions6 = default;
			BattleReplayRunOptions battleReplayRunOptions5 = default;
			int num4 = default;
			BattleReplayRunOptions battleReplayRunOptions12 = default;
			BattleReplayRunOptions battleReplayRunOptions14 = default;
			int num7 = default;
			int num2 = default;
			BattleReplayRunOptions battleReplayRunOptions3 = default;
			BattleReplayRunOptions battleReplayRunOptions2 = default;
			while (true)
			{
				BattleReplayRunOptions battleReplayRunOptions;
				BattleReplayRunOptions battleReplayRunOptions4;
				int num3;
				BattleReplayRunOptions battleReplayRunOptions10;
				BattleReplayRunOptions battleReplayRunOptions9;
				int num5;
				BattleReplayRunOptions battleReplayRunOptions11;
				BattleReplayRunOptions battleReplayRunOptions13;
				int num6;
				switch (num)
				{
				case 3:
					battleReplayRunOptions = battleReplayRunOptions6;
					battleReplayRunOptions4 = battleReplayRunOptions5;
					num3 = TraceRt.WI((num4), (501452323));
					goto IL_01c9;
				case 6:
					Log.Error((string)("Battle live PVE worker configuration failed."));
					return (byte)(0) != 0;
				case 1:
					battleReplayRunOptions10 = battleReplayRunOptions12;
					battleReplayRunOptions14.EnableWorkerThread = (byte)num7 != 0;
					battleReplayRunOptions9 = battleReplayRunOptions10;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						battleReplayRunOptions3 = battleReplayRunOptions9;
						battleReplayRunOptions2 = battleReplayRunOptions10;
						num = 5;
						continue;
					}
					goto IL_01a7;
				case 9:
					battleReplayRunOptions11 = new BattleReplayRunOptions();
					battleReplayRunOptions13 = battleReplayRunOptions11;
					num6 = 1;
					if (TraceRt.On)
					{
						num7 = num6;
						battleReplayRunOptions14 = battleReplayRunOptions13;
						battleReplayRunOptions12 = battleReplayRunOptions11;
						num = 4;
						continue;
					}
					goto IL_0187;
				case 5:
					battleReplayRunOptions10 = battleReplayRunOptions2;
					battleReplayRunOptions9 = battleReplayRunOptions3;
					num5 = TraceRt.WI((num2), (500276365));
					goto IL_01a7;
				case 4:
					battleReplayRunOptions11 = battleReplayRunOptions12;
					battleReplayRunOptions13 = battleReplayRunOptions14;
					num6 = TraceRt.WI((num7), (438899487));
					goto IL_0187;
				case 0:
				{
					BattleReplayRunOptions battleReplayRunOptions7 = battleReplayRunOptions6;
					battleReplayRunOptions5.RequireNoLegacyServices = (byte)num4 != 0;
					BattleReplayRunOptions battleReplayRunOptions8 = battleReplayRunOptions7;
					num = (((BattlePlayerComponent)(player)).ConfigureReplayVerification((BattleReplayRunOptions)(battleReplayRunOptions8)) ? 8 : 6);
					continue;
				}
				case 7:
					battleReplayRunOptions = battleReplayRunOptions2;
					battleReplayRunOptions3.RequireWorkerThread = (byte)num2 != 0;
					battleReplayRunOptions4 = battleReplayRunOptions;
					num3 = 1;
					if (TraceRt.On)
					{
						num4 = num3;
						battleReplayRunOptions5 = battleReplayRunOptions4;
						battleReplayRunOptions6 = battleReplayRunOptions;
						num = 3;
						continue;
					}
					goto IL_01c9;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_01c9:
					num4 = num3;
					battleReplayRunOptions5 = battleReplayRunOptions4;
					battleReplayRunOptions6 = battleReplayRunOptions;
					num = 0;
					continue;
					IL_01a7:
					num2 = num5;
					battleReplayRunOptions3 = battleReplayRunOptions9;
					battleReplayRunOptions2 = battleReplayRunOptions10;
					num = 7;
					continue;
					IL_0187:
					num7 = num6;
					battleReplayRunOptions14 = battleReplayRunOptions13;
					battleReplayRunOptions12 = battleReplayRunOptions11;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((493812577));
			goto IL_006c;
		}

		public static bool TryConfigureLivePveWorkerIfEnabled(this BattlePlayerComponent player, int seed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Info((string)("Battle live PVE worker disabled (EnablePveWorker=false); using main thread."));
					return (byte)(1) != 0;
				case 1:
					Log.Info((string)(ZString.Format((string)("[BattleWorkerDiag] configure requested={0} seed={1}"), ((BattleEntryRequest.Current.EnablePveWorker ? ((byte)1) : ((byte)0))) != 0, (seed))));
					num = (BattleEntryRequest.Current.EnablePveWorker ? 3 : 2);
					continue;
				case 3:
					return ((BattlePlayerComponent)(player)).TryConfigureLivePveWorker();
				}
				break;
			}
			TraceRt.E1((17132490), (seed));
			goto IL_004f;
		}

		public static bool TryConfigureRecordReplayWorker(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_016d;
			IL_016d:
			num = 4;
			goto IL_000b;
			IL_000b:
			BattleReplayRunOptions battleReplayRunOptions2 = default;
			BattleReplayRunOptions battleReplayRunOptions3 = default;
			int num2 = default;
			BattleReplayRunOptions battleReplayRunOptions6 = default;
			BattleReplayRunOptions battleReplayRunOptions5 = default;
			int num4 = default;
			int num6 = default;
			BattleReplayRunOptions battleReplayRunOptions10 = default;
			BattleReplayRunOptions battleReplayRunOptions8 = default;
			while (true)
			{
				BattleReplayRunOptions battleReplayRunOptions13;
				BattleReplayRunOptions battleReplayRunOptions14;
				int num7;
				BattleReplayRunOptions battleReplayRunOptions;
				BattleReplayRunOptions battleReplayRunOptions4;
				int num3;
				BattleReplayRunOptions battleReplayRunOptions7;
				BattleReplayRunOptions battleReplayRunOptions9;
				int num5;
				switch (num)
				{
				case 3:
					battleReplayRunOptions13 = battleReplayRunOptions2;
					battleReplayRunOptions14 = battleReplayRunOptions3;
					num7 = TraceRt.WI((num2), (428348521));
					goto IL_0187;
				case 4:
					battleReplayRunOptions13 = new BattleReplayRunOptions();
					battleReplayRunOptions14 = battleReplayRunOptions13;
					num7 = 1;
					if (TraceRt.On)
					{
						num2 = num7;
						battleReplayRunOptions3 = battleReplayRunOptions14;
						battleReplayRunOptions2 = battleReplayRunOptions13;
						num = 3;
						continue;
					}
					goto IL_0187;
				case 9:
					Log.Error((string)("Battle record replay worker configuration failed."));
					return (byte)(0) != 0;
				case 0:
					battleReplayRunOptions = battleReplayRunOptions6;
					battleReplayRunOptions4 = battleReplayRunOptions5;
					num3 = TraceRt.WI((num4), (222004947));
					goto IL_01a7;
				case 5:
					battleReplayRunOptions7 = battleReplayRunOptions6;
					battleReplayRunOptions5.RequireWorkerThread = (byte)num4 != 0;
					battleReplayRunOptions9 = battleReplayRunOptions7;
					num5 = 1;
					if (TraceRt.On)
					{
						num6 = num5;
						battleReplayRunOptions10 = battleReplayRunOptions9;
						battleReplayRunOptions8 = battleReplayRunOptions7;
						num = 7;
						continue;
					}
					goto IL_01c9;
				case 8:
				{
					BattleReplayRunOptions battleReplayRunOptions11 = battleReplayRunOptions8;
					battleReplayRunOptions10.RequireNoLegacyServices = (byte)num6 != 0;
					BattleReplayRunOptions battleReplayRunOptions12 = battleReplayRunOptions11;
					num = ((!((BattlePlayerComponent)(player)).ConfigureReplayVerification((BattleReplayRunOptions)(battleReplayRunOptions12))) ? 9 : 2);
					continue;
				}
				case 7:
					battleReplayRunOptions7 = battleReplayRunOptions8;
					battleReplayRunOptions9 = battleReplayRunOptions10;
					num5 = TraceRt.WI((num6), (107300101));
					goto IL_01c9;
				case 6:
					battleReplayRunOptions = battleReplayRunOptions2;
					battleReplayRunOptions3.EnableWorkerThread = (byte)num2 != 0;
					battleReplayRunOptions4 = battleReplayRunOptions;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						battleReplayRunOptions5 = battleReplayRunOptions4;
						battleReplayRunOptions6 = battleReplayRunOptions;
						num = 0;
						continue;
					}
					goto IL_01a7;
				case 2:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0187:
					num2 = num7;
					battleReplayRunOptions3 = battleReplayRunOptions14;
					battleReplayRunOptions2 = battleReplayRunOptions13;
					num = 6;
					continue;
					IL_01c9:
					num6 = num5;
					battleReplayRunOptions10 = battleReplayRunOptions9;
					battleReplayRunOptions8 = battleReplayRunOptions7;
					num = 8;
					continue;
					IL_01a7:
					num4 = num3;
					battleReplayRunOptions5 = battleReplayRunOptions4;
					battleReplayRunOptions6 = battleReplayRunOptions;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((491021096));
			goto IL_016d;
		}

		public static bool TryConfigureRecordReplayWorkerIfEnabled(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Info((string)("Battle record replay worker disabled (EnablePveWorker=false); using single-thread playback."));
					return (byte)(1) != 0;
				case 2:
					num = ((!BattleEntryRequest.Current.EnablePveWorker) ? 3 : 0);
					continue;
				case 0:
					return ((BattlePlayerComponent)(player)).TryConfigureRecordReplayWorker();
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1139959553), (1620404957))));
			goto IL_003b;
		}

		public static bool TryConfigurePvpWorkerIfEnabled(this BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00fa;
			IL_00fa:
			num = 6;
			goto IL_000b;
			IL_000b:
			BattleReplayRunOptions battleReplayRunOptions8 = default;
			BattleReplayRunOptions battleReplayRunOptions7 = default;
			int num5 = default;
			int num7 = default;
			BattleReplayRunOptions battleReplayRunOptions12 = default;
			BattleReplayRunOptions battleReplayRunOptions10 = default;
			int num2 = default;
			BattleReplayRunOptions battleReplayRunOptions = default;
			BattleReplayRunOptions battleReplayRunOptions3 = default;
			while (true)
			{
				BattleReplayRunOptions battleReplayRunOptions9;
				BattleReplayRunOptions battleReplayRunOptions11;
				int num6;
				BattleReplayRunOptions battleReplayRunOptions5;
				BattleReplayRunOptions battleReplayRunOptions6;
				int num4;
				BattleReplayRunOptions battleReplayRunOptions4;
				BattleReplayRunOptions battleReplayRunOptions2;
				int num3;
				switch (num)
				{
				case 8:
					battleReplayRunOptions9 = battleReplayRunOptions8;
					battleReplayRunOptions7.RequireWorkerThread = (byte)num5 != 0;
					battleReplayRunOptions11 = battleReplayRunOptions9;
					num6 = 1;
					if (TraceRt.On)
					{
						num7 = num6;
						battleReplayRunOptions12 = battleReplayRunOptions11;
						battleReplayRunOptions10 = battleReplayRunOptions9;
						num = 1;
						continue;
					}
					goto IL_0241;
				case 9:
					battleReplayRunOptions5 = battleReplayRunOptions8;
					battleReplayRunOptions6 = battleReplayRunOptions7;
					num4 = TraceRt.WI((num5), (521082051));
					goto IL_021f;
				case 1:
					battleReplayRunOptions9 = battleReplayRunOptions10;
					battleReplayRunOptions11 = battleReplayRunOptions12;
					num6 = TraceRt.WI((num7), (450424501));
					goto IL_0241;
				case 11:
					battleReplayRunOptions4 = new BattleReplayRunOptions();
					battleReplayRunOptions2 = battleReplayRunOptions4;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						battleReplayRunOptions = battleReplayRunOptions2;
						battleReplayRunOptions3 = battleReplayRunOptions4;
						num = 2;
						continue;
					}
					goto IL_01ff;
				case 10:
				{
					BattleReplayRunOptions battleReplayRunOptions13 = battleReplayRunOptions10;
					battleReplayRunOptions12.RequireNoLegacyServices = (byte)num7 != 0;
					BattleReplayRunOptions battleReplayRunOptions14 = battleReplayRunOptions13;
					num = ((!((BattlePlayerComponent)(player)).ConfigureReplayVerification((BattleReplayRunOptions)(battleReplayRunOptions14))) ? 4 : 7);
					continue;
				}
				case 2:
					battleReplayRunOptions4 = battleReplayRunOptions3;
					battleReplayRunOptions2 = battleReplayRunOptions;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((1772462659), (1030181075))));
					goto IL_01ff;
				case 4:
					Log.Error((string)("Battle PVP worker configuration failed."));
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					if (player != null)
					{
						num = 0;
						continue;
					}
					goto IL_00af;
				case 5:
					battleReplayRunOptions5 = battleReplayRunOptions3;
					battleReplayRunOptions.EnableWorkerThread = (byte)num2 != 0;
					battleReplayRunOptions6 = battleReplayRunOptions5;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						battleReplayRunOptions7 = battleReplayRunOptions6;
						battleReplayRunOptions8 = battleReplayRunOptions5;
						num = 9;
						continue;
					}
					goto IL_021f;
				case 0:
					if (BattleEntryRequest.Current.EnablePvpWorker)
					{
						num = 11;
						continue;
					}
					goto IL_00af;
				case 7:
					{
						Log.Info((string)(ZString.Format((string)("[BattleWorkerDiag] pvp configure seed frame={0}"), (((BattlePlayerComponent)(player)).FrameIndex))));
						return (byte)(1) != 0;
					}
					IL_01ff:
					num2 = num3;
					battleReplayRunOptions = battleReplayRunOptions2;
					battleReplayRunOptions3 = battleReplayRunOptions4;
					num = 5;
					continue;
					IL_00af:
					num = 12;
					continue;
					IL_021f:
					num5 = num4;
					battleReplayRunOptions7 = battleReplayRunOptions6;
					battleReplayRunOptions8 = battleReplayRunOptions5;
					num = 8;
					continue;
					IL_0241:
					num7 = num6;
					battleReplayRunOptions12 = battleReplayRunOptions11;
					battleReplayRunOptions10 = battleReplayRunOptions9;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((169564260));
			goto IL_00fa;
		}
	}
}
