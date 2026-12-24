namespace VGame.Battle.Model
{
	public sealed class BattleSetupData
	{
		public int SceneId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 1:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (71152550));
						goto IL_0050;
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							battleSetupData.<SceneId>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int BattleId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 1:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (478708787));
						goto IL_0050;
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							battleSetupData.<BattleId>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public uint DungeonBattleId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (374881749));
						goto IL_004a;
					case 0:
						{
							battleSetupData.<DungeonBattleId>k__BackingField = (uint)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int DungeonType
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (352350045));
						goto IL_004a;
					case 2:
						{
							battleSetupData.<DungeonType>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public ePVEMode BattleMode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 2:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (140704335));
						goto IL_004a;
					default:
						battleSetupData2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							battleSetupData.<BattleMode>k__BackingField = (ePVEMode)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int FightType
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (0x2A0DB25C ^ 693198335));
						goto IL_0050;
					case 0:
						{
							battleSetupData.<FightType>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public string IP
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				object obj = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					object obj2;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						battleSetupData2 = battleSetupData;
						obj2 = obj;
						TraceRt.WO((obj2), (279224481));
						goto IL_004b;
					case 0:
						{
							battleSetupData.<IP>k__BackingField = (string)obj;
							return;
						}
						IL_004b:
						obj = obj2;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int Port
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 1:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (240023653));
						goto IL_0050;
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							battleSetupData.<Port>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public ulong gameSid
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				long num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					long num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = (long)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WL((num2), (402150404));
						goto IL_004a;
					case 2:
						{
							battleSetupData.<gameSid>k__BackingField = (ulong)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public SID MyTeamSid
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleSetupData battleSetupData = default;
				SID sID = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					SID sID2;
					switch (num)
					{
					case 1:
						battleSetupData2 = battleSetupData;
						sID2 = sID;
						TraceRt.WS((ExprUtility.Multiply((-1333164745), (350512204))));
						goto IL_0059;
					default:
						battleSetupData2 = this;
						sID2 = value;
						if (TraceRt.On)
						{
							sID = sID2;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 0:
						{
							battleSetupData.<MyTeamSid>k__BackingField = sID;
							return;
						}
						IL_0059:
						sID = sID2;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public uint SecretNum
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (219547290));
						goto IL_0050;
					case 2:
						{
							battleSetupData.<SecretNum>k__BackingField = (uint)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public byte[] EncKey
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleSetupData battleSetupData = default;
				byte[] array = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					byte[] array2;
					switch (num)
					{
					case 0:
						battleSetupData2 = battleSetupData;
						array2 = array;
						TraceRt.WO((array2), (196228418));
						goto IL_004b;
					default:
						battleSetupData2 = this;
						array2 = value;
						if (TraceRt.On)
						{
							array = array2;
							battleSetupData = battleSetupData2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 2:
						{
							battleSetupData.<EncKey>k__BackingField = array;
							return;
						}
						IL_004b:
						array = array2;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public int PlayerCount
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (0x6EB86BCC ^ 1653694591));
						goto IL_0050;
					case 0:
						{
							battleSetupData.<PlayerCount>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool IsRecordMode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (98647262));
						goto IL_004a;
					case 0:
						{
							battleSetupData.<IsRecordMode>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int MyFans
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 0:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (161154975));
						goto IL_004a;
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 2:
						{
							battleSetupData.<MyFans>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public int EnemyFans
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 2:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (361185504));
						goto IL_004a;
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							battleSetupData.<EnemyFans>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public string RecordFileName
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleSetupData battleSetupData = default;
				object obj = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					object obj2;
					switch (num)
					{
					case 1:
						battleSetupData2 = battleSetupData;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((872579763), (788516547))));
						goto IL_005a;
					default:
						battleSetupData2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_005a;
					case 2:
						{
							battleSetupData.<RecordFileName>k__BackingField = (string)obj;
							return;
						}
						IL_005a:
						obj = obj2;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool BAutoReplayOperations
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleSetupData battleSetupData = default;
				int num2 = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					case 1:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (97919582));
						goto IL_004a;
					default:
						battleSetupData2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 2:
						{
							battleSetupData.<BAutoReplayOperations>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 2;
						break;
					}
				}
			}
		}

		public HashSet<int> FrameSyncClientRoleIds { get; }

		public int[] OpeningTacticRoleIds
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int[] array = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int[] array2;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						array2 = value;
						if (TraceRt.On)
						{
							array = array2;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						battleSetupData2 = battleSetupData;
						array2 = array;
						TraceRt.WO((array2), (260228561));
						goto IL_004b;
					case 0:
						{
							battleSetupData.<OpeningTacticRoleIds>k__BackingField = array;
							return;
						}
						IL_004b:
						array = array2;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public int EnemyLineupRuleId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleSetupData battleSetupData = default;
				while (true)
				{
					BattleSetupData battleSetupData2;
					int num3;
					switch (num)
					{
					default:
						battleSetupData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleSetupData = battleSetupData2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						battleSetupData2 = battleSetupData;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-109712689), (555368829))));
						goto IL_0059;
					case 0:
						{
							battleSetupData.<EnemyLineupRuleId>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						battleSetupData = battleSetupData2;
						num = 0;
						break;
					}
				}
			}
		}

		public List<(int, bool, TeamSaveData, TeamExtraBuildData)> TeamDatas { get; }

		public BattleSceneInfo battleSceneInfo { get; }

		public bool IsPvp
		{
			get
			{
								goto __obf_state_2392_default;
				__obf_state_2392_1:
					return ((((BattleSetupData)(this)).FightType == 103) ? 1 : 0) == 0;
				__obf_state_2392_2:
					if (((BattleSetupData)(this)).FightType != 5)
					{
						goto __obf_state_2392_4;
					}
					goto IL_0093;
				__obf_state_2392_4:
					if (((BattleSetupData)(this)).FightType != 101)
					{
						goto __obf_state_2392_1;
					}
					goto IL_0093;
				__obf_state_2392_default:
					if (((BattleSetupData)(this)).FightType != 11)
					{
						goto __obf_state_2392_2;
					}
					goto IL_0093;
				__obf_state_2392_3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0093:
					goto __obf_state_2392_3;


			}
		}

		public BattleSetupData()
		{
			RecordFileName = "";
			FrameSyncClientRoleIds = new HashSet<int>();
			TeamDatas = new List<(int, bool, TeamSaveData, TeamExtraBuildData)>();
			battleSceneInfo = new BattleSceneInfo();
			base..ctor();
		}
	}
}
