namespace VGame.Battle.Model
{
	public class TeamEntity : Entity, IAwake<int>, IDestroy, IUniAgent, ITeamIdSource
	{
		public static int MaxMemberCnt = 3;

		public int BoardSize = 3;

		public bool bHumanTeam;

		public bool bInInit;

		public List<TacticInfo> Tactic = new List<TacticInfo>();

		public List<TacticInfo> BackUpTactic = new List<TacticInfo>();

		public eTeamTacticType tacticType;

		public List<Unit> _teamMember = new List<Unit>();

		private static readonly List<BattleCharacterConf> EmptyBackupConfs = new List<BattleCharacterConf>();

		public List<Unit> _backupMember = new List<Unit>();

		public List<FP> manaCache = new List<FP>();

		public EChangeSkillType ChangeSkillType;

		public List<int> curSkillOwner_ForAttackEnd;

		public List<int> curSkillOwner_ForRoundEnd;

		public int OldMemberInsertSlot;

		public List<OnStageShowMode> OnStageShowModeList;

		public cfg.skill.EMoveType lastMoveType;

		public int viewForceIdx;

		public bool bUseRestPP;

		public TeamSaveData DataSource;

		public TeamSaveData DataSourceBackUp;

		public BattleBuildConf BattleConf;

		public cfg.PresetTeam.CChallengeTeamConf ChallengeTeamConf;

		public List<TeamNumericOpInfo> performOps;

		public HashSet<int> HoldBreakDefenseSource;

		public List<FakeBeHitInfo> fakeBeHitList;

		public bool bHasFakeAtkResult;

		public FakeBeHitInfo curFakeAtkResult;

		public List<TeamNumericOpInfo> fakeCrushOps;

		public int extraMana;

