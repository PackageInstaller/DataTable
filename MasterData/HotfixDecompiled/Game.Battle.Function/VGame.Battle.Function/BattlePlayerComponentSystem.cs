namespace VGame.Battle.Function
{
	[LogTrackIgnore]
	[FriendOf(typeof(BattlePlayerComponent))]
	public static class BattlePlayerComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BattlePlayerComponent_int_AwakeSystem : AwakeSystem<BattlePlayerComponent, int>
		{
			protected override void Awake(BattlePlayerComponent self, int frameInterval)
			{
				BattlePlayerComponentSystem.Awake((BattlePlayerComponent)(self), (frameInterval));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BattlePlayerComponent_DestroySystem : DestroySystem<BattlePlayerComponent>
		{
			protected override void Destroy(BattlePlayerComponent self)
			{
				BattlePlayerComponentSystem.Destroy((BattlePlayerComponent)(self));
			}
		}

		private const int FrameHashInterval = 30;

		[EntitySystem]
		private static void Awake(this BattlePlayerComponent self, int frameInterval)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_023d;
			IL_023d:
			num = 6;
			goto IL_000b;
			IL_000b:
			BattlePlayerComponent battlePlayerComponent7 = default;
			BattleStateComponent battleStateComponent2 = default;
			BattlePlayerComponent battlePlayerComponent8 = default;
			BattleScriptComponent battleScriptComponent = default;
			BattlePlayerComponent battlePlayerComponent5 = default;
			PVPFrameBuffer pVPFrameBuffer = default;
			BattlePlayerComponent battlePlayerComponent4 = default;
			WorldComponent worldComponent2 = default;
			BattlePlayerComponent battlePlayerComponent10 = default;
			VKeyProcessorComponent vKeyProcessorComponent2 = default;
			BattleLockstepAdapter battleLockstepAdapter = default;
			BattlePlayerComponent battlePlayerComponent = default;
			BattlePlayerComponent battlePlayerComponent12 = default;
			int num2 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent6;
				BattleStateComponent battleStateComponent;
				BattlePlayerComponent battlePlayerComponent13;
				BattleScriptComponent battleScriptComponent2;
				BattlePlayerComponent battlePlayerComponent11;
				PVPFrameBuffer pVPFrameBuffer2;
				BattlePlayerComponent battlePlayerComponent2;
				BattleLockstepAdapter battleLockstepAdapter2;
				BattlePlayerComponent battlePlayerComponent14;
				int num3;
				BattlePlayerComponent battlePlayerComponent9;
				VKeyProcessorComponent vKeyProcessorComponent;
				BattlePlayerComponent battlePlayerComponent3;
				WorldComponent worldComponent;
				switch (num)
				{
				case 1:
					battlePlayerComponent6 = battlePlayerComponent7;
					battleStateComponent = battleStateComponent2;
					TraceRt.WO((battleStateComponent), (104117740));
					goto IL_02b5;
				case 2:
					battlePlayerComponent13 = battlePlayerComponent8;
					battleScriptComponent2 = battleScriptComponent;
					TraceRt.WO((battleScriptComponent2), (85089827));
					goto IL_02f1;
				case 11:
					battlePlayerComponent11 = battlePlayerComponent5;
					pVPFrameBuffer2 = pVPFrameBuffer;
					TraceRt.WO((pVPFrameBuffer2), (208843018));
					goto IL_0298;
				case 7:
					battlePlayerComponent4.worldComp = worldComponent2;
					battlePlayerComponent13 = self;
					battleScriptComponent2 = ((Entity)(((Entity)(self)).Parent)).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent = battleScriptComponent2;
						battlePlayerComponent8 = battlePlayerComponent13;
						num = 2;
						continue;
					}
					goto IL_02f1;
				case 5:
					battlePlayerComponent10.vkeyProcessorComp = vKeyProcessorComponent2;
					battlePlayerComponent2 = self;
					battleLockstepAdapter2 = new BattleLockstepAdapter(self);
					if (TraceRt.On)
					{
						battleLockstepAdapter = battleLockstepAdapter2;
						battlePlayerComponent = battlePlayerComponent2;
						num = 14;
						continue;
					}
					goto IL_032d;
				case 4:
					battlePlayerComponent14 = battlePlayerComponent12;
					num3 = TraceRt.WI((num2), (300432222));
					goto IL_027d;
				case 8:
					battlePlayerComponent9 = battlePlayerComponent10;
					vKeyProcessorComponent = vKeyProcessorComponent2;
					TraceRt.WO((vKeyProcessorComponent), (178651966));
					goto IL_030f;
				case 6:
					((BattlePlayerComponent)(self)).LogicWriteDigest = (BattleLogicWriteDigest)(null);
					battlePlayerComponent14 = self;
					num3 = frameInterval;
					if (TraceRt.On)
					{
						num2 = num3;
						battlePlayerComponent12 = battlePlayerComponent14;
						num = 4;
						continue;
					}
					goto IL_027d;
				case 15:
					battlePlayerComponent12.frameInterval = num2;
					battlePlayerComponent11 = self;
					pVPFrameBuffer2 = new PVPFrameBuffer(self.frameInterval);
					if (TraceRt.On)
					{
						pVPFrameBuffer = pVPFrameBuffer2;
						battlePlayerComponent5 = battlePlayerComponent11;
						num = 11;
						continue;
					}
					goto IL_0298;
				case 0:
					battlePlayerComponent7.battleStateComp = battleStateComponent2;
					battlePlayerComponent3 = self;
					worldComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<WorldComponent>();
					if (TraceRt.On)
					{
						worldComponent2 = worldComponent;
						battlePlayerComponent4 = battlePlayerComponent3;
						num = 13;
						continue;
					}
					goto IL_02d3;
				case 12:
					battlePlayerComponent8.battleScriptComp = battleScriptComponent;
					battlePlayerComponent9 = self;
					vKeyProcessorComponent = ((Entity)(self)).AddComponent<VKeyProcessorComponent>((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						vKeyProcessorComponent2 = vKeyProcessorComponent;
						battlePlayerComponent10 = battlePlayerComponent9;
						num = 8;
						continue;
					}
					goto IL_030f;
				case 9:
					battlePlayerComponent5.frameBuffer = pVPFrameBuffer;
					battlePlayerComponent6 = self;
					battleStateComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleStateComponent>();
					if (TraceRt.On)
					{
						battleStateComponent2 = battleStateComponent;
						battlePlayerComponent7 = battlePlayerComponent6;
						num = 1;
						continue;
					}
					goto IL_02b5;
				case 13:
					battlePlayerComponent3 = battlePlayerComponent4;
					worldComponent = worldComponent2;
					TraceRt.WO((worldComponent), (127469000));
					goto IL_02d3;
				case 14:
					battlePlayerComponent2 = battlePlayerComponent;
					battleLockstepAdapter2 = battleLockstepAdapter;
					TraceRt.WO((battleLockstepAdapter2), (ExprUtility.Xor((-1482577672), (-1538120409))));
					goto IL_032d;
				case 10:
					{
						battlePlayerComponent.lockstepAdapter = battleLockstepAdapter;
						((BattlePlayerComponent)(self)).InitializeProtocolRuntime();
						((BattlePlayerComponent)(self)).InitializeExecutionContext();
						return;
					}
					IL_02b5:
					battleStateComponent2 = battleStateComponent;
					battlePlayerComponent7 = battlePlayerComponent6;
					num = 0;
					continue;
					IL_0298:
					pVPFrameBuffer = pVPFrameBuffer2;
					battlePlayerComponent5 = battlePlayerComponent11;
					num = 9;
					continue;
					IL_02d3:
					worldComponent2 = worldComponent;
					battlePlayerComponent4 = battlePlayerComponent3;
					num = 7;
					continue;
					IL_02f1:
					battleScriptComponent = battleScriptComponent2;
					battlePlayerComponent8 = battlePlayerComponent13;
					num = 12;
					continue;
					IL_030f:
					vKeyProcessorComponent2 = vKeyProcessorComponent;
					battlePlayerComponent10 = battlePlayerComponent9;
					num = 5;
					continue;
					IL_027d:
					num2 = num3;
					battlePlayerComponent12 = battlePlayerComponent14;
					num = 15;
					continue;
					IL_032d:
					battleLockstepAdapter = battleLockstepAdapter2;
					battlePlayerComponent = battlePlayerComponent2;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E1((359604679), (frameInterval));
			goto IL_023d;
		}

		[EntitySystem]
		private static void Destroy(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00b2;
			IL_00b2:
			num = 7;
			goto IL_000b;
			IL_000b:
			BattlePlayerComponent battlePlayerComponent = default;
			object obj = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent2;
				object obj2;
				switch (num)
				{
				case 5:
					battlePlayerComponent2 = battlePlayerComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Xor((-263581617), (-271610237))));
					goto IL_013e;
				case 3:
					num = 6;
					continue;
				case 2:
					Log.Error((string)("BattlePlayerComponent context disposal skipped because a battle worker is still running."));
					return;
				case 7:
					num = (((IBattleSessionHost)(BattleThreadHostGate.Session)).TryStopBeforeSceneDispose((Scene)(((Entity)(self)).Parent as Scene)) ? 0 : 2);
					continue;
				case 6:
					battlePlayerComponent2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						battlePlayerComponent = battlePlayerComponent2;
						num = 5;
						continue;
					}
					goto IL_013e;
				case 0:
				{
					FrameSyncDebug.ReleaseRecording((self));
					BattleExecutionContext executionContext = self.ExecutionContext;
					if (executionContext == null)
					{
						battleExecutionContext = executionContext;
						num = 3;
					}
					else
					{
						battleExecutionContext = executionContext;
						num = 1;
					}
					continue;
				}
				case 1:
					((BattleExecutionContext)(battleExecutionContext)).Dispose();
					goto case 3;
				case 4:
					{
						battlePlayerComponent.ExecutionContext = (BattleExecutionContext)obj;
						return;
					}
					IL_013e:
					obj = obj2;
					battlePlayerComponent = battlePlayerComponent2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((344180725));
			goto IL_00b2;
		}

		public static IBattleLockstepAdapter EnsureLockstepAdapter(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00a2;
			IL_00a2:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleLockstepAdapter battleLockstepAdapter2 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent;
				BattleLockstepAdapter battleLockstepAdapter;
				switch (num)
				{
				case 2:
					battlePlayerComponent = self;
					battleLockstepAdapter = new BattleLockstepAdapter(self);
					if (TraceRt.On)
					{
						battleLockstepAdapter2 = battleLockstepAdapter;
						battlePlayerComponent2 = battlePlayerComponent;
						num = 0;
						continue;
					}
					goto IL_00c5;
				case 3:
					if (self.lockstepAdapter == null)
					{
						num = 2;
						continue;
					}
					goto IL_00ad;
				case 5:
					battlePlayerComponent2.lockstepAdapter = battleLockstepAdapter2;
					goto IL_00ad;
				case 0:
					battlePlayerComponent = battlePlayerComponent2;
					battleLockstepAdapter = battleLockstepAdapter2;
					TraceRt.WO((battleLockstepAdapter), (ExprUtility.Add((-1320405927), (1825013581))));
					goto IL_00c5;
				case 4:
					{
						return self.lockstepAdapter;
					}
					IL_00c5:
					battleLockstepAdapter2 = battleLockstepAdapter;
					battlePlayerComponent2 = battlePlayerComponent;
					num = 5;
					continue;
					IL_00ad:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((135533336));
			goto IL_00a2;
		}

		public static void Reset(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_04ef;
			IL_04ef:
			num = 18;
			goto IL_000b;
			IL_000b:
			BattlePlayerComponent battlePlayerComponent10 = default;
			int num11 = default;
			BattlePlayerComponent battlePlayerComponent7 = default;
			int num8 = default;
			BattlePlayerComponent battlePlayerComponent15 = default;
			int num16 = default;
			int num18 = default;
			BattlePlayerComponent battlePlayerComponent19 = default;
			HashSet<int> hashSet4 = default;
			BattlePlayerComponent battlePlayerComponent13 = default;
			int num14 = default;
			BattlePlayerComponent battlePlayerComponent9 = default;
			long num10 = default;
			int num2 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			HashSet<int> hashSet2 = default;
			BattlePlayerComponent battlePlayerComponent17 = default;
			PVPFrameBuffer pVPFrameBuffer2 = default;
			BattlePlayerComponent battlePlayerComponent4 = default;
			int num5 = default;
			BattlePlayerComponent battlePlayerComponent3 = default;
			int num4 = default;
			List<SyncFrame> list2 = default;
			List<DungeonFrameHash> list4 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent20;
				int num19;
				BattlePlayerComponent battlePlayerComponent18;
				int num17;
				HashSet<int> hashSet3;
				BattlePlayerComponent battlePlayerComponent12;
				int num13;
				BattlePlayerComponent battlePlayerComponent8;
				long num9;
				BattlePlayerComponent battlePlayerComponent5;
				int num6;
				HashSet<int> hashSet;
				BattlePlayerComponent battlePlayerComponent14;
				int num15;
				BattlePlayerComponent battlePlayerComponent11;
				int num12;
				BattlePlayerComponent battlePlayerComponent16;
				PVPFrameBuffer pVPFrameBuffer;
				List<SyncFrame> list;
				BattlePlayerComponent battlePlayerComponent2;
				int num3;
				List<DungeonFrameHash> list3;
				BattlePlayerComponent battlePlayerComponent6;
				int num7;
				switch (num)
				{
				case 14:
					battlePlayerComponent20 = battlePlayerComponent10;
					num19 = TraceRt.WI((num11), (47497613));
					goto IL_0522;
				case 7:
					battlePlayerComponent7.frameIndex = num8;
					battlePlayerComponent20 = self;
					num19 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num11 = num19;
						battlePlayerComponent10 = battlePlayerComponent20;
						num = 14;
						continue;
					}
					goto IL_0522;
				case 12:
					battlePlayerComponent15.tacticChangeIndex = num16;
					battlePlayerComponent18 = self;
					num17 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num18 = num17;
						battlePlayerComponent19 = battlePlayerComponent18;
						num = 26;
						continue;
					}
					goto IL_065b;
				case 27:
					hashSet3 = hashSet4;
					TraceRt.WS((147184717));
					goto IL_055b;
				case 20:
					battlePlayerComponent12 = battlePlayerComponent13;
					num13 = TraceRt.WI((num14), (362863909));
					goto IL_0591;
				case 1:
					battlePlayerComponent8 = battlePlayerComponent9;
					num9 = TraceRt.WL((num10), (172006130));
					goto IL_0601;
				case 28:
					battlePlayerComponent19.tacticTimeoutIndex = num18;
					battlePlayerComponent5 = self;
					num6 = 0;
					if (TraceRt.On)
					{
						num2 = num6;
						battlePlayerComponent = battlePlayerComponent5;
						num = 19;
						continue;
					}
					goto IL_0679;
				case 26:
					battlePlayerComponent18 = battlePlayerComponent19;
					num17 = TraceRt.WI((num18), (131938468));
					goto IL_065b;
				case 24:
					((HashSet<int>)(hashSet2)).Clear();
					battlePlayerComponent12 = self;
					num13 = 0;
					if (TraceRt.On)
					{
						num14 = num13;
						battlePlayerComponent13 = battlePlayerComponent12;
						num = 20;
						continue;
					}
					goto IL_0591;
				case 29:
					((HashSet<int>)(hashSet4)).Clear();
					((BattlePlayerComponent)(self)).SendOpEnd = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((BattlePlayerComponent)(self)).OpEnd = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					hashSet = ((BattlePlayerComponent)(self)).PlayerSet;
					if (TraceRt.On)
					{
						hashSet2 = hashSet;
						num = 2;
						continue;
					}
					goto IL_0575;
				case 22:
					battlePlayerComponent17.frameBuffer = pVPFrameBuffer2;
					battlePlayerComponent14 = self;
					num15 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num16 = num15;
						battlePlayerComponent15 = battlePlayerComponent14;
						num = 8;
						continue;
					}
					goto IL_063d;
				case 25:
					battlePlayerComponent11 = battlePlayerComponent4;
					num12 = TraceRt.WI((num5), (44166171));
					goto IL_053f;
				case 21:
					battlePlayerComponent16 = battlePlayerComponent17;
					pVPFrameBuffer = pVPFrameBuffer2;
					TraceRt.WO((pVPFrameBuffer), (375339128));
					goto IL_061f;
				case 23:
					battlePlayerComponent3.enableRecordFrames = (byte)num4 != 0;
					list = self.listRecordFrames;
					if (TraceRt.On)
					{
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_05cb;
				case 19:
					battlePlayerComponent5 = battlePlayerComponent;
					num6 = TraceRt.WI((num2), (10765830));
					goto IL_0679;
				case 9:
					battlePlayerComponent13.enableUploadRecord = (byte)num14 != 0;
					battlePlayerComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						battlePlayerComponent3 = battlePlayerComponent2;
						num = 5;
						continue;
					}
					goto IL_05af;
				case 6:
					battlePlayerComponent9.endHash = (ulong)num10;
					battlePlayerComponent16 = self;
					pVPFrameBuffer = new PVPFrameBuffer(self.frameInterval);
					if (TraceRt.On)
					{
						pVPFrameBuffer2 = pVPFrameBuffer;
						battlePlayerComponent17 = battlePlayerComponent16;
						num = 21;
						continue;
					}
					goto IL_061f;
				case 10:
					list2.Clear();
					list3 = self.frameHashes;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 0;
						continue;
					}
					goto IL_05e5;
				case 8:
					battlePlayerComponent14 = battlePlayerComponent15;
					num15 = TraceRt.WI((num16), (449323992));
					goto IL_063d;
				case 13:
					list4.Clear();
					((BattlePlayerComponent)(self)).LogicWriteDigest = (BattleLogicWriteDigest)(null);
					battlePlayerComponent8 = self;
					num9 = 0;
					if (TraceRt.On)
					{
						num10 = num9;
						battlePlayerComponent9 = battlePlayerComponent8;
						num = 1;
						continue;
					}
					goto IL_0601;
				case 4:
					battlePlayerComponent6 = battlePlayerComponent7;
					num7 = TraceRt.WI((num8), (166480266));
					goto IL_0507;
				case 16:
					battlePlayerComponent10.roundBattleTick = num11;
					((BattlePlayerComponent)(self)).winGroup = (-1);
					battlePlayerComponent11 = self;
					num12 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num5 = num12;
						battlePlayerComponent4 = battlePlayerComponent11;
						num = 25;
						continue;
					}
					goto IL_053f;
				case 18:
					FrameSyncDebug.ReleaseRecording((self));
					((BattlePlayerComponent)(self)).DisposeExecutionContext();
					battlePlayerComponent6 = self;
					num7 = 0;
					if (TraceRt.On)
					{
						num8 = num7;
						battlePlayerComponent7 = battlePlayerComponent6;
						num = 4;
						continue;
					}
					goto IL_0507;
				case 0:
					list3 = list4;
					TraceRt.WS((ExprUtility.Xor((552603561), (976003391))));
					goto IL_05e5;
				case 11:
					battlePlayerComponent4.roundBegin = (byte)num5 != 0;
					((BattlePlayerComponent)(self)).IsRoundBegin = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((BattlePlayerComponent)(self)).LoadingFinish = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					hashSet3 = ((BattlePlayerComponent)(self)).LoadingPlayerSet;
					if (TraceRt.On)
					{
						hashSet4 = hashSet3;
						num = 27;
						continue;
					}
					goto IL_055b;
				case 3:
					list = list2;
					TraceRt.WS((310885607));
					goto IL_05cb;
				case 2:
					hashSet = hashSet2;
					TraceRt.WS((460528208));
					goto IL_0575;
				case 5:
					battlePlayerComponent2 = battlePlayerComponent3;
					num3 = TraceRt.WI((num4), (26537431));
					goto IL_05af;
				case 15:
					{
						battlePlayerComponent.controlBegin = (byte)num2 != 0;
						((BattlePlayerComponent)(self)).InitializeProtocolRuntime();
						((BattlePlayerComponent)(self)).InitializeExecutionContext();
						return;
					}
					IL_0679:
					num2 = num6;
					battlePlayerComponent = battlePlayerComponent5;
					num = 15;
					continue;
					IL_0601:
					num10 = num9;
					battlePlayerComponent9 = battlePlayerComponent8;
					num = 6;
					continue;
					IL_0507:
					num8 = num7;
					battlePlayerComponent7 = battlePlayerComponent6;
					num = 7;
					continue;
					IL_0591:
					num14 = num13;
					battlePlayerComponent13 = battlePlayerComponent12;
					num = 9;
					continue;
					IL_05e5:
					list4 = list3;
					num = 13;
					continue;
					IL_055b:
					hashSet4 = hashSet3;
					num = 29;
					continue;
					IL_05af:
					num4 = num3;
					battlePlayerComponent3 = battlePlayerComponent2;
					num = 23;
					continue;
					IL_05cb:
					list2 = list;
					num = 10;
					continue;
					IL_061f:
					pVPFrameBuffer2 = pVPFrameBuffer;
					battlePlayerComponent17 = battlePlayerComponent16;
					num = 22;
					continue;
					IL_053f:
					num5 = num12;
					battlePlayerComponent4 = battlePlayerComponent11;
					num = 11;
					continue;
					IL_063d:
					num16 = num15;
					battlePlayerComponent15 = battlePlayerComponent14;
					num = 12;
					continue;
					IL_065b:
					num18 = num17;
					battlePlayerComponent19 = battlePlayerComponent18;
					num = 28;
					continue;
					IL_0575:
					hashSet2 = hashSet;
					num = 24;
					continue;
					IL_0522:
					num11 = num19;
					battlePlayerComponent10 = battlePlayerComponent20;
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((490138580));
			goto IL_04ef;
		}

		public static void EnterFrame(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0084;
			IL_0084:
			num = 4;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent = default;
			int num2 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent2;
				int num3;
				switch (num)
				{
				case 4:
					if (!self.controlBegin)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					battlePlayerComponent2 = battlePlayerComponent;
					num3 = TraceRt.WI((num2), (51516924));
					goto IL_00b3;
				case 3:
					battlePlayerComponent2 = self;
					num3 = battlePlayerComponent2.roundBattleTick + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 1:
					{
						battlePlayerComponent.roundBattleTick = num2;
						return;
					}
					IL_00b3:
					num2 = num3;
					battlePlayerComponent = battlePlayerComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((44858894));
			goto IL_0084;
		}

		public static void RegisterServerCommandCallback(this BattlePlayerComponent self, int vkey, Action<int, int[], int> callback)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 5;
			goto IL_0008;
			IL_0008:
			List<Action<int, int[], int>> value = default;
			Dictionary<int, List<Action<int, int[], int>>> dictionary = default;
			int num2 = default;
			List<Action<int, int[], int>> list = default;
			List<Action<int, int[], int>> list3 = default;
			Action<int, int[], int> action2 = default;
			while (true)
			{
				Dictionary<int, List<Action<int, int[], int>>> dictionary2;
				int num3;
				List<Action<int, int[], int>> list4;
				List<Action<int, int[], int>> list2;
				Action<int, int[], int> action;
				switch (num)
				{
				case 4:
					if (value.IndexOf(callback) == -1)
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					dictionary2 = dictionary;
					num3 = num2;
					list4 = list;
					TraceRt.WS((ExprUtility.Add((-1844808565), (1887687965))));
					goto IL_0146;
				case 2:
					value = new List<Action<int, int[], int>>();
					dictionary2 = self.flowCommandHandler;
					num3 = vkey;
					list4 = value;
					if (TraceRt.On)
					{
						list = list4;
						num2 = num3;
						dictionary = dictionary2;
						num = 6;
						continue;
					}
					goto IL_0146;
				case 3:
					list3.Add(action2);
					return;
				case 1:
					list2 = value;
					action = callback;
					if (TraceRt.On)
					{
						action2 = action;
						list3 = list2;
						num = 8;
						continue;
					}
					goto IL_0164;
				case 5:
					value = null;
					if (!self.flowCommandHandler.TryGetValue(vkey, out value))
					{
						num = 2;
						continue;
					}
					goto IL_012c;
				case 8:
					list2 = list3;
					action = action2;
					TraceRt.WS((ExprUtility.Add((-830702796), (1246831495))));
					goto IL_0164;
				case 0:
					{
						dictionary.Add(num2, list);
						goto IL_012c;
					}
					IL_012c:
					num = 4;
					continue;
					IL_0146:
					list = list4;
					num2 = num3;
					dictionary = dictionary2;
					num = 0;
					continue;
					IL_0164:
					action2 = action;
					list3 = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((464023427), (vkey));
			goto IL_004d;
		}

		public unsafe static void RoundBegin(this BattlePlayerComponent self, int vkey, int[] arg, int playerID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(self)).CurrentScene();
				Evt_BattleReady evt_BattleReady = default;
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_BattleReady*)((UIntPtr)(&evt_BattleReady)));
				return;
			}
			}
			TraceRt.E2((476658717), (vkey), (playerID));
			goto IL_0021;
		}

		public static void OpStart(this BattlePlayerComponent self, int vkey, int[] arg, int playerID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 4;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent2 = default;
			int num3 = default;
			int num2 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent4;
				int num5;
				BattlePlayerComponent battlePlayerComponent3;
				int num4;
				switch (num)
				{
				case 0:
					battlePlayerComponent2.controlBegin = (byte)num3 != 0;
					battlePlayerComponent4 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						battlePlayerComponent = battlePlayerComponent4;
						num = 2;
						continue;
					}
					goto IL_016b;
				case 1:
					battlePlayerComponent3 = self;
					num4 = 1;
					if (TraceRt.On)
					{
						num3 = num4;
						battlePlayerComponent2 = battlePlayerComponent3;
						num = 3;
						continue;
					}
					goto IL_014f;
				case 4:
					if (self.controlBegin)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					battlePlayerComponent3 = battlePlayerComponent2;
					num4 = TraceRt.WI((num3), (363455136));
					goto IL_014f;
				case 2:
					battlePlayerComponent4 = battlePlayerComponent;
					num5 = TraceRt.WI((num2), (440937174));
					goto IL_016b;
				case 6:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (default));
					return;
				case 7:
					{
						battlePlayerComponent.roundBattleTick = num2;
						if (((BattleStateComponent)(self.battleStateComp)).IsPvp())
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_014f:
					num3 = num4;
					battlePlayerComponent2 = battlePlayerComponent3;
					num = 0;
					continue;
					IL_016b:
					num2 = num5;
					battlePlayerComponent = battlePlayerComponent4;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E2((392975683), (vkey), (playerID));
			goto IL_0082;
		}

		public static void CheckFlowSyncFrame(this BattlePlayerComponent self, SyncFrame serverFrame, bool runImmediately = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0104;
			IL_0104:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<Action<int, int[], int>> value = default;
			int num2 = default;
			int vkey = default;
			SyncCmd syncCmd = default;
			int num3 = default;
			int count2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value[num2](vkey, syncCmd.args, syncCmd.playerId);
					num2 += 1;
					goto IL_01dc;
				case 1:
					value = null;
					if (self.flowCommandHandler.TryGetValue(vkey, out value))
					{
						num = 11;
						continue;
					}
					goto IL_0110;
				case 0:
					vkey = syncCmd.vkey;
					if (runImmediately)
					{
						num = 12;
						continue;
					}
					goto IL_0155;
				case 2:
					num3 += 1;
					goto IL_01be;
				case 9:
					syncCmd = serverFrame.cmdList[num3];
					if (syncCmd != null)
					{
						num = 0;
						continue;
					}
					goto IL_0110;
				case 12:
					if (serverFrame.frameId != 0)
					{
						goto IL_0110;
					}
					goto IL_0155;
				case 11:
					count2 = value.Count;
					num2 = 0;
					goto IL_01dc;
				case 4:
					if (num2 < count2)
					{
						num = 3;
						continue;
					}
					goto IL_0110;
				case 7:
					count = serverFrame.cmdList.Count;
					num3 = 0;
					goto IL_01be;
				case 10:
					if (serverFrame.cmdList != null)
					{
						num = 7;
						continue;
					}
					return;
				case 8:
					if (num3 < count)
					{
						num = 9;
						continue;
					}
					return;
				case 6:
					{
						if (serverFrame != null)
						{
							num = 10;
							continue;
						}
						return;
					}
					IL_0155:
					num = 1;
					continue;
					IL_01dc:
					num = 4;
					continue;
					IL_0110:
					num = 2;
					continue;
					IL_01be:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((453460051), (runImmediately ? 1 : 0));
			goto IL_0104;
		}

		public unsafe static void TickEngine(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattlePlayerComponent)(self)).ExecuteMeasuredTick((((byte)(1))) != 0, (((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			}
			TraceRt.E0((ExprUtility.Add((-213057803), (224159469))));
			goto IL_0021;
		}

		public unsafe static void TickEngineWithoutWorld(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattlePlayerComponent)(self)).ExecuteMeasuredTick((((byte)(1))) != 0, (((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((370970754));
			goto IL_0040;
		}

		public unsafe static void PreBattleTick(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattlePlayerComponent)(self)).ExecuteMeasuredTick((((byte)(0))) != 0, (((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue), (((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((158118221));
			goto IL_0020;
		}

		internal unsafe static void ExecuteMeasuredTick(this BattlePlayerComponent self, bool advanceFrame, long externalTimeScaleRaw, bool tickWorld = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_008a;
			IL_008a:
			num = 1;
			goto IL_0009;
			IL_0009:
			BattleExecutionContext battleExecutionContext = default;
			BattleExecutionContext.ExecutionScope executionScope = default;
			object obj2 = default;
			BattleExecutionContext battleExecutionContext3 = default;
			Action<int> action = default;
			BattleExecutionContext battleExecutionContext5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					battleExecutionContext = ((BattlePlayerComponent)(self)).Context;
					if (battleExecutionContext == null)
					{
						return;
					}
					goto IL_0031;
				case 2:
				{
					if (!((BattleExecutionContext)(battleExecutionContext)).TryEnterLogicScope((string)("BattlePlayer.Tick"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), (((byte)(1))) != 0))
					{
						return;
					}
					BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
					try
					{
						if (!advanceFrame)
						{
							num = 1;
							goto IL_00ad;
						}
						goto IL_00d8;
						IL_00d8:
						if (advanceFrame)
						{
							num = 2;
							goto IL_00ad;
						}
						object obj = null;
						goto IL_011e;
						IL_00ad:
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							default:
								goto IL_00f8;
							case 0:
								goto IL_0105;
							case 3:
							{
								BattleLogicWriteDigest.Scope scope = BattleLogicWriteDigest.Enter((BattleLogicWriteDigest)(obj2));
								try
								{
									num = 8;
									while (true)
									{
										BattleExecutionContext battleExecutionContext4;
										int num2;
										switch (num)
										{
										case 0:
											if (!((BattlePlayerComponent)(self)).HasEndHash)
											{
												num = 5;
												break;
											}
											goto IL_02b2;
										case 12:
											battleExecutionContext4 = battleExecutionContext3;
											num2 = self.frameIndex;
											goto IL_02f3;
										case 5:
											((BattlePlayerComponent)(self)).FinishLogicWriteFrame((((byte)(0))) != 0, (0));
											goto IL_02b2;
										case 6:
											action(self.frameIndex);
											return;
										case 11:
											((BattlePlayerComponent)(self)).AdvanceLogicFrameCore(((tickWorld ? ((byte)1) : ((byte)0))) != 0);
											goto IL_0198;
										case 1:
											((BattleExecutionContext)(battleExecutionContext)).CompleteTick((self.frameIndex));
											if (advanceFrame)
											{
												num = 2;
												break;
											}
											goto IL_02b2;
										case 9:
											((BattleExecutionContext)(battleExecutionContext5)).BeginTick((num3), ((advanceFrame ? ((byte)1) : ((byte)0))) != 0, (externalTimeScaleRaw));
											num = ((!advanceFrame) ? 4 : 11);
											break;
										case 3:
											battleExecutionContext4 = battleExecutionContext3;
											num2 = ExprUtility.Add((self.frameIndex), (1));
											goto IL_02f3;
										case 10:
										{
											Action<int> action2 = ((BattlePlayerComponent)(self)).RecordStepCompleted;
											if (action2 == null)
											{
												action = action2;
												num = 7;
											}
											else
											{
												action = action2;
												num = 6;
											}
											break;
										}
										case 4:
											((BattlePlayerComponent)(self)).AdvancePreBattleTickCore();
											goto IL_0198;
										case 2:
											if (((BattlePlayerComponent)(self)).LogicWriteDigest != null)
											{
												num = 0;
												break;
											}
											goto IL_02b2;
										default:
										{
											BattleExecutionContext battleExecutionContext2 = battleExecutionContext;
											if (!advanceFrame)
											{
												battleExecutionContext3 = battleExecutionContext2;
												num = 12;
											}
											else
											{
												battleExecutionContext3 = battleExecutionContext2;
												num = 3;
											}
											break;
										}
										case 7:
											return;
											IL_0198:
											num = 1;
											break;
											IL_02f3:
											num3 = num2;
											battleExecutionContext5 = battleExecutionContext4;
											num = 9;
											break;
											IL_02b2:
											if (advanceFrame)
											{
												num = 10;
												break;
											}
											return;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)scope/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
							break;
							IL_0105:
							if (((BattleScriptComponent)(self.battleScriptComp)).TryTickBeforeBattleStartWithoutOpening())
							{
								return;
							}
							goto IL_00d8;
							IL_00f8:
							if (self.battleScriptComp != null)
							{
								num = 0;
								continue;
							}
							goto IL_00d8;
						}
						obj = ((BattlePlayerComponent)(self)).LogicWriteDigest;
						goto IL_011e;
						IL_011e:
						obj2 = obj;
						num = 3;
						goto IL_00ad;
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
				IL_0031:
				num = 2;
			}
			TraceRt.E3((232145217), (advanceFrame ? 1 : 0), ((int)ExprUtility.Xor((externalTimeScaleRaw), (externalTimeScaleRaw >> 32))), (tickWorld ? 1 : 0));
			goto IL_008a;
		}

		internal static void AdvanceLogicFrameCore(this BattlePlayerComponent self, bool tickWorld = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_005c;
			IL_005c:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattlePlayerComponent battlePlayerComponent2 = default;
			int num3 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent;
				int num2;
				switch (num)
				{
				case 4:
					if (ExprUtility.Rem((self.frameIndex), (0x23965891 ^ 597055631)) == 0)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					battlePlayerComponent2.frameIndex = num3;
					FrameSyncDebug.AdvanceRecording((self), (self.frameIndex));
					FrameSyncDebug.EnterFrame((self.frameIndex));
					if (tickWorld)
					{
						num = 6;
						continue;
					}
					goto IL_00dd;
				case 5:
					((BattlePlayerComponent)(self)).RecordFrameHash((0));
					return;
				case 1:
					battlePlayerComponent = self;
					num2 = battlePlayerComponent.frameIndex + (1);
					if (TraceRt.On)
					{
						num3 = num2;
						battlePlayerComponent2 = battlePlayerComponent;
						num = 3;
						continue;
					}
					goto IL_013a;
				case 6:
					((WorldComponent)(self.worldComp)).EnterFrame();
					goto IL_00dd;
				case 3:
					{
						battlePlayerComponent = battlePlayerComponent2;
						num2 = TraceRt.WI((num3), (423277435));
						goto IL_013a;
					}
					IL_00dd:
					num = 4;
					continue;
					IL_013a:
					num3 = num2;
					battlePlayerComponent2 = battlePlayerComponent;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((332919112), (tickWorld ? 1 : 0));
			goto IL_005c;
		}

		[LogTrackIgnore]
		internal static void FinishLogicWriteFrame(this BattlePlayerComponent self, bool battleEnded = false, int point = 0)
		{
			int num = 3;
			BattleLogicWriteDigest battleLogicWriteDigest4 = default;
			int num5 = default;
			BattleLogicWriteDigest battleLogicWriteDigest = default;
			BattleScriptComponent battleScriptComp = default;
			List<int> list2 = default;
			List<int> list = default;
			int num3 = default;
			BattleLogicWriteDigest battleLogicWriteDigest3 = default;
			EngineRuntime engineRuntime = default;
			int num2 = default;
			while (true)
			{
				BattleLogicWriteDigest battleLogicWriteDigest2;
				int num4;
				switch (num)
				{
				case 8:
					((BattleLogicWriteDigest)(battleLogicWriteDigest4)).Mix((num5));
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((((BattleScriptComponent)(battleScriptComp)).CurRound));
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((((BattleScriptComponent)(battleScriptComp)).TurnIndex));
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((((BattleScriptComponent)(battleScriptComp)).ExecutantTeamIndex));
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((((BattleScriptComponent)(battleScriptComp)).LastAgainstWinnerTeam));
					list2 = ((BattleScriptComponent)(battleScriptComp)).RoundScore;
					list = ((BattleScriptComponent)(battleScriptComp)).TotalScore;
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((list2.Count));
					num3 = 0;
					goto IL_0293;
				case 4:
					battleLogicWriteDigest2 = battleLogicWriteDigest3;
					num4 = ((EngineRuntime)(engineRuntime)).GetRandomTime();
					goto IL_0327;
				case 11:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((list2[num3]));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0293;
				case 7:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((list[num2]));
					num2 += 1;
					goto IL_0287;
				case 5:
					battleLogicWriteDigest2 = battleLogicWriteDigest3;
					num4 = -1;
					goto IL_0327;
				case 2:
					self.frameHashes.Add(new DungeonFrameHash
					{
						frameId = self.frameIndex,
						point = point,
						hash = ((BattleLogicWriteDigest)(battleLogicWriteDigest)).CompletedValue
					});
					return;
				case 0:
					num = ((num3 >= list2.Count) ? 10 : 11);
					continue;
				case 12:
					if (self.frameIndex % ExprUtility.Add((-201418147), (201418157)) == 0)
					{
						goto IL_0145;
					}
					return;
				case 9:
					self.endHash = ((BattleLogicWriteDigest)(battleLogicWriteDigest)).CompletedValue;
					goto IL_029f;
				case 6:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).CompleteFrame((self.frameIndex), ((battleEnded ? ((byte)1) : ((byte)0))) != 0);
					if (battleEnded)
					{
						num = 9;
						continue;
					}
					goto IL_029f;
				case 10:
					((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((list.Count));
					num2 = 0;
					goto IL_0287;
				case 1:
					{
						num = ((num2 < list.Count) ? 7 : 6);
						continue;
					}
					IL_0293:
					num = 0;
					continue;
					IL_0287:
					num = 1;
					continue;
					IL_029f:
					if (!battleEnded)
					{
						num = 12;
						continue;
					}
					goto IL_0145;
					IL_0145:
					num = 2;
					continue;
					IL_0327:
					num5 = num4;
					battleLogicWriteDigest4 = battleLogicWriteDigest2;
					num = 8;
					continue;
				}
				battleLogicWriteDigest = ((BattlePlayerComponent)(self)).LogicWriteDigest;
				battleScriptComp = self.battleScriptComp;
				((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((6));
				((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((self.frameIndex));
				BattleLogicWriteDigest battleLogicWriteDigest5 = battleLogicWriteDigest;
				EngineRuntime engineRuntime2 = ((BattleScriptComponent)(battleScriptComp)).Engine;
				if (engineRuntime2 == null)
				{
					engineRuntime = engineRuntime2;
					battleLogicWriteDigest3 = battleLogicWriteDigest5;
					num = 5;
				}
				else
				{
					engineRuntime = engineRuntime2;
					battleLogicWriteDigest3 = battleLogicWriteDigest5;
					num = 4;
				}
			}
		}

		public static void RecordFrameHash(this BattlePlayerComponent self, int point)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					BattlePlayerComponentSystem.MixStateHash((BattlePlayerComponent)(self));
					return;
				case 1:
					if (!((BattlePlayerComponent)(self)).HasEndHash)
					{
						goto IL_0039;
					}
					return;
				}
				break;
				IL_0039:
				num = 0;
			}
			TraceRt.E1((458681132), (point));
			goto IL_0031;
		}

		private static void MixStateHash(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ulong num2 = BattleUtil.GenerateCanonicalHash((BattlePlayerComponent)(self));
				((BattleLogicWriteDigest)(((BattlePlayerComponent)(self)).LogicWriteDigest)).Mix((7));
				((BattleLogicWriteDigest)(((BattlePlayerComponent)(self)).LogicWriteDigest)).Mix(((long)num2));
				return;
			}
			}
			TraceRt.E0((401166494));
			goto IL_0040;
		}

		public static void RecordEndHash(this BattlePlayerComponent self, int point)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((BattlePlayerComponent)(self)).HasEndHash)
					{
						goto IL_0024;
					}
					return;
				case 2:
					BattlePlayerComponentSystem.MixStateHash((BattlePlayerComponent)(self));
					((BattlePlayerComponent)(self)).FinishLogicWriteFrame((((byte)(1))) != 0, (point));
					((BattlePlayerComponent)(self)).Context.RecordedEndFrame = self.frameIndex;
					FrameSyncDebug.EndRecording((self));
					return;
				}
				break;
				IL_0024:
				num = 2;
			}
			TraceRt.E1((0x40260AC3 ^ 1121418211), (point));
			goto IL_001c;
		}

		public static IReadOnlyList<DungeonFrameHash> GetFrameHashes(this BattlePlayerComponent self)
		{
			return self.frameHashes;
		}

		internal static void AdvancePreBattleTickCore(this BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((WorldComponent)(self.worldComp)).EnterFrame();
				return;
			}
			TraceRt.E0((535477698));
			goto IL_003a;
		}

		public unsafe static int GetPublishedFrameIndex(this BattlePlayerComponent self)
		{
			int num = 1;
			BattleWorkerSnapshot publishedWorkerSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattlePlayerComponent)(self)).FrameIndex;
				case 2:
					return ((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->FrameIndex;
				}
				publishedWorkerSnapshot = self.PublishedWorkerSnapshot;
				num = (((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->IsValid ? 2 : 0);
			}
		}

		public unsafe static int GetPublishedWinGroup(this BattlePlayerComponent self)
		{
			int num = 1;
			BattleWorkerSnapshot publishedWorkerSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((BattlePlayerComponent)(self)).winGroup;
				case 0:
					return ((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->WinGroup;
				}
				publishedWorkerSnapshot = self.PublishedWorkerSnapshot;
				num = (((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->IsValid ? 0 : 2);
			}
		}

		public unsafe static int GetPublishedTacticChangeIndex(this BattlePlayerComponent self)
		{
			int num = 0;
			BattleWorkerSnapshot publishedWorkerSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattlePlayerComponent)(self)).TacticChangeIndex;
				case 2:
					return ((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->TacticChangeIndex;
				}
				publishedWorkerSnapshot = self.PublishedWorkerSnapshot;
				num = (((BattleWorkerSnapshot*)((nint)(&publishedWorkerSnapshot)))->IsValid ? 2 : 1);
			}
		}

		public static bool ExecFrameCmd(this BattlePlayerComponent self, SyncFrame frame)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0109;
			IL_0109:
			num = 8;
			goto IL_000c;
			IL_000c:
			SyncCmd syncCmd = default;
			int num2 = default;
			int vkey = default;
			int playerId = default;
			int count = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
					syncCmd = frame.cmdList[num2];
					vkey = syncCmd.vkey;
					playerId = syncCmd.playerId;
					if (BattleLockstepCommandCatalog.ShouldExecuteInSimulation((vkey)))
					{
						num = 5;
						continue;
					}
					goto IL_029e;
				case 4:
					if (frame.cmdList != null)
					{
						num = 2;
						continue;
					}
					goto IL_028c;
				case 5:
					if (BattleLockstepCommandCatalog.IsSimulation((vkey)))
					{
						num = 3;
						continue;
					}
					goto IL_00f7;
				case 1:
					((BattlePlayerComponent)(self)).CheckFlowSyncFrame((SyncFrame)(frame), (((byte)(0))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0295;
				case 2:
					count = frame.cmdList.Count;
					num = ((count == 0) ? 9 : 1);
					continue;
				case 8:
					if (frame != null)
					{
						num = 4;
						continue;
					}
					goto IL_028c;
				case 9:
					return (byte)(0) != 0;
				case 6:
					obj2 = ((BattlePlayerComponent)(self)).LogicWriteDigest;
					goto IL_01a5;
				case 3:
					if (!((BattlePlayerComponent)(self)).HasEndHash)
					{
						num = 6;
						continue;
					}
					goto IL_00f7;
				case 10:
					{
						BattleLogicWriteDigest battleLogicWriteDigest = (BattleLogicWriteDigest)obj;
						BattleLogicWriteDigest.Scope scope = BattleLogicWriteDigest.Enter((BattleLogicWriteDigest)(battleLogicWriteDigest));
						try
						{
							if (battleLogicWriteDigest != null)
							{
								num = 1;
								goto IL_01ce;
							}
							goto IL_01df;
							IL_01df:
							num = 0;
							goto IL_01ce;
							IL_01ce:
							switch (num)
							{
							default:
								((BattleLogicWriteDigest)(battleLogicWriteDigest)).Input((vkey), (playerId), (syncCmd.args));
								break;
							case 0:
								((VKeyProcessorComponent)(self.vkeyProcessorComp)).Process((BattlePlayerComponent)(self), (SyncFrame)(frame), (SyncCmd)(syncCmd));
								goto end_IL_01c5;
							}
							goto IL_01df;
							end_IL_01c5:;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)scope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_029e;
					}
					IL_0295:
					num = 1;
					goto IL_0255;
					IL_029e:
					num = 2;
					goto IL_0255;
					IL_0255:
					switch (num)
					{
					case 1:
						goto IL_0283;
					case 0:
						return (byte)(1) != 0;
					}
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0295;
					IL_0283:
					if (num2 < count)
					{
						num = 7;
						continue;
					}
					goto IL_028c;
					IL_00f7:
					obj2 = null;
					goto IL_01a5;
					IL_01a5:
					obj = obj2;
					num = 10;
					continue;
					IL_028c:
					num = 0;
					goto IL_0255;
				}
				break;
			}
			TraceRt.E0((17723844));
			goto IL_0109;
		}

		public static void SetEnableRecordFrames(this BattlePlayerComponent self, bool value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0065;
			IL_0065:
			num = 5;
			goto IL_000b;
			IL_000b:
			List<SyncFrame> list4 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			List<SyncFrame> list2 = default;
			int num3 = default;
			BattlePlayerComponent battlePlayerComponent4 = default;
			while (true)
			{
				BattlePlayerComponent battlePlayerComponent;
				List<SyncFrame> list3;
				List<SyncFrame> list;
				BattlePlayerComponent battlePlayerComponent3;
				int num2;
				switch (num)
				{
				case 11:
					battlePlayerComponent = self;
					list3 = new List<SyncFrame>(4096);
					if (TraceRt.On)
					{
						list4 = list3;
						battlePlayerComponent2 = battlePlayerComponent;
						num = 1;
						continue;
					}
					goto IL_0179;
				case 0:
					battlePlayerComponent2.listRecordFrames = list4;
					goto IL_005d;
				case 1:
					battlePlayerComponent = battlePlayerComponent2;
					list3 = list4;
					TraceRt.WO((list3), (1551728671 ^ 0x4717CEE3));
					goto IL_0179;
				case 3:
					list = list2;
					TraceRt.WS((58805051));
					goto IL_0194;
				case 5:
					battlePlayerComponent3 = self;
					num2 = (value ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						battlePlayerComponent4 = battlePlayerComponent3;
						num = 10;
						continue;
					}
					goto IL_015e;
				case 9:
					num = ((self.listRecordFrames != null) ? 6 : 11);
					continue;
				case 7:
					list2.Clear();
					goto IL_005d;
				case 4:
					battlePlayerComponent4.enableRecordFrames = (byte)num3 != 0;
					if (value)
					{
						num = 9;
						continue;
					}
					goto IL_005d;
				case 10:
					battlePlayerComponent3 = battlePlayerComponent4;
					num2 = TraceRt.WI((num3), (64249339));
					goto IL_015e;
				case 6:
					list = self.listRecordFrames;
					if (TraceRt.On)
					{
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_0194;
				case 2:
					{
						Log.Info((string)(ZString.Format((string)("BattlePlayerComponent.SetEnableRecordFrames, value:{0}"), ((value ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_005d:
					num = 2;
					continue;
					IL_0179:
					list4 = list3;
					battlePlayerComponent2 = battlePlayerComponent;
					num = 0;
					continue;
					IL_015e:
					num3 = num2;
					battlePlayerComponent4 = battlePlayerComponent3;
					num = 4;
					continue;
					IL_0194:
					list2 = list;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((0x6D41834D ^ 1786887127), (value ? 1 : 0));
			goto IL_0065;
		}
	}
}
