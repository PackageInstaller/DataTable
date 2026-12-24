namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class BattleScriptComponent : Entity, IAwake<EngineRuntime>, IFixedUpdate, IUpdate, IDestroy
	{
		public static readonly string BattleSettingPath = GameCfgPath.Key((string)(GameCfgPath.Setting((string)("BattleSetting.json"))));

		public FakeBattleScript fakeSpt = new FakeBattleScript();

		[fsHideInInspector]
		public BattleConf battleSetting;

		[fsHideInInspector]
		public bool bInBattle;

		[fsHideInInspector]
		public bool bRequestStartBattle;

		[fsHideInInspector]
		public bool bRealStartBattle;

		[fsHideInInspector]
		public bool bOpEnd = (byte)(1) != 0;

		[fsHideInInspector]
		public bool bOpRunStartStart = (byte)(1) != 0;

		[fsHideInInspector]
		public bool bOpRunStartEnd = (byte)(1) != 0;

		[fsHideInInspector]
		public bool bSkipOpening_NormalBattle;

		[fsHideInInspector]
		public bool bSkipOpening;

		[fsHideInInspector]
		public bool bInit;

		[fsHideInInspector]
		public bool bInitTeam;

		[fsHideInInspector]
		public int curBattleID = -1;

		[fsHideInInspector]
		public int freeStateFrame;

		[fsHideInInspector]
		public int freeStateFrameLimit = 5;

		[fsHideInInspector]
		public Unit DirectorUnit;

		[fsHideInInspector]
		public Dictionary<long, Dictionary<cfg.battle_point_event.EStateTag, int>> TLStateList;

		[fsHideInInspector]
		public Dictionary<long, Dictionary<cfg.battle_point_event.EStateTag, int>> StateList;

		[fsHideInInspector]
		public int lastRegID;

		[fsHideInInspector]
		public PerformTrigger tmpPerformTrigger_B;

		[fsHideInInspector]
		public PerformTrigger tmpPerformTrigger_A;

		[fsHideInInspector]
		public List<PerformTrigger> PerformTriggerList;

		[fsHideInInspector]
		public List<PerformBPTrigger> PerformTriggerList_BP;

		[fsHideInInspector]
		public Dictionary<int, SpChapterTLTrigger> SpChapterTriggerList_TL;

		[fsHideInInspector]
		public List<SpChapterBPTrigger> SpChapterTriggerList_BP;

		public Dictionary<int, List<cfg.Perform.EPerformType>> Bp2PerformDic;

		public Dictionary<int, List<int>> Bp2SpChaperDic;

		public Dictionary<int, List<int>> Bp2SkillDic;

		public Dictionary<int, Dictionary<cfg.Perform.EPerformAction, List<int>>> C2PerformActionDic;

		public Dictionary<int, Dictionary<cfg.Perform.EPerformAction, List<int>>> C2BackStagePerformActionDic;

		public Dictionary<int, Dictionary<bool, Dictionary<bool, List<cfg.Perform.EPerformType>>>> C2PerformTypeDic;

		public Dictionary<int, List<int>> C2ChangeAtklDic;

		public Dictionary<int, List<int>> C2ChangeDefDic;

		public Dictionary<int, List<int>> C2SupportDic;

		public Dictionary<int, List<int>> C2SkillDic;

		public Dictionary<int, List<int>> C2FakeAtkDic;

		public Dictionary<int, Dictionary<cfg.attackCombo.EMoveSkillType, List<int>>> C2MoveSkillDic;

		public Dictionary<long, Dictionary<cfg.Perform.EPerformAction, List<performActionInfo>>> performActionCache;

		public Dictionary<long, Dictionary<cfg.Perform.EPerformAction, CPerformAction>> performActionRandResultCache;

		public Dictionary<int, List<int>> FakeSptCache;

		[fsHideInInspector]
		public bool bWaitDerive;

		[fsHideInInspector]
		public long WaitDeriveUnitID;

		[fsHideInInspector]
		public int WaitDerivePerformStandard;

		[fsHideInInspector]
		public Dictionary<long, Dictionary<int, int>> skillTimeDic_Character;

		[fsHideInInspector]
		public Dictionary<long, Dictionary<string, int>> skillGorupTimeDic_Character;

		[fsHideInInspector]
		public Dictionary<int, Dictionary<int, int>> skillTimeDic_Team;

		[fsHideInInspector]
		public Dictionary<int, Dictionary<string, int>> skillGorupTimeDic_Team;

		[fsHideInInspector]
		public Dictionary<int, int> skillTimeDic_Global;

		[fsHideInInspector]
		public Dictionary<string, int> skillGorupTimeDic_Global;

		[fsHideInInspector]
		public List<string> inputEvents;

		[fsHideInInspector]
		public Dictionary<int, int> ChangeTurnDic;

		[fsHideInInspector]
		public int GlobalChangeTurn;

		[fsHideInInspector]
		public int ChapterGenID;

		[fsHideInInspector]
		public int RestRoundCnt;

		[PoolManualRelease("由 BattleScriptExComponentSystem.RemoveTurnList 在回合替换时统一归还")]
		public ObjectPool<BattleTurnInfo> TurnInfoPool;

		public List<BattleTurnInfo> turnList;

		[fsHideInInspector]
		public int CurTurn;

		[fsHideInInspector]
		public int FakeStartTurn;

		[fsHideInInspector]
		public HashSet<int> UsedFakeSptSet;

		[fsHideInInspector]
		public int LastStartTurn;

		[fsHideInInspector]
		public bool bBattleEnd;

		[fsHideInInspector]
		public bool bRoundStart;

		[fsHideInInspector]
		public int roundFirstTurnIdx;

		[fsHideInInspector]
		public bool bWaitRoundStart;

		[fsHideInInspector]
		public int waitRoundPauseTeamId;

		[fsHideInInspector]
		public int DirectorSkillTeamID;

		[fsHideInInspector]
		public int curExecutant;

		[fsHideInInspector]
		public int lastExecutant;

		[fsHideInInspector]
		public int spChapterExecutant;

		[fsHideInInspector]
		public int spChapterExecutantRestTurn;

		[fsHideInInspector]
		public cfg.numeric.ENumericId lastAgainstNid;

		[fsHideInInspector]
		public TSVector AgainstMidPoint;

		[fsHideInInspector]
		public int curSpChapterID;

		[fsHideInInspector]
		public int curSpChapterTurn;

		[fsHideInInspector]
		public List<int> SceneFeatureList;

		[fsHideInInspector]
		public List<int> ShownExtraUnlockSFList;

		[fsHideInInspector]
		public List<int> SceneRoundFeatureList;

		[fsHideInInspector]
		public Dictionary<int, int> SceneRoundFeatureResult;

		[fsHideInInspector]
		public Unit WinnerUnit;

		[fsHideInInspector]
		public int FirstAgainstWinner;

		[fsHideInInspector]
		public int LastAgainstWinner;

		[fsHideInInspector]
		public bool LastAgainstIsFirst;

		[fsHideInInspector]
		public List<int> CurRoundScore;

		[fsHideInInspector]
		public List<int> TotalRoundScore;

		[fsHideInInspector]
		public PassiveSkillInstance curRoundFeature;

		[fsHideInInspector]
		public string curRoundFeatureName;

		[fsHideInInspector]
		public string curRoundFeatureDesc;

		[fsHideInInspector]
		public string curRoundFeatureIcon;

		[fsHideInInspector]
		public FP safeR;

		[fsHideInInspector]
		public FP limitR;

		[fsHideInInspector]
		public FP farLimitR;

		public DateTime time;

		[fsHideInInspector]
		public BattleReport curBattleReport;

		[fsHideInInspector]
		public bool FakePvp;

		[fsHideInInspector]
		public bool bDebugePerform;

		[fsHideInInspector]
		public cfg.Perform.EPerformType DebugePerformType;

		[fsHideInInspector]
		public int DebugePAtkSkillID;

		[fsHideInInspector]
		public int DebugePDefSkillID;

		[fsHideInInspector]
		public FP DebugeStartDis;

		[fsHideInInspector]
		public bool DebugeBattleStart;

		[fsHideInInspector]
		public bool DebugDisablePvpOpeningCamera;

		[fsHideInInspector]
		public int ReplayPauseFrame;

		[fsHideInInspector]
		public bool bWaitReset;

		[fsHideInInspector]
		public BattleRecord Record;

		[fsHideInInspector]
		public BattleRecord ReplaySourceRecord;

		[fsHideInInspector]
		public bool bAutoReplayOperations;

		[fsHideInInspector]
		public string RecordFileName;

		[fsHideInInspector]
		public bool bRecording;

		[fsHideInInspector]
		public Dictionary<int, HashSet<EInputKey>> InputingKey;

		[fsHideInInspector]
		public string CurFrameLog;

		[NonSerialized]
		[fsHideInInspector]
		public readonly BattleFrameLog<cfg.numeric.ENumericId> FrameLog;

		[fsHideInInspector]
		public bool bWaitRebattle;

		[fsHideInInspector]
		public bool bResetRandSeed;

		[fsHideInInspector]
		public TeamComponent TeamSys;

		public bool isCountingDown;

		public FP countDownTime;

		public bool bDecisionForceOpen;

		[fsHideInInspector]
		public BattleConf BattleSetting => battleSetting;

		[fsHideInInspector]
		public bool BInBattle => bInBattle;

		[fsHideInInspector]
		public bool bInPreBattle
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (19757167));
						goto IL_0050;
					default:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleScriptComponent.<bInPreBattle>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public bool bInBattleSettle
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 2:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (237248805));
						goto IL_0050;
					default:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 0:
						{
							battleScriptComponent.<bInBattleSettle>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public bool BInit => bInit;

		[fsHideInInspector]
		public bool BInitTeam => bInitTeam;

		[fsHideInInspector]
		public EPreBattleType preBattleType
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					default:
						battleScriptComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (96463322));
						goto IL_004a;
					case 2:
						{
							battleScriptComponent.<preBattleType>k__BackingField = (EPreBattleType)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public List<TeamEntity> BattleTeamList { get; }

		public bool BWaitDerive => bWaitDerive;

		[fsHideInInspector]
		public int RoundTotal
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 1:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (35055687));
						goto IL_004a;
					default:
						battleScriptComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 2:
						{
							battleScriptComponent.<RoundTotal>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public int CurRound
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ExprUtility.Subtract((((BattleScriptComponent)(this)).RoundTotal), (RestRoundCnt));
					}
					if (bInBattle)
					{
						num = 0;
						continue;
					}
					return -1;
				}
			}
		}

		public List<BattleTurnInfo> TurnList => turnList;

		[fsHideInInspector]
		public int curFrame
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					default:
						battleScriptComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-561926465), (1330192139))));
						goto IL_0059;
					case 0:
						{
							battleScriptComponent.<curFrame>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public int CurFakeTurn => ExprUtility.Subtract((CurTurn), (FakeStartTurn));

		[fsHideInInspector]
		public bool BBattleEnd => bBattleEnd;

		[fsHideInInspector]
		public int RoundFirstTurnIdx => roundFirstTurnIdx;

		[fsHideInInspector]
		public bool BWaitRoundStart => bWaitRoundStart;

		[fsHideInInspector]
		public int CurSpChapterID => curSpChapterID;

		[fsHideInInspector]
		public int CurSpChapterTurn => curSpChapterTurn;

		[fsHideInInspector]
		public cfg.passive.EScenePassiveUIType curRoundFeatureType
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					default:
						battleScriptComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (272013776));
						goto IL_004a;
					case 0:
						{
							battleScriptComponent.<curRoundFeatureType>k__BackingField = (cfg.passive.EScenePassiveUIType)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public int ReplayStopFrame
		{
			get
			{
				return ReplayPauseFrame;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0046;
				IL_0046:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battleScriptComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 2;
							continue;
						}
						goto IL_0074;
					case 2:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (355381553));
						goto IL_0074;
					case 1:
						{
							battleScriptComponent.ReplayPauseFrame = num2;
							return;
						}
						IL_0074:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((502051546), (value));
				goto IL_0046;
			}
		}

		[fsHideInInspector]
		public EScriptType ScriptType
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					default:
						battleScriptComponent2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (501059018));
						goto IL_0050;
					case 1:
						{
							battleScriptComponent.<ScriptType>k__BackingField = (EScriptType)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public bool bFake => ((((BattleScriptComponent)(this)).ScriptType == (EScriptType)(1)) ? 1 : 0) == 0;

		[fsHideInInspector]
		public int ForcedWinnerTeamId
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 1:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-936343890), (1228226071))));
						goto IL_0059;
					default:
						battleScriptComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 0:
						{
							battleScriptComponent.<ForcedWinnerTeamId>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public bool bSkipFinishPerform
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 2:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (511774222));
						goto IL_0050;
					default:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleScriptComponent.<bSkipFinishPerform>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public int fakeTurnStartFrame
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (217554791));
						goto IL_0050;
					default:
						battleScriptComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleScriptComponent.<fakeTurnStartFrame>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		[fsHideInInspector]
		public bool bFakeRoundEnd
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					default:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (459480861));
						goto IL_0050;
					case 2:
						{
							battleScriptComponent.<bFakeRoundEnd>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool ResetRandSeed
		{
			get
			{
				return bResetRandSeed;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0060;
				IL_0060:
				num = 2;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 2:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 3;
							continue;
						}
						goto IL_007a;
					case 3:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (261355925));
						goto IL_007a;
					case 0:
						{
							battleScriptComponent.bResetRandSeed = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E1((298860867), (value ? 1 : 0));
				goto IL_0060;
			}
		}

		public EngineRuntime Engine
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleScriptComponent battleScriptComponent = default;
				EngineRuntime engineRuntime = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					EngineRuntime engineRuntime2;
					switch (num)
					{
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						engineRuntime2 = engineRuntime;
						TraceRt.WO((engineRuntime2), (ExprUtility.Xor((2077839169), (1755364911))));
						goto IL_005a;
					default:
						battleScriptComponent2 = this;
						engineRuntime2 = value;
						if (TraceRt.On)
						{
							engineRuntime = engineRuntime2;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							break;
						}
						goto IL_005a;
					case 1:
						{
							battleScriptComponent.<Engine>k__BackingField = engineRuntime;
							return;
						}
						IL_005a:
						engineRuntime = engineRuntime2;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public DecisionContext DecisionCtx
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleScriptComponent battleScriptComponent = default;
				DecisionContext decisionContext = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					DecisionContext decisionContext2;
					switch (num)
					{
					case 1:
						battleScriptComponent2 = battleScriptComponent;
						decisionContext2 = decisionContext;
						TraceRt.WO((decisionContext2), (497475579));
						goto IL_004b;
					default:
						battleScriptComponent2 = this;
						decisionContext2 = value;
						if (TraceRt.On)
						{
							decisionContext = decisionContext2;
							battleScriptComponent = battleScriptComponent2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 0:
						{
							battleScriptComponent.<DecisionCtx>k__BackingField = decisionContext;
							return;
						}
						IL_004b:
						decisionContext = decisionContext2;
						battleScriptComponent = battleScriptComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public List<int> EditingTeamIds { get; }

		public FP DecisionCountDownTime => countDownTime;

		public bool DecisionForceOpen => bDecisionForceOpen;

		public bool RealStartBattleStarted => bRealStartBattle;

		public bool BattleEnded => bBattleEnd;

		public bool OpeningEnded => bOpEnd;

		public bool OpeningRunStarted => bOpRunStartStart;

		public bool OpeningRunEnded => bOpRunStartEnd;

		public int BattleId => curBattleID;

		public int TurnIndex => CurTurn;

		public int ExecutantTeamIndex => curExecutant;

		public int WaitPauseTeamId => waitRoundPauseTeamId;

		public int DirectorSkillTeamId => DirectorSkillTeamID;

		public cfg.numeric.ENumericId LastAgainstNumericId => lastAgainstNid;

		public TSVector AgainstMidPointPosition => AgainstMidPoint;

		public int LastAgainstWinnerTeam => LastAgainstWinner;

		public bool LastAgainstWasFirst => LastAgainstIsFirst;

		public List<int> RoundScore => CurRoundScore;

		public List<int> TotalScore => TotalRoundScore;

		public PassiveSkillInstance RoundFeature => curRoundFeature;

		public string RoundFeatureName => curRoundFeatureName;

		public string RoundFeatureDesc => curRoundFeatureDesc;

		public string RoundFeatureIcon => curRoundFeatureIcon;

		public List<int> SceneFeatureIds => SceneRoundFeatureList;

		public Dictionary<int, int> SceneFeatureResults => SceneRoundFeatureResult;

		public List<int> ExtraUnlockedFeatureIds => ShownExtraUnlockSFList;

		public Dictionary<long, Dictionary<cfg.battle_point_event.EStateTag, int>> StateTagCounts => StateList;

		public FakeBattleScript FakeScript => fakeSpt;

		public bool RealStartBattle => bRealStartBattle;

		public bool SkipOpening => bSkipOpening;

		public bool AutoReplayOperations
		{
			get
			{
				return bAutoReplayOperations;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_006b;
				IL_006b:
				num = 3;
				goto IL_0008;
				IL_0008:
				BattleScriptComponent battleScriptComponent = default;
				int num2 = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 1:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1364683139), (717912562))));
						goto IL_008c;
					case 3:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 1;
							continue;
						}
						goto IL_008c;
					case 2:
						{
							battleScriptComponent.bAutoReplayOperations = (byte)num2 != 0;
							return;
						}
						IL_008c:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((13177680), (value ? 1 : 0));
				goto IL_006b;
			}
		}

		public bool DebugPerformLog
		{
			get
			{
				return bDebugePerform;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 1;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					int num3;
					switch (num)
					{
					case 1:
						battleScriptComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleScriptComponent = battleScriptComponent2;
							num = 0;
							continue;
						}
						goto IL_0095;
					case 0:
						battleScriptComponent2 = battleScriptComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((1777664029), (-2117482286))));
						goto IL_0095;
					case 3:
						{
							battleScriptComponent.bDebugePerform = (byte)num2 != 0;
							return;
						}
						IL_0095:
						num2 = num3;
						battleScriptComponent = battleScriptComponent2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Multiply((1273921999), (-1778224908))), (value ? 1 : 0));
				goto IL_0034;
			}
		}

		public FP DebugStartDistance
		{
			get
			{
				return DebugeStartDis;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0085;
				IL_0085:
				num = 0;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				BattleScriptComponent battleScriptComponent = default;
				while (true)
				{
					BattleScriptComponent battleScriptComponent2;
					FP fP2;
					switch (num)
					{
					case 0:
						battleScriptComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							battleScriptComponent = battleScriptComponent2;
							num = 2;
							continue;
						}
						goto IL_009d;
					case 2:
						battleScriptComponent2 = battleScriptComponent;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Add((-1317108324), (1443166279))));
						goto IL_009d;
					case 1:
						{
							battleScriptComponent.DebugeStartDis = fP;
							return;
						}
						IL_009d:
						fP = fP2;
						battleScriptComponent = battleScriptComponent2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 70985010;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0085;
			}
		}

		public BattleScriptComponent()
		{
			preBattleType = (EPreBattleType)(1);
			BattleTeamList = new List<TeamEntity>();
			TLStateList = new Dictionary<long, Dictionary<cfg.battle_point_event.EStateTag, int>>();
			StateList = new Dictionary<long, Dictionary<cfg.battle_point_event.EStateTag, int>>();
			tmpPerformTrigger_B = new PerformTrigger();
			tmpPerformTrigger_A = new PerformTrigger();
			PerformTriggerList = new List<PerformTrigger>();
			PerformTriggerList_BP = new List<PerformBPTrigger>();
			SpChapterTriggerList_TL = new Dictionary<int, SpChapterTLTrigger>();
			SpChapterTriggerList_BP = new List<SpChapterBPTrigger>();
			Bp2PerformDic = new Dictionary<int, List<cfg.Perform.EPerformType>>();
			Bp2SpChaperDic = new Dictionary<int, List<int>>();
			Bp2SkillDic = new Dictionary<int, List<int>>();
			C2PerformActionDic = new Dictionary<int, Dictionary<cfg.Perform.EPerformAction, List<int>>>();
			C2BackStagePerformActionDic = new Dictionary<int, Dictionary<cfg.Perform.EPerformAction, List<int>>>();
			C2PerformTypeDic = new Dictionary<int, Dictionary<bool, Dictionary<bool, List<cfg.Perform.EPerformType>>>>();
			C2ChangeAtklDic = new Dictionary<int, List<int>>();
			C2ChangeDefDic = new Dictionary<int, List<int>>();
			C2SupportDic = new Dictionary<int, List<int>>();
			C2SkillDic = new Dictionary<int, List<int>>();
			C2FakeAtkDic = new Dictionary<int, List<int>>();
			C2MoveSkillDic = new Dictionary<int, Dictionary<cfg.attackCombo.EMoveSkillType, List<int>>>();
			performActionCache = new Dictionary<long, Dictionary<cfg.Perform.EPerformAction, List<performActionInfo>>>();
			performActionRandResultCache = new Dictionary<long, Dictionary<cfg.Perform.EPerformAction, CPerformAction>>();
			FakeSptCache = new Dictionary<int, List<int>>();
			skillTimeDic_Character = new Dictionary<long, Dictionary<int, int>>();
			skillGorupTimeDic_Character = new Dictionary<long, Dictionary<string, int>>();
			skillTimeDic_Team = new Dictionary<int, Dictionary<int, int>>();
			skillGorupTimeDic_Team = new Dictionary<int, Dictionary<string, int>>();
			skillTimeDic_Global = new Dictionary<int, int>();
			skillGorupTimeDic_Global = new Dictionary<string, int>();
			inputEvents = new List<string>();
			ChangeTurnDic = new Dictionary<int, int>();
			RoundTotal = 3;
			turnList = new List<BattleTurnInfo>();
			UsedFakeSptSet = new HashSet<int>();
			waitRoundPauseTeamId = -1;
			lastExecutant = -1;
			curSpChapterID = -1;
			SceneFeatureList = new List<int>();
			ShownExtraUnlockSFList = new List<int>();
			SceneRoundFeatureList = new List<int>();
			SceneRoundFeatureResult = new Dictionary<int, int>();
			FirstAgainstWinner = -1;
			LastAgainstWinner = -1;
			LastAgainstIsFirst = (byte)(1) != 0;
			CurRoundScore = new List<int>();
			TotalRoundScore = new List<int>();
			curRoundFeatureName = "";
			curRoundFeatureDesc = "";
			curRoundFeatureIcon = "";
			safeR = (FP)(ExprUtility.Xor((2145438344), (2145438343)));
			limitR = (FP)(25);
			farLimitR = (FP)(0x23965891 ^ 597055631);
			DebugePAtkSkillID = -1;
			DebugePDefSkillID = -1;
			DebugeStartDis = (FP)(0);
			ScriptType = (EScriptType)(1);
			ForcedWinnerTeamId = -1;
			Record = new BattleRecord();
			InputingKey = new Dictionary<int, HashSet<EInputKey>>();
			FrameLog = new BattleFrameLog<cfg.numeric.ENumericId>();
			DecisionCtx = new DecisionContext();
			EditingTeamIds = new List<int>();
			countDownTime = (FP)(0);
			base..ctor();
		}
	}
}