		public int TeamId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 1:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((1054058592), (728383303))));
						goto IL_0059;
					case 2:
						{
							teamEntity.<TeamId>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 2;
						break;
					}
				}
			}
		}

		protected override string ViewName => string.Format("{0} ({1})", "Team - ", ((TeamEntity)(this)).TeamId);

		public List<Unit> TeamMember => _teamMember;

		public List<BattleCharacterConf> BackupConfs
		{
			get
			{
				int num = 1;
				BattleBuildConf battleBuildConf = default;
				object obj3 = default;
				object result = default;
				while (true)
				{
					object obj2;
					object obj;
					switch (num)
					{
					case 5:
						obj2 = battleBuildConf.BackUpCharacterConfs;
						goto IL_0067;
					case 4:
						obj2 = null;
						goto IL_0067;
					case 0:
						obj = obj3;
						if (obj == null)
						{
							result = obj;
							num = 2;
							break;
						}
						goto IL_0079;
					default:
					{
						BattleBuildConf battleConf = BattleConf;
						if (battleConf == null)
						{
							battleBuildConf = battleConf;
							num = 4;
						}
						else
						{
							battleBuildConf = battleConf;
							num = 5;
						}
						break;
					}
					case 2:
						obj = EmptyBackupConfs;
						goto IL_0079;
					case 3:
						{
							return (List<BattleCharacterConf>)result;
						}
						IL_0067:
						obj3 = obj2;
						num = 0;
						break;
						IL_0079:
						result = obj;
						num = 3;
						break;
					}
				}
			}
		}

		public List<Unit> BackupMember => _backupMember;

		public Unit changeSkillOldMember
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamEntity teamEntity = default;
				Unit unit = default;
				while (true)
				{
					TeamEntity teamEntity2;
					Unit unit2;
					switch (num)
					{
					case 1:
						teamEntity2 = teamEntity;
						unit2 = unit;
						TraceRt.WO((unit2), (ExprUtility.Multiply((185834997), (957196463))));
						goto IL_005a;
					default:
						teamEntity2 = this;
						unit2 = value;
						if (TraceRt.On)
						{
							unit = unit2;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_005a;
					case 2:
						{
							teamEntity.<changeSkillOldMember>k__BackingField = unit;
							return;
						}
						IL_005a:
						unit = unit2;
						teamEntity = teamEntity2;
						num = 2;
						break;
					}
				}
			}
		}

		public Unit changeSkillNewMember
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Unit unit = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					Unit unit2;
					switch (num)
					{
					default:
						teamEntity2 = this;
						unit2 = value;
						if (TraceRt.On)
						{
							unit = unit2;
							teamEntity = teamEntity2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						teamEntity2 = teamEntity;
						unit2 = unit;
						TraceRt.WO((unit2), (391863806));
						goto IL_004b;
					case 1:
						{
							teamEntity.<changeSkillNewMember>k__BackingField = unit;
							return;
						}
						IL_004b:
						unit = unit2;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool bChangeSkillTriggered
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 2:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (446041338));
						goto IL_004a;
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							teamEntity.<bChangeSkillTriggered>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						break;
					}
				}
			}
		}

		public CChangeSkill changeSkill
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				CChangeSkill cChangeSkill = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					CChangeSkill cChangeSkill2;
					switch (num)
					{
					default:
						teamEntity2 = this;
						cChangeSkill2 = value;
						if (TraceRt.On)
						{
							cChangeSkill = cChangeSkill2;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_005a;
					case 2:
						teamEntity2 = teamEntity;
						cChangeSkill2 = cChangeSkill;
						TraceRt.WO((cChangeSkill2), (ExprUtility.Add((-159564327), (470108237))));
						goto IL_005a;
					case 1:
						{
							teamEntity.<changeSkill>k__BackingField = cChangeSkill;
							return;
						}
						IL_005a:
						cChangeSkill = cChangeSkill2;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public int BonusSceneId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 1:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (477844997));
						goto IL_0050;
					default:
						teamEntity2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							teamEntity.<BonusSceneId>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 2;
						break;
					}
				}
			}
		}

		public int atkTurn
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (135775381));
						goto IL_004a;
					case 1:
						{
							teamEntity.<atkTurn>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public int defTurn
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (9508501));
						goto IL_0050;
					case 1:
						{
							teamEntity.<defTurn>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public int latestTurn
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 2:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-77872727), (369937830))));
						goto IL_0059;
					default:
						teamEntity2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 1:
						{
							teamEntity.<latestTurn>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public int TurnLength
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((1156242611), (-912244291))));
						goto IL_0059;
					case 0:
						{
							teamEntity.<TurnLength>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						break;
					}
				}
			}
		}

		public EAIStateType aiState
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (315866063));
						goto IL_004a;
					case 1:
						{
							teamEntity.<aiState>k__BackingField = (EAIStateType)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool bHasRestInput
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 0:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-93579835), (153652010))));
						goto IL_0059;
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 1:
						{
							teamEntity.<bHasRestInput>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public ETeamState state
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (312438767));
						goto IL_004a;
					case 1:
						{
							teamEntity.<state>k__BackingField = (ETeamState)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public TSVector InitPos
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TSVector tSVector = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					TSVector tSVector2;
					switch (num)
					{
					default:
						teamEntity2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						teamEntity2 = teamEntity;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (238212376));
						goto IL_004a;
					case 0:
						{
							teamEntity.<InitPos>k__BackingField = tSVector;
							return;
						}
						IL_004a:
						tSVector = tSVector2;
						teamEntity = teamEntity2;
						num = 0;
						break;
					}
				}
			}
		}

		public TSQuaternion InitRot
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TSQuaternion tSQuaternion = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					TSQuaternion tSQuaternion2;
					switch (num)
					{
					default:
						teamEntity2 = this;
						tSQuaternion2 = value;
						if (TraceRt.On)
						{
							tSQuaternion = tSQuaternion2;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 1:
						teamEntity2 = teamEntity;
						tSQuaternion2 = __TraceHelpers.W_TSQuaternion((tSQuaternion), (ExprUtility.Multiply((781312939), (1413420376))));
						goto IL_0059;
					case 0:
						{
							teamEntity.<InitRot>k__BackingField = tSQuaternion;
							return;
						}
						IL_0059:
						tSQuaternion = tSQuaternion2;
						teamEntity = teamEntity2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool bInForceChange
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 0:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-1505743072), (1863005895))));
						goto IL_0059;
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 1:
						{
							teamEntity.<bInForceChange>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool bLogicEnd
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 1:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (84787015));
						goto IL_0050;
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							teamEntity.<bLogicEnd>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 2;
						break;
					}
				}
			}
		}

		public TeamExtraBuildData ExtraBuildData
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamEntity teamEntity = default;
				TeamExtraBuildData teamExtraBuildData = default;
				while (true)
				{
					TeamEntity teamEntity2;
					TeamExtraBuildData teamExtraBuildData2;
					switch (num)
					{
					case 1:
						teamEntity2 = teamEntity;
						teamExtraBuildData2 = teamExtraBuildData;
						TraceRt.WO((teamExtraBuildData2), (137054381));
						goto IL_004b;
					default:
						teamEntity2 = this;
						teamExtraBuildData2 = value;
						if (TraceRt.On)
						{
							teamExtraBuildData = teamExtraBuildData2;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 2:
						{
							teamEntity.<ExtraBuildData>k__BackingField = teamExtraBuildData;
							return;
						}
						IL_004b:
						teamExtraBuildData = teamExtraBuildData2;
						teamEntity = teamEntity2;
						num = 2;
						break;
					}
				}
			}
		}

		public int ViewForceIndex => viewForceIdx;

		public bool HumanTeam => bHumanTeam;

		public int BoardSizeLimit => BoardSize;

		public BattleBuildConf BuildConf => BattleConf;

		public TeamSaveData SaveData => DataSource;

		public List<TacticInfo> TacticList => Tactic;

		public List<TacticInfo> BackUpTacticList => BackUpTactic;

		public int bHoldBreakDefense => ((HashSet<int>)(HoldBreakDefenseSource)).Count;

		public bool bDelayDead
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 1:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (428236985));
						goto IL_004a;
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 0:
						{
							teamEntity.<bDelayDead>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool DoDead
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (18676672));
						goto IL_004a;
					case 0:
						{
							teamEntity.<DoDead>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						break;
					}
				}
			}
		}

		public Unit recordMember
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TeamEntity teamEntity = default;
				Unit unit = default;
				while (true)
				{
					TeamEntity teamEntity2;
					Unit unit2;
					switch (num)
					{
					case 0:
						teamEntity2 = teamEntity;
						unit2 = unit;
						TraceRt.WO((unit2), (315030790));
						goto IL_004b;
					default:
						teamEntity2 = this;
						unit2 = value;
						if (TraceRt.On)
						{
							unit = unit2;
							teamEntity = teamEntity2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 1:
						{
							teamEntity.<recordMember>k__BackingField = unit;
							return;
						}
						IL_004b:
						unit = unit2;
						teamEntity = teamEntity2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool Pause { get; }

		public bool EditorPause
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamEntity teamEntity = default;
				int num2 = default;
				while (true)
				{
					TeamEntity teamEntity2;
					int num3;
					switch (num)
					{
					case 1:
						teamEntity2 = teamEntity;
						num3 = TraceRt.WI((num2), (459483904));
						goto IL_0050;
					default:
						teamEntity2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							teamEntity = teamEntity2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							teamEntity.<EditorPause>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						teamEntity = teamEntity2;
						num = 2;
						break;
					}
				}
			}
		}

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				string text = ZString.Concat((string)("Team - "), (((TeamEntity)(this)).TeamId), (string)(" : "), (string)("{"));
				bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				List<Unit>.Enumerator enumerator = ((TeamEntity)(this)).TeamMember.GetEnumerator();
				try
				{
					Unit current = default;
					while (true)
					{
						IL_0119:
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!flag)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_00a4;
								}
								num = 2;
								continue;
							case 0:
								goto IL_00de;
							case 3:
								text += ",";
								break;
							}
							num = 0;
							continue;
							IL_00de:
							text += current.ToString();
							flag = (byte)(0) != 0;
							goto IL_0119;
							continue;
							end_IL_00a4:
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
				return 0 switch
				{
					_ => text + "}", 
				};
			}
			}
			TraceRt.E0((427400573));
			goto IL_0023;
		}

		public void FreshBackUpData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamSaveData)(DataSourceBackUp)).CopyFrom((TeamSaveData)(DataSource));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-1136911391), (-10986034))));
			goto IL_0049;
		}

		public TeamEntity()
		{
			bChangeSkillTriggered = (byte)(1) != 0;
			BonusSceneId = -1;
			curSkillOwner_ForAttackEnd = new List<int>();
			curSkillOwner_ForRoundEnd = new List<int>();
			OnStageShowModeList = new List<OnStageShowMode>();
			viewForceIdx = -1;
			bLogicEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			DataSourceBackUp = new TeamSaveData();
			performOps = new List<TeamNumericOpInfo>();
			HoldBreakDefenseSource = new HashSet<int>();
			fakeBeHitList = new List<FakeBeHitInfo>();
			fakeCrushOps = new List<TeamNumericOpInfo>();
			base..ctor();
		}
	}
}
