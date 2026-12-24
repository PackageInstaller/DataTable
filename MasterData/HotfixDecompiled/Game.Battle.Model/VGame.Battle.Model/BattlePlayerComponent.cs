namespace VGame.Battle.Model
{
	public class BattlePlayerComponent : Entity, IAwake<int>, IDestroy
	{
		public BattleStateComponent battleStateComp;

		public WorldComponent worldComp;

		public VKeyProcessorComponent vkeyProcessorComp;

		public BattleScriptComponent battleScriptComp;

		public readonly BattleProtocolRuntime ProtocolRuntime = new BattleProtocolRuntime();

		public BattleExecutionContext ExecutionContext;

		public BattleWorkerSnapshot PublishedWorkerSnapshot;

		public PVPFrameBuffer frameBuffer;

		public Dictionary<int, List<Action<int, int[], int>>> flowCommandHandler = new Dictionary<int, List<Action<int, int[], int>>>();

		public List<SyncFrame> listRecordFrames;

		public readonly List<DungeonFrameHash> frameHashes = new List<DungeonFrameHash>();

		public ulong endHash;

		public bool enableRecordFrames;

		public bool enableUploadRecord;

		public int roundBattleTick;

		public int m_story_started;

		public bool isReadyStart;

		public bool roundBegin;

		public int frameInterval;

		public bool controlBegin;

		public int[] m_statisticsarr;

		public int[] m_playerScores;

		public int[] m_arrPingDelay;

		public int Randomparam;

		public int frameIndex;

		public HashSet<int> playerSet;

		public int tacticChangeIndex;

		public int tacticTimeoutIndex;

		public IBattleLockstepAdapter lockstepAdapter;

		public BattleStateComponent BattleStateComp => battleStateComp;

		public BattleProtocolRuntime Protocol => ProtocolRuntime;

		public BattleExecutionContext Context => ExecutionContext;

		public PVPFrameBuffer FrameBuffer => frameBuffer;

		public List<SyncFrame> ListRecordFrames => listRecordFrames;

		[LogTrackIgnore]
		public BattleLogicWriteDigest LogicWriteDigest { get; set; }

		public ulong EndHash => endHash;

		public int RecordedEndFrame
		{
			get
			{
				int num = 2;
				BattleExecutionContext battleExecutionContext = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return -1;
					case 1:
						return battleExecutionContext.RecordedEndFrame;
					}
					BattleExecutionContext executionContext = ExecutionContext;
					if (executionContext == null)
					{
						battleExecutionContext = executionContext;
						num = 0;
					}
					else
					{
						battleExecutionContext = executionContext;
						num = 1;
					}
				}
			}
		}

		public bool HasEndHash => ((((BattlePlayerComponent)(this)).RecordedEndFrame < 0) ? 1 : 0) == 0;

		[LogTrackIgnore]
		public ulong RecordHash
		{
			get
			{
				int num = 1;
				BattleLogicWriteDigest battleLogicWriteDigest2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
					{
						BattleLogicWriteDigest battleLogicWriteDigest = ((BattlePlayerComponent)(this)).LogicWriteDigest;
						if (battleLogicWriteDigest == null)
						{
							battleLogicWriteDigest2 = battleLogicWriteDigest;
							num = 3;
						}
						else
						{
							battleLogicWriteDigest2 = battleLogicWriteDigest;
							num = 2;
						}
						break;
					}
					case 3:
						return (ulong)ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return ((BattleLogicWriteDigest)(battleLogicWriteDigest2)).CompletedValue;
					default:
						num = ((!((BattlePlayerComponent)(this)).HasEndHash) ? 4 : 0);
						break;
					case 0:
						return ((BattlePlayerComponent)(this)).EndHash;
					}
				}
			}
		}

		public bool EnableRecordFrames => enableRecordFrames;

		public bool RecordsInputs
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return enableUploadRecord;
					case 1:
						return (byte)(1) != 0;
					}
					num = (enableRecordFrames ? 1 : 0);
				}
			}
		}

		public Action<int> RecordStepCompleted
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Action<int> action = default;
				BattlePlayerComponent battlePlayerComponent = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					Action<int> action2;
					switch (num)
					{
					default:
						battlePlayerComponent2 = this;
						action2 = value;
						if (TraceRt.On)
						{
							action = action2;
							battlePlayerComponent = battlePlayerComponent2;
							num = 0;
							break;
						}
						goto IL_005a;
					case 0:
						battlePlayerComponent2 = battlePlayerComponent;
						action2 = action;
						TraceRt.WO((action2), (ExprUtility.Add((2140583143), (-1948184643))));
						goto IL_005a;
					case 2:
						{
							battlePlayerComponent.<RecordStepCompleted>k__BackingField = action;
							return;
						}
						IL_005a:
						action = action2;
						battlePlayerComponent = battlePlayerComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public Action<int> RecordInputProcessed
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattlePlayerComponent battlePlayerComponent = default;
				Action<int> action = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					Action<int> action2;
					switch (num)
					{
					case 1:
						battlePlayerComponent2 = battlePlayerComponent;
						action2 = action;
						TraceRt.WO((action2), (364337117));
						goto IL_004b;
					default:
						battlePlayerComponent2 = this;
						action2 = value;
						if (TraceRt.On)
						{
							action = action2;
							battlePlayerComponent = battlePlayerComponent2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 0:
						{
							battlePlayerComponent.<RecordInputProcessed>k__BackingField = action;
							return;
						}
						IL_004b:
						action = action2;
						battlePlayerComponent = battlePlayerComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public int winGroup
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattlePlayerComponent battlePlayerComponent = default;
				int num2 = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (398929349));
						goto IL_0050;
					default:
						battlePlayerComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battlePlayerComponent.<winGroup>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public int RoundBattleTick => roundBattleTick;

		public bool LoadingFinish
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattlePlayerComponent battlePlayerComponent = default;
				int num2 = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					int num3;
					switch (num)
					{
					case 1:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (111099152));
						goto IL_0050;
					default:
						battlePlayerComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							battlePlayerComponent.<LoadingFinish>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public HashSet<int> LoadingPlayerSet { get; }

		public bool SendOpEnd
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattlePlayerComponent battlePlayerComponent = default;
				int num2 = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((149270113), (452685959))));
						goto IL_0059;
					default:
						battlePlayerComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 1:
						{
							battlePlayerComponent.<SendOpEnd>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool OpEnd
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				BattlePlayerComponent battlePlayerComponent = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					int num3;
					switch (num)
					{
					default:
						battlePlayerComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 0:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1945502345), (-873563525))));
						goto IL_0059;
					case 1:
						{
							battlePlayerComponent.<OpEnd>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool RoundBegin
		{
			get
			{
				return roundBegin;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				BattlePlayerComponent battlePlayerComponent = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battlePlayerComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 3;
							continue;
						}
						goto IL_0080;
					case 3:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (502622915));
						goto IL_0080;
					case 1:
						{
							battlePlayerComponent.roundBegin = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((419317549), (value ? 1 : 0));
				goto IL_0020;
			}
		}

		public bool ControlBegin => controlBegin;

		public bool IsRoundBegin
		{
			get
			{
				return roundBegin;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_003e;
				IL_003e:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				BattlePlayerComponent battlePlayerComponent = default;
				while (true)
				{
					BattlePlayerComponent battlePlayerComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battlePlayerComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 3;
							continue;
						}
						goto IL_007a;
					case 3:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (0x2B7FB1EF ^ 586317187));
						goto IL_007a;
					case 2:
						{
							battlePlayerComponent.roundBegin = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((69391649), (value ? 1 : 0));
				goto IL_003e;
			}
		}

		public int FrameIndex => frameIndex;

		public HashSet<int> PlayerSet => playerSet;

		public int TacticChangeIndex
		{
			get
			{
				return tacticChangeIndex;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0068;
				IL_0068:
				num = 0;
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
					case 1:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (324283082));
						goto IL_007a;
					case 0:
						battlePlayerComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 2:
						{
							battlePlayerComponent.tacticChangeIndex = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((352925652), (value));
				goto IL_0068;
			}
		}

		public int TacticTimeoutIndex
		{
			get
			{
				return tacticTimeoutIndex;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0056;
				IL_0056:
				num = 3;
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
					case 1:
						battlePlayerComponent2 = battlePlayerComponent;
						num3 = TraceRt.WI((num2), (698784300 ^ 0x3439143F));
						goto IL_007a;
					case 3:
						battlePlayerComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battlePlayerComponent = battlePlayerComponent2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 2:
						{
							battlePlayerComponent.tacticTimeoutIndex = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						battlePlayerComponent = battlePlayerComponent2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((512497509), (value));
				goto IL_0056;
			}
		}

		public IBattleLockstepAdapter LockstepAdapter => lockstepAdapter;

		public BattlePlayerComponent()
		{
			winGroup = -1;
			LoadingPlayerSet = new HashSet<int>();
			m_statisticsarr = new int[4];
			m_playerScores = new int[ExprUtility.Add((2018297415), (-2018297411))];
			m_arrPingDelay = new int[4];
			playerSet = new HashSet<int>();
			tacticChangeIndex = 1;
			base..ctor();
		}
	}
}
