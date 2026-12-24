namespace VGame.Battle.Model
{
	[OutsideBattleWorld]
	public class BattleStateComponent : Entity, IAwake<BattleEntryData>
	{
		public BattleSetupData setup;

		public BattleSetupData Setup => setup;

		public BattleExecutionMode ExecutionMode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				BattleStateComponent battleStateComponent = default;
				while (true)
				{
					BattleStateComponent battleStateComponent2;
					int num3;
					switch (num)
					{
					default:
						battleStateComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleStateComponent = battleStateComponent2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 1:
						battleStateComponent2 = battleStateComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((-176805789), (-75745629))));
						goto IL_0059;
					case 0:
						{
							battleStateComponent.<ExecutionMode>k__BackingField = (BattleExecutionMode)num2;
							return;
						}
						IL_0059:
						num2 = num3;
						battleStateComponent = battleStateComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public int Seed
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleStateComponent battleStateComponent = default;
				int num2 = default;
				while (true)
				{
					BattleStateComponent battleStateComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battleStateComponent2 = battleStateComponent;
						num3 = TraceRt.WI((num2), (312918279));
						goto IL_0050;
					default:
						battleStateComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleStateComponent = battleStateComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleStateComponent.<Seed>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleStateComponent = battleStateComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public string InitFakeSptName
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				object obj = default;
				BattleStateComponent battleStateComponent = default;
				while (true)
				{
					BattleStateComponent battleStateComponent2;
					object obj2;
					switch (num)
					{
					default:
						battleStateComponent2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							battleStateComponent = battleStateComponent2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 1:
						battleStateComponent2 = battleStateComponent;
						obj2 = obj;
						TraceRt.WO((obj2), (222654457));
						goto IL_0051;
					case 2:
						{
							battleStateComponent.<InitFakeSptName>k__BackingField = (string)obj;
							return;
						}
						IL_0051:
						obj = obj2;
						battleStateComponent = battleStateComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsReconnectMode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleStateComponent battleStateComponent = default;
				int num2 = default;
				while (true)
				{
					BattleStateComponent battleStateComponent2;
					int num3;
					switch (num)
					{
					case 2:
						battleStateComponent2 = battleStateComponent;
						num3 = TraceRt.WI((num2), (430089437));
						goto IL_0050;
					default:
						battleStateComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleStateComponent = battleStateComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 0:
						{
							battleStateComponent.<IsReconnectMode>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleStateComponent = battleStateComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public DungeonRecord DungeonRecord
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleStateComponent battleStateComponent = default;
				DungeonRecord dungeonRecord = default;
				while (true)
				{
					BattleStateComponent battleStateComponent2;
					DungeonRecord dungeonRecord2;
					switch (num)
					{
					case 2:
						battleStateComponent2 = battleStateComponent;
						dungeonRecord2 = dungeonRecord;
						TraceRt.WO((dungeonRecord2), (463420079));
						goto IL_004b;
					default:
						battleStateComponent2 = this;
						dungeonRecord2 = value;
						if (TraceRt.On)
						{
							dungeonRecord = dungeonRecord2;
							battleStateComponent = battleStateComponent2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 1:
						{
							battleStateComponent.<DungeonRecord>k__BackingField = dungeonRecord;
							return;
						}
						IL_004b:
						dungeonRecord = dungeonRecord2;
						battleStateComponent = battleStateComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool bFail
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleStateComponent battleStateComponent = default;
				while (true)
				{
					BattleStateComponent battleStateComponent2;
					int num3;
					switch (num)
					{
					default:
						battleStateComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleStateComponent = battleStateComponent2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						battleStateComponent2 = battleStateComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((1824497720), (-1595368473))));
						goto IL_0059;
					case 0:
						{
							battleStateComponent.<bFail>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						battleStateComponent = battleStateComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public int SceneId => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).SceneId;

		public int BattleId => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).BattleId;

		public uint DungeonBattleId => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).DungeonBattleId;

		public int DungeonType => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).DungeonType;

		public ePVEMode BattleMode => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).BattleMode;

		public int FightType => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).FightType;

		public string IP => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).IP;

		public int Port => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).Port;

		public ulong gameSid => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).gameSid;

		public SID MyTeamSid => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).MyTeamSid;

		public uint SecretNum => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).SecretNum;

		public byte[] EncKey => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).EncKey;

		public int PlayerCount
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 1;
					case 2:
						return ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).PlayerCount;
					}
					num = ((((BattleStateComponent)(this)).ExecutionMode != (BattleExecutionMode)(1)) ? 1 : 2);
				}
			}
		}

		public bool IsRecordMode => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).IsRecordMode;

		public int MyFans => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).MyFans;

		public int EnemyFans => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).EnemyFans;

		public string RecordFileName => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).RecordFileName;

		public bool BAutoReplayOperations => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).BAutoReplayOperations;

		public HashSet<int> FrameSyncClientRoleIds => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).FrameSyncClientRoleIds;

		public List<(int, bool, TeamSaveData, TeamExtraBuildData)> TeamDatas => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).TeamDatas;

		public BattleSceneInfo battleSceneInfo => ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).battleSceneInfo;

		[LogTrackIgnore]
		public bool IsRealPvp()
		{
			return ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).IsPvp;
		}

		[LogTrackIgnore]
		public bool IsPvp()
		{
			return ((BattleSetupData)(((BattleStateComponent)(this)).Setup)).IsPvp;
		}

		[LogTrackIgnore]
		public bool IsSinglePvp()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleStateComponent)(this)).PlayerCount == (1);
				case 1:
					return (byte)(0) != 0;
				}
				num = (((BattleSetupData)(((BattleStateComponent)(this)).Setup)).IsPvp ? 0 : 1);
			}
		}

		[LogTrackIgnore]
		public bool IsPvpAndNotRecord()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (((BattleStateComponent)(this)).IsRecordMode ? 1 : 0) == 0;
				case 2:
					return (byte)(0) != 0;
				}
				num = (((BattleStateComponent)(this)).IsPvp() ? 1 : 2);
			}
		}

		public bool IsSimulateMode()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleStateComponent)(this)).DungeonRecord != null;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!((BattleStateComponent)(this)).IsReconnectMode) ? 0 : 1);
			}
		}

		public bool IsDungeonRecordBrokenOrTooLong()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((DungeonRecord)(((BattleStateComponent)(this)).DungeonRecord)).BrokenOrTooLong;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((((BattleStateComponent)(this)).DungeonRecord != null) ? 2 : 1);
			}
		}

		public void ClearDynamicData()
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
				((BattleStateComponent)(this)).IsReconnectMode = (((byte)(0))) != 0;
				((BattleStateComponent)(this)).DungeonRecord = (DungeonRecord)(null);
				return;
			}
			TraceRt.E0((395488496));
			goto IL_003a;
		}
	}
}
