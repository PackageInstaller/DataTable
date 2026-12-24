namespace VGame.YIUI.CultivationTeamEditor
{
	[FriendOf(typeof(YIUI_CultivationTeamEditorComponent))]
	[FriendOf(typeof(YIUI_BattleTeamEditorComponent))]
	public static class YIUI_CultivationTeamEditorComponentSystem
	{
		public static void OpenPanel(this YIUI_CultivationTeamEditorComponent self)
		{
			int num = 0;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).OpenCultivationTeamEditorPanel();
					return;
				}
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
				if (yIUI_BattleTeamEditorComponent2 == null)
				{
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num = 1;
				}
				else
				{
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num = 2;
				}
			}
		}

		public static BattleTeamEditorPageData BuildPageData(YIUI_BattleTeamEditorComponent editor)
		{
			int num = 3;
			DungeonComponent dungeonComponent = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = (int)((DungeonComponent)(dungeonComponent)).GetEnemyInfoUnlockStatus().Item1;
					goto IL_0065;
				case 0:
					num3 = 0;
					goto IL_0065;
				default:
					dungeonComponent = YIUI_CultivationTeamEditorComponentSystem.GetCultivationDungeon();
					num = ((dungeonComponent != null) ? 1 : 0);
					break;
				case 2:
					{
						EBattleIntelType eBattleIntelType = (EBattleIntelType)num2;
						return YIUI_CultivationTeamEditorComponentSystem.ApplyOutOfBattleView((BattleTeamEditorPageData)(((YIUI_BattleTeamEditorComponent)(editor)).BuildSaveDataPageData((EBattleIntelType)((int)eBattleIntelType))), (YIUI_BattleTeamEditorComponent)(editor));
					}
					IL_0065:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		public static BattleTeamEditorPageData ApplyOutOfBattleView(BattleTeamEditorPageData pageData, YIUI_BattleTeamEditorComponent editor)
		{
			if (pageData != null && editor != null)
			{
				int num = 3;
				DungeonComponent dungeonComponent = default;
				EBattleIntelType eBattleIntelType = default;
				int enemyUnlockStatus = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 8:
						pageData.ExplosiveSfID = ((DungeonComponent)(dungeonComponent)).GetRoundFeature((1));
						goto IL_01c7;
					case 5:
						if (((DungeonComponent)(dungeonComponent)).IsExplosionPointVisibleByIntel((ExprUtility.Xor((-2097817526), (-2097817525)))))
						{
							num = 8;
							break;
						}
						goto IL_01c7;
					default:
						dungeonComponent = YIUI_CultivationTeamEditorComponentSystem.GetCultivationDungeon();
						num = ((dungeonComponent == null) ? 6 : 7);
						break;
					case 6:
						num2 = 0;
						goto IL_0272;
					case 0:
						eBattleIntelType = (editor.EnemyUnlockStatus = (EBattleIntelType)enemyUnlockStatus);
						pageData.showMyTeamDetail = (byte)(1) != 0;
						pageData.showEnemyTeamDetail = (byte)(1) != 0;
						pageData.IsInBattle = (byte)(0) != 0;
						pageData.NextRound = 1;
						pageData.MyTeam.Roles.Clear();
						pageData.EnemyTeam.Roles.Clear();
						YIUI_CultivationTeamEditorComponentSystem.FillCultivationTeam((BattleTeamEditorTeamData)(pageData.MyTeam), (BattleBuildConf)(pageData.MyBattleConf), (((byte)(1))) != 0, (EBattleIntelType)((int)eBattleIntelType), (YIUI_BattleTeamEditorComponent)(editor));
						YIUI_CultivationTeamEditorComponentSystem.FillCultivationTeam((BattleTeamEditorTeamData)(pageData.EnemyTeam), (BattleBuildConf)(pageData.EnemyBattleConf), (((byte)(0))) != 0, (EBattleIntelType)((int)eBattleIntelType), (YIUI_BattleTeamEditorComponent)(editor));
						YIUI_CultivationTeamEditorComponentSystem.NormalizeTeamRoleAttributes((BattleTeamEditorTeamData)(pageData.MyTeam), (BattleTeamEditorTeamData)(pageData.EnemyTeam));
						if (pageData.EnemyStrategy != null)
						{
							num = 2;
							break;
						}
						goto IL_01d2;
					case 2:
						pageData.EnemyStrategy.CanOpenDetails = (byte)(1) != 0;
						if (!DungeonComponentSystem.IsEnemyStrategyVisibleByIntel((EBattleIntelType)((int)eBattleIntelType), (1)))
						{
							num = 9;
							break;
						}
						goto IL_01d2;
					case 9:
						pageData.EnemyStrategy.HasData = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_01d2;
					case 1:
						pageData.ExplosiveSfID = 0;
						if (dungeonComponent != null)
						{
							num = 5;
							break;
						}
						goto IL_01c7;
					case 7:
						num2 = (int)((DungeonComponent)(dungeonComponent)).GetEnemyInfoUnlockStatus().Item1;
						goto IL_0272;
					case 4:
						{
							editor.ExplosiveSfID = pageData.ExplosiveSfID;
							editor.NextRound = 1;
							return pageData;
						}
						IL_01c7:
						num = 4;
						break;
						IL_01d2:
						num = 1;
						break;
						IL_0272:
						enemyUnlockStatus = num2;
						num = 0;
						break;
					}
				}
			}
			return pageData;
		}

		public static void SaveOutOfBattleTeamData(YIUI_BattleTeamEditorComponent editor)
		{
			object obj = editor?.MyTeamSaveData;
			int num = 3;
			TeamSaveData teamSaveData2 = default;
			Scene scene2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			int num8 = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 6:
				{
					TeamSaveData teamSaveData4 = teamSaveData2;
					TraceRt.ViewEnter((354740180));
					((TeamSaveData)(teamSaveData4)).SaveData();
					TraceRt.ViewExit();
					scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Scene scene4 = scene2;
					TraceRt.ViewEnter((ExprUtility.Xor((1643051327), (1971046435))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene4));
					TraceRt.ViewExit();
					if (battleWorldSnapshot2 == null)
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 0;
					}
					else
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 5;
					}
					break;
				}
				case 5:
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					goto IL_013e;
				case 2:
					if (((YIUI_BattleTeamEditorComponent)(editor)).GetMyTeamId() != 0)
					{
						return;
					}
					num = 6;
					break;
				default:
					teamSaveData2 = (TeamSaveData)obj;
					if (teamSaveData2 == null)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					num3 = num8;
					if (num3 != 0)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					num7 = 0;
					goto IL_013e;
				case 1:
					{
						Scene scene = scene2;
						int num2 = num3;
						TeamSaveData teamSaveData = teamSaveData2;
						int num4 = 1;
						TraceRt.ViewEnter((485616176));
						BattleAPI.ApplyTeamData((Scene)(scene), (num2), (TeamSaveData)(teamSaveData), (EBattleTeamApply)(((byte)num4)));
						TraceRt.ViewExit();
						Scene scene3 = scene2;
						int num5 = num3;
						TeamSaveData teamSaveData3 = teamSaveData2;
						int num6 = 10;
						TraceRt.ViewEnter((256828569));
						BattleAPI.ApplyTeamData((Scene)(scene3), (num5), (TeamSaveData)(teamSaveData3), (EBattleTeamApply)(((byte)num6)));
						TraceRt.ViewExit();
						return;
					}
					IL_013e:
					num8 = num7;
					num = 4;
					break;
				}
			}
		}

		public static DungeonComponent GetCultivationDungeon()
		{
			int num = 0;
			CultivationComponent cultivationComponent = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CultivationComponent cultivationComponent2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					if (cultivationComponent2 == null)
					{
						cultivationComponent = cultivationComponent2;
						num = 3;
					}
					else
					{
						cultivationComponent = cultivationComponent2;
						num = 2;
					}
					break;
				}
				case 2:
				{
					Scene scene2 = ((Entity)(cultivationComponent)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 4;
					}
					break;
				}
				case 3:
					return null;
				case 1:
					return null;
				case 4:
					return ((Entity)(scene)).GetComponent<DungeonComponent>();
				}
			}
		}

		private static void FillCultivationTeam(BattleTeamEditorTeamData teamData, BattleBuildConf battleConf, bool isMine, EBattleIntelType unlockStatus, YIUI_BattleTeamEditorComponent editor)
		{
			int num = 21;
			TeamPresetComponent teamPresetComponent2 = default;
			TeamAttrBuildReult teamAttrBuildReult2 = default;
			TeamAttrBuildReult teamAttrBuildReult3 = default;
			BattleCharacterConf[] array = default;
			int num2 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData = default;
			int showNotObtainedBar = default;
			bool flag = default;
			bool flag2 = default;
			int num14 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData3 = default;
			int num12 = default;
			int num13 = default;
			int num6 = default;
			int num4 = default;
			BattleCharacterConf battleCharacterConf = default;
			while (true)
			{
				int num7;
				int num10;
				TeamAttrBuildReult teamAttrBuildReult;
				BattleTeamEditorTeamData battleTeamEditorTeamData2;
				int num8;
				int num3;
				int num5;
				switch (num)
				{
				case 5:
					num7 = 0;
					goto IL_03e9;
				case 17:
					teamPresetComponent2 = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<TeamPresetComponent>();
					if (teamPresetComponent2 != null && battleConf != null)
					{
						num = 3;
						continue;
					}
					goto IL_0204;
				case 11:
					num10 = 1;
					goto IL_03a1;
				case 13:
					teamAttrBuildReult2 = teamAttrBuildReult3;
					array = YIUI_CultivationTeamEditorComponentSystem.GetOnStageSlotConfs((BattleBuildConf)(battleConf));
					num2 = 0;
					goto IL_006f;
				case 3:
					if (battleConf.CharacterConfs.Count <= 0)
					{
						goto IL_0204;
					}
					num = 1;
					continue;
				case 7:
					battleTeamEditorTeamData.ShowNotObtainedBar = (byte)showNotObtainedBar != 0;
					if (!teamData.ShowNotObtainedBar)
					{
						num = 17;
						continue;
					}
					return;
				case 22:
					teamData.Roles.Add(YIUI_CultivationTeamEditorComponentSystem.BuildEmptyRoleData(((isMine ? ((byte)1) : ((byte)0))) != 0, (num2 + (1)), ((flag ? ((byte)1) : ((byte)0))) != 0));
					goto IL_008d;
				case 6:
					teamAttrBuildReult = default;
					goto IL_03db;
				case 16:
					flag2 = (byte)num14 != 0;
					teamData.IsEnemyIntelUnlocked = ((isMine ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & flag2;
					if (!isMine)
					{
						battleTeamEditorTeamData3 = teamData;
						num = 15;
					}
					else
					{
						battleTeamEditorTeamData3 = teamData;
						num = 19;
					}
					continue;
				case 20:
				{
					int num11 = num12;
					flag = (byte)num13 != 0;
					num = ((num11 == 0) ? 22 : 18);
					continue;
				}
				case 19:
					battleTeamEditorTeamData2 = battleTeamEditorTeamData3;
					num8 = 0;
					goto IL_03cb;
				case 0:
					num2 += 1;
					goto IL_006f;
				case 12:
					num10 = (YIUI_CultivationTeamEditorComponentSystem.HasAnyEnemyCharacterIntel((EBattleIntelType)((int)unlockStatus)) ? 1 : 0);
					goto IL_03a1;
				case 4:
				{
					int num9 = num6;
					if (!isMine)
					{
						num4 = num9;
						num = 14;
					}
					else
					{
						num4 = num9;
						num = 8;
					}
					continue;
				}
				case 15:
					battleTeamEditorTeamData2 = battleTeamEditorTeamData3;
					num8 = (((flag2 ? 1 : 0) == 0) ? 1 : 0);
					goto IL_03cb;
				case 14:
					num3 = num4;
					num5 = (YIUI_CultivationTeamEditorComponentSystem.IsEnemyCharacterUnlocked((EBattleIntelType)((int)unlockStatus), (ExprUtility.Add((num2), (1)))) ? 1 : 0);
					break;
				case 2:
					_ = battleCharacterConf.Info;
					num7 = ((battleCharacterConf.Info.VTypeID > 0) ? 1 : 0);
					goto IL_03e9;
				default:
					teamData.IsMine = isMine;
					teamData.IsInBattle = (byte)(0) != 0;
					num = ((!isMine) ? 12 : 11);
					continue;
				case 10:
					battleCharacterConf = array[num2];
					num = ((battleCharacterConf == null) ? 5 : 2);
					continue;
				case 18:
					teamData.Roles.Add(((YIUI_BattleTeamEditorComponent)(editor)).BuildRoleData((battleCharacterConf.Info.VTypeID), ((isMine ? ((byte)1) : ((byte)0))) != 0, (ExprUtility.Add((num2), (1))), (teamAttrBuildReult2), ((flag ? ((byte)1) : ((byte)0))) != 0));
					goto IL_008d;
				case 8:
					num3 = num4;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
				{
					TeamPresetComponent teamPresetComponent = teamPresetComponent2;
					TraceRt.ViewEnter((406213290));
					teamAttrBuildReult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleConf));
					TraceRt.ViewExit();
					goto IL_03db;
				}
				case 9:
					{
						if (num2 < 3)
						{
							num = 10;
							continue;
						}
						return;
					}
					IL_008d:
					num = 0;
					continue;
					IL_03e9:
					num6 = num7;
					num = 4;
					continue;
					IL_0204:
					num = 6;
					continue;
					IL_006f:
					num = 9;
					continue;
					IL_03cb:
					showNotObtainedBar = num8;
					battleTeamEditorTeamData = battleTeamEditorTeamData2;
					num = 7;
					continue;
					IL_03a1:
					num14 = num10;
					num = 16;
					continue;
					IL_03db:
					teamAttrBuildReult3 = teamAttrBuildReult;
					num = 13;
					continue;
				}
				num13 = num5;
				num12 = num3;
				num = 20;
			}
		}

		private static BattleTeamEditorRoleData BuildEmptyRoleData(bool isMine, int index, bool isUnlocked)
		{
			return new BattleTeamEditorRoleData
			{
				ConfigId = ExprUtility.Multiply((-1691519837), (0)),
				Index = index,
				IsMine = isMine,
				IsInBattle = ((byte)(0) != 0),
				IsUnlocked = isUnlocked,
				IsEmpty = isUnlocked
			};
		}

		private static BattleCharacterConf[] GetOnStageSlotConfs(BattleBuildConf battleConf)
		{
			int num = 7;
			int num2 = default;
			TeamSaveData teamSaveData = default;
			ChessBoardData chessBoardData = default;
			BoardInfo boardInfo = default;
			BattleCharacterConf[] array = default;
			cfg.Board.CChess cChess = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00df;
				case 11:
					obj = ((TeamSaveData)(teamSaveData)).GetCurBoardInfo();
					goto IL_026b;
				case 5:
					chessBoardData = boardInfo.ChessData[num2];
					if (chessBoardData.idx >= (1))
					{
						num = 1;
						break;
					}
					goto IL_009d;
				case 12:
				{
					TeamSaveData dataSource = battleConf.dataSource;
					if (dataSource == null)
					{
						teamSaveData = dataSource;
						num = 9;
					}
					else
					{
						teamSaveData = dataSource;
						num = 11;
					}
					break;
				}
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00df;
				case 9:
					obj = null;
					goto IL_026b;
				case 0:
					if (num2 < boardInfo.ChessData.Count)
					{
						num = 5;
						break;
					}
					goto IL_004f;
				default:
					array = new BattleCharacterConf[3];
					if (battleConf != null)
					{
						num = 12;
						break;
					}
					return array;
				case 1:
					if (chessBoardData.idx <= 3)
					{
						num = 3;
						break;
					}
					goto IL_009d;
				case 3:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData)).id));
					if (cChess != null)
					{
						num = 4;
						break;
					}
					goto IL_009d;
				case 10:
					boardInfo = (BoardInfo)obj3;
					obj2 = boardInfo?.ChessData;
					num = 6;
					break;
				case 6:
					if (obj2 != null)
					{
						num = 2;
						break;
					}
					goto IL_004f;
				case 4:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_009d;
				case 13:
					array[ExprUtility.Subtract((chessBoardData.idx), (1))] = YIUI_CultivationTeamEditorComponentSystem.FindCharacterConfByChessId((BattleBuildConf)(battleConf), (((ChessBoardData)(chessBoardData)).id));
					goto IL_009d;
				case 14:
					{
						YIUI_CultivationTeamEditorComponentSystem.FillUnusedCharacterConfs((array), (BattleBuildConf)(battleConf));
						return array;
					}
					IL_026b:
					obj3 = obj;
					num = 10;
					break;
					IL_00df:
					num = 0;
					break;
					IL_009d:
					num = 8;
					break;
					IL_004f:
					num = 14;
					break;
				}
			}
		}

		private static void FillUnusedCharacterConfs(BattleCharacterConf[] slots, BattleBuildConf battleConf)
		{
			if (slots == null)
			{
				return;
			}
			object obj = battleConf?.CharacterConfs;
			int num3 = default;
			int num2 = default;
						goto __obf_state_711_default;
			__obf_state_711_3:
				if (!YIUI_CultivationTeamEditorComponentSystem.ContainsCharacterConf((slots), (BattleCharacterConf)(battleConf.CharacterConfs[num3])))
				{
					goto IL_007c;
				}
				goto __obf_state_711_5;
			__obf_state_711_2:
				if (num2 >= slots.Length)
				{
					return;
				}
				goto __obf_state_711_9;
			__obf_state_711_5:
				num3 += 1;
				goto IL_0084;
			__obf_state_711_0:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num2 = 0;
				goto IL_003e;
			__obf_state_711_9:
				if (slots[num2] == null)
				{
					goto IL_0084;
				}
				goto IL_016e;
			__obf_state_711_8:
				if (num3 < battleConf.CharacterConfs.Count)
				{
					goto __obf_state_711_3;
				}
				goto IL_007c;
			__obf_state_711_1:
				slots[num2] = battleConf.CharacterConfs[num3];
				num3 += 1;
				goto IL_016e;
			__obf_state_711_4:
				if (num3 < battleConf.CharacterConfs.Count)
				{
					goto __obf_state_711_1;
				}
				return;
			__obf_state_711_default:
				if (obj != null)
				{
					goto __obf_state_711_0;
				}
				return;
			__obf_state_711_7:
				{
					num2 += 1;
					goto IL_003e;
				}
			IL_007c:
				goto __obf_state_711_4;
			IL_016e:
				goto __obf_state_711_7;
			IL_003e:
				goto __obf_state_711_2;
			IL_0084:
				goto __obf_state_711_8;


		}

		private static bool ContainsCharacterConf(BattleCharacterConf[] slots, BattleCharacterConf conf)
		{
			int num = ((conf == null) ? 3 : 5);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 >= slots.Length) ? 10 : 4);
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0080;
				default:
					return (byte)(1) != 0;
				case 5:
					num2 = 0;
					goto IL_0080;
				case 7:
					return (byte)(1) != 0;
				case 2:
					if (slots[num2] != null)
					{
						num = 0;
						break;
					}
					goto IL_00be;
				case 0:
					if (slots[num2].ChessID == conf.ChessID)
					{
						num = 1;
						break;
					}
					goto IL_00be;
				case 4:
					num = ((slots[num2] != conf) ? 2 : 7);
					break;
				case 9:
					return (byte)(1) != 0;
				case 1:
					if (conf.ChessID != 0)
					{
						num = 9;
						break;
					}
					goto IL_00be;
				case 10:
					{
						return (byte)(0) != 0;
					}
					IL_0080:
					num = 8;
					break;
					IL_00be:
					num = 6;
					break;
				}
			}
		}

		private static BattleCharacterConf FindCharacterConfByChessId(BattleBuildConf battleConf, int chessId)
		{
			object obj = battleConf?.CharacterConfs;
			int num2 = default;
			BattleCharacterConf battleCharacterConf = default;
						goto __obf_state_712_default;
			__obf_state_712_0:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_002b;
			__obf_state_712_default:
				if (obj == null)
				{
					return null;
				}
				goto __obf_state_712_5;
			__obf_state_712_1:
				if (num2 < battleConf.CharacterConfs.Count)
				{
					goto __obf_state_712_4;
				}
				return null;
			__obf_state_712_5:
				num2 = 0;
				goto IL_002b;
			__obf_state_712_4:
				battleCharacterConf = battleConf.CharacterConfs[num2];
				if (battleCharacterConf != null)
				{
					goto __obf_state_712_2;
				}
				goto IL_0092;
			__obf_state_712_2:
				{
					if (battleCharacterConf.ChessID == chessId)
					{
						return battleCharacterConf;
					}
					goto IL_0092;
				}
			IL_002b:
				goto __obf_state_712_1;
			IL_0092:
				goto __obf_state_712_0;


		}

		private static void NormalizeTeamRoleAttributes(BattleTeamEditorTeamData myTeam, BattleTeamEditorTeamData enemyTeam)
		{
			YIUI_CultivationTeamEditorComponentSystem.NormalizeTeamRoles((BattleTeamEditorTeamData)(myTeam));
			YIUI_CultivationTeamEditorComponentSystem.NormalizeTeamRoles((BattleTeamEditorTeamData)(enemyTeam));
		}

		private static void NormalizeTeamRoles(BattleTeamEditorTeamData team)
		{
			if (team == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_713_default;
			__obf_state_713_0:
				YIUI_CultivationTeamEditorComponentSystem.NormalizeRoleAttributes((BattleTeamEditorRoleData)(team.Roles[num2]), (BattleTeamEditorRoleData)(null));
				num2 += 1;
				goto IL_0043;
			__obf_state_713_1:
				if (num2 < team.Roles.Count)
				{
					goto __obf_state_713_0;
				}
				return;
			__obf_state_713_default:
				{
					num2 = 0;
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_713_1;


		}

		private static void NormalizeRoleAttributes(BattleTeamEditorRoleData role, BattleTeamEditorRoleData opponent)
		{
			if (role == null)
			{
				return;
			}
			int num = 1;
			float num3 = default;
			int num5 = default;
			int num8 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData7 = default;
			float num7 = default;
			int num4 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData = default;
			int num2 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData5 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData2 = default;
			float fillAmount = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData3 = default;
			while (true)
			{
				BattleTeamEditorAttributeData battleTeamEditorAttributeData4;
				float num6;
				switch (num)
				{
				case 9:
					num3 = -1069793968;
					num5 = 0;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f7;
				case 19:
					if (battleTeamEditorAttributeData7.ComparisonValue > num3)
					{
						num = 17;
						continue;
					}
					goto IL_0283;
				case 21:
					num7 = num3 * (float)((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).AttrOverride;
					num4 = 0;
					goto IL_019b;
				case 8:
					battleTeamEditorAttributeData = opponent.Attributes[num2];
					if (battleTeamEditorAttributeData.RawValue > num3)
					{
						num = 16;
						continue;
					}
					goto IL_00df;
				case 3:
					battleTeamEditorAttributeData4 = battleTeamEditorAttributeData5;
					num6 = 1913848805;
					break;
				case 2:
					battleTeamEditorAttributeData2.FillAmount = fillAmount;
					battleTeamEditorAttributeData3.IsMax = num4 == num5;
					num4 += 1;
					goto IL_019b;
				case 16:
					num3 = battleTeamEditorAttributeData.RawValue;
					goto IL_00df;
				case 18:
					if (battleTeamEditorAttributeData.ComparisonValue > num3)
					{
						num = 20;
						continue;
					}
					goto IL_02af;
				case 20:
					num3 = battleTeamEditorAttributeData.ComparisonValue;
					goto IL_02af;
				case 10:
					battleTeamEditorAttributeData4 = battleTeamEditorAttributeData5;
					num6 = battleTeamEditorAttributeData3.RawValue / num7;
					break;
				case 15:
					num8 = ExprUtility.Add((num8), (1));
					goto IL_00f7;
				case 5:
					num2 = 0;
					goto IL_02de;
				case 17:
					num3 = battleTeamEditorAttributeData7.ComparisonValue;
					num5 = num8;
					goto IL_0283;
				case 12:
					battleTeamEditorAttributeData7 = role.Attributes[num8];
					if (battleTeamEditorAttributeData7.RawValue > num3)
					{
						num = 13;
						continue;
					}
					goto IL_0308;
				case 13:
					num3 = battleTeamEditorAttributeData7.RawValue;
					num5 = num8;
					goto IL_0308;
				case 0:
					if (num8 >= role.Attributes.Count)
					{
						if (opponent != null)
						{
							num = 5;
							continue;
						}
						goto IL_035d;
					}
					num = 12;
					continue;
				case 7:
				{
					battleTeamEditorAttributeData3 = role.Attributes[num4];
					BattleTeamEditorAttributeData battleTeamEditorAttributeData6 = battleTeamEditorAttributeData3;
					if (!(num7 > 1913848805))
					{
						battleTeamEditorAttributeData5 = battleTeamEditorAttributeData6;
						num = 3;
					}
					else
					{
						battleTeamEditorAttributeData5 = battleTeamEditorAttributeData6;
						num = 10;
					}
					continue;
				}
				case 11:
					if (num4 < role.Attributes.Count)
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					if (num2 < opponent.Attributes.Count)
					{
						num = 8;
						continue;
					}
					goto IL_035d;
				case 6:
					if (role.Attributes.Count == 0)
					{
						return;
					}
					num = 9;
					continue;
				default:
					if (role.IsEmpty)
					{
						return;
					}
					num = 6;
					continue;
				case 14:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_02de;
					}
					IL_00df:
					num = 18;
					continue;
					IL_035d:
					num = 21;
					continue;
					IL_019b:
					num = 11;
					continue;
					IL_00f7:
					num = 0;
					continue;
					IL_0308:
					num = 19;
					continue;
					IL_02de:
					num = 4;
					continue;
					IL_0283:
					num = 15;
					continue;
					IL_02af:
					num = 14;
					continue;
				}
				fillAmount = num6;
				battleTeamEditorAttributeData2 = battleTeamEditorAttributeData4;
				num = 2;
			}
		}

		private static bool HasAnyEnemyCharacterIntel(EBattleIntelType unlockStatus)
		{
						goto __obf_state_714_default;
			__obf_state_714_2:
				if (!YIUI_CultivationTeamEditorComponentSystem.IsEnemyCharacterUnlocked((EBattleIntelType)((int)unlockStatus), (2)))
				{
					goto __obf_state_714_1;
				}
				goto IL_0042;
			__obf_state_714_default:
				if (!YIUI_CultivationTeamEditorComponentSystem.IsEnemyCharacterUnlocked((EBattleIntelType)((int)unlockStatus), (1)))
				{
					goto __obf_state_714_2;
				}
				goto IL_0042;
			__obf_state_714_1:
				return YIUI_CultivationTeamEditorComponentSystem.IsEnemyCharacterUnlocked((EBattleIntelType)((int)unlockStatus), (3));
			__obf_state_714_0:
				{
					return (byte)(1) != 0;
				}
			IL_0042:
				goto __obf_state_714_0;


		}

		private static bool IsEnemyCharacterUnlocked(EBattleIntelType unlockStatus, int index)
		{
			int num = 1;
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					eBattleIntelType = (EBattleIntelType)8;
					goto IL_00d7;
				case 4:
					eBattleIntelType = (EBattleIntelType)16;
					goto IL_00d7;
				default:
					num = ((unlockStatus == (EBattleIntelType)-1) ? 2 : 7);
					break;
				case 7:
					num = (index - (1)) switch
					{
						0 => 0, 
						1 => 4, 
						2 => 5, 
						_ => 6, 
					};
					break;
				case 5:
					eBattleIntelType = (EBattleIntelType)32;
					goto IL_00d7;
				case 3:
					{
						return ExprUtility.And(((int)unlockStatus), ((int)eBattleIntelType)) == (int)eBattleIntelType;
					}
					IL_00d7:
					num = 3;
					break;
				}
			}
		}
	}
}
