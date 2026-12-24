namespace VGame.Battle.Model
{
	public sealed class BattleWorldSnapshot
	{
		private BattleWorldUnit[] units = new BattleWorldUnit[16];

		private BattleWorldUnit[] recycledUnits = new BattleWorldUnit[4];

		private BattleWorldTeam[] teams = new BattleWorldTeam[ExprUtility.Add((2018297415), (-2018297411))];

		private BattleWorldBuff[] buffs = new BattleWorldBuff[32];

		private BattleWorldSkill[] skills = new BattleWorldSkill[32];

		private int[] members = new int[16];

		private BattleWorldBackupConf[] backupConfs = new BattleWorldBackupConf[8];

		private int[] tactics = new int[8];

		private int[] tacticIdx = new int[8];

		private BattleWorldLogicBuff[] logicBuffs = new BattleWorldLogicBuff[32];

		private int[] featureIds = new int[8];

		private int[] featureResults = new int[8];

		private BattleWorldTokenState[] tokenStates = new BattleWorldTokenState[8];

		private BattleWorldStateTag[] stateTags = new BattleWorldStateTag[16];

		private int[] tacticFeatures = new int[16];

		private bool[] againstWins = new bool[8];

		private FP[] numerics = new FP[128];

		private int[] numericSlot;

		private readonly Dictionary<int, int> unitIndex = new Dictionary<int, int>(64);

		private int numericCount;

		public long Sequence { get; internal set; }

		public long Tick { get; internal set; }

		public int FrameIndex { get; internal set; }

		public int RoundBattleTick { get; internal set; }

		public int WinGroup { get; internal set; }

		public int TacticChangeIndex { get; internal set; }

		public bool RoundBegin { get; internal set; }

		public bool OpEnd { get; internal set; }

		public bool ControlBegin { get; internal set; }

		public bool Paused { get; internal set; }

		public int UnitCount { get; private set; }

		public int RecycledUnitCount { get; private set; }

		public int TeamCount { get; private set; }

		internal int BuffCount { get; private set; }

		internal int SkillCount { get; private set; }

		internal int MemberCount { get; private set; }

		internal int BackupConfCount { get; private set; }

		internal int TacticCount { get; private set; }

		public int MyTeamId { get; internal set; }

		public int OpponentTeamId { get; internal set; }

		public int ExecutantTeamId { get; internal set; }

		public int CurRound { get; internal set; }

		public int RoundTotal { get; internal set; }

		public bool RoundStarted { get; internal set; }

		public bool InBattle { get; internal set; }

		public bool InTimeScale { get; internal set; }

		public long FixedDeltaRaw { get; internal set; }

		public long OriginalFixedDeltaRaw { get; internal set; }

		public FP WorldFrameRemainder { get; internal set; }

		public int WaitPauseTeamId { get; internal set; }

		public int CurRoundScore0 { get; internal set; }

		public int CurRoundScore1 { get; internal set; }

		public int TotalRoundScore0 { get; internal set; }

		public int TotalRoundScore1 { get; internal set; }

		public int LastAgainstNid { get; internal set; }

		public int CurFeatureId { get; internal set; }

		public int CurFeatureType { get; internal set; }

		public string CurFeatureName { get; internal set; }

		public string CurFeatureIcon { get; internal set; }

		public string CurFeatureDesc { get; internal set; }

		public int FeatureCount { get; private set; }

		public bool BattleEnd { get; internal set; }

		public bool LastAgainstIsFirst { get; internal set; }

		public int LastAgainstWinnerTeamId { get; internal set; }

		public int CurSpChapterId { get; internal set; }

		public bool InPreBattle { get; internal set; }

		public bool RealStartBattle { get; internal set; }

		public int CurTurn { get; internal set; }

		public int ScriptFrame { get; internal set; }

		public TSVector AgainstMidPoint { get; internal set; }

		public int DirectorSkillTeamId { get; internal set; }

		public int BattleId { get; internal set; }

		public int SceneId { get; internal set; }

		public EPreBattleType PreBattleType { get; internal set; }

		public bool SkipOpening { get; internal set; }

		public bool EnemyTeamChangePending { get; internal set; }

		public bool ShowTeamEditorGuide { get; internal set; }

		public int ShownUnlockRoundMask { get; internal set; }

		public EBattleState DecisionState { get; internal set; }

		public EDecisionSubState DecisionSubState { get; internal set; }

		public bool LocalEditing { get; internal set; }

		public FP DecisionCountDownTime { get; internal set; }

		public bool DecisionForceOpen { get; internal set; }

		public BattleSettleSource Settle { get; internal set; }

		public bool Fail { get; internal set; }

		public int Seed { get; internal set; }

		public ePVEMode BattleMode { get; internal set; }

		public bool ManualInput { get; internal set; }

		public bool InitTeam { get; internal set; }

		public bool Inited { get; internal set; }

		public bool AutoReplayOperations { get; internal set; }

		public bool ResetRandSeed { get; internal set; }

		public int ReplayPauseFrame { get; internal set; }

		public EScriptType ScriptType { get; internal set; }

		public bool Fake { get; internal set; }

		public int FakeTurnStartFrame { get; internal set; }

		public int CurFakeTurn { get; internal set; }

		public bool DebugPerform { get; internal set; }

		public FP DebugStartDis { get; internal set; }

		public EAttackResult RoundTableSelfResult { get; internal set; }

		public EAttackResult RoundTableEnemyResult { get; internal set; }

		public EBattleRoundTableDebugResultMask RoundTableSelfSuppressed { get; internal set; }

		public EBattleRoundTableDebugResultMask RoundTableEnemySuppressed { get; internal set; }

		internal int LogicBuffCount { get; private set; }

		internal int TokenStateCount { get; private set; }

		internal int StateTagCount { get; private set; }

		internal int TacticFeatureCount { get; private set; }

		internal int AgainstWinCount { get; private set; }

		public BattleTurnDebugSample TurnDebug { get; internal set; }

		public int[] BonusSceneIds { get; internal set; }

		public int BonusSceneVersion { get; internal set; }

		public ref readonly BattleWorldUnit UnitAt(int index)
		{
			return ref units[index];
		}

		public ref readonly BattleWorldUnit RecycledUnitAt(int index)
		{
			return ref recycledUnits[index];
		}

		public ref readonly BattleWorldTeam TeamAt(int index)
		{
			return ref teams[index];
		}

		public bool TryGetUnitIndex(int logicId, out int index)
		{
			return unitIndex.TryGetValue(logicId, out index);
		}

		public int UnitIndexOf(int logicId)
		{
			switch (0)
			{
			default:
			{
				if (!unitIndex.TryGetValue(logicId, out var value))
				{
					return -1;
				}
				return value;
			}
			}
		}

		public int TeamIndexOf(int teamId)
		{
			int num2 = default;
						goto __obf_state_91_default;
			__obf_state_91_3:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_003f;
			__obf_state_91_default:
				num2 = 0;
				goto IL_003f;
			__obf_state_91_1:
				if (teams[num2].TeamId == teamId)
				{
					return num2;
				}
				goto __obf_state_91_3;
			__obf_state_91_2:
				{
					if (num2 < ((BattleWorldSnapshot)(this)).TeamCount)
					{
						goto __obf_state_91_1;
					}
					return -1;
				}
			IL_003f:
				goto __obf_state_91_2;


		}

		public int MemberAt(in BattleWorldTeam team, int index)
		{
			return members[team.MemberStart + index];
		}

		public BattleWorldBackupConf BackupConfAt(in BattleWorldTeam team, int index)
		{
			return backupConfs[ExprUtility.Add((team.BackupConfStart), (index))];
		}

		internal int MemberLogicIdAt(int index)
		{
			return members[index];
		}

		public bool IsExtraUnlockShown(int round)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (uint)(((BattleWorldSnapshot)(this)).ShownUnlockRoundMask & ExprUtility.ShiftLeft((ExprUtility.Xor((-2097817526), (-2097817525))), (round & (31)))) > (uint)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				num = (((uint)round >= (uint)32) ? 0 : 2);
			}
		}

		public int MainMemberOf(int teamId)
		{
			int num = 1;
			int num2 = default;
			ref BattleWorldTeam reference = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BattleWorldSnapshot)(this)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 0 : 4);
					break;
				case 0:
					reference = ref teams[num2];
					num = ((reference.MemberCount <= 0) ? 3 : 2);
					break;
				case 3:
					return 0;
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return members[reference.MemberStart];
				}
			}
		}

		public bool TryPositionOf(int logicId, out TSVector position)
		{
			int num;
			if (logicId != 0)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					position = units[value].Position;
					return (byte)(1) != 0;
				case 0:
					position = default;
					return (byte)(0) != 0;
				}
				if (!unitIndex.TryGetValue(logicId, out value))
				{
					break;
				}
				num = 1;
			}
			goto IL_0031;
		}

		public int OtherTeamOf(int teamId)
		{
			int num = 0;
			int teamId2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					teamId2 = teams[num2].TeamId;
					if (teamId2 != 0)
					{
						num = 2;
						break;
					}
					goto IL_0063;
				default:
					num2 = 0;
					goto IL_0053;
				case 3:
					num2 += 1;
					goto IL_0053;
				case 2:
					if (teamId2 != teamId)
					{
						return teamId2;
					}
					goto IL_0063;
				case 5:
					num = ((num2 >= ((BattleWorldSnapshot)(this)).TeamCount) ? 4 : 1);
					break;
				case 4:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0053:
					num = 5;
					break;
					IL_0063:
					num = 3;
					break;
				}
			}
		}

		public int TeamOfUnit(int logicId)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (units[num3].Type == (EEntityType)(4))
					{
						goto IL_00d8;
					}
					num = 3;
					break;
				default:
					num3 = ((BattleWorldSnapshot)(this)).UnitIndexOf((logicId));
					if (num3 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_00d8;
				case 3:
					num2 = ((BattleWorldSnapshot)(this)).UnitIndexOf((units[num3].RootLogicId));
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 1:
					return 0;
				case 0:
					return units[num3].Group;
				case 2:
					{
						return units[num2].Group;
					}
					IL_00d8:
					num = 1;
					break;
				}
			}
		}

		public ref readonly BattleWorldBuff BuffAt(int index)
		{
			return ref buffs[index];
		}

		public ref readonly BattleWorldSkill SkillAt(int index)
		{
			return ref skills[index];
		}

		public int TacticAt(int index)
		{
			return tactics[index];
		}

		public int TacticIdxAt(int index)
		{
			return tacticIdx[index];
		}

		public TacticInfo TacticInfoAt(int index)
		{
			return new TacticInfo((EAgainstTag)tactics[index], tacticIdx[index]);
		}

		public ref readonly BattleWorldLogicBuff LogicBuffAt(int index)
		{
			return ref logicBuffs[index];
		}

		public int FeatureIdAt(int index)
		{
			return featureIds[index];
		}

		public int FeatureResultAt(int index)
		{
			return featureResults[index];
		}

		public int SceneRoundFeature(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return featureIds[index];
				}
				num = (((uint)index < (uint)((BattleWorldSnapshot)(this)).FeatureCount) ? 1 : 2);
			}
		}

		public int SceneRoundFeatureResult(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((uint)index >= (uint)((BattleWorldSnapshot)(this)).FeatureCount)
					{
						return -1;
					}
					break;
				case 1:
					return featureResults[index];
				}
				num = 1;
			}
		}

		public ref readonly BattleWorldTokenState TokenStateAt(int index)
		{
			return ref tokenStates[index];
		}

		public int TokenState(int start, int count, ETokenType type)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 1;
					goto IL_008a;
				default:
					num2 = start;
					goto IL_008a;
				case 5:
					num = ((tokenStates[num2].Type == type) ? 2 : 1);
					break;
				case 2:
					return tokenStates[num2].State;
				case 0:
					num = ((num2 < start + count) ? 5 : 3);
					break;
				case 3:
					{
						return 0;
					}
					IL_008a:
					num = 0;
					break;
				}
			}
		}

		public ref readonly BattleWorldStateTag StateTagAt(int index)
		{
			return ref stateTags[index];
		}

		public int TacticFeatureCountOf(in BattleWorldTeam team, EAgainstTag tag)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return team.DodgeFeatureCount;
				case 0:
					return team.CrushFeatureCount;
				case 4:
					return team.BlockFeatureCount;
				case 2:
					return team.FocusFeatureCount;
				case 5:
					return 0;
				}
				num = (tag - (1)) switch
				{
					EAgainstTag.Dodge => 2, 
					EAgainstTag.Focus => 0, 
					EAgainstTag.Block => 1, 
					EAgainstTag.Nan => 4, 
					_ => 5, 
				};
			}
		}

		public int TacticFeatureAt(in BattleWorldTeam team, EAgainstTag tag, int index)
		{
			int num2 = default;
						goto __obf_state_92_default;
			__obf_state_92_3:
				if ((int)tag >= 4)
				{
					goto __obf_state_92_0;
				}
				goto IL_0075;
			__obf_state_92_0:
				num2 += team.FocusFeatureCount;
				goto IL_0075;
			__obf_state_92_4:
				num2 += team.DodgeFeatureCount;
				goto IL_009b;
			__obf_state_92_2:
				if ((int)tag >= 3)
				{
					goto __obf_state_92_4;
				}
				goto IL_009b;
			__obf_state_92_6:
				num2 += team.BlockFeatureCount;
				goto IL_005a;
			__obf_state_92_default:
				num2 = team.TacticFeatureStart;
				if ((int)tag >= 2)
				{
					goto __obf_state_92_6;
				}
				goto IL_005a;
			__obf_state_92_5:
				{
					return tacticFeatures[num2 + index];
				}
			IL_005a:
				goto __obf_state_92_2;
			IL_0075:
				goto __obf_state_92_5;
			IL_009b:
				goto __obf_state_92_3;


		}

		public bool AgainstWinAt(int index)
		{
			return againstWins[index];
		}

		public bool HasWonTactic(in BattleWorldTeam team, EAgainstTag tactic)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			EAgainstTag eAgainstTag = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 7:
					num = ((num2 < num3) ? 2 : 3);
					break;
				case 2:
					eAgainstTag = (EAgainstTag)((BattleWorldSnapshot)(this)).TacticAt((ExprUtility.Add((team.TacticStart), (num2))));
					if (eAgainstTag != EAgainstTag.Nan)
					{
						num = 0;
						break;
					}
					goto IL_00a9;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0053;
				default:
					num3 = Math.Min(((BattleWorldSnapshot)(this)).CurRound, Math.Min(team.AgainstWinCount, team.TacticCount));
					num2 = 0;
					goto IL_0053;
				case 6:
					if (((BattleWorldSnapshot)(this)).AgainstWinAt((ExprUtility.Add((team.AgainstWinStart), (num2)))))
					{
						num = 5;
						break;
					}
					goto IL_00a9;
				case 0:
					if (eAgainstTag == tactic)
					{
						num = 6;
						break;
					}
					goto IL_00a9;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00a9:
					num = 1;
					break;
					IL_0053:
					num = 7;
					break;
				}
			}
		}

		public FP Numeric(int numericStart, ENumericId id)
		{
			int num4 = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_93_default;
			__obf_state_93_5:
				num4 = (int)id;
				if ((uint)num4 >= (uint)numericSlot.Length)
				{
					return FP.Zero;
				}
				goto __obf_state_93_2;
			__obf_state_93_4:
				num2 = numericStart + num3;
				if ((uint)num2 >= (uint)numericCount)
				{
					return FP.Zero;
				}
				goto __obf_state_93_0;
			__obf_state_93_2:
				num3 = numericSlot[num4];
				if (num3 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return FP.Zero;
				}
				goto __obf_state_93_4;
			__obf_state_93_default:
				if (numericStart >= 0)
				{
					goto __obf_state_93_1;
				}
				goto IL_008d;
			__obf_state_93_1:
				if (numericSlot != null)
				{
					goto __obf_state_93_5;
				}
				goto IL_008d;
			__obf_state_93_0:
				{
					return numerics[num2];
				}
			IL_008d:
				return FP.Zero;


		}

		public bool HasNumeric(ENumericId id)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					num = ((numericSlot != null) ? 2 : 0);
					break;
				case 2:
					num2 = (int)id;
					num = (((uint)num2 >= (uint)numericSlot.Length) ? 3 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return ((numericSlot[num2] < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		internal void Clear()
		{
			((BattleWorldSnapshot)(this)).UnitCount = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).RecycledUnitCount = (0);
			((BattleWorldSnapshot)(this)).TeamCount = (0);
			((BattleWorldSnapshot)(this)).BuffCount = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).SkillCount = (0);
			((BattleWorldSnapshot)(this)).MemberCount = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).BackupConfCount = (0);
			((BattleWorldSnapshot)(this)).TacticCount = (0);
			((BattleWorldSnapshot)(this)).LogicBuffCount = (0);
			((BattleWorldSnapshot)(this)).FeatureCount = (0);
			((BattleWorldSnapshot)(this)).TokenStateCount = (0);
			((BattleWorldSnapshot)(this)).StateTagCount = (0);
			((BattleWorldSnapshot)(this)).TacticFeatureCount = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).AgainstWinCount = (0);
			numericCount = 0;
			unitIndex.Clear();
			((BattleWorldSnapshot)(this)).MyTeamId = (0);
			((BattleWorldSnapshot)(this)).OpponentTeamId = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).ExecutantTeamId = (0);
			((BattleWorldSnapshot)(this)).CurRound = (-1);
			((BattleWorldSnapshot)(this)).RoundTotal = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).RoundStarted = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).InBattle = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).InTimeScale = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).FixedDeltaRaw = (0);
			((BattleWorldSnapshot)(this)).OriginalFixedDeltaRaw = (0);
			((BattleWorldSnapshot)(this)).WorldFrameRemainder = (FP.Zero);
			((BattleWorldSnapshot)(this)).WaitPauseTeamId = (-1);
			((BattleWorldSnapshot)(this)).CurRoundScore0 = (0);
			((BattleWorldSnapshot)(this)).CurRoundScore1 = (0);
			((BattleWorldSnapshot)(this)).TotalRoundScore0 = (0);
			((BattleWorldSnapshot)(this)).TotalRoundScore1 = (0);
			((BattleWorldSnapshot)(this)).LastAgainstNid = (0);
			((BattleWorldSnapshot)(this)).CurFeatureId = (0);
			((BattleWorldSnapshot)(this)).CurFeatureType = (0);
			((BattleWorldSnapshot)(this)).CurFeatureName = (string)("");
			((BattleWorldSnapshot)(this)).CurFeatureIcon = (string)("");
			((BattleWorldSnapshot)(this)).CurFeatureDesc = (string)("");
			((BattleWorldSnapshot)(this)).BattleEnd = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).LastAgainstIsFirst = (((byte)(1))) != 0;
			((BattleWorldSnapshot)(this)).LastAgainstWinnerTeamId = (-1);
			((BattleWorldSnapshot)(this)).CurSpChapterId = (-1);
			((BattleWorldSnapshot)(this)).InPreBattle = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).RealStartBattle = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).CurTurn = (0);
			((BattleWorldSnapshot)(this)).ScriptFrame = (0);
			((BattleWorldSnapshot)(this)).AgainstMidPoint = (TSVector.zero);
			((BattleWorldSnapshot)(this)).DirectorSkillTeamId = (0);
			((BattleWorldSnapshot)(this)).BattleId = (-1);
			((BattleWorldSnapshot)(this)).SceneId = (0);
			((BattleWorldSnapshot)(this)).PreBattleType = (EPreBattleType)(1);
			((BattleWorldSnapshot)(this)).SkipOpening = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).EnemyTeamChangePending = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).ShowTeamEditorGuide = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).ShownUnlockRoundMask = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).DecisionState = (EBattleState)(0);
			((BattleWorldSnapshot)(this)).DecisionSubState = (EDecisionSubState)(0);
			((BattleWorldSnapshot)(this)).LocalEditing = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).DecisionCountDownTime = (FP.Zero);
			((BattleWorldSnapshot)(this)).DecisionForceOpen = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).Settle = (BattleSettleSource)(null);
			((BattleWorldSnapshot)(this)).Fail = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).Seed = (0);
			((BattleWorldSnapshot)(this)).BattleMode = (ePVEMode)(0);
			((BattleWorldSnapshot)(this)).ManualInput = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).InitTeam = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).Inited = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).AutoReplayOperations = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((BattleWorldSnapshot)(this)).ResetRandSeed = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).ReplayPauseFrame = (0);
			((BattleWorldSnapshot)(this)).ScriptType = (VGame.Battle.Model.EScriptType)(1);
			((BattleWorldSnapshot)(this)).Fake = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).FakeTurnStartFrame = (0);
			((BattleWorldSnapshot)(this)).CurFakeTurn = (ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).DebugPerform = (((byte)(0))) != 0;
			((BattleWorldSnapshot)(this)).DebugStartDis = (FP.Zero);
			((BattleWorldSnapshot)(this)).RoundTableSelfResult = (EAttackResult)(ExprUtility.Multiply((-1691519837), (0)));
			((BattleWorldSnapshot)(this)).RoundTableEnemyResult = (EAttackResult)(0);
			((BattleWorldSnapshot)(this)).RoundTableSelfSuppressed = (EBattleRoundTableDebugResultMask)(((byte)ExprUtility.Multiply((-1691519837), (0))));
			((BattleWorldSnapshot)(this)).RoundTableEnemySuppressed = (EBattleRoundTableDebugResultMask)(((byte)ExprUtility.Multiply((-1691519837), (0))));
			((BattleWorldSnapshot)(this)).TurnDebug = (BattleTurnDebugSample)(null);
			((BattleWorldSnapshot)(this)).BonusSceneIds = (null);
			((BattleWorldSnapshot)(this)).BonusSceneVersion = (-1);
		}

		internal void BindNumericMap(int[] slot)
		{
			numericSlot = slot;
		}

		internal ref BattleWorldUnit UnitRef(int index)
		{
			return ref units[index];
		}

		internal unsafe ref BattleWorldUnit AddUnit(int logicId)
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldUnit>(ref *(BattleWorldUnit[]*)((UIntPtr)Unsafe.AsPointer(ref units)), (((BattleWorldSnapshot)(this)).UnitCount + (1)));
			unitIndex[logicId] = ((BattleWorldSnapshot)(this)).UnitCount;
			BattleWorldUnit[] array = units;
			int num = ((BattleWorldSnapshot)(this)).UnitCount;
			((BattleWorldSnapshot)(this)).UnitCount = (ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))));
			return ref array[num];
		}

		internal unsafe ref BattleWorldUnit AddRecycledUnit()
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldUnit>(ref *(BattleWorldUnit[]*)((UIntPtr)Unsafe.AsPointer(ref recycledUnits)), (((BattleWorldSnapshot)(this)).RecycledUnitCount + ExprUtility.Xor((-2097817526), (-2097817525))));
			BattleWorldUnit[] array = recycledUnits;
			int num = ((BattleWorldSnapshot)(this)).RecycledUnitCount;
			((BattleWorldSnapshot)(this)).RecycledUnitCount = (ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))));
			return ref array[num];
		}

		internal unsafe ref BattleWorldTeam AddTeam()
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldTeam>(ref *(BattleWorldTeam[]*)((UIntPtr)Unsafe.AsPointer(ref teams)), (((BattleWorldSnapshot)(this)).TeamCount + ExprUtility.Xor((-2097817526), (-2097817525))));
			BattleWorldTeam[] array = teams;
			int num = ((BattleWorldSnapshot)(this)).TeamCount;
			((BattleWorldSnapshot)(this)).TeamCount = (num + (1));
			return ref array[num];
		}

		internal unsafe ref BattleWorldBuff AddBuff()
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldBuff>(ref *(BattleWorldBuff[]*)((UIntPtr)Unsafe.AsPointer(ref buffs)), (((BattleWorldSnapshot)(this)).BuffCount + (1)));
			BattleWorldBuff[] array = buffs;
			int num = ((BattleWorldSnapshot)(this)).BuffCount;
			((BattleWorldSnapshot)(this)).BuffCount = (num + (1));
			return ref array[num];
		}

		internal unsafe ref BattleWorldSkill AddSkill()
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldSkill>(ref *(BattleWorldSkill[]*)((UIntPtr)Unsafe.AsPointer(ref skills)), (((BattleWorldSnapshot)(this)).SkillCount + (1)));
			BattleWorldSkill[] array = skills;
			int num = ((BattleWorldSnapshot)(this)).SkillCount;
			((BattleWorldSnapshot)(this)).SkillCount = (num + ExprUtility.Xor((-2097817526), (-2097817525)));
			return ref array[num];
		}

		internal unsafe void AddMember(int logicId)
		{
			BattleWorldSnapshot.EnsureCapacity<int>(ref *(int[]*)((UIntPtr)Unsafe.AsPointer(ref members)), (((BattleWorldSnapshot)(this)).MemberCount + (1)));
			int[] array = members;
			int num = ((BattleWorldSnapshot)(this)).MemberCount;
			((BattleWorldSnapshot)(this)).MemberCount = (num + (1));
			array[num] = logicId;
		}

		internal unsafe ref BattleWorldBackupConf AddBackupConf()
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldBackupConf>(ref *(BattleWorldBackupConf[]*)((UIntPtr)Unsafe.AsPointer(ref backupConfs)), (ExprUtility.Add((((BattleWorldSnapshot)(this)).BackupConfCount), (1))));
			BattleWorldBackupConf[] array = backupConfs;
			int num = ((BattleWorldSnapshot)(this)).BackupConfCount;
			((BattleWorldSnapshot)(this)).BackupConfCount = (ExprUtility.Add((num), (1)));
			return ref array[num];
		}

		internal unsafe void AddTactic(int type, int idx)
		{
			BattleWorldSnapshot.EnsureCapacity<int>(ref *(int[]*)((UIntPtr)Unsafe.AsPointer(ref tactics)), (((BattleWorldSnapshot)(this)).TacticCount + (1)));
			BattleWorldSnapshot.EnsureCapacity<int>(ref *(int[]*)((UIntPtr)Unsafe.AsPointer(ref tacticIdx)), (ExprUtility.Add((((BattleWorldSnapshot)(this)).TacticCount), (1))));
			tactics[((BattleWorldSnapshot)(this)).TacticCount] = type;
			tacticIdx[((BattleWorldSnapshot)(this)).TacticCount] = idx;
			int num = ((BattleWorldSnapshot)(this)).TacticCount;
			((BattleWorldSnapshot)(this)).TacticCount = (num + (1));
		}

		internal unsafe ref BattleWorldLogicBuff AddLogicBuff()
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldLogicBuff>(ref *(BattleWorldLogicBuff[]*)((UIntPtr)Unsafe.AsPointer(ref logicBuffs)), (((BattleWorldSnapshot)(this)).LogicBuffCount + ExprUtility.Xor((-2097817526), (-2097817525))));
			BattleWorldLogicBuff[] array = logicBuffs;
			int num = ((BattleWorldSnapshot)(this)).LogicBuffCount;
			((BattleWorldSnapshot)(this)).LogicBuffCount = (num + (1));
			return ref array[num];
		}

		internal unsafe void AddFeature(int id, int result)
		{
			BattleWorldSnapshot.EnsureCapacity<int>(ref *(int[]*)((UIntPtr)Unsafe.AsPointer(ref featureIds)), (((BattleWorldSnapshot)(this)).FeatureCount + (1)));
			BattleWorldSnapshot.EnsureCapacity<int>(ref *(int[]*)((UIntPtr)Unsafe.AsPointer(ref featureResults)), (ExprUtility.Add((((BattleWorldSnapshot)(this)).FeatureCount), (1))));
			featureIds[((BattleWorldSnapshot)(this)).FeatureCount] = id;
			featureResults[((BattleWorldSnapshot)(this)).FeatureCount] = result;
			int num = ((BattleWorldSnapshot)(this)).FeatureCount;
			((BattleWorldSnapshot)(this)).FeatureCount = (ExprUtility.Add((num), (1)));
		}

		internal unsafe void AddTokenState(ETokenType type, int state)
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldTokenState>(ref *(BattleWorldTokenState[]*)((UIntPtr)Unsafe.AsPointer(ref tokenStates)), (((BattleWorldSnapshot)(this)).TokenStateCount + (1)));
			BattleWorldTokenState[] array = tokenStates;
			int num = ((BattleWorldSnapshot)(this)).TokenStateCount;
			((BattleWorldSnapshot)(this)).TokenStateCount = (num + ExprUtility.Xor((-2097817526), (-2097817525)));
			array[num] = new BattleWorldTokenState
			{
				Type = type,
				State = state
			};
		}

		internal unsafe void AddStateTag(EStateTag tag, int count)
		{
			BattleWorldSnapshot.EnsureCapacity<BattleWorldStateTag>(ref *(BattleWorldStateTag[]*)((UIntPtr)Unsafe.AsPointer(ref stateTags)), (ExprUtility.Add((((BattleWorldSnapshot)(this)).StateTagCount), (1))));
			BattleWorldStateTag[] array = stateTags;
			int num = ((BattleWorldSnapshot)(this)).StateTagCount;
			((BattleWorldSnapshot)(this)).StateTagCount = (num + (1));
			array[num] = new BattleWorldStateTag
			{
				Tag = tag,
				Count = count
			};
		}

		internal unsafe void AddTacticFeature(int id)
		{
			BattleWorldSnapshot.EnsureCapacity<int>(ref *(int[]*)((UIntPtr)Unsafe.AsPointer(ref tacticFeatures)), (ExprUtility.Add((((BattleWorldSnapshot)(this)).TacticFeatureCount), (1))));
			int[] array = tacticFeatures;
			int num = ((BattleWorldSnapshot)(this)).TacticFeatureCount;
			((BattleWorldSnapshot)(this)).TacticFeatureCount = (num + (1));
			array[num] = id;
		}

		internal unsafe void AddAgainstWin(bool win)
		{
			BattleWorldSnapshot.EnsureCapacity<bool>(ref *(bool[]*)((UIntPtr)Unsafe.AsPointer(ref againstWins)), (((BattleWorldSnapshot)(this)).AgainstWinCount + (1)));
			bool[] array = againstWins;
			int num = ((BattleWorldSnapshot)(this)).AgainstWinCount;
			((BattleWorldSnapshot)(this)).AgainstWinCount = (num + (1));
			array[num] = win;
		}

		internal unsafe int BeginNumerics(int count)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (count <= 0)
					{
						return -1;
					}
					break;
				case 1:
				{
					int num2 = numericCount;
					BattleWorldSnapshot.EnsureCapacity<FP>(ref *(FP[]*)((UIntPtr)Unsafe.AsPointer(ref numerics)), (num2 + count));
					numericCount = num2 + count;
					return num2;
				}
				}
				num = 1;
			}
		}

		internal void SetNumeric(int index, FP value)
		{
			numerics[index] = value;
		}

		private static void EnsureCapacity<T>(ref T[] array, int need)
		{
			if (need > array.Length)
			{
				int num = array.Length;
				if (num < ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 4;
				}
				while (num < need)
				{
					num *= 2;
				}
				Array.Resize(ref array, num);
			}
		}

		internal long EstimatePayloadBytes()
		{
			return ExprUtility.Add((ExprUtility.Add((ExprUtility.Add((ExprUtility.Add((ExprUtility.Add((0 + BattleWorldSnapshot.Bytes<BattleWorldUnit>((units))), (BattleWorldSnapshot.Bytes<BattleWorldUnit>((recycledUnits))))), (BattleWorldSnapshot.Bytes<BattleWorldTeam>((teams)))) + BattleWorldSnapshot.Bytes<BattleWorldBuff>((buffs)) + BattleWorldSnapshot.Bytes<BattleWorldSkill>((skills)) + BattleWorldSnapshot.Bytes<int>((members)) + BattleWorldSnapshot.Bytes<BattleWorldBackupConf>((backupConfs))), (BattleWorldSnapshot.Bytes<int>((tactics)))) + BattleWorldSnapshot.Bytes<int>((tacticIdx)) + BattleWorldSnapshot.Bytes<BattleWorldLogicBuff>((logicBuffs)) + BattleWorldSnapshot.Bytes<int>((featureIds)) + BattleWorldSnapshot.Bytes<int>((featureResults))), (BattleWorldSnapshot.Bytes<BattleWorldTokenState>((tokenStates)))) + BattleWorldSnapshot.Bytes<BattleWorldStateTag>((stateTags)) + BattleWorldSnapshot.Bytes<int>((tacticFeatures))), (BattleWorldSnapshot.Bytes<bool>((againstWins)))) + BattleWorldSnapshot.Bytes<FP>((numerics)) + BattleWorldSnapshot.Bytes<int>((numericSlot));
		}

		private static long Bytes<T>(T[] array)
		{
			if (array == null)
			{
				return 0;
			}
			return (long)Unsafe.SizeOf<T>() * (long)array.Length;
		}
	}
}
