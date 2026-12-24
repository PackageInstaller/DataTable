namespace VGame.YIUI.PVPBattleRecordDetails
{
	[FriendOf(typeof(YIUI_PVPBattleRecordDetailsComponent))]
	public static class YIUI_PVPBattleRecordDetailsComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadDetail>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public YIUI_PVPBattleRecordDetailsComponent self;

			public long id;

			private int <version>5__2;

			private PVPArenaComponent <arena>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 6);
					bool flag2 = default;
					ETTask<bool> eTTask = default;
					ulong num3 = default;
					PlayerComponent playerComponent = default;
					PvpHistoryDetailInfo pvpHistoryDetailInfo = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_0303;
						case 11:
							eTTask = ((ETTask<bool>)(((PVPPeakComponent)(((PVPArenaComponent)(<arena>5__3)).PeakComp())).PVPHistoryDetailReq((id)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02df;
						case 8:
							if (<arena>5__3 != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_02d7;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02df;
						default:
							<version>5__2 = (self.DataVersion += 1);
							<arena>5__3 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (<arena>5__3 != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0303;
						case 5:
							num3 = ((PlayerComponent)(playerComponent)).GID;
							goto IL_0120;
						case 0:
							num2 = ((self.DataVersion == <version>5__2) ? 12 : 10);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							pvpHistoryDetailInfo = ((PVPArenaComponent)(<arena>5__3)).PeakComp().CurPvpHistoryDetail;
							goto IL_02d7;
						case 9:
							YIUI_PVPBattleRecordDetailsComponentSystem.ClearLists((YIUI_PVPBattleRecordDetailsComponent)(self));
							self.TimeDes = string.Empty;
							self.IsWin = (byte)(0) != 0;
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 13:
							num3 = (ulong)(0);
							playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
							if (playerComponent != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0120;
						case 12:
							pvpHistoryDetailInfo = null;
							if (flag2)
							{
								num2 = 8;
								continue;
							}
							goto IL_02d7;
						case 4:
							if (((PvpHistoryDetailInfo)(pvpHistoryDetailInfo)).Id != (ulong)id)
							{
								goto IL_0114;
							}
							num2 = 13;
							continue;
						case 10:
							flag = (byte)(0) != 0;
							break;
						case 2:
							{
								((YIUI_PVPBattleRecordDetailsComponent)(self)).Build((PvpHistoryDetailInfo)(pvpHistoryDetailInfo), (num3));
								flag = (byte)(1) != 0;
								break;
							}
							IL_02df:
							num2 = 14;
							continue;
							IL_02d7:
							if (pvpHistoryDetailInfo != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0114;
							IL_0114:
							num2 = 9;
							continue;
							IL_0120:
							num2 = 2;
							continue;
							IL_0303:
							num2 = 0;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<arena>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<arena>5__3 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int MaxBattleCharacters = 3;

		public static void InvalidateDetail(this YIUI_PVPBattleRecordDetailsComponent self)
		{
			self.DataVersion += 1;
		}

		[AsyncStateMachine(typeof(<LoadDetail>d__1))]
		public unsafe static ETTask<bool> LoadDetail(this YIUI_PVPBattleRecordDetailsComponent self, long id)
		{
			<LoadDetail>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void Build(this YIUI_PVPBattleRecordDetailsComponent self, PvpHistoryDetailInfo detail, ulong myGid)
		{
			int num = 8;
			FightDetail fightDetail = default;
			int num3 = default;
			PvpHisotryDetailTeamInfo pvpHisotryDetailTeamInfo = default;
			YIUI_PVPBattleRecordDetailsComponent yIUI_PVPBattleRecordDetailsComponent2 = default;
			YIUI_PVPBattleRecordDetailsComponent yIUI_PVPBattleRecordDetailsComponent3 = default;
			int isWin = default;
			while (true)
			{
				YIUI_PVPBattleRecordDetailsComponent yIUI_PVPBattleRecordDetailsComponent;
				int num2;
				switch (num)
				{
				case 5:
					fightDetail = ((RepeatedField<FightDetail>)(((PvpHistoryDetailInfo)(detail)).ResultList))[(num3)];
					goto IL_013f;
				case 6:
					num3 += 1;
					goto IL_0107;
				case 9:
					pvpHisotryDetailTeamInfo = ((RepeatedField<PvpHisotryDetailTeamInfo>)(((PvpHistoryDetailInfo)(detail)).TeamList))[(num3)];
					fightDetail = null;
					if (num3 < ((RepeatedField<FightDetail>)(((PvpHistoryDetailInfo)(detail)).ResultList)).Count)
					{
						num = 5;
						break;
					}
					goto IL_013f;
				default:
					self.TimeDes = YIUI_PVPBattleRecordDetailsComponentSystem.FormatBattleDuration((PvpHistoryDetailInfo)(detail));
					if (((PvpHistoryDetailInfo)(detail)).Result != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						yIUI_PVPBattleRecordDetailsComponent2 = self;
						num = 0;
					}
					else
					{
						yIUI_PVPBattleRecordDetailsComponent2 = self;
						num = 4;
					}
					break;
				case 10:
					yIUI_PVPBattleRecordDetailsComponent3.IsWin = (byte)isWin != 0;
					YIUI_PVPBattleRecordDetailsComponentSystem.ClearLists((YIUI_PVPBattleRecordDetailsComponent)(self));
					num3 = 0;
					goto IL_0107;
				case 1:
					num = ((num3 >= ((RepeatedField<PvpHisotryDetailTeamInfo>)(((PvpHistoryDetailInfo)(detail)).TeamList)).Count) ? 3 : 9);
					break;
				case 7:
					YIUI_PVPBattleRecordDetailsComponentSystem.FillTeam((List<BattleDataCardData>)(self.MyBattleCards), (List<CharacterAttriCellData>)(self.MyAttriCells), (List<SkillStatisticsCellData>)(self.MySkillCells), (PvpHisotryDetailTeamInfo)(pvpHisotryDetailTeamInfo), (FightDetail)(fightDetail));
					goto IL_0112;
				case 11:
					num = ((((PvpHisotryDetailTeamInfo)(pvpHisotryDetailTeamInfo)).Gid == myGid) ? 7 : 2);
					break;
				case 2:
					YIUI_PVPBattleRecordDetailsComponentSystem.FillTeam((List<BattleDataCardData>)(self.EnemyBattleCards), (List<CharacterAttriCellData>)(self.EnemyAttriCells), (List<SkillStatisticsCellData>)(self.EnemySkillCells), (PvpHisotryDetailTeamInfo)(pvpHisotryDetailTeamInfo), (FightDetail)(fightDetail));
					goto IL_0112;
				case 0:
					yIUI_PVPBattleRecordDetailsComponent = yIUI_PVPBattleRecordDetailsComponent2;
					num2 = ((((PvpHistoryDetailInfo)(detail)).Result == 3) ? 1 : 0);
					goto IL_0212;
				case 4:
					yIUI_PVPBattleRecordDetailsComponent = yIUI_PVPBattleRecordDetailsComponent2;
					num2 = 1;
					goto IL_0212;
				case 3:
					{
						YIUI_PVPBattleRecordDetailsComponentSystem.FillStrategy((YIUI_PVPBattleRecordDetailsComponent)(self), (PvpHistoryDetailInfo)(detail), (myGid));
						YIUI_PVPBattleRecordDetailsComponentSystem.MarkMvp((YIUI_PVPBattleRecordDetailsComponent)(self));
						self.MyTeamDamage = YIUI_PVPBattleRecordDetailsComponentSystem.SumTeamStat((List<BattleDataCardData>)(self.MyBattleCards), (ExprUtility.Multiply((-1691519837), (0))));
						self.MyTeamTaken = YIUI_PVPBattleRecordDetailsComponentSystem.SumTeamStat((List<BattleDataCardData>)(self.MyBattleCards), (ExprUtility.Xor((-2097817526), (-2097817525))));
						self.MyTeamHeal = YIUI_PVPBattleRecordDetailsComponentSystem.SumTeamStat((List<BattleDataCardData>)(self.MyBattleCards), (2));
						self.EnemyTeamDamage = YIUI_PVPBattleRecordDetailsComponentSystem.SumTeamStat((List<BattleDataCardData>)(self.EnemyBattleCards), (ExprUtility.Multiply((-1691519837), (0))));
						self.EnemyTeamTaken = YIUI_PVPBattleRecordDetailsComponentSystem.SumTeamStat((List<BattleDataCardData>)(self.EnemyBattleCards), (1));
						self.EnemyTeamHeal = YIUI_PVPBattleRecordDetailsComponentSystem.SumTeamStat((List<BattleDataCardData>)(self.EnemyBattleCards), (2));
						return;
					}
					IL_0212:
					isWin = num2;
					yIUI_PVPBattleRecordDetailsComponent3 = yIUI_PVPBattleRecordDetailsComponent;
					num = 10;
					break;
					IL_0112:
					num = 6;
					break;
					IL_013f:
					num = 11;
					break;
					IL_0107:
					num = 1;
					break;
				}
			}
		}

		private static void ClearLists(YIUI_PVPBattleRecordDetailsComponent self)
		{
			self.MyBattleCards.Clear();
			self.EnemyBattleCards.Clear();
			self.MyAttriCells.Clear();
			self.EnemyAttriCells.Clear();
			self.MySkillCells.Clear();
			self.EnemySkillCells.Clear();
			self.StrategyRounds.Clear();
			self.MyTeamDamage = 0;
			self.MyTeamTaken = 0;
			self.MyTeamHeal = 0;
			self.EnemyTeamDamage = ExprUtility.Multiply((-1691519837), (0));
			self.EnemyTeamTaken = 0;
			self.EnemyTeamHeal = 0;
		}

		private static void FillTeam(List<BattleDataCardData> battleList, List<CharacterAttriCellData> attriList, List<SkillStatisticsCellData> skillList, PvpHisotryDetailTeamInfo team, FightDetail fight)
		{
			int num = 10;
			int num7 = default;
			CellBoxBoardCharacterInfoMsg cellBoxBoardCharacterInfoMsg = default;
			int num2 = default;
			FightDetailCharacter fightDetailCharacter = default;
			List<CellBoxBoardCharacterInfoMsg> list3 = default;
			int num8 = default;
			string name = default;
			object obj = default;
			CCharacter cCharacter = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
			string subName = default;
			object obj2 = default;
			int damage = default;
			int taken = default;
			int heal = default;
			int stress = default;
			long score = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> dictionary = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			while (true)
			{
				string text2;
				string text;
				switch (num)
				{
				case 14:
					num7 = ((CellBoxBoardCharacterVtypeInfoMsg)(((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).VtypeList))[(0)])).VtypeId;
					goto IL_0323;
				case 4:
					if (num2 >= ((RepeatedField<FightDetailCharacterRound>)(((FightDetailCharacter)(fightDetailCharacter)).CharacterRoundList)).Count)
					{
						goto IL_050b;
					}
					num = 15;
					continue;
				case 1:
					cellBoxBoardCharacterInfoMsg = list3[num8];
					num7 = 0;
					num = ((((RepeatedField<int>)(((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).SelectVtypeIdList)).Count > ExprUtility.Multiply((-1691519837), (0))) ? 8 : 12);
					continue;
				case 11:
					name = (string)obj;
					if (cCharacter == null)
					{
						text2 = string.Empty;
						break;
					}
					num = 3;
					continue;
				case 6:
					if (num8 >= list3.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 9:
					text = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
					goto IL_05ae;
				default:
					cellBoxBoardInfoMsg = YIUI_PVPBattleRecordDetailsComponentSystem.GetBoard((PvpHisotryDetailTeamInfo)(team));
					if (cellBoxBoardInfoMsg == null)
					{
						return;
					}
					num = 16;
					continue;
				case 12:
					if (((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).VtypeList)).Count > 0)
					{
						num = 14;
						continue;
					}
					goto IL_0323;
				case 8:
					num7 = ((RepeatedField<int>)(((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).SelectVtypeIdList))[(0)];
					goto IL_0323;
				case 5:
					subName = (string)obj2;
					damage = 0;
					taken = 0;
					heal = 0;
					stress = 0;
					score = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					num4 = 0;
					num5 = 0;
					num6 = 0;
					if (fightDetailCharacter != null)
					{
						num = 7;
						continue;
					}
					goto IL_050b;
				case 7:
					damage = ((FightDetailCharacter)(fightDetailCharacter)).OutputDamage;
					taken = ((FightDetailCharacter)(fightDetailCharacter)).SufferDamage;
					heal = ((FightDetailCharacter)(fightDetailCharacter)).HealHp;
					stress = ((FightDetailCharacter)(fightDetailCharacter)).RemainStress;
					score = ((FightDetailCharacter)(fightDetailCharacter)).BattleScore;
					if (((FightDetailCharacter)(fightDetailCharacter)).CharacterRoundList != null)
					{
						num = 2;
						continue;
					}
					goto IL_050b;
				case 16:
					dictionary = YIUI_PVPBattleRecordDetailsComponentSystem.BuildTeamAttr((PvpHisotryDetailTeamInfo)(team));
					list3 = YIUI_PVPBattleRecordDetailsComponentSystem.CollectBattleCharacters((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg));
					num8 = 0;
					goto IL_0165;
				case 0:
				{
					RecordHeadData recordHeadData = new RecordHeadData();
					recordHeadData.Ip = iPCharacterEnum;
					recordHeadData.Name = name;
					recordHeadData.SubName = subName;
					recordHeadData.Score = score;
					RecordTokenData recordTokenData = new RecordTokenData();
					recordTokenData.Stress = stress;
					recordTokenData.Dodge = num3;
					recordTokenData.Block = num4;
					recordTokenData.Counter = num5;
					recordTokenData.Crit = num6;
					List<SkillRecordData> list = new List<SkillRecordData>();
					List<SkillRecordData> list2 = new List<SkillRecordData>();
					YIUI_PVPBattleRecordDetailsComponentSystem.FillSkills((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg), (num7), (FightDetailCharacter)(fightDetailCharacter), (List<SkillRecordData>)(list), (List<SkillRecordData>)(list2));
					BattleDataCardData battleDataCardData = new BattleDataCardData();
					battleDataCardData.Head = recordHeadData;
					battleDataCardData.Damage = damage;
					battleDataCardData.Taken = taken;
					battleDataCardData.Heal = heal;
					battleList.Add(battleDataCardData);
					CharacterAttriCellData characterAttriCellData = new CharacterAttriCellData();
					characterAttriCellData.Head = recordHeadData;
					characterAttriCellData.Token = recordTokenData;
					characterAttriCellData.ActiveSkills = list;
					characterAttriCellData.PassiveSkills = list2;
					YIUI_PVPBattleRecordDetailsComponentSystem.FillShowAttrs((CharacterAttriCellData)(characterAttriCellData), (num7), (Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>>)(dictionary));
					attriList.Add(characterAttriCellData);
					SkillStatisticsCellData skillStatisticsCellData = new SkillStatisticsCellData();
					skillStatisticsCellData.Head = recordHeadData;
					skillStatisticsCellData.Token = recordTokenData;
					skillStatisticsCellData.ActiveSkills = list;
					skillStatisticsCellData.PassiveSkills = list2;
					skillList.Add(skillStatisticsCellData);
					num8 += 1;
					goto IL_0165;
				}
				case 3:
					text2 = ((CUnit)(cCharacter)).Name;
					break;
				case 13:
					fightDetailCharacter = YIUI_PVPBattleRecordDetailsComponentSystem.FindFight((FightDetail)(fight), (num7));
					iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((CellBoxBoardCharacterInfoMsg)(cellBoxBoardCharacterInfoMsg)).IpId;
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num7));
					if (cIPCharacter == null)
					{
						text = string.Empty;
						goto IL_05ae;
					}
					num = 9;
					continue;
				case 15:
				{
					FightDetailCharacterRound fightDetailCharacterRound = ((RepeatedField<FightDetailCharacterRound>)(((FightDetailCharacter)(fightDetailCharacter)).CharacterRoundList))[(num2)];
					num3 = ExprUtility.Add((num3), (((FightDetailCharacterRound)(fightDetailCharacterRound)).DodgeCount));
					num4 += ((FightDetailCharacterRound)(fightDetailCharacterRound)).BlockCount;
					num5 += ((FightDetailCharacterRound)(fightDetailCharacterRound)).CounterHitCount;
					num6 += ((FightDetailCharacterRound)(fightDetailCharacterRound)).CriticalHitCount;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e2;
				}
				case 2:
					{
						num2 = 0;
						goto IL_02e2;
					}
					IL_02e2:
					num = 4;
					continue;
					IL_0165:
					num = 6;
					continue;
					IL_050b:
					num = 0;
					continue;
					IL_0323:
					num = 13;
					continue;
					IL_05ae:
					obj = text;
					num = 11;
					continue;
				}
				obj2 = text2;
				num = 5;
			}
		}

		private static Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> BuildTeamAttr(PvpHisotryDetailTeamInfo team)
		{
			if (team != null)
			{
				int num = 2;
				TeamSaveData teamSaveData2 = default;
				PVPArenaComponent pVPArenaComponent = default;
				Scene clientScene = default;
				TeamPresetComponent teamPresetComponent2 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						if (((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam)).Info == null)
						{
							break;
						}
						num = 6;
						continue;
					case 3:
						if (teamSaveData2.boardList.Count == 0)
						{
							goto IL_0139;
						}
						num = 0;
						continue;
					case 1:
						pVPArenaComponent = ((Entity)(clientScene)).PVPArenaComp();
						teamPresetComponent2 = ((Entity)(clientScene)).GetComponent<TeamPresetComponent>();
						if (pVPArenaComponent != null && teamPresetComponent2 != null)
						{
							num = 5;
							continue;
						}
						return null;
					default:
						if (((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam != null)
						{
							num = 7;
							continue;
						}
						break;
					case 4:
						if (teamSaveData2.boardList != null)
						{
							num = 3;
							continue;
						}
						goto IL_0139;
					case 5:
						teamSaveData2 = ((PVPArenaComponent)(pVPArenaComponent)).PVPGetTeamSaveDataFromMsg((CellBoxInfoMsg)(((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam)).Info));
						if (teamSaveData2 != null)
						{
							num = 4;
							continue;
						}
						goto IL_0139;
					case 6:
						clientScene = YIUIComponent.ClientScene;
						if (clientScene != null)
						{
							num = 1;
							continue;
						}
						return null;
					case 0:
						{
							VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam)).TeamExtraBuildData));
							BattleBuildConf battleBuildConf = new BattleBuildConf();
							TeamPresetComponent teamPresetComponent = teamPresetComponent2;
							TeamSaveData teamSaveData = teamSaveData2;
							TraceRt.ViewEnter((118912527));
							BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
							TraceRt.ViewExit();
							TeamPresetComponent teamPresetComponent3 = teamPresetComponent2;
							TraceRt.ViewEnter((38521063));
							TeamAttrBuildReult teamAttrBuildReult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent3), (BattleBuildConf)(battleBuildConf));
							TraceRt.ViewExit();
							return teamAttrBuildReult.result;
						}
						IL_0139:
						return null;
					}
					break;
				}
			}
			return null;
		}

		private static void FillShowAttrs(CharacterAttriCellData attri, int vtype, Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> attrMap)
		{
			int num = 5;
			CCharacterAttrShowConf cCharacterAttrShowConf = default;
			List<CCharacterAttrShowConf> list2 = default;
			int num2 = default;
			List<AttrRecordData> list = default;
			FP value = default;
			Dictionary<cfg.numeric.ENumericId, FP> value2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					cCharacterAttrShowConf = list2[num2];
					if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric != cfg.numeric.ENumericId.None)
					{
						num = 6;
						break;
					}
					goto IL_0071;
				case 2:
					list = attri.BonusAttrs;
					goto IL_00c8;
				case 11:
				{
					AttrRecordData attrRecordData = new AttrRecordData();
					attrRecordData.Name = ((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Name;
					attrRecordData.ValueText = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric), (value));
					list.Add(attrRecordData);
					goto IL_0071;
				}
				default:
					value2 = null;
					if (attrMap != null)
					{
						num = 8;
						break;
					}
					goto IL_0227;
				case 4:
					value2.TryGetValue(((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric, out value);
					goto IL_011b;
				case 8:
					attrMap.TryGetValue(vtype, out value2);
					goto IL_0227;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_005e;
				case 3:
					list2 = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005e;
				case 12:
					if (num2 < list2.Count)
					{
						num = 9;
						break;
					}
					return;
				case 0:
					if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).ShowType == (cfg.Board.EAttrShowType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_0071;
				case 1:
					list = attri.CharacterAttrs;
					goto IL_00c8;
				case 6:
					num = ((((CCharacterAttrShowConf)(cCharacterAttrShowConf)).ShowType != cfg.Board.EAttrShowType.Noraml) ? 0 : 1);
					break;
				case 7:
					{
						value = (FP)(0);
						if (value2 != null)
						{
							num = 4;
							break;
						}
						goto IL_011b;
					}
					IL_0227:
					num = 3;
					break;
					IL_00c8:
					num = 7;
					break;
					IL_005e:
					num = 12;
					break;
					IL_011b:
					num = 11;
					break;
					IL_0071:
					num = 10;
					break;
				}
			}
		}

		private static void FillStrategy(this YIUI_PVPBattleRecordDetailsComponent self, PvpHistoryDetailInfo detail, ulong myGid)
		{
			int num = 7;
			int num5 = default;
			int num13 = default;
			PvpHisotryDetailTeamInfo pvpHisotryDetailTeamInfo2 = default;
			FightDetail fightDetail2 = default;
			int num3 = default;
			int num10 = default;
			int num8 = default;
			int num9 = default;
			FightDetail fightDetail = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg2 = default;
			int num7 = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
			int num14 = default;
			int num15 = default;
			int num4 = default;
			bool flag = default;
			CellBoxBoardInfoMsg cellBoxBoardInfoMsg3 = default;
			ZoneFightExplosionPointDetailInfo zoneFightExplosionPointDetailInfo = default;
			int num12 = default;
			while (true)
			{
				PvpHisotryDetailTeamInfo pvpHisotryDetailTeamInfo;
				int num16;
				int num6;
				int num2;
				switch (num)
				{
				case 30:
					if (num5 >= num13)
					{
						return;
					}
					num = 8;
					continue;
				case 20:
					pvpHisotryDetailTeamInfo = pvpHisotryDetailTeamInfo2;
					fightDetail2 = ((RepeatedField<FightDetail>)(((PvpHistoryDetailInfo)(detail)).ResultList))[(num3)];
					goto IL_0688;
				case 5:
					if (num10 > num13)
					{
						num13 = num10;
					}
					num = 2;
					continue;
				case 14:
					num8 = num9;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					if (fightDetail != null)
					{
						num = 3;
						continue;
					}
					goto IL_0605;
				case 12:
					num3 += 1;
					goto IL_010a;
				case 22:
					num16 = ((RepeatedField<int>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg2)).TacticList)).Count;
					goto IL_06a4;
				case 23:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0295;
				default:
					cellBoxBoardInfoMsg = null;
					cellBoxBoardInfoMsg2 = null;
					fightDetail = null;
					num3 = 0;
					goto IL_010a;
				case 24:
					if (num8 > num13)
					{
						num13 = num8;
					}
					num = 5;
					continue;
				case 17:
					num14 = num15;
					num = ((cellBoxBoardInfoMsg2 != null) ? 22 : 27);
					continue;
				case 25:
					num = ((((ZoneFightExplosionPointDetailInfo)(((RepeatedField<ZoneFightExplosionPointDetailInfo>)(((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo)).ExplosionPointList))[(num4)])).Round == 0) ? 6 : 4);
					continue;
				case 1:
					num13 = ExprUtility.Multiply((-1691519837), (0));
					num = ((cellBoxBoardInfoMsg == null) ? 33 : 0);
					continue;
				case 6:
					flag = (byte)(1) != 0;
					goto IL_066e;
				case 13:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0295;
				case 3:
					if (((FightDetail)(fightDetail)).TeamRoundDetailList != null)
					{
						num = 21;
						continue;
					}
					goto IL_0605;
				case 18:
					cellBoxBoardInfoMsg = cellBoxBoardInfoMsg3;
					fightDetail = fightDetail2;
					goto IL_049e;
				case 27:
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06a4;
				case 21:
					num10 = ((RepeatedField<FightDetailTeamRound>)(((FightDetail)(fightDetail)).TeamRoundDetailList)).Count;
					goto IL_0605;
				case 32:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo != null)
					{
						num = 34;
						continue;
					}
					goto IL_01c5;
				case 15:
					num = ((num3 < ((RepeatedField<PvpHisotryDetailTeamInfo>)(((PvpHistoryDetailInfo)(detail)).TeamList)).Count) ? 9 : 1);
					continue;
				case 29:
					if (((PvpHisotryDetailTeamInfo)(pvpHisotryDetailTeamInfo2)).Gid == myGid)
					{
						num = 18;
						continue;
					}
					cellBoxBoardInfoMsg2 = cellBoxBoardInfoMsg3;
					goto IL_049e;
				case 0:
					num6 = ((RepeatedField<int>)(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).TacticList)).Count;
					goto IL_0696;
				case 28:
					zoneFightExplosionPointDetailInfo = ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo)).ExplosionPointList))[(num7)];
					num = (flag ? 26 : 31);
					continue;
				case 35:
					num4 = 0;
					goto IL_00ad;
				case 10:
					if (num14 > num13)
					{
						num13 = num14;
					}
					num = 24;
					continue;
				case 11:
				{
					int num11 = num12;
					if (num11 > num13)
					{
						num13 = num11;
					}
					num = 23;
					continue;
				}
				case 9:
					pvpHisotryDetailTeamInfo = ((RepeatedField<PvpHisotryDetailTeamInfo>)(((PvpHistoryDetailInfo)(detail)).TeamList))[(num3)];
					cellBoxBoardInfoMsg3 = YIUI_PVPBattleRecordDetailsComponentSystem.GetBoard((PvpHisotryDetailTeamInfo)(pvpHisotryDetailTeamInfo));
					fightDetail2 = null;
					if (num3 < ((RepeatedField<FightDetail>)(((PvpHistoryDetailInfo)(detail)).ResultList)).Count)
					{
						pvpHisotryDetailTeamInfo2 = pvpHisotryDetailTeamInfo;
						num = 20;
						continue;
					}
					goto IL_0688;
				case 8:
				{
					StrategyDetailsCellData strategyDetailsCellData = new StrategyDetailsCellData();
					strategyDetailsCellData.Round = ExprUtility.Add((num5), (1));
					strategyDetailsCellData.Mine = YIUI_PVPBattleRecordDetailsComponentSystem.BuildTeamStrategy((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg), (num5));
					strategyDetailsCellData.Enemy = YIUI_PVPBattleRecordDetailsComponentSystem.BuildTeamStrategy((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg2), (num5));
					YIUI_PVPBattleRecordDetailsComponentSystem.FillCenter((StrategyDetailsCellData)(strategyDetailsCellData), (ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo), (num5), ((flag ? ((byte)1) : ((byte)0))) != 0);
					strategyDetailsCellData.MineWin = YIUI_PVPBattleRecordDetailsComponentSystem.IsMineWinRound((FightDetail)(fightDetail), (num5));
					self.StrategyRounds.Add(strategyDetailsCellData);
					num5 += 1;
					goto IL_0599;
				}
				case 19:
					if (num7 < ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo)).ExplosionPointList)).Count)
					{
						num = 28;
						continue;
					}
					goto IL_01c5;
				case 4:
					num4 += 1;
					goto IL_00ad;
				case 33:
					num6 = 0;
					goto IL_0696;
				case 26:
					num2 = ((ZoneFightExplosionPointDetailInfo)(zoneFightExplosionPointDetailInfo)).Round + (1);
					break;
				case 2:
					num5 = 0;
					goto IL_0599;
				case 16:
					if (num4 < ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo)).ExplosionPointList)).Count)
					{
						num = 25;
						continue;
					}
					goto IL_066e;
				case 34:
					if (((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(detail)).ExplosionPointInfo)).ExplosionPointList != null)
					{
						num = 35;
						continue;
					}
					goto IL_01c5;
				case 31:
					{
						num2 = ((ZoneFightExplosionPointDetailInfo)(zoneFightExplosionPointDetailInfo)).Round;
						break;
					}
					IL_010a:
					num = 15;
					continue;
					IL_0599:
					num = 30;
					continue;
					IL_0605:
					num = 32;
					continue;
					IL_00ad:
					num = 16;
					continue;
					IL_0688:
					pvpHisotryDetailTeamInfo2 = pvpHisotryDetailTeamInfo;
					num = 29;
					continue;
					IL_0696:
					num15 = num6;
					num = 17;
					continue;
					IL_0295:
					num = 19;
					continue;
					IL_01c5:
					num = 10;
					continue;
					IL_049e:
					num = 12;
					continue;
					IL_06a4:
					num9 = num16;
					num = 14;
					continue;
					IL_066e:
					num = 13;
					continue;
				}
				num12 = num2;
				num = 11;
			}
		}

		private static StrategyTeamData BuildTeamStrategy(CellBoxBoardInfoMsg board, int roundIndex)
		{
			StrategyTeamData strategyTeamData = default;
			CTactic cTactic = default;
			int num3 = default;
			CFeature cFeature = default;
			EAgainstTag eAgainstTag = default;
						goto __obf_state_348_default;
			__obf_state_348_7:
				strategyTeamData.Name = ((CTactic)(cTactic)).Name;
				strategyTeamData.Icon = ((CTactic)(cTactic)).Icon;
				goto IL_015a;
			__obf_state_348_4:
				num3 = 0;
				goto IL_0037;
			__obf_state_348_0:
				if (num3 < ((RepeatedField<int>)(((CellBoxBoardInfoMsg)(board)).FeatureList)).Count)
				{
					goto __obf_state_348_6;
				}
				return strategyTeamData;
			__obf_state_348_5:
				if (((CFeature)(cFeature)).AgainstTag == eAgainstTag)
				{
					goto __obf_state_348_1;
				}
				goto IL_009b;
			__obf_state_348_default:
				strategyTeamData = new StrategyTeamData();
				strategyTeamData.Name = string.Empty;
				strategyTeamData.Icon = string.Empty;
				eAgainstTag = YIUI_PVPBattleRecordDetailsComponentSystem.GetTacticTag((CellBoxBoardInfoMsg)(board), (roundIndex));
				if (eAgainstTag != EAgainstTag.Nan)
				{
					goto __obf_state_348_3;
				}
				goto IL_015a;
			__obf_state_348_1:
				{
					StrategyBuffData strategyBuffData = new StrategyBuffData();
					strategyBuffData.Rarity = ((CFeature)(cFeature)).Rarity;
					strategyBuffData.Icon = ((CFeature)(cFeature)).Icon;
					strategyTeamData.Buffs.Add(strategyBuffData);
					goto IL_009b;
				}
			__obf_state_348_3:
				cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)eAgainstTag));
				if (cTactic != null)
				{
					goto __obf_state_348_7;
				}
				goto IL_015a;
			__obf_state_348_8:
				num3 += 1;
				goto IL_0037;
			__obf_state_348_6:
				{
					int num2 = ((RepeatedField<int>)(((CellBoxBoardInfoMsg)(board)).FeatureList))[(num3)];
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((num2));
					if (cFeature != null)
					{
						goto __obf_state_348_5;
					}
					goto IL_009b;
				}
			IL_015a:
				if (board == null)
				{
					return strategyTeamData;
				}
				goto __obf_state_348_4;
			IL_0037:
				goto __obf_state_348_0;
			IL_009b:
				goto __obf_state_348_8;


		}

		private static EAgainstTag GetTacticTag(CellBoxBoardInfoMsg board, int roundIndex)
		{
			int num;
			if (board != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_012a;
			IL_012a:
			num = 3;
			goto IL_000b;
			IL_000b:
			cfg.Board.CBoard cBoard = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((cfg.Board.CBoard)(cBoard)).Tactics == null)
					{
						goto IL_0155;
					}
					num = 6;
					continue;
				case 6:
					num2 = YIUI_PVPBattleRecordDetailsComponentSystem.TacticIndexAt((IList<int>)(((CellBoxBoardInfoMsg)(board)).TacticList), (roundIndex));
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					goto IL_014a;
				case 8:
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((((CellBoxBoardInfoMsg)(board)).BoardId));
					if (cBoard != null)
					{
						num = 1;
						continue;
					}
					goto IL_0155;
				case 5:
					return (EAgainstTag)(0);
				case 7:
					return (EAgainstTag)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (EAgainstTag)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					if (num2 < ((cfg.Board.CBoard)(cBoard)).Tactics.Count)
					{
						num = 0;
						continue;
					}
					goto IL_014a;
				case 0:
					{
						return ((cfg.Board.CBoard)(cBoard)).Tactics[num2];
					}
					IL_014a:
					num = 7;
					continue;
					IL_0155:
					num = 5;
					continue;
				}
				if (roundIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 8;
					continue;
				}
				break;
			}
			goto IL_012a;
		}

		private static int TacticIndexAt(IList<int> tacticList, int roundIndex)
		{
			int num = 9;
			List<int> list = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (roundIndex < list.Count)
					{
						num = 1;
						break;
					}
					return -1;
				case 3:
					num2 = 0;
					goto IL_0129;
				case 5:
					num = ((list.Count < 3) ? 4 : 2);
					break;
				case 8:
					num3 = 0;
					goto IL_00a9;
				case 7:
					list.Add(tacticList[num2]);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0129;
				case 6:
					list.Add(num3);
					goto IL_00a9;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a9;
				case 4:
					num = ((!list.Contains(num3)) ? 6 : 0);
					break;
				case 10:
					if (num2 < tacticList.Count)
					{
						num = 7;
						break;
					}
					goto IL_014d;
				default:
					list = new List<int>();
					if (tacticList != null)
					{
						num = 3;
						break;
					}
					goto IL_014d;
				case 1:
					{
						return list[roundIndex];
					}
					IL_014d:
					num = 8;
					break;
					IL_0129:
					num = 10;
					break;
					IL_00a9:
					num = 5;
					break;
				}
			}
		}

		private static void FillCenter(StrategyDetailsCellData cell, ZoneFightExplosionPointInfo info, int roundIndex, bool explosionFromZero)
		{
			int num = 7;
			PassiveSkill passiveSkill = default;
			ZoneFightExplosionPointDetailInfo zoneFightExplosionPointDetailInfo = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
					cell.CenterName = string.Empty;
					cell.CenterIcon = string.Empty;
					if (info == null)
					{
						return;
					}
					num = 3;
					continue;
				case 5:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((ZoneFightExplosionPointDetailInfo)(zoneFightExplosionPointDetailInfo)).ExplosionPointId), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (passiveSkill == null)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					num4 += 1;
					goto IL_0149;
				case 8:
					num5 = roundIndex + ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 0:
					zoneFightExplosionPointDetailInfo = ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(((ZoneFightExplosionPointInfo)(info)).ExplosionPointList))[(num4)];
					num = ((((ZoneFightExplosionPointDetailInfo)(zoneFightExplosionPointDetailInfo)).Round == num2) ? 5 : 2);
					continue;
				case 1:
					cell.CenterName = ((PassiveSkill)(passiveSkill)).Name;
					cell.CenterIcon = ((PassiveSkill)(passiveSkill)).Icon;
					return;
				case 6:
					if (num4 < ((RepeatedField<ZoneFightExplosionPointDetailInfo>)(((ZoneFightExplosionPointInfo)(info)).ExplosionPointList)).Count)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					if (((ZoneFightExplosionPointInfo)(info)).ExplosionPointList == null)
					{
						return;
					}
					if (!explosionFromZero)
					{
						num = 8;
						continue;
					}
					num5 = roundIndex;
					break;
				case 4:
					{
						num2 = num3;
						num4 = 0;
						goto IL_0149;
					}
					IL_0149:
					num = 6;
					continue;
				}
				num3 = num5;
				num = 4;
			}
		}

		private static string FormatBattleDuration(PvpHistoryDetailInfo detail)
		{
			int num3 = default;
			int num6 = default;
			FightDetail fightDetail = default;
						goto __obf_state_349_default;
			__obf_state_349_3:
				num3 = 0;
				goto IL_010e;
			__obf_state_349_6:
				num6 = 0;
				goto IL_0057;
			__obf_state_349_default:
				num3 = 0;
				if (((PvpHistoryDetailInfo)(detail)).ResultList != null)
				{
					goto __obf_state_349_6;
				}
				goto IL_00f6;
			__obf_state_349_8:
				if (num6 >= ((RepeatedField<FightDetail>)(((PvpHistoryDetailInfo)(detail)).ResultList)).Count)
				{
					goto IL_00f6;
				}
				goto __obf_state_349_7;
			__obf_state_349_7:
				fightDetail = ((RepeatedField<FightDetail>)(((PvpHistoryDetailInfo)(detail)).ResultList))[(num6)];
				if (fightDetail != null)
				{
					goto __obf_state_349_9;
				}
				goto IL_0060;
			__obf_state_349_1:
				num6 = ExprUtility.Add((num6), (1));
				goto IL_0057;
			__obf_state_349_9:
				if (((FightDetail)(fightDetail)).BattleTimeMs > num3)
				{
					goto __obf_state_349_0;
				}
				goto IL_0060;
			__obf_state_349_0:
				num3 = ((FightDetail)(fightDetail)).BattleTimeMs;
				goto IL_0060;
			__obf_state_349_4:
				if (num3 < 0)
				{
					goto __obf_state_349_3;
				}
				goto IL_010e;
			__obf_state_349_5:
				{
					int num2 = ExprUtility.Divide((num3), (ExprUtility.Multiply((654786763), (-1431824712))));
					int num4 = num2 / 60;
					int num5 = num2 % 60;
					return $"战斗时长：{num4}:{num5:00}";
				}
			IL_00f6:
				goto __obf_state_349_4;
			IL_0057:
				goto __obf_state_349_8;
			IL_0060:
				goto __obf_state_349_1;
			IL_010e:
				goto __obf_state_349_5;


		}

		private static bool IsMineWinRound(FightDetail myFight, int roundIndex)
		{
			int num;
			if (myFight != null)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (roundIndex >= 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (roundIndex < ((RepeatedField<FightDetailTeamRound>)(((FightDetail)(myFight)).TeamRoundDetailList)).Count)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					if (((FightDetail)(myFight)).TeamRoundDetailList != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					return ((FightDetailTeamRound)(((RepeatedField<FightDetailTeamRound>)(((FightDetail)(myFight)).TeamRoundDetailList))[(roundIndex)])).StalemateResult == (1);
				}
				break;
			}
			goto IL_0039;
		}

		private static void FillSkills(CellBoxBoardCharacterInfoMsg ch, int vtype, FightDetailCharacter fightCh, List<SkillRecordData> active, List<SkillRecordData> passive)
		{
			int num = 16;
			int num12 = default;
			Dictionary<int, int> dictionary2 = default;
			ECharacterPassiveType eCharacterPassiveType = default;
			CharacterPassiveSkill characterPassiveSkill2 = default;
			CNumericSkill cNumericSkill = default;
			List<CNumericSkill> list3 = default;
			int num13 = default;
			int num10 = default;
			Dictionary<int, CNumericSkill> dictionary = default;
			int num11 = default;
			CNumericSkill value2 = default;
			CellBoxBoardCharacterVtypeInfoMsg cellBoxBoardCharacterVtypeInfoMsg = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			CNumericSkill value = default;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			int num6 = default;
			int num8 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					IntKV intKV = ((RepeatedField<IntKV>)(((FightDetailCharacter)(fightCh)).SkillUseCntList))[(num12)];
					dictionary2[((IntKV)(intKV)).Key] = ((IntKV)(intKV)).Value;
					num12 += 1;
					goto IL_01f2;
				}
				case 4:
					eCharacterPassiveType = ((CharacterPassiveSkill)(characterPassiveSkill2)).SkillType;
					if (eCharacterPassiveType != (ECharacterPassiveType)3)
					{
						num = 9;
						break;
					}
					goto IL_0260;
				case 6:
					if (((FightDetailCharacter)(fightCh)).SkillUseCntList != null)
					{
						num = 21;
						break;
					}
					goto IL_012a;
				case 22:
					cNumericSkill = list3[num13];
					if (((CNumericSkill)(cNumericSkill)).VTypeID == vtype)
					{
						num = 0;
						break;
					}
					goto IL_01db;
				case 5:
					if (num12 < ((RepeatedField<IntKV>)(((FightDetailCharacter)(fightCh)).SkillUseCntList)).Count)
					{
						num = 8;
						break;
					}
					goto IL_012a;
				case 23:
					if (num10 >= ((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(((CellBoxBoardCharacterInfoMsg)(ch)).VtypeList)).Count)
					{
						goto IL_027a;
					}
					num = 14;
					break;
				case 3:
					num10 += 1;
					goto IL_0160;
				case 17:
					num = ((num13 >= list3.Count) ? 24 : 22);
					break;
				case 11:
					if (eCharacterPassiveType != (ECharacterPassiveType)6)
					{
						goto IL_01db;
					}
					goto IL_0260;
				case 21:
					num12 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f2;
				case 10:
					if (((CNumericSkill)(cNumericSkill)).PSkillID != 0)
					{
						num = 20;
						break;
					}
					goto IL_01db;
				case 13:
					dictionary = new Dictionary<int, CNumericSkill>();
					list3 = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).DataList;
					num13 = 0;
					goto IL_041c;
				case 9:
					if (eCharacterPassiveType != (ECharacterPassiveType)5)
					{
						num = 19;
						break;
					}
					goto IL_0260;
				case 18:
					num13 += 1;
					goto IL_041c;
				case 7:
					num11 = 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0160;
				case 20:
					characterPassiveSkill2 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(cNumericSkill)).PSkillID), (((CNumericSkill)(cNumericSkill)).PSkillLevel)) as CharacterPassiveSkill;
					if (characterPassiveSkill2 != null)
					{
						num = 4;
						break;
					}
					goto IL_01db;
				case 12:
					dictionary[((CNumericSkill)(cNumericSkill)).PSkillID] = cNumericSkill;
					goto IL_01db;
				default:
					dictionary2 = new Dictionary<int, int>();
					if (fightCh != null)
					{
						num = 6;
						break;
					}
					goto IL_012a;
				case 19:
					if (eCharacterPassiveType != (ECharacterPassiveType)(4))
					{
						num = 11;
						break;
					}
					goto IL_0260;
				case 1:
					if (((CNumericSkill)(cNumericSkill)).PSkillLevel >= ((CNumericSkill)(value2)).PSkillLevel)
					{
						goto IL_01db;
					}
					goto IL_028b;
				case 14:
					cellBoxBoardCharacterVtypeInfoMsg = ((RepeatedField<CellBoxBoardCharacterVtypeInfoMsg>)(((CellBoxBoardCharacterInfoMsg)(ch)).VtypeList))[(num10)];
					num = ((((CellBoxBoardCharacterVtypeInfoMsg)(cellBoxBoardCharacterVtypeInfoMsg)).VtypeId == vtype) ? 15 : 3);
					break;
				case 15:
					num11 = ((CellBoxBoardCharacterVtypeInfoMsg)(cellBoxBoardCharacterVtypeInfoMsg)).SelectStyleId;
					goto IL_027a;
				case 2:
					if (dictionary.TryGetValue(((CNumericSkill)(cNumericSkill)).PSkillID, out value2))
					{
						num = 1;
						break;
					}
					goto IL_028b;
				case 0:
					if (((CNumericSkill)(cNumericSkill)).StyleID == num11)
					{
						num = 10;
						break;
					}
					goto IL_01db;
				case 24:
					{
						List<CNumericSkill> list = new List<CNumericSkill>();
						List<CNumericSkill> list2 = new List<CNumericSkill>();
						Dictionary<int, CNumericSkill>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_057e:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0497;
										}
										num = 1;
										continue;
									case 0:
										if (((CharacterPassiveSkill)(characterPassiveSkill)).SkillType != (ECharacterPassiveType)(4))
										{
											break;
										}
										goto IL_04f1;
									default:
										value = enumerator.Current.Value;
										characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(value)).PSkillID), (((CNumericSkill)(value)).PSkillLevel)) as CharacterPassiveSkill;
										if (characterPassiveSkill != null)
										{
											num = 5;
											continue;
										}
										break;
									case 5:
										num = ((((CharacterPassiveSkill)(characterPassiveSkill)).SkillType != (ECharacterPassiveType)3) ? 3 : 6);
										continue;
									case 3:
										if (((CharacterPassiveSkill)(characterPassiveSkill)).SkillType != (ECharacterPassiveType)5)
										{
											num = 0;
											continue;
										}
										goto IL_04f1;
									case 6:
										list2.Add(value);
										break;
									case 2:
										{
											list.Add(value);
											break;
										}
										IL_04f1:
										num = 2;
										continue;
									}
									goto IL_057e;
									continue;
									end_IL_0497:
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
						num = 3;
						while (true)
						{
							int num7;
							int num9;
							switch (num)
							{
							case 8:
								num7 = 4;
								goto IL_07e1;
							case 1:
								active.Add(YIUI_PVPBattleRecordDetailsComponentSystem.ToSkillRecord((CNumericSkill)(list[num4]), (Dictionary<int, int>)(dictionary2), (((byte)(1))) != 0));
								num4 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0751;
							case 7:
								if (num5 >= num2)
								{
									return;
								}
								num = 5;
								continue;
							default:
								list.Sort(CompareActiveSkill);
								list2.Sort(ComparePassiveSkill);
								if (list.Count < ExprUtility.Add((2018297415), (-2018297411)))
								{
									num7 = list.Count;
									goto IL_07e1;
								}
								num = 8;
								continue;
							case 4:
								num5 = 0;
								goto IL_075d;
							case 2:
								num6 = num8;
								num9 = ((list2.Count >= 3) ? 3 : list2.Count);
								break;
							case 6:
								num = ((num4 < num6) ? 1 : 4);
								continue;
							case 5:
								passive.Add(YIUI_PVPBattleRecordDetailsComponentSystem.ToSkillRecord((CNumericSkill)(list2[num5]), (Dictionary<int, int>)(dictionary2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								num5 = ExprUtility.Add((num5), (1));
								goto IL_075d;
							case 0:
								{
									num2 = num3;
									num4 = 0;
									goto IL_0751;
								}
								IL_07e1:
								num8 = num7;
								num = 2;
								continue;
								IL_075d:
								num = 7;
								continue;
								IL_0751:
								num = 6;
								continue;
							}
							num3 = num9;
							num = 0;
						}
					}
					IL_0160:
					num = 23;
					break;
					IL_027a:
					if (num11 == 0)
					{
						return;
					}
					num = 13;
					break;
					IL_012a:
					num = 7;
					break;
					IL_028b:
					num = 12;
					break;
					IL_01f2:
					num = 5;
					break;
					IL_0260:
					num = 2;
					break;
					IL_041c:
					num = 17;
					break;
					IL_01db:
					num = 18;
					break;
				}
			}
		}

		private static int CompareActiveSkill(CNumericSkill a, CNumericSkill b)
		{
			int num = 7;
			int num4 = default;
			int num7 = default;
			int num3 = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num5;
				switch (num)
				{
				case 1:
					num4 = num7;
					num = ((num3 == num4) ? 2 : 3);
					break;
				case 5:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f2;
				default:
					num = ((!YIUI_PVPBattleRecordDetailsComponentSystem.IsSuperSkill((CNumericSkill)(a))) ? 5 : 4);
					break;
				case 6:
					num5 = 1;
					goto IL_00ff;
				case 8:
					num3 = num6;
					num = (YIUI_PVPBattleRecordDetailsComponentSystem.IsSuperSkill((CNumericSkill)(b)) ? 0 : 6);
					break;
				case 0:
					num5 = 0;
					goto IL_00ff;
				case 3:
					return num3.CompareTo(num4);
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f2;
				case 2:
					{
						return ((CNumericSkill)(a)).PSkillID.CompareTo(((CNumericSkill)(b)).PSkillID);
					}
					IL_00ff:
					num7 = num5;
					num = 1;
					break;
					IL_00f2:
					num6 = num2;
					num = 8;
					break;
				}
			}
		}

		private static int ComparePassiveSkill(CNumericSkill a, CNumericSkill b)
		{
			return ((CNumericSkill)(a)).PSkillID.CompareTo(((CNumericSkill)(b)).PSkillID);
		}

		private static bool IsSuperSkill(CNumericSkill conf)
		{
			int num = 0;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CharacterPassiveSkill)(characterPassiveSkill)).SkillType == (ECharacterPassiveType)5;
				case 1:
					return (byte)(0) != 0;
				}
				characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(conf)).PSkillID), (((CNumericSkill)(conf)).PSkillLevel)) as CharacterPassiveSkill;
				num = ((characterPassiveSkill != null) ? 2 : 1);
			}
		}

		private static SkillRecordData ToSkillRecord(CNumericSkill conf, Dictionary<int, int> use, bool isActive)
		{
			SkillRecordData skillRecordData = default;
			int value = default;
						goto __obf_state_350_default;
			__obf_state_350_default:
				skillRecordData = new SkillRecordData();
				if (use.TryGetValue(((CNumericSkill)(conf)).PSkillID, out value))
				{
					goto __obf_state_350_0;
				}
				goto IL_001a;
			__obf_state_350_0:
				skillRecordData.UseCount = value;
				goto IL_001a;
			__obf_state_350_2:
				{
					skillRecordData.IsActive = isActive;
					skillRecordData.IsUltimate = YIUI_PVPBattleRecordDetailsComponentSystem.IsSuperSkill((CNumericSkill)(conf));
					skillRecordData.Icon = ((CNumericSkill)(conf)).Icon;
					skillRecordData.NumericSkillId = ((CNumericSkill)(conf)).Id;
					skillRecordData.Name = ((CNumericSkill)(conf)).Name;
					return skillRecordData;
				}
			IL_001a:
				goto __obf_state_350_2;


		}

		private static void MarkMvp(this YIUI_PVPBattleRecordDetailsComponent self)
		{
			int num = 3;
			List<BattleDataCardData> list2 = default;
			int num3 = default;
			List<BattleDataCardData> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					list2[num3].Head.IsSvp = (byte)(1) != 0;
					return;
				case 4:
					if (list[num2].Head != null)
					{
						num = 1;
						break;
					}
					goto IL_0037;
				case 7:
					if (num3 >= 0)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					list = self.MyBattleCards;
					list2 = self.EnemyBattleCards;
					goto IL_00e0;
				case 2:
					if (list2[num3].Head != null)
					{
						num = 5;
						break;
					}
					return;
				case 1:
					list[num2].Head.IsMvp = (byte)(1) != 0;
					goto IL_0037;
				default:
					num = ((!self.IsWin) ? 0 : 6);
					break;
				case 8:
					num2 = YIUI_PVPBattleRecordDetailsComponentSystem.FindBestIndex((List<BattleDataCardData>)(list));
					num3 = YIUI_PVPBattleRecordDetailsComponentSystem.FindBestIndex((List<BattleDataCardData>)(list2));
					if (num2 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_0037;
				case 0:
					{
						list = self.EnemyBattleCards;
						list2 = self.MyBattleCards;
						goto IL_00e0;
					}
					IL_0037:
					num = 7;
					break;
					IL_00e0:
					num = 8;
					break;
				}
			}
		}

		private static int FindBestIndex(List<BattleDataCardData> list)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_351_default;
			__obf_state_351_3:
				if (num2 >= 0)
				{
					goto __obf_state_351_1;
				}
				goto IL_0022;
			__obf_state_351_0:
				if (num3 < list.Count)
				{
					goto __obf_state_351_3;
				}
				return num2;
			__obf_state_351_4:
				num3 += 1;
				goto IL_0036;
			__obf_state_351_1:
				if (list[num3].Damage > list[num2].Damage)
				{
					goto IL_0022;
				}
				goto IL_007d;
			__obf_state_351_default:
				{
					num2 = -1;
					num3 = 0;
					goto IL_0036;
				}
			IL_0036:
				goto __obf_state_351_0;
			IL_007d:
				goto __obf_state_351_4;
			IL_0022:
				num2 = num3;
				goto IL_007d;


		}

		private static int SumTeamStat(List<BattleDataCardData> list, int kind)
		{
			int num = 1;
			int num3 = default;
			BattleDataCardData battleDataCardData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 += 1;
					goto IL_00c2;
				case 2:
					battleDataCardData = list[num3];
					num = ((kind != 0) ? 5 : 7);
					break;
				default:
					num2 = 0;
					num3 = 0;
					goto IL_00c2;
				case 6:
					num2 = ExprUtility.Add((num2), (battleDataCardData.Heal));
					goto IL_004e;
				case 3:
					if (num3 < list.Count)
					{
						num = 2;
						break;
					}
					return num2;
				case 0:
					num2 = ExprUtility.Add((num2), (battleDataCardData.Taken));
					goto IL_004e;
				case 7:
					num2 += battleDataCardData.Damage;
					goto IL_004e;
				case 5:
					{
						num = ((kind == (1)) ? 0 : 6);
						break;
					}
					IL_00c2:
					num = 3;
					break;
					IL_004e:
					num = 4;
					break;
				}
			}
		}

		private static List<CellBoxBoardCharacterInfoMsg> CollectBattleCharacters(CellBoxBoardInfoMsg board)
		{
			int num = 27;
			bool[] array3 = default;
			int num8 = default;
			List<CellBoxBoardCharacterInfoMsg> list = default;
			int num2 = default;
			cfg.Board.CChess cChess = default;
			int num6 = default;
			CellBoxBoardChessInfoMsg cellBoxBoardChessInfoMsg = default;
			int num7 = default;
			int[] array = default;
			int num4 = default;
			int[] array2 = default;
			int num5 = default;
			int num9 = default;
			int num10 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					array3[num8] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					list.Add(((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList))[(num8)]);
					goto IL_03ed;
				case 29:
					list.Add(((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList))[(num2)]);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0126;
				case 13:
					if (((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo != null)
					{
						num = 23;
						break;
					}
					goto IL_0227;
				case 19:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_041c;
				case 23:
					num6 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID;
					if (num6 > 0)
					{
						num = 31;
						break;
					}
					goto IL_0227;
				case 14:
					if (((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info != null)
					{
						num = 25;
						break;
					}
					goto IL_0227;
				case 1:
					if (((cfg.Board.CChess)(cChess)).DefaultLevel != null)
					{
						num = 13;
						break;
					}
					goto IL_0227;
				case 16:
					if (num8 >= ((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList)).Count)
					{
						goto IL_03ed;
					}
					num = 0;
					break;
				case 7:
					cellBoxBoardChessInfoMsg = ((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(board)).ChessList))[(num7)];
					if (cellBoxBoardChessInfoMsg != null)
					{
						num = 14;
						break;
					}
					goto IL_0227;
				case 21:
					num8 = ExprUtility.Add((num8), (1));
					goto IL_041c;
				case 15:
					array[num4] = ((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Idx;
					array2[num4] = num6;
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0227;
				case 31:
					num4 = num5;
					goto IL_0473;
				case 26:
					if (((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList)).Count > 0)
					{
						num = 17;
						break;
					}
					goto IL_0467;
				case 11:
					if (list.Count > 0)
					{
						return list;
					}
					goto IL_0467;
				case 12:
					array3 = new bool[((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList)).Count];
					num9 = 0;
					goto IL_0165;
				case 18:
					num = ((num7 < num10) ? 7 : 12);
					break;
				case 28:
					if (((CellBoxBoardCharacterInfoMsg)(((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList))[(num8)])).IpId == array2[num9])
					{
						num = 6;
						break;
					}
					goto IL_037c;
				case 17:
					num10 = ((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(board)).ChessList)).Count;
					array = new int[num10];
					array2 = new int[num10];
					num5 = 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0159;
				case 2:
					if (list.Count >= 3)
					{
						goto IL_0543;
					}
					num = 19;
					break;
				case 5:
					if (num9 < num5)
					{
						num = 2;
						break;
					}
					goto IL_0543;
				case 25:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Info)).ChessId));
					if (cChess != null)
					{
						num = 9;
						break;
					}
					goto IL_0227;
				case 9:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
					{
						num = 1;
						break;
					}
					goto IL_0227;
				case 24:
					num7 += 1;
					goto IL_0159;
				case 30:
					array[num4] = array[num4 - (1)];
					array2[num4] = array2[num4 - (1)];
					num4 -= 1;
					goto IL_0473;
				case 22:
					if (num4 > 0)
					{
						num = 4;
						break;
					}
					goto IL_0370;
				case 20:
					num9 += 1;
					goto IL_0165;
				case 4:
					if (array[ExprUtility.Subtract((num4), (1))] > ((CellBoxBoardChessInfoMsg)(cellBoxBoardChessInfoMsg)).Idx)
					{
						num = 30;
						break;
					}
					goto IL_0370;
				case 8:
					num2 = 0;
					goto IL_0126;
				case 0:
					if (!array3[num8])
					{
						num = 28;
						break;
					}
					goto IL_037c;
				case 10:
					num3 = ((RepeatedField<CellBoxBoardCharacterInfoMsg>)(((CellBoxBoardInfoMsg)(board)).CharacterList)).Count;
					if (num3 > 3)
					{
						num3 = 3;
					}
					num = 8;
					break;
				default:
					list = new List<CellBoxBoardCharacterInfoMsg>(3);
					if (((RepeatedField<CellBoxBoardChessInfoMsg>)(((CellBoxBoardInfoMsg)(board)).ChessList)).Count > 0)
					{
						num = 26;
						break;
					}
					goto IL_0467;
				case 3:
					{
						if (num2 < num3)
						{
							num = 29;
							break;
						}
						return list;
					}
					IL_0473:
					num = 22;
					break;
					IL_03ed:
					num = 20;
					break;
					IL_0227:
					num = 24;
					break;
					IL_0370:
					num = 15;
					break;
					IL_0543:
					num = 11;
					break;
					IL_0126:
					num = 3;
					break;
					IL_0159:
					num = 18;
					break;
					IL_037c:
					num = 21;
					break;
					IL_0165:
					num = 5;
					break;
					IL_041c:
					num = 16;
					break;
					IL_0467:
					num = 10;
					break;
				}
			}
		}

		private static CellBoxBoardInfoMsg GetBoard(PvpHisotryDetailTeamInfo team)
		{
			if (team != null)
			{
				int num = 6;
				CellBoxInfoMsg cellBoxInfoMsg = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((((CellBoxBoardInfoMsg)(((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList))[(num2)])).InstanceId == ((CellBoxInfoMsg)(cellBoxInfoMsg)).SelectBoardInstanceId) ? 2 : 7);
						continue;
					case 0:
						num = ((num2 >= ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList)).Count) ? 3 : 1);
						continue;
					case 7:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00eb;
					case 5:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00eb;
					case 8:
						if (((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam)).Info == null)
						{
							break;
						}
						num = 4;
						continue;
					default:
						if (((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam != null)
						{
							num = 8;
							continue;
						}
						break;
					case 2:
						return ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList))[(num2)];
					case 4:
						cellBoxInfoMsg = ((CellBoxTeamInfo)(((PvpHisotryDetailTeamInfo)(team)).CellBoxTeam)).Info;
						if (((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList)).Count == 0)
						{
							return null;
						}
						num = 5;
						continue;
					case 3:
						{
							return ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList))[(ExprUtility.Multiply((-1691519837), (0)))];
						}
						IL_00eb:
						num = 0;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private static FightDetailCharacter FindFight(FightDetail fight, int vtype)
		{
			if (fight != null)
			{
				int num = 4;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 < ((RepeatedField<FightDetailCharacter>)(((FightDetail)(fight)).CharacterFightDetailList)).Count)
						{
							num = 5;
							continue;
						}
						return null;
					case 5:
						num = ((((FightDetailCharacter)(((RepeatedField<FightDetailCharacter>)(((FightDetail)(fight)).CharacterFightDetailList))[(num2)])).CharacterId == vtype) ? 0 : 2);
						continue;
					case 1:
						num2 = 0;
						goto IL_0070;
					case 0:
						return ((RepeatedField<FightDetailCharacter>)(((FightDetail)(fight)).CharacterFightDetailList))[(num2)];
					case 2:
						{
							num2 += 1;
							goto IL_0070;
						}
						IL_0070:
						num = 3;
						continue;
					}
					if (((FightDetail)(fight)).CharacterFightDetailList != null)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return null;
		}
	}
}
