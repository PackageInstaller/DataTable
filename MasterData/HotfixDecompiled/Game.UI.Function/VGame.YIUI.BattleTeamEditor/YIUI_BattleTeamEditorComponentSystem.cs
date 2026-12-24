namespace VGame.YIUI.BattleTeamEditor
{
	[FriendOf(typeof(YIUI_BattleTeamEditorComponent))]
	public static class YIUI_BattleTeamEditorComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenBattlePanelAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_BattleTeamEditorComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						self.IsOpeningPanel = (byte)(1) != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00cc;
							default:
							{
								BattleTeamEditorPageData battleTeamEditorPageData = ((YIUI_BattleTeamEditorComponent)(self)).BuildPageData();
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<BattleTeamEditorPanel, BattleTeamEditorPageData>((BattleTeamEditorPageData)(battleTeamEditorPageData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00cc;
							}
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00cc:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01a4;
								}
								break;
							case 0:
								self.IsOpeningPanel = (byte)(0) != 0;
								break;
							}
							break;
							IL_01a4:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void OpenPanel(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BattleTeamEditorPanel>((((byte)(1))) != 0))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((ETTask)(YIUI_BattleTeamEditorComponentSystem.OpenBattlePanelAsync((YIUI_BattleTeamEditorComponent)(self)))).Coroutine();
					return;
				}
				Log.Info((string)($"[BTEditor][Open] OpenPanel opening={self.IsOpeningPanel} opened={((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BattleTeamEditorPanel>((((byte)(1))) != 0)}"));
				if (self.IsOpeningPanel)
				{
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OpenBattlePanelAsync>d__1))]
		private unsafe static ETTask OpenBattlePanelAsync(this YIUI_BattleTeamEditorComponent self)
		{
			<OpenBattlePanelAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OpenPanel<TPanel>(this YIUI_BattleTeamEditorComponent self) where TPanel : BasePanel, IYIUIOpen<BattleTeamEditorPageData>, new()
		{
			BattleTeamEditorPageData p = ((YIUI_BattleTeamEditorComponent)(self)).BuildPageData();
			((ETTask)(YIUIFramework.Singleton<PanelMgr>.Inst.OpenPanelAsync<TPanel, BattleTeamEditorPageData>(p, (EWindowOpenOption)(0)))).Coroutine();
		}

		public static void OpenPVPTeamEditorPanel(this YIUI_BattleTeamEditorComponent self)
		{
			((YIUI_BattleTeamEditorComponent)(self)).BuildPageData();
		}

		public static void OpenPVETeamEditorPanel(this YIUI_BattleTeamEditorComponent self, cfg.Coach.CCoachLevel coachLevel, int teamId, int slotId)
		{
			int num = 1;
			Scene scene = default;
			DungeonComponent dungeonComponent = default;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				case 4:
					num = 2;
					continue;
				case 0:
				{
					DungeonComponent dungeonComponent2 = ((Entity)(scene)).DungeonComp();
					if (dungeonComponent2 == null)
					{
						dungeonComponent = dungeonComponent2;
						num = 4;
					}
					else
					{
						dungeonComponent = dungeonComponent2;
						num = 5;
					}
					continue;
				}
				case 5:
					((DungeonComponent)(dungeonComponent)).SetCoachDungeonData((CoachDungeonData)(new CoachDungeonData
					{
						GloryTeamId = teamId,
						GlorySlotId = slotId
					}));
					goto case 3;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVETeamEditorPanel, BattleTeamEditorPageData, cfg.Coach.CCoachLevel, int, int>((BattleTeamEditorPageData)(battleTeamEditorPageData), (cfg.Coach.CCoachLevel)(coachLevel), (teamId), (slotId), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				battleTeamEditorPageData = ((YIUI_BattleTeamEditorComponent)(self)).BuildSaveDataPageData((EBattleIntelType)(-1));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		public static void OpenVtuberChallengeTeamEditorPanel(this YIUI_BattleTeamEditorComponent self, VtuberChallengeEditorEntryData entryData)
		{
			BattleTeamEditorPageData battleTeamEditorPageData = ((YIUI_BattleTeamEditorComponent)(self)).BuildSaveDataPageData((EBattleIntelType)(-1));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVETeamEditorPanel, BattleTeamEditorPageData, VtuberChallengeEditorEntryData>((BattleTeamEditorPageData)(battleTeamEditorPageData), (VtuberChallengeEditorEntryData)(entryData), (EWindowOpenOption)(0)))).Coroutine();
		}

		public static void OpenCultivationTeamEditorPanel(this YIUI_BattleTeamEditorComponent self)
		{
			BattleTeamEditorPageData battleTeamEditorPageData = YIUI_CultivationTeamEditorComponentSystem.BuildPageData((YIUI_BattleTeamEditorComponent)(self));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CultivationTeamEditorPanel, BattleTeamEditorPageData>((BattleTeamEditorPageData)(battleTeamEditorPageData), (EWindowOpenOption)(0)))).Coroutine();
		}

		public static BattleTeamEditorPageData BuildPageData(this YIUI_BattleTeamEditorComponent self)
		{
			Log.Info((string)("[BTEditor][Open] BuildPageData (in-battle page)"));
			((YIUI_BattleTeamEditorComponent)(self)).ClearTeamSaveData();
			self.EnemyBattleConf = null;
			self.EnemyUnlockStatus = (EBattleIntelType)(0);
			self.countDownTime = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC1;
			((YIUI_BattleTeamEditorComponent)(self)).RefreshContextData();
			YIUI_BattleTeamEditorComponentSystem.CacheMyOpenMana((YIUI_BattleTeamEditorComponent)(self));
			((YIUI_BattleTeamEditorComponent)(self)).RefreshExplosivePoint();
			return ((YIUI_BattleTeamEditorComponent)(self)).ToPageData();
		}

		public static BattleTeamEditorPageData BuildSaveDataPageData(this YIUI_BattleTeamEditorComponent self, EBattleIntelType enemyUnlockStatus)
		{
			Log.Info((string)($"[BTEditor][Open] BuildSaveDataPageData intel={enemyUnlockStatus}"));
			self.MyOpenManaList.Clear();
			((YIUI_BattleTeamEditorComponent)(self)).LoadMyTeamSaveData();
			self.EnemyUnlockStatus = enemyUnlockStatus;
			self.countDownTime = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC1;
			((YIUI_BattleTeamEditorComponent)(self)).RefreshContextData();
			((YIUI_BattleTeamEditorComponent)(self)).RefreshExplosivePoint();
			return ((YIUI_BattleTeamEditorComponent)(self)).ToPageData();
		}

		public static void ClearTeamSaveData(this YIUI_BattleTeamEditorComponent self)
		{
			self.MyBattleConf = null;
			self.MyTeamSaveData = null;
			self.MyExtraData = null;
			self.MyBoardData = null;
		}

		public unsafe static void LoadMyTeamSaveData(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 6;
			int num6 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			BattleWorldTeam battleWorldTeam = default;
			GameScene gameScene = default;
			DungeonComponent dungeonComponent = default;
			TeamSaveData teamSaveData = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num7;
				switch (num)
				{
				case 7:
				{
					int num5 = num6;
					if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot2), (num5), out battleWorldTeam))
					{
						num = 2;
						break;
					}
					goto IL_025b;
				}
				case 9:
					num4 = ((((GameScene)(gameScene)).SceneType == (ESceneType)(4)) ? 1 : 0);
					goto IL_0288;
				case 10:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((205054218));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					num = ((battleWorldSnapshot2 != null) ? 12 : 1);
					break;
				}
				default:
					((YIUI_BattleTeamEditorComponent)(self)).ClearTeamSaveData();
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).Id));
					num = ((gameScene == null) ? 5 : 9);
					break;
				case 0:
					dungeonComponent = ((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>();
					if (dungeonComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_025b;
				case 1:
					num7 = 0;
					goto IL_0296;
				case 8:
				{
					BattleTeamBuild build = battleWorldTeam.Build;
					TraceRt.ViewEnter((349594782));
					TeamSaveData teamSaveData4 = ((BattleTeamBuild)(build)).CopyDataSource();
					TraceRt.ViewExit();
					teamSaveData = teamSaveData4;
					teamExtraBuildData = ((BattleTeamBuild)(battleWorldTeam.Build)).Extra;
					goto IL_025b;
				}
				case 5:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0288;
				case 12:
					num7 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId;
					goto IL_0296;
				case 4:
					teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
					teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
					goto IL_025b;
				case 2:
					if (battleWorldTeam.Build != null)
					{
						num = 8;
						break;
					}
					goto IL_025b;
				case 3:
				{
					int num2 = num3;
					teamSaveData = null;
					teamExtraBuildData = null;
					num = ((num2 != 0) ? 10 : 0);
					break;
				}
				case 11:
					{
						TeamPresetComponent teamPresetComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<TeamPresetComponent>();
						self.MyTeamSaveData = teamSaveData;
						self.MyExtraData = teamExtraBuildData;
						self.MyBattleConf = new BattleBuildConf();
						TeamSaveData teamSaveData2 = teamSaveData;
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData;
						TraceRt.ViewEnter((461259011));
						BoardData myBoardData = ((TeamSaveData)(teamSaveData2)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2), (BoardData)(null));
						TraceRt.ViewExit();
						self.MyBoardData = myBoardData;
						BattleBuildConf myBattleConf = self.MyBattleConf;
						TeamSaveData teamSaveData3 = teamSaveData;
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = teamExtraBuildData;
						TraceRt.ViewEnter((405194486));
						BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(myBattleConf), (TeamSaveData)(teamSaveData3), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData3));
						TraceRt.ViewExit();
						return;
					}
					IL_0288:
					num3 = num4;
					num = 3;
					break;
					IL_0296:
					num6 = num7;
					num = 7;
					break;
					IL_025b:
					if (teamSaveData != null)
					{
						num = 11;
						break;
					}
					return;
				}
			}
		}

		public static bool IsFromSaveData(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self.EnemyBattleConf != null;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((self.MyTeamSaveData != null) ? 0 : 2);
			}
		}

		public static BattleTeamEditorPageData ToPageData(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 4;
			BattleTeamEditorPageData battleTeamEditorPageData17 = default;
			BattleTeamEditorPageData battleTeamEditorPageData19 = default;
			bool flag = default;
			BattleTeamEditorPageData battleTeamEditorPageData12 = default;
			BattleTeamEditorPageData battleTeamEditorPageData14 = default;
			cfg.common.Text text = default;
			BattleTeamEditorPageData battleTeamEditorPageData10 = default;
			BattleTeamEditorPageData battleTeamEditorPageData9 = default;
			object helpText = default;
			bool flag3 = default;
			int num5 = default;
			bool flag2 = default;
			int num2 = default;
			BattleTeamEditorPageData battleTeamEditorPageData6 = default;
			BattleTeamEditorPageData battleTeamEditorPageData8 = default;
			object obj2 = default;
			BattleTeamEditorPageData battleTeamEditorPageData2 = default;
			BattleTeamEditorPageData battleTeamEditorPageData3 = default;
			int tacticalAdjustState = default;
			while (true)
			{
				BattleTeamEditorPageData battleTeamEditorPageData16;
				BattleTeamEditorPageData battleTeamEditorPageData18;
				int num6;
				BattleTeamEditorPageData battleTeamEditorPageData11;
				BattleTeamEditorPageData battleTeamEditorPageData13;
				object obj3;
				int num3;
				int num4;
				BattleTeamEditorPageData battleTeamEditorPageData5;
				BattleTeamEditorPageData battleTeamEditorPageData7;
				object obj;
				switch (num)
				{
				case 2:
					battleTeamEditorPageData16 = battleTeamEditorPageData17;
					battleTeamEditorPageData18 = battleTeamEditorPageData19;
					num6 = 0;
					goto IL_02ad;
				case 7:
					battleTeamEditorPageData16 = battleTeamEditorPageData17;
					battleTeamEditorPageData18 = battleTeamEditorPageData19;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02ad;
				default:
					flag = ((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData();
					num = ((!flag) ? 6 : 1);
					break;
				case 10:
					battleTeamEditorPageData11 = battleTeamEditorPageData12;
					battleTeamEditorPageData13 = battleTeamEditorPageData14;
					obj3 = ((cfg.common.Text)(text)).Zh;
					goto IL_0257;
				case 0:
					battleTeamEditorPageData11 = battleTeamEditorPageData12;
					battleTeamEditorPageData13 = battleTeamEditorPageData14;
					obj3 = null;
					goto IL_0257;
				case 11:
				{
					BattleTeamEditorPageData battleTeamEditorPageData20 = battleTeamEditorPageData10;
					battleTeamEditorPageData9.HelpText = (string)helpText;
					if (!flag3)
					{
						battleTeamEditorPageData19 = battleTeamEditorPageData20;
						battleTeamEditorPageData17 = battleTeamEditorPageData20;
						num = 2;
					}
					else
					{
						battleTeamEditorPageData19 = battleTeamEditorPageData20;
						battleTeamEditorPageData17 = battleTeamEditorPageData20;
						num = 7;
					}
					break;
				}
				case 5:
					num3 = 0;
					goto IL_0225;
				case 9:
				{
					flag3 = (byte)num5 != 0;
					BattleTeamEditorPageData battleTeamEditorPageData15 = new BattleTeamEditorPageData
					{
						IsInBattle = flag2,
						showMyTeamDetail = ((flag ? 1 : 0) == 0),
						showEnemyTeamDetail = ((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))),
						CurRound = self.CurRound,
						NextRound = ((YIUI_BattleTeamEditorComponent)(self)).GetNextRound(),
						CountDownTime = self.countDownTime,
						MyBattleConf = self.MyBattleConf,
						EnemyBattleConf = self.EnemyBattleConf,
						ExplosiveSfID = self.ExplosiveSfID
					};
					cfg.common.Text text2 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((300063));
					if (text2 == null)
					{
						text = text2;
						battleTeamEditorPageData14 = battleTeamEditorPageData15;
						battleTeamEditorPageData12 = battleTeamEditorPageData15;
						num = 0;
					}
					else
					{
						text = text2;
						battleTeamEditorPageData14 = battleTeamEditorPageData15;
						battleTeamEditorPageData12 = battleTeamEditorPageData15;
						num = 10;
					}
					break;
				}
				case 6:
					num4 = (self.IsInBattle ? 1 : 0);
					goto IL_0217;
				case 1:
					num4 = 0;
					goto IL_0217;
				case 3:
					battleTeamEditorPageData5 = battleTeamEditorPageData10;
					battleTeamEditorPageData7 = battleTeamEditorPageData9;
					obj = string.Empty;
					goto IL_027b;
				case 14:
					num3 = (BattleTeamEditorPvp.IsPvpBattle() ? 1 : 0);
					goto IL_0225;
				case 8:
					flag2 = (byte)num2 != 0;
					num = ((!flag2) ? 5 : 14);
					break;
				case 13:
					battleTeamEditorPageData5 = battleTeamEditorPageData6;
					battleTeamEditorPageData7 = battleTeamEditorPageData8;
					obj = obj2;
					if (obj == null)
					{
						helpText = obj;
						battleTeamEditorPageData9 = battleTeamEditorPageData7;
						battleTeamEditorPageData10 = battleTeamEditorPageData5;
						num = 3;
						break;
					}
					goto IL_027b;
				case 12:
					{
						BattleTeamEditorPageData battleTeamEditorPageData = battleTeamEditorPageData2;
						battleTeamEditorPageData3.TacticalAdjustState = tacticalAdjustState;
						BattleTeamEditorPageData battleTeamEditorPageData4 = battleTeamEditorPageData;
						YIUI_BattleTeamEditorComponentSystem.FillTeamData((BattleTeamEditorTeamData)(battleTeamEditorPageData4.MyTeam), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), (BattleBuildConf)(self.MyBattleConf), (((byte)(1))) != 0, (YIUI_BattleTeamEditorComponent)(self));
						YIUI_BattleTeamEditorComponentSystem.FillTeamData((BattleTeamEditorTeamData)(battleTeamEditorPageData4.EnemyTeam), (((YIUI_BattleTeamEditorComponent)(self)).GetEnemyTeamId()), (BattleBuildConf)(self.EnemyBattleConf), (((byte)(0))) != 0, (YIUI_BattleTeamEditorComponent)(self));
						YIUI_BattleTeamEditorComponentSystem.NormalizeTeamRoleAttributes((BattleTeamEditorTeamData)(battleTeamEditorPageData4.MyTeam), (BattleTeamEditorTeamData)(battleTeamEditorPageData4.EnemyTeam), ((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						YIUI_BattleTeamEditorComponentSystem.FillStrategyData((BattleTeamEditorPageData)(battleTeamEditorPageData4), (YIUI_BattleTeamEditorComponent)(self));
						YIUI_BattleTeamEditorComponentSystem.FillTacticSlots((BattleTeamEditorPageData)(battleTeamEditorPageData4), (YIUI_BattleTeamEditorComponent)(self));
						return battleTeamEditorPageData4;
					}
					IL_0257:
					obj2 = obj3;
					battleTeamEditorPageData8 = battleTeamEditorPageData13;
					battleTeamEditorPageData6 = battleTeamEditorPageData11;
					num = 13;
					break;
					IL_027b:
					helpText = obj;
					battleTeamEditorPageData9 = battleTeamEditorPageData7;
					battleTeamEditorPageData10 = battleTeamEditorPageData5;
					num = 11;
					break;
					IL_0217:
					num2 = num4;
					num = 8;
					break;
					IL_0225:
					num5 = num3;
					num = 9;
					break;
					IL_02ad:
					tacticalAdjustState = num6;
					battleTeamEditorPageData3 = battleTeamEditorPageData18;
					battleTeamEditorPageData2 = battleTeamEditorPageData16;
					num = 12;
					break;
				}
			}
		}

		private unsafe static void FillTeamData(BattleTeamEditorTeamData teamData, int teamId, BattleBuildConf battleConf, bool isMine, YIUI_BattleTeamEditorComponent self)
		{
			int num = 6;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			int num7 = default;
			BattleWorldUnit battleWorldUnit = default;
			int num3 = default;
			TeamAttrBuildReult teamAttrBuildReult = default;
			TeamAttrBuildReult teamAttrBuildReult2 = default;
			int num6 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData3 = default;
			int isEnemyIntelUnlocked = default;
			bool flag2 = default;
			int num11 = default;
			BattleCharacterConf battleCharacterConf = default;
			int num4 = default;
			BattleTeamEditorTeamData battleTeamEditorTeamData2 = default;
			int num8 = default;
			int num10 = default;
			TeamPresetComponent teamPresetComponent = default;
			while (true)
			{
				int num2;
				int num5;
				BattleTeamEditorTeamData battleTeamEditorTeamData;
				int num9;
				TeamAttrBuildReult teamAttrBuildReult3;
				switch (num)
				{
				case 18:
					if (YIUI_BattleTeamEditorComponentSystem.TryGetMember((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (num7), out battleWorldUnit))
					{
						num = 26;
						break;
					}
					goto IL_00b5;
				case 21:
					num2 = (YIUI_BattleTeamEditorComponentSystem.IsEnemyCharacterUnlocked((EBattleIntelType)((int)self.EnemyUnlockStatus), (num3)) ? 1 : 0);
					goto IL_0503;
				case 13:
					teamAttrBuildReult = teamAttrBuildReult2;
					num3 = 0;
					num6 = 0;
					goto IL_0308;
				case 11:
					battleTeamEditorTeamData3.IsEnemyIntelUnlocked = (byte)isEnemyIntelUnlocked != 0;
					if (flag2 && battleConf != null)
					{
						num = 16;
						break;
					}
					if (teamId != 0)
					{
						num = 23;
						break;
					}
					return;
				case 20:
				{
					bool flag = (byte)num11 != 0;
					teamData.Roles.Add(((YIUI_BattleTeamEditorComponent)(self)).BuildRoleData((battleCharacterConf.Info.VTypeID), ((isMine ? ((byte)1) : ((byte)0))) != 0, (num3), (teamAttrBuildReult), ((flag ? ((byte)1) : ((byte)0))) != 0));
					goto IL_00c1;
				}
				case 22:
					num6 += 1;
					goto IL_0308;
				case 17:
					_ = battleCharacterConf.Info;
					num5 = 0;
					goto IL_04f5;
				case 25:
					num4 = ((battleWorldTeam.MemberCount < 3) ? battleWorldTeam.MemberCount : 3);
					num = 14;
					break;
				default:
					flag2 = ((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData();
					teamData.IsMine = isMine;
					teamData.IsInBattle = (flag2 ? 1 : 0) == 0;
					if (!isMine)
					{
						battleTeamEditorTeamData2 = teamData;
						num = 0;
					}
					else
					{
						battleTeamEditorTeamData2 = teamData;
						num = 10;
					}
					break;
				case 0:
					battleTeamEditorTeamData = battleTeamEditorTeamData2;
					num9 = (((uint)self.EnemyUnlockStatus > (uint)(0)) ? 1 : 0);
					goto IL_04d7;
				case 5:
					if (num6 < battleConf.CharacterConfs.Count)
					{
						num = 12;
						break;
					}
					return;
				case 4:
					teamAttrBuildReult3 = default;
					goto IL_04e7;
				case 3:
					if (battleConf.CharacterConfs.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0423;
					}
					num = 19;
					break;
				case 14:
					num8 = num4;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_045b;
				case 24:
					battleCharacterConf = battleConf.CharacterConfs[num6];
					num = ((battleCharacterConf != null) ? 17 : 15);
					break;
				case 27:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((!isMine) ? 21 : 7);
					break;
				case 2:
					if (num10 == 0)
					{
						num = 8;
						break;
					}
					goto IL_00c1;
				case 8:
					if (battleCharacterConf.Info.VTypeID > 0)
					{
						num = 27;
						break;
					}
					goto IL_00c1;
				case 10:
					battleTeamEditorTeamData = battleTeamEditorTeamData2;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04d7;
				case 9:
					if (num7 < num8)
					{
						num = 18;
						break;
					}
					return;
				case 1:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_045b;
				case 19:
				{
					TeamPresetComponent teamPresetComponent2 = teamPresetComponent;
					TraceRt.ViewEnter((394438053));
					teamAttrBuildReult3 = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent2), (BattleBuildConf)(battleConf));
					TraceRt.ViewExit();
					goto IL_04e7;
				}
				case 26:
					teamData.Roles.Add(((YIUI_BattleTeamEditorComponent)(self)).BuildRoleData((BattleWorldSnapshot)(battleWorldSnapshot), in *(BattleWorldUnit*)((UIntPtr)(&battleWorldUnit)), ((isMine ? ((byte)1) : ((byte)0))) != 0, (num7 + (1))));
					goto IL_00b5;
				case 12:
					if (num3 < 3)
					{
						num = 24;
						break;
					}
					return;
				case 15:
					num5 = 1;
					goto IL_04f5;
				case 16:
					teamPresetComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<TeamPresetComponent>();
					if (teamPresetComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_0423;
				case 7:
					num2 = 1;
					goto IL_0503;
				case 23:
					{
						battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
						if (!YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (teamId), out battleWorldTeam))
						{
							return;
						}
						num = 25;
						break;
					}
					IL_0308:
					num = 5;
					break;
					IL_00b5:
					num = 1;
					break;
					IL_04f5:
					num10 = num5;
					num = 2;
					break;
					IL_00c1:
					num = 22;
					break;
					IL_045b:
					num = 9;
					break;
					IL_0423:
					num = 4;
					break;
					IL_04e7:
					teamAttrBuildReult2 = teamAttrBuildReult3;
					num = 13;
					break;
					IL_0503:
					num11 = num2;
					num = 20;
					break;
					IL_04d7:
					isEnemyIntelUnlocked = num9;
					battleTeamEditorTeamData3 = battleTeamEditorTeamData;
					num = 11;
					break;
				}
			}
		}

		private unsafe static void FillStrategyData(BattleTeamEditorPageData data, YIUI_BattleTeamEditorComponent self)
		{
			switch (0)
			{
			default:
			{
				BattleBuildConf battleBuildConf = data.MyBattleConf;
				BattleBuildConf battleBuildConf2 = data.EnemyBattleConf;
				List<TacticInfo> list = default;
				VGame.Core.Pool.PooledObject<List<TacticInfo>> pooledObject = VGame.Core.Pool.ListPool<TacticInfo>.Get(out list);
				try
				{
					switch (0)
					{
					default:
					{
						List<TacticInfo> list2 = default;
						VGame.Core.Pool.PooledObject<List<TacticInfo>> pooledObject2 = VGame.Core.Pool.ListPool<TacticInfo>.Get(out list2);
						try
						{
							int num = 33;
							object obj25 = default;
							object[] array36 = default;
							object[] array38 = default;
							int num27 = default;
							object obj6 = default;
							object[] array7 = default;
							object[] array6 = default;
							int num5 = default;
							object obj33 = default;
							object[] array49 = default;
							object[] array50 = default;
							int num37 = default;
							object obj19 = default;
							object[] array26 = default;
							object[] array28 = default;
							int num20 = default;
							bool flag2 = default;
							int num31 = default;
							BattleWorldSnapshot battleWorldSnapshot = default;
							BattleWorldTeam battleWorldTeam2 = default;
							object obj21 = default;
							object[] array31 = default;
							object[] array32 = default;
							int num22 = default;
							int num23 = default;
							int num11 = default;
							object[] array15 = default;
							object[] array13 = default;
							object obj11 = default;
							BattleTeamBuild battleTeamBuild2 = default;
							object obj17 = default;
							object[] array22 = default;
							object[] array24 = default;
							int num17 = default;
							BattleWorldTeam battleWorldTeam = default;
							BattleTeamBuild battleTeamBuild = default;
							object obj31 = default;
							object[] array46 = default;
							object[] array45 = default;
							int num35 = default;
							int num34 = default;
							object obj27 = default;
							object[] array41 = default;
							object[] array40 = default;
							int num30 = default;
							object obj36 = default;
							object[] array54 = default;
							object[] array53 = default;
							int num41 = default;
							float num40 = default;
							object obj13 = default;
							object[] array18 = default;
							object[] array17 = default;
							int num14 = default;
							object obj35 = default;
							List<TacticInfo> list4 = default;
							object obj14 = default;
							List<TacticInfo> list3 = default;
							object obj29 = default;
							object[] array43 = default;
							object[] array44 = default;
							int num32 = default;
							object obj30 = default;
							object obj23 = default;
							object[] array34 = default;
							object[] array33 = default;
							int num25 = default;
							object obj22 = default;
							bool flag = default;
							object obj7 = default;
							object[] array10 = default;
							object[] array8 = default;
							int num8 = default;
							float num6 = default;
							object obj4 = default;
							object[] array4 = default;
							object[] array5 = default;
							int num3 = default;
							object obj5 = default;
							object obj = default;
							object[] array = default;
							object[] array2 = default;
							int num2 = default;
							object obj2 = default;
							while (true)
							{
								object obj24;
								object[] array35;
								object[] array37;
								int num26;
								int num28;
								object obj15;
								object[] array19;
								object[] array20;
								int num15;
								string text;
								object obj9;
								object obj8;
								object[] array11;
								object[] array9;
								int num9;
								float num7;
								object obj18;
								object[] array25;
								object[] array27;
								int num19;
								string text3;
								object obj16;
								object[] array21;
								object[] array23;
								int num16;
								string text2;
								object obj37;
								object obj34;
								object[] array51;
								object[] array52;
								int num38;
								int num39;
								object obj32;
								object[] array47;
								object[] array48;
								int num36;
								string text4;
								object obj10;
								object[] array12;
								object[] array14;
								int num10;
								float num12;
								int num18;
								switch (num)
								{
								case 4:
									obj24 = obj25;
									array35 = array36;
									array37 = array38;
									num26 = num27;
									num28 = 0;
									goto IL_075a;
								case 30:
									obj15 = obj6;
									array19 = array7;
									array20 = array6;
									num15 = num5;
									text = data.EnemyStrategy.TacticType.ToString();
									goto IL_0814;
								case 38:
									obj9 = null;
									goto IL_06bc;
								case 13:
									obj8 = obj33;
									array11 = array49;
									array9 = array50;
									num9 = num37;
									num7 = 943836882;
									goto IL_0798;
								case 31:
									obj18 = obj19;
									array25 = array26;
									array27 = array28;
									num19 = num20;
									text3 = data.MyStrategy.TacticType.ToString();
									goto IL_071c;
								case 9:
									flag2 = (byte)num31 != 0;
									if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), out battleWorldTeam2))
									{
										num = 20;
										break;
									}
									goto IL_0302;
								case 29:
									obj24 = obj25;
									array35 = array36;
									array37 = array38;
									num26 = num27;
									num28 = (data.MyStrategy.IsCounterWin ? 1 : 0);
									goto IL_075a;
								case 2:
								{
									object obj20 = obj21;
									object[] array30 = array31;
									array32[num22] = (byte)num23 != 0;
									int num24 = 12;
									if (data.EnemyStrategy == null)
									{
										num11 = num24;
										array15 = array30;
										array13 = array30;
										obj11 = obj20;
										num = 21;
									}
									else
									{
										num11 = num24;
										array15 = array30;
										array13 = array30;
										obj11 = obj20;
										num = 39;
									}
									break;
								}
								case 24:
									obj9 = ((BattleTeamBuild)(battleTeamBuild2)).Conf;
									goto IL_06bc;
								case 15:
									obj18 = obj19;
									array25 = array26;
									array27 = array28;
									num19 = num20;
									text3 = "-";
									goto IL_071c;
								case 32:
									obj16 = obj17;
									array21 = array22;
									array23 = array24;
									num16 = num17;
									text2 = "-";
									goto IL_08ce;
								case 36:
								{
									BattleTeamBuild build = battleWorldTeam.Build;
									if (build == null)
									{
										battleTeamBuild = build;
										num = 25;
									}
									else
									{
										battleTeamBuild = build;
										num = 3;
									}
									break;
								}
								case 17:
								{
									object obj39 = obj31;
									object[] array56 = array46;
									array45[num35] = (byte)num34 != 0;
									int num43 = 8;
									if (data.MyStrategy == null)
									{
										num37 = num43;
										array50 = array56;
										array49 = array56;
										obj33 = obj39;
										num = 13;
									}
									else
									{
										num37 = num43;
										array50 = array56;
										array49 = array56;
										obj33 = obj39;
										num = 27;
									}
									break;
								}
								case 6:
									if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetEnemyTeamId()), out battleWorldTeam))
									{
										num = 36;
										break;
									}
									goto IL_0238;
								case 16:
									obj15 = obj6;
									array19 = array7;
									array20 = array6;
									num15 = num5;
									text = "-";
									goto IL_0814;
								case 25:
									obj37 = null;
									goto IL_06e6;
								case 22:
									obj34 = obj27;
									array51 = array41;
									array52 = array40;
									num38 = num30;
									num39 = 0;
									goto IL_0852;
								case 8:
								{
									object obj38 = obj36;
									object[] array55 = array54;
									array53[num41] = num40;
									int num42 = 13;
									if (data.EnemyStrategy == null)
									{
										num17 = num42;
										array24 = array55;
										array22 = array55;
										obj17 = obj38;
										num = 32;
									}
									else
									{
										num17 = num42;
										array24 = array55;
										array22 = array55;
										obj17 = obj38;
										num = 7;
									}
									break;
								}
								case 7:
									obj16 = obj17;
									array21 = array22;
									array23 = array24;
									num16 = num17;
									text2 = data.EnemyStrategy.CurAttrValueText;
									goto IL_08ce;
								case 3:
									obj37 = ((BattleTeamBuild)(battleTeamBuild)).Conf;
									goto IL_06e6;
								case 35:
									obj32 = obj13;
									array47 = array18;
									array48 = array17;
									num36 = num14;
									text4 = "-";
									goto IL_07d6;
								case 21:
									obj10 = obj11;
									array12 = array13;
									array14 = array15;
									num10 = num11;
									num12 = 943836882;
									goto IL_0890;
								case 34:
									battleBuildConf2 = (BattleBuildConf)obj35;
									YIUI_BattleTeamEditorComponentSystem.CopyTeamTactics((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (List<TacticInfo>)(list2));
									list4 = list2;
									goto IL_0238;
								case 18:
									battleBuildConf = (BattleBuildConf)obj14;
									YIUI_BattleTeamEditorComponentSystem.CopyTeamTactics((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam2), (List<TacticInfo>)(list));
									list3 = list;
									goto IL_0302;
								case 14:
									obj34 = obj27;
									array51 = array41;
									array52 = array40;
									num38 = num30;
									num39 = (data.EnemyStrategy.IsCounterWin ? 1 : 0);
									goto IL_0852;
								case 27:
									obj8 = obj33;
									array11 = array49;
									array9 = array50;
									num9 = num37;
									num7 = data.MyStrategy.CurAttrValue;
									goto IL_0798;
								case 26:
									obj32 = obj13;
									array47 = array18;
									array48 = array17;
									num36 = num14;
									text4 = data.MyStrategy.CurAttrValueText;
									goto IL_07d6;
								case 5:
									num18 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle ? 1 : 0);
									goto IL_0692;
								case 11:
								{
									object obj28 = obj29;
									object[] array42 = array43;
									array44[num32] = obj30;
									int num33 = 7;
									if (data.MyStrategy != null)
									{
										num27 = num33;
										array38 = array42;
										array36 = array42;
										obj25 = obj28;
										num = 29;
									}
									else
									{
										num27 = num33;
										array38 = array42;
										array36 = array42;
										obj25 = obj28;
										num = 4;
									}
									break;
								}
								case 37:
								{
									object obj26 = obj23;
									object[] array39 = array34;
									array33[num25] = obj22;
									int num29 = 11;
									if (data.EnemyStrategy != null)
									{
										num30 = num29;
										array40 = array39;
										array41 = array39;
										obj27 = obj26;
										num = 14;
									}
									else
									{
										num30 = num29;
										array40 = array39;
										array41 = array39;
										obj27 = obj26;
										num = 22;
									}
									break;
								}
								default:
									list3 = null;
									list4 = null;
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									if (!((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData())
									{
										num = 0;
										break;
									}
									goto IL_0238;
								case 23:
								{
									data.MyStrategy = ((YIUI_BattleTeamEditorComponent)(self)).BuildStrategyData((BattleBuildConf)(battleBuildConf), (BattleBuildConf)(battleBuildConf2), (List<TacticInfo>)(list3), (List<TacticInfo>)(list4), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									data.EnemyStrategy = ((YIUI_BattleTeamEditorComponent)(self)).BuildStrategyData((BattleBuildConf)(battleBuildConf2), (BattleBuildConf)(battleBuildConf), (List<TacticInfo>)(list4), (List<TacticInfo>)(list3), (((byte)(0))) != 0);
									YIUI_BattleTeamEditorComponentSystem.FillStrategyAttrValue((BattleTeamEditorStrategyData)(data.MyStrategy), (BattleTeamEditorTeamData)(data.MyTeam));
									YIUI_BattleTeamEditorComponentSystem.FillStrategyAttrValue((BattleTeamEditorStrategyData)(data.EnemyStrategy), (BattleTeamEditorTeamData)(data.EnemyTeam));
									object[] array29 = new object[14];
									array29[0] = ((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData();
									array29[1] = self.IsInBattle;
									array29[2] = data.IsInBattle;
									array29[3] = flag;
									array29[4] = flag2;
									array29[5] = self.CurRound;
									int num21 = 6;
									if (data.MyStrategy == null)
									{
										num20 = num21;
										array28 = array29;
										array26 = array29;
										obj19 = "[BTEditor][Attr] fromSave={0} compInBattle={1} pageInBattle={2} hasSnap={3} snapInBattle={4} round={5} myTag={6} myCounterWin={7} myValue={8} myText={9} enemyTag={10} enemyCounterWin={11} enemyValue={12} enemyText={13}";
										num = 15;
									}
									else
									{
										num20 = num21;
										array28 = array29;
										array26 = array29;
										obj19 = "[BTEditor][Attr] fromSave={0} compInBattle={1} pageInBattle={2} hasSnap={3} snapInBattle={4} round={5} myTag={6} myCounterWin={7} myValue={8} myText={9} enemyTag={10} enemyCounterWin={11} enemyValue={12} enemyText={13}";
										num = 31;
									}
									break;
								}
								case 20:
								{
									BattleTeamBuild build2 = battleWorldTeam2.Build;
									if (build2 == null)
									{
										battleTeamBuild2 = build2;
										num = 38;
									}
									else
									{
										battleTeamBuild2 = build2;
										num = 24;
									}
									break;
								}
								case 10:
									num18 = 0;
									goto IL_0692;
								case 0:
									battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
									flag = battleWorldSnapshot != null;
									num = ((battleWorldSnapshot == null) ? 10 : 5);
									break;
								case 19:
									if (data.IsInBattle)
									{
										num = 6;
										break;
									}
									goto IL_0238;
								case 1:
								{
									object obj12 = obj7;
									object[] array16 = array10;
									array8[num8] = num6;
									int num13 = 9;
									if (data.MyStrategy == null)
									{
										num14 = num13;
										array17 = array16;
										array18 = array16;
										obj13 = obj12;
										num = 35;
									}
									else
									{
										num14 = num13;
										array17 = array16;
										array18 = array16;
										obj13 = obj12;
										num = 26;
									}
									break;
								}
								case 39:
									obj10 = obj11;
									array12 = array13;
									array14 = array15;
									num10 = num11;
									num12 = data.EnemyStrategy.CurAttrValue;
									goto IL_0890;
								case 28:
								{
									object obj3 = obj4;
									object[] array3 = array4;
									array5[num3] = obj5;
									int num4 = ExprUtility.Add((-201418147), (201418157));
									if (data.EnemyStrategy == null)
									{
										num5 = num4;
										array6 = array3;
										array7 = array3;
										obj6 = obj3;
										num = 16;
									}
									else
									{
										num5 = num4;
										array6 = array3;
										array7 = array3;
										obj6 = obj3;
										num = 30;
									}
									break;
								}
								case 12:
									{
										object format = obj;
										object[] args = array;
										array2[num2] = obj2;
										Log.Info((string)(string.Format((string)format, args)));
										return;
									}
									IL_0798:
									num6 = num7;
									num8 = num9;
									array8 = array9;
									array10 = array11;
									obj7 = obj8;
									num = 1;
									break;
									IL_06bc:
									obj14 = obj9;
									num = 18;
									break;
									IL_08ce:
									obj2 = text2;
									num2 = num16;
									array2 = array23;
									array = array21;
									obj = obj16;
									num = 12;
									break;
									IL_0814:
									obj22 = text;
									num25 = num15;
									array33 = array20;
									array34 = array19;
									obj23 = obj15;
									num = 37;
									break;
									IL_075a:
									num34 = num28;
									num35 = num26;
									array45 = array37;
									array46 = array35;
									obj31 = obj24;
									num = 17;
									break;
									IL_0302:
									num = 19;
									break;
									IL_0692:
									num31 = num18;
									num = 9;
									break;
									IL_0890:
									num40 = num12;
									num41 = num10;
									array53 = array14;
									array54 = array12;
									obj36 = obj10;
									num = 8;
									break;
									IL_07d6:
									obj5 = text4;
									num3 = num36;
									array5 = array48;
									array4 = array47;
									obj4 = obj32;
									num = 28;
									break;
									IL_071c:
									obj30 = text3;
									num32 = num19;
									array44 = array27;
									array43 = array25;
									obj29 = obj18;
									num = 11;
									break;
									IL_0852:
									num23 = num39;
									num22 = num38;
									array32 = array52;
									array31 = array51;
									obj21 = obj34;
									num = 2;
									break;
									IL_06e6:
									obj35 = obj37;
									num = 34;
									break;
									IL_0238:
									num = 23;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void FillStrategyAttrValue(BattleTeamEditorStrategyData strategy, BattleTeamEditorTeamData team)
		{
			if (strategy != null)
			{
				switch (0)
				{
				}
				float curAttrValue = default;
				strategy.CurAttrValueText = YIUI_BattleTeamEditorComponentSystem.GetStrategyAttrValueText((BattleTeamEditorTeamData)(team), (EAgainstTag)((int)strategy.TacticType), ((strategy.IsCounterWin ? ((byte)1) : ((byte)0))) != 0, out curAttrValue);
				strategy.CurAttrValue = curAttrValue;
			}
		}

		private static string GetStrategyAttrValueText(BattleTeamEditorTeamData team, EAgainstTag tacticType, bool isCounterWin, out float attrValue)
		{
			int num = 7;
			List<BattleTeamEditorAttributeData> attributes = default;
			int num2 = default;
			cfg.numeric.ENumericId eNumericId = default;
			object result = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 9:
					switch (tacticType - (1))
					{
					case EAgainstTag.Focus:
						num = 14;
						break;
					default:
						return string.Empty;
					case EAgainstTag.Block:
						num = 2;
						break;
					case EAgainstTag.Dodge:
						num = 13;
						break;
					case EAgainstTag.Nan:
						num = 4;
						break;
					}
					continue;
				case 12:
					if (attributes[num2].NumericId != eNumericId)
					{
						num = 8;
					}
					else
					{
						num = ((!isCounterWin) ? 6 : 1);
					}
					continue;
				case 2:
					eNumericId = (cfg.numeric.ENumericId)(112);
					goto IL_0099;
				case 0:
					if (num2 < attributes.Count)
					{
						num = 12;
						continue;
					}
					return string.Empty;
				case 6:
					attrValue = attributes[num2].RawValue;
					text = attributes[num2].ValueText;
					if (text == null)
					{
						result = text;
						num = 11;
						continue;
					}
					break;
				case 3:
					attributes = team.Roles[0].Attributes;
					num2 = 0;
					goto IL_01a5;
				case 13:
					eNumericId = (cfg.numeric.ENumericId)110;
					goto IL_0099;
				case 8:
					num2 += 1;
					goto IL_01a5;
				default:
					attrValue = 1913848805;
					if (team != null)
					{
						num = 10;
						continue;
					}
					goto IL_01bd;
				case 11:
					text = string.Empty;
					break;
				case 15:
					return (string)result;
				case 14:
					eNumericId = (cfg.numeric.ENumericId)(116);
					goto IL_0099;
				case 5:
					if (!team.Roles[0].IsUnlocked)
					{
						goto IL_01bd;
					}
					num = 9;
					continue;
				case 4:
					eNumericId = (cfg.numeric.ENumericId)(114);
					goto IL_0099;
				case 1:
				{
					float num3 = -1492999995;
					attrValue = attributes[num2].RawValue * num3;
					return BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)eNumericId), ((FP)(attrValue)));
				}
				case 10:
					{
						if (team.Roles.Count != 0)
						{
							num = 5;
							continue;
						}
						goto IL_01bd;
					}
					IL_01bd:
					return string.Empty;
					IL_01a5:
					num = 0;
					continue;
					IL_0099:
					num = 3;
					continue;
				}
				result = text;
				num = 15;
			}
		}

		private unsafe static void FillTacticSlots(BattleTeamEditorPageData data, YIUI_BattleTeamEditorComponent self)
		{
			int num = 3;
			int num7 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			object obj5 = default;
			BattleBuildConf battleBuildConf = default;
			BattleBuildConf battleBuildConf2 = default;
			object obj6 = default;
			List<TacticInfo> list = default;
			List<TacticInfo> list2 = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldTeam battleWorldTeam2 = default;
			BattleTeamBuild battleTeamBuild = default;
			BattleTeamBuild battleTeamBuild2 = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				int num6;
				int num4;
				switch (num)
				{
				case 2:
					num6 = num7;
					num4 = 1;
					goto IL_013b;
				case 5:
				{
					int num8 = num5;
					num2 = num3;
					if (num8 == 0)
					{
						num = 6;
						break;
					}
					obj5 = battleBuildConf?.Tactic;
					num = 0;
					break;
				}
				case 7:
					num6 = num7;
					num4 = ((YIUI_BattleTeamEditorComponent)(self)).GetNextRound();
					goto IL_013b;
				case 1:
					YIUI_BattleTeamEditorComponentSystem.FillTacticSlotList((List<BattleTeamEditorTacticSlotData>)(data.TacticSlots), (List<TacticInfo>)(battleBuildConf.Tactic), (BattleBuildConf)(battleBuildConf), (num2));
					goto IL_0052;
				default:
				{
					bool flag = ((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData();
					battleBuildConf = data.MyBattleConf;
					battleBuildConf2 = data.EnemyBattleConf;
					if (!flag)
					{
						num7 = (flag ? 1 : 0);
						num = 7;
					}
					else
					{
						num7 = (flag ? 1 : 0);
						num = 2;
					}
					break;
				}
				case 8:
					YIUI_BattleTeamEditorComponentSystem.FillTacticSlotList((List<BattleTeamEditorTacticSlotData>)(data.EnemyTacticSlots), (List<TacticInfo>)(battleBuildConf2.Tactic), (BattleBuildConf)(battleBuildConf2), (num2));
					return;
				case 4:
					if (obj6 != null)
					{
						num = 8;
						break;
					}
					return;
				case 0:
					if (obj5 != null)
					{
						num = 1;
						break;
					}
					goto IL_0052;
				case 6:
					{
						BattleWorldSnapshot battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
						VGame.Core.Pool.PooledObject<List<TacticInfo>> pooledObject = VGame.Core.Pool.ListPool<TacticInfo>.Get(out list);
						try
						{
							switch (0)
							{
							default:
							{
								VGame.Core.Pool.PooledObject<List<TacticInfo>> pooledObject2 = VGame.Core.Pool.ListPool<TacticInfo>.Get(out list2);
								try
								{
									num = 0;
									while (true)
									{
										object obj;
										object obj4;
										switch (num)
										{
										case 9:
											if (data.IsInBattle)
											{
												num = 5;
												break;
											}
											return;
										case 11:
											obj = null;
											goto IL_0380;
										case 10:
											obj4 = null;
											goto IL_0356;
										default:
											if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), out battleWorldTeam))
											{
												num = 12;
												break;
											}
											goto IL_02d1;
										case 7:
										{
											BattleTeamBuild build2 = battleWorldTeam2.Build;
											if (build2 == null)
											{
												battleTeamBuild = build2;
												num = 11;
											}
											else
											{
												battleTeamBuild = build2;
												num = 6;
											}
											break;
										}
										case 8:
											obj4 = ((BattleTeamBuild)(battleTeamBuild2)).Conf;
											goto IL_0356;
										case 5:
											if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetEnemyTeamId()), out battleWorldTeam2))
											{
												num = 7;
												break;
											}
											return;
										case 4:
											YIUI_BattleTeamEditorComponentSystem.FillTacticSlotList((List<BattleTeamEditorTacticSlotData>)(data.EnemyTacticSlots), (List<TacticInfo>)(list2), (BattleBuildConf)(battleBuildConf2), (num2));
											return;
										case 2:
											YIUI_BattleTeamEditorComponentSystem.FillTacticSlotList((List<BattleTeamEditorTacticSlotData>)(data.TacticSlots), (List<TacticInfo>)(list), (BattleBuildConf)(battleBuildConf), (num2));
											goto IL_02d1;
										case 12:
										{
											BattleTeamBuild build = battleWorldTeam.Build;
											if (build == null)
											{
												battleTeamBuild2 = build;
												num = 10;
											}
											else
											{
												battleTeamBuild2 = build;
												num = 8;
											}
											break;
										}
										case 1:
											battleBuildConf2 = (BattleBuildConf)obj3;
											YIUI_BattleTeamEditorComponentSystem.CopyTeamTactics((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam2), (List<TacticInfo>)(list2));
											if (battleBuildConf2 != null)
											{
												num = 4;
												break;
											}
											return;
										case 3:
											battleBuildConf = (BattleBuildConf)obj2;
											YIUI_BattleTeamEditorComponentSystem.CopyTeamTactics((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (List<TacticInfo>)(list));
											if (battleBuildConf != null)
											{
												num = 2;
												break;
											}
											goto IL_02d1;
										case 6:
											{
												obj = ((BattleTeamBuild)(battleTeamBuild)).Conf;
												goto IL_0380;
											}
											IL_02d1:
											num = 9;
											break;
											IL_0356:
											obj2 = obj4;
											num = 3;
											break;
											IL_0380:
											obj3 = obj;
											num = 1;
											break;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_013b:
					num3 = num4;
					num5 = num6;
					num = 5;
					break;
					IL_0052:
					obj6 = battleBuildConf2?.Tactic;
					num = 4;
					break;
				}
			}
		}

		private static void FillTacticSlotList(List<BattleTeamEditorTacticSlotData> target, List<TacticInfo> tactics, BattleBuildConf battleConf, int nextRound)
		{
			if (battleConf == null)
			{
				return;
			}
			int num = 4;
			int num2 = default;
			List<BattleTeamEditorTacticSlotData> list3 = default;
			BattleTeamEditorTacticSlotData battleTeamEditorTacticSlotData4 = default;
			BattleTeamEditorTacticSlotData battleTeamEditorTacticSlotData3 = default;
			Dictionary<EAgainstTag, List<int>> dictionary = default;
			TacticInfo tactic = default;
			List<int> value = default;
			List<int> featureIds = default;
			while (true)
			{
				List<BattleTeamEditorTacticSlotData> list;
				BattleTeamEditorTacticSlotData battleTeamEditorTacticSlotData;
				BattleTeamEditorTacticSlotData battleTeamEditorTacticSlotData2;
				List<int> list2;
				switch (num)
				{
				case 6:
					if (num2 < tactics.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					list = list3;
					battleTeamEditorTacticSlotData = battleTeamEditorTacticSlotData4;
					battleTeamEditorTacticSlotData2 = battleTeamEditorTacticSlotData3;
					list2 = new List<int>();
					break;
				case 8:
					dictionary.TryGetValue(tactic.type, out value);
					goto case 2;
				default:
					num2 = 0;
					goto IL_0038;
				case 0:
					if (num2 < 3)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					num = 3;
					continue;
				case 7:
				{
					List<BattleTeamEditorTacticSlotData> list4 = list3;
					BattleTeamEditorTacticSlotData battleTeamEditorTacticSlotData5 = battleTeamEditorTacticSlotData4;
					battleTeamEditorTacticSlotData3.FeatureIds = featureIds;
					battleTeamEditorTacticSlotData5.Enabled = ((num2 < nextRound - (1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					battleTeamEditorTacticSlotData5.IsMasked = num2 < nextRound - ExprUtility.Xor((-2097817526), (-2097817525));
					battleTeamEditorTacticSlotData5.IsDraggable = ((num2 < nextRound - (1)) ? 1 : 0) == 0;
					list4.Add(battleTeamEditorTacticSlotData5);
					num2 += 1;
					goto IL_0038;
				}
				case 3:
					list = target;
					battleTeamEditorTacticSlotData = new BattleTeamEditorTacticSlotData
					{
						Tactic = tactic
					};
					battleTeamEditorTacticSlotData2 = battleTeamEditorTacticSlotData;
					list2 = value;
					if (list2 == null)
					{
						featureIds = list2;
						battleTeamEditorTacticSlotData3 = battleTeamEditorTacticSlotData2;
						battleTeamEditorTacticSlotData4 = battleTeamEditorTacticSlotData;
						list3 = list;
						num = 5;
						continue;
					}
					break;
				case 1:
					{
						tactic = tactics[num2];
						value = null;
						Dictionary<EAgainstTag, List<int>> tacticFeatureDic = battleConf.TacticFeatureDic;
						if (tacticFeatureDic == null)
						{
							dictionary = tacticFeatureDic;
							num = 2;
						}
						else
						{
							dictionary = tacticFeatureDic;
							num = 8;
						}
						continue;
					}
					IL_0038:
					num = 6;
					continue;
				}
				featureIds = list2;
				battleTeamEditorTacticSlotData3 = battleTeamEditorTacticSlotData2;
				battleTeamEditorTacticSlotData4 = battleTeamEditorTacticSlotData;
				list3 = list;
				num = 7;
			}
		}

		public static void RefreshContextData(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 16;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent8 = default;
			int isInBattle = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent4 = default;
			int num9 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent7 = default;
			DungeonComponent dungeonComponent = default;
			object obj3 = default;
			object[] array6 = default;
			object[] array5 = default;
			int num7 = default;
			int num6 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent6 = default;
			int curRound = default;
			int num3 = default;
			object[] array4 = default;
			object[] array2 = default;
			object obj2 = default;
			int num10 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent3 = default;
			int enemyUnlockStatus = default;
			while (true)
			{
				int num5;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent5;
				int num11;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent9;
				int num13;
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent;
				int num8;
				object obj;
				object[] array;
				object[] array3;
				int num2;
				int num4;
				switch (num)
				{
				case 15:
					yIUI_BattleTeamEditorComponent8.IsInBattle = (byte)isInBattle != 0;
					num = ((battleWorldSnapshot != null) ? 12 : 2);
					break;
				default:
					battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
					if (battleWorldSnapshot != null)
					{
						yIUI_BattleTeamEditorComponent2 = self;
						num = 5;
					}
					else
					{
						yIUI_BattleTeamEditorComponent2 = self;
						num = 17;
					}
					break;
				case 6:
					if (self.MyTeamSaveData == null)
					{
						num = 7;
						break;
					}
					goto IL_02a2;
				case 12:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound;
					goto IL_0344;
				case 11:
					yIUI_BattleTeamEditorComponent5 = yIUI_BattleTeamEditorComponent4;
					num11 = num9;
					goto IL_036b;
				case 20:
					yIUI_BattleTeamEditorComponent9 = yIUI_BattleTeamEditorComponent7;
					num13 = (int)((DungeonComponent)(dungeonComponent)).GetEnemyInfoUnlockStatus().Item1;
					goto IL_03cf;
				case 10:
				{
					object format = obj3;
					object[] array8 = array6;
					array5[num7] = (byte)num6 != 0;
					array8[2] = num9;
					array8[3] = self.IsInBattle;
					array8[4] = self.MyTeamSaveData != null;
					array8[5] = self.EnemyBattleConf != null;
					array8[6] = ((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData();
					Log.Info((string)(string.Format((string)format, array8)));
					if (!((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData())
					{
						num = 18;
						break;
					}
					return;
				}
				case 0:
					yIUI_BattleTeamEditorComponent6.CurRound = curRound;
					if (self.IsInBattle)
					{
						num = 6;
						break;
					}
					goto IL_02a2;
				case 14:
					yIUI_BattleTeamEditorComponent9 = yIUI_BattleTeamEditorComponent7;
					num13 = 0;
					goto IL_03cf;
				case 5:
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num8 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle ? 1 : 0);
					goto IL_0335;
				case 8:
					yIUI_BattleTeamEditorComponent5 = yIUI_BattleTeamEditorComponent4;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_036b;
				case 1:
				{
					object[] array7 = new object[7];
					array7[0] = battleWorldSnapshot != null;
					int num12 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (battleWorldSnapshot != null)
					{
						num3 = num12;
						array4 = array7;
						array2 = array7;
						obj2 = "[BTEditor][Ctx] snap={0} snapInBattle={1} round={2} compInBattle={3} saveData={4} enemyConf={5} fromSave={6}";
						num = 3;
					}
					else
					{
						num3 = num12;
						array4 = array7;
						array2 = array7;
						obj2 = "[BTEditor][Ctx] snap={0} snapInBattle={1} round={2} compInBattle={3} saveData={4} enemyConf={5} fromSave={6}";
						num = 19;
					}
					break;
				}
				case 18:
					dungeonComponent = ((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>();
					if (dungeonComponent == null)
					{
						yIUI_BattleTeamEditorComponent7 = self;
						num = 14;
					}
					else
					{
						yIUI_BattleTeamEditorComponent7 = self;
						num = 20;
					}
					break;
				case 4:
					self.EnemyBattleConf = ((YIUI_BattleTeamEditorComponent)(self)).BuildEnemyBattleConf();
					goto IL_02ca;
				case 9:
					num9 = num10;
					if (num9 <= 0)
					{
						yIUI_BattleTeamEditorComponent4 = self;
						num = 8;
					}
					else
					{
						yIUI_BattleTeamEditorComponent4 = self;
						num = 11;
					}
					break;
				case 13:
					yIUI_BattleTeamEditorComponent3.EnemyUnlockStatus = (EBattleIntelType)enemyUnlockStatus;
					return;
				case 17:
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num8 = 0;
					goto IL_0335;
				case 7:
					self.EnemyBattleConf = null;
					goto IL_02ca;
				case 19:
					obj = obj2;
					array = array2;
					array3 = array4;
					num2 = num3;
					num4 = 0;
					goto IL_03a0;
				case 2:
					num5 = 0;
					goto IL_0344;
				case 3:
					{
						obj = obj2;
						array = array2;
						array3 = array4;
						num2 = num3;
						num4 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle ? 1 : 0);
						goto IL_03a0;
					}
					IL_03a0:
					num6 = num4;
					num7 = num2;
					array5 = array3;
					array6 = array;
					obj3 = obj;
					num = 10;
					break;
					IL_036b:
					curRound = num11;
					yIUI_BattleTeamEditorComponent6 = yIUI_BattleTeamEditorComponent5;
					num = 0;
					break;
					IL_02ca:
					num = 1;
					break;
					IL_0344:
					num10 = num5;
					num = 9;
					break;
					IL_0335:
					isInBattle = num8;
					yIUI_BattleTeamEditorComponent8 = yIUI_BattleTeamEditorComponent;
					num = 15;
					break;
					IL_02a2:
					num = 4;
					break;
					IL_03cf:
					enemyUnlockStatus = num13;
					yIUI_BattleTeamEditorComponent3 = yIUI_BattleTeamEditorComponent9;
					num = 13;
					break;
				}
			}
		}

		public static bool HasEnemyStrategyIntel(this YIUI_BattleTeamEditorComponent self)
		{
						goto __obf_state_973_default;
			__obf_state_973_0:
				return YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((3));
			__obf_state_973_default:
				if (!YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((1)))
				{
					goto __obf_state_973_1;
				}
				goto IL_003e;
			__obf_state_973_1:
				if (!YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((2)))
				{
					goto __obf_state_973_0;
				}
				goto IL_003e;
			__obf_state_973_2:
				{
					return (byte)(1) != 0;
				}
			IL_003e:
				goto __obf_state_973_2;


		}

		public static bool IsEnemyIntelUnlocked(EBattleIntelType intelType)
		{
			int num = 12;
			DungeonComponent dungeonComponent4 = default;
			CultivationComponent cultivationComponent2 = default;
			Scene scene = default;
			DungeonComponent dungeonComponent2 = default;
			object obj2 = default;
			DungeonComponent dungeonComponent = default;
			int num2 = default;
			while (true)
			{
				DungeonComponent dungeonComponent3;
				int num3;
				object obj;
				switch (num)
				{
				case 1:
					dungeonComponent3 = dungeonComponent4;
					num3 = (int)intelType;
					goto IL_019d;
				case 2:
					obj = null;
					goto IL_0176;
				case 3:
				{
					Scene scene2 = ((Entity)(cultivationComponent2)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 5;
					}
					else
					{
						scene = scene2;
						num = 8;
					}
					break;
				}
				case 9:
					return (byte)(1) != 0;
				case 8:
					obj = ((Entity)(scene)).GetComponent<DungeonComponent>();
					goto IL_0176;
				case 13:
					dungeonComponent2 = (DungeonComponent)obj2;
					if (dungeonComponent2 != null)
					{
						num = 6;
						break;
					}
					goto IL_0108;
				case 11:
				{
					DungeonComponent dungeonComponent5 = dungeonComponent2;
					if (intelType != EBattleIntelType.None)
					{
						dungeonComponent4 = dungeonComponent5;
						num = 1;
					}
					else
					{
						dungeonComponent4 = dungeonComponent5;
						num = 10;
					}
					break;
				}
				case 5:
					obj = null;
					goto IL_0176;
				case 10:
					dungeonComponent3 = dungeonComponent4;
					num3 = -1;
					goto IL_019d;
				case 4:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 2;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 3;
					}
					break;
				}
				case 6:
					if (((DungeonComponent)(dungeonComponent2)).GetDungeonType() != (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_0108;
					}
					num = 11;
					break;
				default:
					num = (BattleTeamEditorPvp.IsPvpBattle() ? 7 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					{
						return ((DungeonComponent)(dungeonComponent)).IsEnemyInfoUnlocked((EBattleIntelType)(num2));
					}
					IL_0108:
					num = 9;
					break;
					IL_019d:
					num2 = num3;
					dungeonComponent = dungeonComponent3;
					num = 0;
					break;
					IL_0176:
					obj2 = obj;
					num = 13;
					break;
				}
			}
		}

		public static bool IsEnemyStrategyIntelUnlocked(int round)
		{
			return YIUI_BattleTeamEditorComponentSystem.IsEnemyIntelUnlocked((EBattleIntelType)((int)DungeonComponentSystem.GetStrategyIntelType((round))));
		}

		public static bool IsEnemyStrategySlotIntelUnlocked(int slotIndex)
		{
						goto __obf_state_974_default;
			__obf_state_974_default:
				if (slotIndex >= 0)
				{
					goto __obf_state_974_0;
				}
				goto IL_0061;
			__obf_state_974_0:
				if (slotIndex < 3)
				{
					goto __obf_state_974_1;
				}
				goto IL_0061;
			__obf_state_974_1:
				return YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((slotIndex + ExprUtility.Xor((-2097817526), (-2097817525))));
			__obf_state_974_3:
				{
					return YIUI_BattleTeamEditorComponentSystem.IsEnemyIntelUnlocked((EBattleIntelType)(ExprUtility.Multiply((-1691519837), (0))));
				}
			IL_0061:
				goto __obf_state_974_3;


		}

		public static BattleBuildConf BuildEnemyBattleConf(this YIUI_BattleTeamEditorComponent self)
		{
			TeamSaveData teamSaveData2 = default;
			DungeonComponent dungeonComponent = default;
						goto __obf_state_975_default;
			__obf_state_975_2:
				teamSaveData2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(0))) != 0);
				if (teamSaveData2 != null)
				{
					goto __obf_state_975_1;
				}
				return null;
			__obf_state_975_default:
				dungeonComponent = ((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>();
				if (dungeonComponent != null)
				{
					goto __obf_state_975_2;
				}
				return null;
			__obf_state_975_1:
				{
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					TeamPresetComponent teamPresetComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<TeamPresetComponent>();
					BattleBuildConf battleBuildConf = new BattleBuildConf();
					TeamSaveData teamSaveData = teamSaveData2;
					TraceRt.ViewEnter((ExprUtility.Add((408521197), (-255861939))));
					BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
					TraceRt.ViewExit();
					return battleBuildConf;
				}


		}

		public static int GetMyTeamId(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
				}
				battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
				num = ((battleWorldSnapshot == null) ? 1 : 0);
			}
		}

		public static int GetEnemyTeamId(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
				}
				battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
				num = ((battleWorldSnapshot == null) ? 2 : 1);
			}
		}

		public unsafe static bool CanMoveMyTeamMember(this YIUI_BattleTeamEditorComponent self, int currentRoleIndex, int targetRoleIndex, int currentSlotIndex, int targetSlotIndex)
		{
			int num = 13;
			List<BattleCharacterConf> list = default;
			object obj2 = default;
			BattleBuildConf battleBuildConf = default;
			BattleWorldTeam battleWorldTeam = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 16:
					list = (List<BattleCharacterConf>)obj2;
					if (list != null)
					{
						num = 15;
						break;
					}
					goto IL_01b4;
				case 12:
					obj = null;
					goto IL_01f8;
				case 5:
				{
					BattleBuildConf myBattleConf = self.MyBattleConf;
					if (myBattleConf == null)
					{
						battleBuildConf = myBattleConf;
						num = 12;
					}
					else
					{
						battleBuildConf = myBattleConf;
						num = 0;
					}
					break;
				}
				case 2:
					if (currentRoleIndex < battleWorldTeam.MemberCount)
					{
						num = 10;
						break;
					}
					goto IL_0055;
				case 8:
					if (currentRoleIndex != targetRoleIndex)
					{
						num = 7;
						break;
					}
					goto IL_010f;
				case 15:
					if (currentRoleIndex < list.Count)
					{
						num = 14;
						break;
					}
					goto IL_01b4;
				case 10:
					if (targetRoleIndex < battleWorldTeam.MemberCount)
					{
						num = 1;
						break;
					}
					goto IL_0055;
				case 14:
					return targetRoleIndex < list.Count;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (currentRoleIndex >= 0)
					{
						num = 3;
						break;
					}
					goto IL_010f;
				case 3:
					if (targetRoleIndex >= 0)
					{
						num = 8;
						break;
					}
					goto IL_010f;
				case 11:
					if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot()), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), out battleWorldTeam))
					{
						num = 2;
						break;
					}
					goto IL_0055;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					obj = battleBuildConf.CharacterConfs;
					goto IL_01f8;
				case 9:
					return (byte)(0) != 0;
				case 7:
					num = ((self.MyTeamSaveData == null) ? 11 : 5);
					break;
				case 1:
					{
						return (((YIUI_BattleTeamEditorComponent)(self)).IsMoveBlockedByForbidOnStage((currentRoleIndex), (targetRoleIndex), (currentSlotIndex), (targetSlotIndex)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_01f8:
					obj2 = obj;
					num = 16;
					break;
					IL_0055:
					num = 4;
					break;
					IL_01b4:
					num = 9;
					break;
					IL_010f:
					num = 6;
					break;
				}
			}
		}

		public unsafe static bool IsMoveBlockedByForbidOnStage(this YIUI_BattleTeamEditorComponent self, int currentRoleIndex, int targetRoleIndex, int currentSlotIndex, int targetSlotIndex)
		{
			int num = 2;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (currentRoleIndex >= 0)
					{
						num = 5;
						break;
					}
					goto IL_0155;
				case 10:
					return (byte)(0) != 0;
				case 0:
					if (currentRoleIndex < battleWorldTeam.MemberCount)
					{
						num = 12;
						break;
					}
					goto IL_00b3;
				default:
					num = ((self.MyTeamSaveData != null) ? 7 : 4);
					break;
				case 13:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 11:
					battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
					if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), out battleWorldTeam))
					{
						num = 0;
						break;
					}
					goto IL_00b3;
				case 5:
					if (targetRoleIndex >= 0)
					{
						num = 3;
						break;
					}
					goto IL_0155;
				case 3:
					if (currentRoleIndex != targetRoleIndex)
					{
						num = 11;
						break;
					}
					goto IL_0155;
				case 1:
					if (YIUI_BattleTeamEditorComponentSystem.IsMemberForceBackStage((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (currentRoleIndex)))
					{
						num = 13;
						break;
					}
					goto IL_00c9;
				case 12:
					if (targetRoleIndex < battleWorldTeam.MemberCount)
					{
						if (targetSlotIndex == 0)
						{
							num = 1;
							break;
						}
						goto IL_00c9;
					}
					goto IL_00b3;
				case 9:
					if (YIUI_BattleTeamEditorComponentSystem.IsMemberForceBackStage((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (targetRoleIndex)))
					{
						num = 8;
						break;
					}
					goto IL_006d;
				case 14:
					return (byte)(0) != 0;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00c9:
					if (currentSlotIndex == 0)
					{
						num = 9;
						break;
					}
					goto IL_006d;
					IL_006d:
					num = 6;
					break;
					IL_0155:
					num = 10;
					break;
					IL_00b3:
					num = 14;
					break;
				}
			}
		}

		private unsafe static bool IsMemberForceBackStage(BattleWorldSnapshot snapshot, BattleWorldTeam team, int memberIndex)
		{
			int num = 2;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (battleWorldUnit.ForceBackStage) > (FP.Zero);
				}
				num = ((!YIUI_BattleTeamEditorComponentSystem.TryGetMember((BattleWorldSnapshot)(snapshot), (team), (memberIndex), out battleWorldUnit)) ? 1 : 0);
			}
		}

		public unsafe static bool TryMoveMyTeamMember(this YIUI_BattleTeamEditorComponent self, int curIdx, int targetIdx)
		{
			List<BattleCharacterConf> list = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldTeam battleWorldTeam = default;
			int teamCode = default;
			BattleWorldUnit battleWorldUnit = default;
			BattleBuildConf battleBuildConf = default;
			object obj = default;
			Dictionary<int, int> dictionary = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 14:
					if (curIdx < list.Count)
					{
						num = 10;
						break;
					}
					goto IL_0176;
				case 3:
					return (byte)(0) != 0;
				case 9:
					obj2 = null;
					goto IL_01b9;
				case 5:
					if (targetIdx >= 0)
					{
						num = 11;
						break;
					}
					goto IL_0146;
				case 12:
					if (self.MyTeamSaveData != null)
					{
						num = 7;
						break;
					}
					num = 1;
										goto __obf_state_976_4;
					__obf_state_976_default:
						battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
						if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), out battleWorldTeam))
						{
							goto __obf_state_976_6;
						}
						goto IL_0376;
					__obf_state_976_3:
						teamCode = battleWorldUnit.TeamCode;
						goto IL_03b7;
					__obf_state_976_2:
						teamCode = -1;
						if (YIUI_BattleTeamEditorComponentSystem.TryGetMember((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (ExprUtility.Multiply((-1691519837), (0))), out battleWorldUnit))
						{
							goto __obf_state_976_3;
						}
						goto IL_03b7;
					__obf_state_976_4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_ChangeTeamUnit evt_ChangeTeamUnit = new Evt_ChangeTeamUnit
							{
								curIdx = curIdx,
								targetIdx = targetIdx,
								teamCode = teamCode
							};
							TraceRt.ViewEnter((368585553));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ChangeTeamUnit));
							TraceRt.ViewExit();
							return (byte)(1) != 0;
						}
					__obf_state_976_0:
						if (targetIdx < battleWorldTeam.MemberCount)
						{
							goto __obf_state_976_2;
						}
						goto IL_0376;
					__obf_state_976_5:
						return (byte)(0) != 0;
					__obf_state_976_6:
						{
							if (curIdx < battleWorldTeam.MemberCount)
							{
								goto __obf_state_976_0;
							}
							goto IL_0376;
						}
					IL_03b7:
						goto __obf_state_976_4;
					IL_0376:
						goto __obf_state_976_5;


				case 2:
					obj2 = battleBuildConf.CharacterConfs;
					goto IL_01b9;
				case 7:
					num = ((self.MyBoardData != null) ? 13 : 6);
					break;
				default:
					if (curIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0146;
				case 0:
					list = (List<BattleCharacterConf>)obj;
					if (list != null)
					{
						num = 14;
						break;
					}
					goto IL_0176;
				case 13:
				{
					BattleBuildConf myBattleConf = self.MyBattleConf;
					if (myBattleConf == null)
					{
						battleBuildConf = myBattleConf;
						num = 9;
					}
					else
					{
						battleBuildConf = myBattleConf;
						num = 2;
					}
					break;
				}
				case 11:
					if (curIdx != targetIdx)
					{
						num = 12;
						break;
					}
					goto IL_0146;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 10:
					if (targetIdx < list.Count)
					{
						num = 8;
						break;
					}
					goto IL_0176;
				case 8:
					{
						VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out dictionary);
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									num = ((num2 >= list.Count) ? 0 : 3);
									break;
								case 3:
									dictionary[list[num2].ChessID] = ExprUtility.Add((num2), (1));
									num2 += 1;
									goto IL_028f;
								default:
								{
									BattleCharacterConf item = list[curIdx];
									list.RemoveAt(curIdx);
									list.Insert(targetIdx, item);
									num2 = 0;
									goto IL_028f;
								}
								case 0:
									{
										TeamSaveData myTeamSaveData = self.MyTeamSaveData;
										int boardIdx = self.MyBoardData.BoardIdx;
										Dictionary<int, int> dictionary2 = dictionary;
										TraceRt.ViewEnter((81102231));
										((TeamSaveData)(myTeamSaveData)).FreshTeamIdx((boardIdx), (Dictionary<int, int>)(dictionary2));
										TraceRt.ViewExit();
										return ((YIUI_BattleTeamEditorComponent)(self)).CommitMyTeamData();
									}
									IL_028f:
									num = 2;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_01b9:
					obj = obj2;
					num = 0;
					break;
					IL_0176:
					num = 3;
					break;
					IL_0146:
					num = 1;
					break;
				}
			}
		}

		public static bool TrySwapMyTeamMember(this YIUI_BattleTeamEditorComponent self, int curIdx, int targetIdx)
		{
			return ((YIUI_BattleTeamEditorComponent)(self)).TryMoveMyTeamMember((curIdx), (targetIdx));
		}

		public static bool CommitMyTeamData(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 1;
			Scene scene = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((421720583));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					goto IL_002d;
				}
				case 5:
					return (byte)(0) != 0;
				case 6:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((475385282));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					if (battleWorldSnapshot != null)
					{
						num = 0;
						break;
					}
					goto IL_0086;
				}
				case 4:
					((YIUI_BattleTeamEditorComponent)(self)).RebuildMyBattleConf();
					num2 = ((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId();
					scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					if (num2 != 0)
					{
						num = 6;
						break;
					}
					goto IL_0086;
				default:
					num = ((self.MyTeamSaveData != null) ? 4 : 5);
					break;
				case 0:
				{
					TeamSaveData myTeamSaveData = self.MyTeamSaveData;
					TraceRt.ViewEnter((174352079));
					((TeamSaveData)(myTeamSaveData)).SaveData();
					TraceRt.ViewExit();
					BattleLineupGate.ApplyTeamData((Scene)(scene), (num2), (TeamSaveData)(self.MyTeamSaveData), (EBattleTeamApply)(((byte)3)));
					goto IL_002d;
				}
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0086:
					num = 2;
					break;
					IL_002d:
					num = 3;
					break;
				}
			}
		}

		public static int GetNextRound(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 1;
				case 1:
					return self.CurRound + (1);
				}
				num = ((self.CurRound > 0) ? 1 : 0);
			}
		}

		private unsafe static void CacheMyOpenMana(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 2;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			BattleWorldTeam battleWorldTeam = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num4 = num3;
					num2 = 0;
					goto IL_0061;
				case 1:
					if (num2 < num4)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					num3 = ((battleWorldTeam.MemberCount >= 3) ? 3 : battleWorldTeam.MemberCount);
					num = 3;
					continue;
				case 4:
					{
						YIUI_BattleTeamEditorComponentSystem.TryGetMember((BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldTeam), (num2), out battleWorldUnit);
						self.MyOpenManaList.Add(battleWorldUnit.Mana);
						num2 += 1;
						goto IL_0061;
					}
					IL_0061:
					num = 1;
					continue;
				}
				self.MyOpenManaList.Clear();
				battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
				if (!YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(battleWorldSnapshot), (((YIUI_BattleTeamEditorComponent)(self)).GetMyTeamId()), out battleWorldTeam))
				{
					return;
				}
				num = 0;
			}
		}

		private unsafe static int GetRoleManaValue(this YIUI_BattleTeamEditorComponent self, in BattleWorldUnit unit, bool isMine, int index)
		{
			int num2 = default;
			FP fP = default;
						goto __obf_state_977_default;
			__obf_state_977_0:
				if (num2 < self.MyOpenManaList.Count)
				{
					goto __obf_state_977_4;
				}
				goto IL_006e;
			__obf_state_977_default:
				num2 = ExprUtility.Subtract((index), (ExprUtility.Xor((-2097817526), (-2097817525))));
				fP = unit.Mana;
				if (isMine)
				{
					goto __obf_state_977_2;
				}
				goto IL_006e;
			__obf_state_977_4:
				fP = self.MyOpenManaList[num2];
				goto IL_006e;
			__obf_state_977_2:
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_977_0;
				}
				goto IL_006e;
			__obf_state_977_3:
				{
					fP = TSMath.Clamp((fP), (FP.Zero), (unit.ManaMax));
					return Mathf.RoundToInt((ExprUtility.Multiply((((FP*)((nint)(&fP)))->AsFloat()), (-1148162845)) / -1148162845));
				}
			IL_006e:
				goto __obf_state_977_3;


		}

		public unsafe static BattleTeamEditorRoleData BuildRoleData(this YIUI_BattleTeamEditorComponent self, BattleWorldSnapshot snapshot, in BattleWorldUnit unit, bool isMine, int index)
		{
			BattleTeamEditorRoleData battleTeamEditorRoleData = new BattleTeamEditorRoleData
			{
				ConfigId = unit.ConfigId,
				UnitId = unit.LogicId,
				Index = index,
				IsMine = isMine,
				IsInBattle = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
				IsUnlocked = ((byte)(1) != 0),
				IsForbidOnStage = (unit.ForceBackStage) > (FP.Zero),
				GuardPercent = YIUI_BattleTeamEditorComponentSystem.CalcGuardPercent((unit.Guard), (unit.GuardMax)),
				ManaValue = YIUI_BattleTeamEditorComponentSystem.GetRoleManaValue((YIUI_BattleTeamEditorComponent)(self), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref unit)), ((isMine ? ((byte)1) : ((byte)0))) != 0, (index))
			};
			YIUI_BattleTeamEditorComponentSystem.FillBattleAttributes((BattleTeamEditorRoleData)(battleTeamEditorRoleData), (BattleWorldSnapshot)(snapshot), (unit.NumericStart));
			return battleTeamEditorRoleData;
		}

		public static BattleTeamEditorRoleData BuildRoleData(this YIUI_BattleTeamEditorComponent self, int vtypeId, bool isMine, int index, TeamAttrBuildReult attrResult, bool isUnlocked = true)
		{
			BattleTeamEditorRoleData battleTeamEditorRoleData = new BattleTeamEditorRoleData
			{
				ConfigId = vtypeId,
				Index = index,
				IsMine = isMine,
				IsInBattle = ((byte)(0) != 0),
				IsUnlocked = isUnlocked
			};
			YIUI_BattleTeamEditorComponentSystem.FillOutOfBattleAttributes((BattleTeamEditorRoleData)(battleTeamEditorRoleData), (vtypeId), (attrResult));
			return battleTeamEditorRoleData;
		}

		public static BattleTeamEditorStrategyData BuildStrategyData(this YIUI_BattleTeamEditorComponent self, BattleBuildConf displayConf, BattleBuildConf opponentConf, List<TacticInfo> displayTactics, List<TacticInfo> opponentTactics, bool isMine)
		{
			int num = 25;
			int num3 = default;
			TacticInfo tacticInfo3 = default;
			List<TacticInfo> list4 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData2 = default;
			List<int> value = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData11 = default;
			TacticInfo tacticInfo2 = default;
			TacticInfo tacticInfo = default;
			int num5 = default;
			List<TacticInfo> list2 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData13 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData12 = default;
			int isInBattle = default;
			bool flag3 = default;
			TacticInfo tacticInfo6 = default;
			TacticInfo tacticInfo4 = default;
			TacticInfo tacticInfo5 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData8 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData4 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData6 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData9 = default;
			int isCounterWin = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData = default;
			int isCounterLose = default;
			while (true)
			{
				int num4;
				BattleTeamEditorStrategyData battleTeamEditorStrategyData14;
				bool flag2;
				List<TacticInfo> list;
				List<TacticInfo> list3;
				BattleTeamEditorStrategyData battleTeamEditorStrategyData3;
				BattleTeamEditorStrategyData battleTeamEditorStrategyData5;
				int num2;
				BattleTeamEditorStrategyData battleTeamEditorStrategyData7;
				bool flag;
				switch (num)
				{
				case 13:
					if (!YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((num3)))
					{
						num = 20;
						continue;
					}
					goto IL_0224;
				case 11:
					tacticInfo3 = YIUI_BattleTeamEditorComponentSystem.GetTacticByRound((List<TacticInfo>)(list4), (num3));
					num = ((tacticInfo3.type == EAgainstTag.Nan) ? 16 : 18);
					continue;
				case 12:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03cd;
				case 2:
					battleTeamEditorStrategyData2.FeatureIds.AddRange(value);
					goto IL_00e7;
				case 23:
					if (displayConf.TacticFeatureDic.TryGetValue(tacticInfo3.type, out value) && value != null)
					{
						num = 2;
						continue;
					}
					goto IL_00e7;
				case 26:
					battleTeamEditorStrategyData14 = battleTeamEditorStrategyData11;
					flag2 = YIUI_BattleTeamEditorComponentSystem.IsCounterAgainst((EAgainstTag)((int)tacticInfo2.type), (EAgainstTag)((int)tacticInfo.type));
					goto IL_0477;
				case 16:
					battleTeamEditorStrategyData2.HasData = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return battleTeamEditorStrategyData2;
				case 14:
					list = opponentConf.Tactic;
					goto IL_0405;
				case 19:
					num3 = num5;
					if (!isMine)
					{
						num = 13;
						continue;
					}
					goto IL_0224;
				case 9:
					battleTeamEditorStrategyData14 = battleTeamEditorStrategyData11;
					flag2 = YIUI_BattleTeamEditorComponentSystem.IsCounterAgainst((EAgainstTag)((int)tacticInfo.type), (EAgainstTag)((int)tacticInfo2.type));
					goto IL_0477;
				case 7:
					num4 = ((YIUI_BattleTeamEditorComponent)(self)).GetNextRound();
					goto IL_03cd;
				case 17:
					list = opponentTactics;
					if (list == null)
					{
						list2 = list;
						num = 14;
						continue;
					}
					goto IL_0405;
				case 5:
				{
					BattleTeamEditorStrategyData battleTeamEditorStrategyData16 = battleTeamEditorStrategyData13;
					battleTeamEditorStrategyData12.IsInBattle = (byte)isInBattle != 0;
					battleTeamEditorStrategyData2 = battleTeamEditorStrategyData16;
					if (displayConf == null)
					{
						return battleTeamEditorStrategyData2;
					}
					num = ((!flag3) ? 7 : 12);
					continue;
				}
				case 20:
					battleTeamEditorStrategyData2.CanOpenDetails = (byte)(1) != 0;
					return battleTeamEditorStrategyData2;
				case 27:
					tacticInfo6 = YIUI_BattleTeamEditorComponentSystem.GetTacticByRound((List<TacticInfo>)(list2), (num3));
					tacticInfo4 = ((!isMine) ? tacticInfo6 : tacticInfo3);
					num = 22;
					continue;
				case 24:
				{
					tacticInfo2 = tacticInfo5;
					BattleTeamEditorStrategyData battleTeamEditorStrategyData15 = battleTeamEditorStrategyData2;
					if (!isMine)
					{
						battleTeamEditorStrategyData8 = battleTeamEditorStrategyData15;
						num = 1;
					}
					else
					{
						battleTeamEditorStrategyData8 = battleTeamEditorStrategyData15;
						num = 21;
					}
					continue;
				}
				case 6:
					list3 = displayConf.Tactic;
					goto IL_03e9;
				case 22:
					tacticInfo = tacticInfo4;
					tacticInfo5 = ((!isMine) ? tacticInfo3 : tacticInfo6);
					num = 24;
					continue;
				case 18:
					battleTeamEditorStrategyData2.TacticType = tacticInfo3.type;
					if (displayConf.TacticFeatureDic != null)
					{
						num = 23;
						continue;
					}
					goto IL_00e7;
				case 10:
					battleTeamEditorStrategyData2.HasData = (byte)(1) != 0;
					list3 = displayTactics;
					if (list3 == null)
					{
						list4 = list3;
						num = 6;
						continue;
					}
					goto IL_03e9;
				case 15:
					battleTeamEditorStrategyData3 = battleTeamEditorStrategyData4;
					battleTeamEditorStrategyData5 = battleTeamEditorStrategyData6;
					num2 = (self.IsInBattle ? 1 : 0);
					goto IL_03bb;
				case 8:
				{
					battleTeamEditorStrategyData9.IsCounterWin = (byte)isCounterWin != 0;
					BattleTeamEditorStrategyData battleTeamEditorStrategyData10 = battleTeamEditorStrategyData2;
					if (!isMine)
					{
						battleTeamEditorStrategyData11 = battleTeamEditorStrategyData10;
						num = 9;
					}
					else
					{
						battleTeamEditorStrategyData11 = battleTeamEditorStrategyData10;
						num = 26;
					}
					continue;
				}
				case 1:
					battleTeamEditorStrategyData7 = battleTeamEditorStrategyData8;
					flag = YIUI_BattleTeamEditorComponentSystem.IsCounterAgainst((EAgainstTag)((int)tacticInfo2.type), (EAgainstTag)((int)tacticInfo.type));
					goto IL_044b;
				case 0:
					if (YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((num3)))
					{
						num = 17;
						continue;
					}
					return battleTeamEditorStrategyData2;
				case 21:
					battleTeamEditorStrategyData7 = battleTeamEditorStrategyData8;
					flag = YIUI_BattleTeamEditorComponentSystem.IsCounterAgainst((EAgainstTag)((int)tacticInfo.type), (EAgainstTag)((int)tacticInfo2.type));
					goto IL_044b;
				case 3:
					battleTeamEditorStrategyData3 = battleTeamEditorStrategyData4;
					battleTeamEditorStrategyData5 = battleTeamEditorStrategyData6;
					num2 = 0;
					goto IL_03bb;
				case 4:
					{
						battleTeamEditorStrategyData.IsCounterLose = (byte)isCounterLose != 0;
						return battleTeamEditorStrategyData2;
					}
					IL_00e7:
					if (opponentConf == null)
					{
						return battleTeamEditorStrategyData2;
					}
					num = 0;
					continue;
					IL_044b:
					isCounterWin = (flag ? 1 : 0);
					battleTeamEditorStrategyData9 = battleTeamEditorStrategyData7;
					num = 8;
					continue;
					IL_0224:
					num = 10;
					continue;
					IL_03bb:
					isInBattle = num2;
					battleTeamEditorStrategyData12 = battleTeamEditorStrategyData5;
					battleTeamEditorStrategyData13 = battleTeamEditorStrategyData3;
					num = 5;
					continue;
					IL_0405:
					list2 = list;
					num = 27;
					continue;
					IL_03e9:
					list4 = list3;
					num = 11;
					continue;
					IL_03cd:
					num5 = num4;
					num = 19;
					continue;
					IL_0477:
					isCounterLose = (flag2 ? 1 : 0);
					battleTeamEditorStrategyData = battleTeamEditorStrategyData14;
					num = 4;
					continue;
				}
				flag3 = ((YIUI_BattleTeamEditorComponent)(self)).IsFromSaveData();
				BattleTeamEditorStrategyData battleTeamEditorStrategyData17 = new BattleTeamEditorStrategyData
				{
					IsMine = isMine
				};
				if (!flag3)
				{
					battleTeamEditorStrategyData6 = battleTeamEditorStrategyData17;
					battleTeamEditorStrategyData4 = battleTeamEditorStrategyData17;
					num = 15;
				}
				else
				{
					battleTeamEditorStrategyData6 = battleTeamEditorStrategyData17;
					battleTeamEditorStrategyData4 = battleTeamEditorStrategyData17;
					num = 3;
				}
			}
		}

		private static TacticInfo GetTacticByRound(List<TacticInfo> tactics, int round)
		{
			int num;
			if (tactics != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (round <= tactics.Count)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					return tactics[ExprUtility.Subtract((round), (1))];
				default:
					if (round > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					return new TacticInfo((EAgainstTag)(0), -1);
				}
				break;
			}
			goto IL_002d;
		}

		private unsafe static float CalcGuardPercent(FP guard, FP guardMax)
		{
			int num = 0;
			float num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Mathf.Max((-982804268), (num2));
				case 1:
					num2 = (float)num3 / (float)num4;
					if (num2 != 1913848805)
					{
						num = 2;
						continue;
					}
					return 1913848805;
				}
				num3 = ((FP*)((nint)(&guard)))->AsInt();
				num4 = ((FP*)((nint)(&guardMax)))->AsInt();
				if (num4 != 0)
				{
					num = 1;
					continue;
				}
				return 1913848805;
			}
		}

		private unsafe static void FillBattleAttributes(BattleTeamEditorRoleData data, BattleWorldSnapshot snapshot, int numericStart)
		{
			if (snapshot == null)
			{
				return;
			}
			CCharacterAttrShowConf cCharacterAttrShowConf = default;
			int num2 = default;
			List<CCharacterAttrShowConf> list = default;
						goto __obf_state_978_default;
			__obf_state_978_2:
				{
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric));
					cfg.numeric.ENumericId eNumericId = ((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric - (1);
					List<BattleTeamEditorAttributeData> attributes = data.Attributes;
					BattleTeamEditorAttributeData battleTeamEditorAttributeData = new BattleTeamEditorAttributeData
					{
						Name = ((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Name,
						ValueText = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric), (fP)),
						RawValue = ((FP*)((nint)(&fP)))->AsFloat()
					};
					FP fP2 = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)eNumericId));
					battleTeamEditorAttributeData.ComparisonValue = ((FP*)((nint)(&fP2)))->AsFloat();
					battleTeamEditorAttributeData.NumericId = ((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric;
					attributes.Add(battleTeamEditorAttributeData);
					goto IL_014a;
				}
			__obf_state_978_0:
				num2 += 1;
				goto IL_00e5;
			__obf_state_978_default:
				list = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList;
				num2 = 0;
				goto IL_00e5;
			__obf_state_978_3:
				if (num2 >= list.Count)
				{
					return;
				}
				goto __obf_state_978_5;
			__obf_state_978_5:
				cCharacterAttrShowConf = list[num2];
				if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).ShowType == (cfg.Board.EAttrShowType)2)
				{
					goto __obf_state_978_4;
				}
				goto IL_014a;
			__obf_state_978_4:
				{
					if (((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Numeric != cfg.numeric.ENumericId.None)
					{
						goto __obf_state_978_2;
					}
					goto IL_014a;
				}
			IL_00e5:
				goto __obf_state_978_3;
			IL_014a:
				goto __obf_state_978_0;


		}

		private unsafe static void FillOutOfBattleAttributes(BattleTeamEditorRoleData data, int vtypeId, TeamAttrBuildReult attrResult)
		{
			int num = 1;
			Dictionary<cfg.numeric.ENumericId, FP> value = default;
			CCharacterAttrShowConf current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!attrResult.result.TryGetValue(vtypeId, out value))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (attrResult.result != null)
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (((CCharacterAttrShowConf)(current)).Numeric != cfg.numeric.ENumericId.None)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								default:
									current = enumerator.Current;
									if (((CCharacterAttrShowConf)(current)).ShowType == (cfg.Board.EAttrShowType)2)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
								{
									value.TryGetValue(((CCharacterAttrShowConf)(current)).Numeric, out var value2);
									value.TryGetValue(((CCharacterAttrShowConf)(current)).Numeric - (1), out var value3);
									data.Attributes.Add(new BattleTeamEditorAttributeData
									{
										Name = ((CCharacterAttrShowConf)(current)).Name,
										ValueText = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric), (value2)),
										RawValue = ((FP*)((nint)(&value2)))->AsFloat(),
										ComparisonValue = ((FP*)((nint)(&value3)))->AsFloat(),
										NumericId = ((CCharacterAttrShowConf)(current)).Numeric
									});
									break;
								}
								}
								break;
							}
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
				}
				}
			}
		}

		private static void NormalizeTeamRoleAttributes(BattleTeamEditorTeamData myTeam, BattleTeamEditorTeamData enemyTeam, bool compareWithOpponent)
		{
			int num = ((myTeam != null) ? 9 : 5);
			BattleTeamEditorRoleData battleTeamEditorRoleData7 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData = default;
			object obj = default;
			int num4 = default;
			int num5 = default;
			int num7 = default;
			int num8 = default;
			int num2 = default;
			int num10 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData3 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData10 = default;
			object obj8 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData8 = default;
			object obj7 = default;
			BattleTeamEditorRoleData battleTeamEditorRoleData4 = default;
			object obj5 = default;
			int num3 = default;
			while (true)
			{
				BattleTeamEditorRoleData battleTeamEditorRoleData6;
				object obj6;
				object obj2;
				object obj3;
				int num6;
				BattleTeamEditorRoleData battleTeamEditorRoleData2;
				object obj4;
				int num9;
				switch (num)
				{
				case 14:
					battleTeamEditorRoleData6 = battleTeamEditorRoleData7;
					obj6 = null;
					break;
				case 7:
					battleTeamEditorRoleData = (BattleTeamEditorRoleData)obj;
					if (num4 >= num5)
					{
						obj2 = null;
						goto IL_0237;
					}
					num = 18;
					continue;
				case 6:
					num5 = num7;
					num8 = ((num2 <= num5) ? num5 : num2);
					num = 15;
					continue;
				case 13:
					obj3 = myTeam.Roles[num4];
					goto IL_0229;
				default:
					num6 = 0;
					goto IL_01ff;
				case 17:
					if (num4 < num10)
					{
						num = 0;
						continue;
					}
					return;
				case 16:
					battleTeamEditorRoleData2 = battleTeamEditorRoleData3;
					obj4 = null;
					goto IL_0261;
				case 12:
					YIUI_BattleTeamEditorComponentSystem.NormalizeRoleAttributes((BattleTeamEditorRoleData)(battleTeamEditorRoleData10), (BattleTeamEditorRoleData)(obj8));
					num4 = ExprUtility.Add((num4), (1));
					goto IL_01b2;
				case 9:
					num6 = myTeam.Roles.Count;
					goto IL_01ff;
				case 15:
					num10 = num8;
					num4 = 0;
					goto IL_01b2;
				case 10:
				{
					YIUI_BattleTeamEditorComponentSystem.NormalizeRoleAttributes((BattleTeamEditorRoleData)(battleTeamEditorRoleData8), (BattleTeamEditorRoleData)(obj7));
					BattleTeamEditorRoleData battleTeamEditorRoleData9 = battleTeamEditorRoleData4;
					if (!compareWithOpponent)
					{
						battleTeamEditorRoleData7 = battleTeamEditorRoleData9;
						num = 14;
					}
					else
					{
						battleTeamEditorRoleData7 = battleTeamEditorRoleData9;
						num = 1;
					}
					continue;
				}
				case 3:
					num9 = enemyTeam.Roles.Count;
					goto IL_020d;
				case 8:
					num9 = 0;
					goto IL_020d;
				case 1:
					battleTeamEditorRoleData6 = battleTeamEditorRoleData7;
					obj6 = battleTeamEditorRoleData;
					break;
				case 4:
				{
					battleTeamEditorRoleData4 = (BattleTeamEditorRoleData)obj5;
					BattleTeamEditorRoleData battleTeamEditorRoleData5 = battleTeamEditorRoleData;
					if (!compareWithOpponent)
					{
						battleTeamEditorRoleData3 = battleTeamEditorRoleData5;
						num = 16;
					}
					else
					{
						battleTeamEditorRoleData3 = battleTeamEditorRoleData5;
						num = 11;
					}
					continue;
				}
				case 18:
					obj2 = enemyTeam.Roles[num4];
					goto IL_0237;
				case 11:
					battleTeamEditorRoleData2 = battleTeamEditorRoleData3;
					obj4 = battleTeamEditorRoleData4;
					goto IL_0261;
				case 0:
					if (num4 >= num2)
					{
						obj3 = null;
						goto IL_0229;
					}
					num = 13;
					continue;
				case 2:
					{
						num2 = num3;
						num = ((enemyTeam != null) ? 3 : 8);
						continue;
					}
					IL_01ff:
					num3 = num6;
					num = 2;
					continue;
					IL_0229:
					obj = obj3;
					num = 7;
					continue;
					IL_020d:
					num7 = num9;
					num = 6;
					continue;
					IL_0237:
					obj5 = obj2;
					num = 4;
					continue;
					IL_01b2:
					num = 17;
					continue;
					IL_0261:
					obj7 = obj4;
					battleTeamEditorRoleData8 = battleTeamEditorRoleData2;
					num = 10;
					continue;
				}
				obj8 = obj6;
				battleTeamEditorRoleData10 = battleTeamEditorRoleData6;
				num = 12;
			}
		}

		private static void NormalizeRoleAttributes(BattleTeamEditorRoleData role, BattleTeamEditorRoleData opponent)
		{
			if (role == null)
			{
				return;
			}
			int num = 4;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData2 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData4 = default;
			float num8 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData6 = default;
			float num5 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData5 = default;
			int num6 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			BattleTeamEditorAttributeData battleTeamEditorAttributeData3 = default;
			float fillAmount = default;
			while (true)
			{
				BattleTeamEditorAttributeData battleTeamEditorAttributeData;
				float num7;
				switch (num)
				{
				case 14:
					if (role.Attributes.Count == 0)
					{
						return;
					}
					num = 2;
					continue;
				case 8:
					battleTeamEditorAttributeData = battleTeamEditorAttributeData2;
					num7 = battleTeamEditorAttributeData4.RawValue / num8;
					break;
				case 19:
					if (battleTeamEditorAttributeData6.ComparisonValue > num5)
					{
						num = 21;
						continue;
					}
					goto IL_00d4;
				case 3:
					num5 = battleTeamEditorAttributeData5.RawValue;
					goto IL_02f2;
				case 2:
					num5 = -1069793968;
					num6 = 0;
					num3 = 0;
					goto IL_029a;
				case 0:
					num4 += 1;
					goto IL_0204;
				case 9:
					num5 = battleTeamEditorAttributeData6.RawValue;
					num6 = num3;
					goto IL_00f5;
				case 20:
					battleTeamEditorAttributeData5 = opponent.Attributes[num4];
					if (battleTeamEditorAttributeData5.RawValue > num5)
					{
						num = 3;
						continue;
					}
					goto IL_02f2;
				case 21:
					num5 = battleTeamEditorAttributeData6.ComparisonValue;
					num6 = num3;
					goto IL_00d4;
				case 11:
				{
					battleTeamEditorAttributeData4 = role.Attributes[num2];
					BattleTeamEditorAttributeData battleTeamEditorAttributeData7 = battleTeamEditorAttributeData4;
					if (!(num8 > 1913848805))
					{
						battleTeamEditorAttributeData2 = battleTeamEditorAttributeData7;
						num = 12;
					}
					else
					{
						battleTeamEditorAttributeData2 = battleTeamEditorAttributeData7;
						num = 8;
					}
					continue;
				}
				case 1:
					num8 = num5 * (float)((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).AttrOverride;
					num2 = 0;
					goto IL_01ec;
				case 18:
					battleTeamEditorAttributeData6 = role.Attributes[num3];
					if (battleTeamEditorAttributeData6.RawValue > num5)
					{
						num = 9;
						continue;
					}
					goto IL_00f5;
				default:
					if (!role.IsEmpty)
					{
						num = 14;
						continue;
					}
					return;
				case 7:
					num5 = battleTeamEditorAttributeData5.ComparisonValue;
					goto IL_015e;
				case 5:
					num4 = 0;
					goto IL_0204;
				case 17:
					if (battleTeamEditorAttributeData5.ComparisonValue > num5)
					{
						num = 7;
						continue;
					}
					goto IL_015e;
				case 16:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_029a;
				case 6:
					battleTeamEditorAttributeData3.FillAmount = fillAmount;
					battleTeamEditorAttributeData4.IsMax = num2 == num6;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01ec;
				case 12:
					battleTeamEditorAttributeData = battleTeamEditorAttributeData2;
					num7 = 1913848805;
					break;
				case 15:
					if (num4 < opponent.Attributes.Count)
					{
						num = 20;
						continue;
					}
					goto IL_01af;
				case 10:
					if (num3 < role.Attributes.Count)
					{
						num = 18;
						continue;
					}
					if (opponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_01af;
				case 13:
					{
						if (num2 < role.Attributes.Count)
						{
							num = 11;
							continue;
						}
						return;
					}
					IL_00f5:
					num = 19;
					continue;
					IL_0204:
					num = 15;
					continue;
					IL_01af:
					num = 1;
					continue;
					IL_029a:
					num = 10;
					continue;
					IL_015e:
					num = 0;
					continue;
					IL_02f2:
					num = 17;
					continue;
					IL_01ec:
					num = 13;
					continue;
					IL_00d4:
					num = 16;
					continue;
				}
				fillAmount = num7;
				battleTeamEditorAttributeData3 = battleTeamEditorAttributeData;
				num = 6;
			}
		}

		private static bool IsEnemyCharacterUnlocked(EBattleIntelType unlockStatus, int index)
		{
			int num = 2;
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = (index - ExprUtility.Xor((-2097817526), (-2097817525))) switch
					{
						2 => 1, 
						1 => 0, 
						0 => 5, 
						_ => 6, 
					};
					break;
				case 1:
					eBattleIntelType = (EBattleIntelType)32;
					goto IL_0031;
				case 0:
					eBattleIntelType = (EBattleIntelType)16;
					goto IL_0031;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					eBattleIntelType = (EBattleIntelType)8;
					goto IL_0031;
				default:
					num = ((unlockStatus == (EBattleIntelType)-1) ? 4 : 7);
					break;
				case 3:
					{
						return (unlockStatus & eBattleIntelType) == eBattleIntelType;
					}
					IL_0031:
					num = 3;
					break;
				}
			}
		}

		public static void RefreshExplosivePoint(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 13;
			DungeonComponent dungeonComponent2 = default;
			object obj2 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent3 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			DungeonComponent dungeonComponent = default;
			Scene scene2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			CultivationComponent cultivationComponent2 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
			int explosiveSfID = default;
			while (true)
			{
				YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2;
				int num2;
				object obj;
				switch (num)
				{
				case 14:
					self.NextRound = 1;
					if (((DungeonComponent)(dungeonComponent2)).IsExplosionPointVisibleByIntel((1)))
					{
						num = 16;
						break;
					}
					return;
				case 8:
					dungeonComponent2 = (DungeonComponent)obj2;
					if (dungeonComponent2 != null)
					{
						num = 4;
						break;
					}
					goto IL_022d;
				case 7:
					yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent3;
					num2 = 0;
					goto IL_0361;
				case 3:
					obj = null;
					goto IL_0337;
				case 17:
					obj = null;
					goto IL_0337;
				case 4:
					if (((DungeonComponent)(dungeonComponent2)).GetDungeonType() == (EDungeonType)(1))
					{
						num = 6;
						break;
					}
					goto IL_022d;
				case 12:
					self.NextRound = ((YIUI_BattleTeamEditorComponent)(self)).GetNextRound();
					num3 = self.NextRound - (1);
					battleWorldSnapshot2 = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
					if (battleWorldSnapshot2 == null)
					{
						yIUI_BattleTeamEditorComponent3 = self;
						num = 7;
					}
					else
					{
						yIUI_BattleTeamEditorComponent3 = self;
						num = 10;
					}
					break;
				case 16:
					self.ExplosiveSfID = ((DungeonComponent)(dungeonComponent2)).GetRoundFeature((ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 15:
					self.ExplosiveSfID = ((DungeonComponent)(dungeonComponent)).GetRoundFeature((self.NextRound));
					return;
				case 9:
					num = ((((GameScene)(((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).Id)))).SceneType == (ESceneType)(4)) ? 12 : 0);
					break;
				case 1:
					obj = ((Entity)(scene2)).GetComponent<DungeonComponent>();
					goto IL_0337;
				case 5:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
					{
						goto IL_020a;
					}
					goto IL_022d;
				case 11:
				{
					Scene scene = ((Entity)(cultivationComponent2)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 17;
					}
					else
					{
						scene2 = scene;
						num = 1;
					}
					break;
				}
				case 10:
					yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent3;
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).SceneRoundFeature((num3));
					goto IL_0361;
				default:
				{
					self.ExplosiveSfID = 0;
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 3;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 11;
					}
					break;
				}
				case 6:
					battleWorldSnapshot = YIUI_BattleTeamEditorComponentSystem.ReadBattleSnapshot();
					if (battleWorldSnapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_020a;
				case 0:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					self.NextRound = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((DungeonComponent)(dungeonComponent)).IsRoundFeatureUnlock((self.NextRound)))
					{
						num = 15;
						break;
					}
					return;
				case 2:
					{
						yIUI_BattleTeamEditorComponent.ExplosiveSfID = explosiveSfID;
						return;
					}
					IL_022d:
					num = 9;
					break;
					IL_0337:
					obj2 = obj;
					num = 8;
					break;
					IL_020a:
					num = 14;
					break;
					IL_0361:
					explosiveSfID = num2;
					yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
					num = 2;
					break;
				}
			}
		}

		public static void RebuildMyBattleConf(this YIUI_BattleTeamEditorComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.MyTeamSaveData == null)
					{
						return;
					}
					break;
				case 1:
				{
					TeamPresetComponent teamPresetComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<TeamPresetComponent>();
					self.MyBattleConf = new BattleBuildConf();
					TeamSaveData myTeamSaveData = self.MyTeamSaveData;
					VGame.Battle.Model.TeamExtraBuildData myExtraData = self.MyExtraData;
					TraceRt.ViewEnter((114734657));
					BoardData myBoardData = ((TeamSaveData)(myTeamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(myExtraData), (BoardData)(null));
					TraceRt.ViewExit();
					self.MyBoardData = myBoardData;
					BattleBuildConf myBattleConf = self.MyBattleConf;
					TeamSaveData myTeamSaveData2 = self.MyTeamSaveData;
					VGame.Battle.Model.TeamExtraBuildData myExtraData2 = self.MyExtraData;
					TraceRt.ViewEnter((438286941));
					BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(myBattleConf), (TeamSaveData)(myTeamSaveData2), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(myExtraData2));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		internal static BattleWorldSnapshot ReadBattleSnapshot()
		{
			int num = 1;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 3:
					obj3 = null;
					goto IL_0054;
				case 2:
					obj3 = ((Scene)(scene)).CurrentScene();
					goto IL_0054;
				case 0:
					{
						object obj = obj2;
						TraceRt.ViewEnter((422020934));
						BattleWorldSnapshot result = BattleWorldView.Read((Scene)(obj));
						TraceRt.ViewExit();
						return result;
					}
					IL_0054:
					obj2 = obj3;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		internal static bool TryGetTeam(BattleWorldSnapshot snapshot, int teamId, out BattleWorldTeam team)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 2 : 1);
					break;
				default:
					team = default;
					num = ((snapshot != null && teamId != 0) ? 4 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					team = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		internal unsafe static bool TryGetMember(BattleWorldSnapshot snapshot, BattleWorldTeam team, int memberIndex, out BattleWorldUnit unit)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					unit = default;
					if (snapshot != null)
					{
						num = 2;
						break;
					}
					goto IL_005c;
				case 4:
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&team)), (memberIndex))));
					num = ((num2 >= 0) ? 0 : 5);
					break;
				case 2:
					if ((uint)memberIndex >= (uint)team.MemberCount)
					{
						goto IL_005c;
					}
					num = 4;
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					{
						unit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
						return (byte)(1) != 0;
					}
					IL_005c:
					num = 3;
					break;
				}
			}
		}

		internal unsafe static bool TryGetMainUnit(BattleWorldSnapshot snapshot, int teamId, out BattleWorldUnit unit)
		{
			int num = 1;
			BattleWorldTeam battleWorldTeam = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return YIUI_BattleTeamEditorComponentSystem.TryGetMember((BattleWorldSnapshot)(snapshot), (battleWorldTeam), (ExprUtility.Multiply((-1691519837), (0))), out unit);
				}
				unit = default;
				num = (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(snapshot), (teamId), out battleWorldTeam) ? 0 : 2);
			}
		}

		internal unsafe static BattleBuildConf TeamConf(BattleWorldSnapshot snapshot, int teamId)
		{
			int num = 1;
			BattleWorldTeam battleWorldTeam = default;
			BattleTeamBuild battleTeamBuild = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return null;
				case 2:
				{
					BattleTeamBuild build = battleWorldTeam.Build;
					if (build == null)
					{
						battleTeamBuild = build;
						num = 3;
					}
					else
					{
						battleTeamBuild = build;
						num = 0;
					}
					break;
				}
				default:
					if (!YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(snapshot), (teamId), out battleWorldTeam))
					{
						return null;
					}
					num = 2;
					break;
				case 0:
					return ((BattleTeamBuild)(battleTeamBuild)).Conf;
				}
			}
		}

		internal static void CopyTeamTactics(BattleWorldSnapshot snapshot, BattleWorldTeam team, List<TacticInfo> dst)
		{
			int num2 = default;
						goto __obf_state_979_default;
			__obf_state_979_0:
				dst.Add(((BattleWorldSnapshot)(snapshot)).TacticInfoAt((team.TacticStart + num2)));
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_001a;
			__obf_state_979_2:
				if (num2 < team.TacticCount)
				{
					goto __obf_state_979_0;
				}
				return;
			__obf_state_979_default:
				{
					dst.Clear();
					num2 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_979_2;


		}

		internal unsafe static void ReadTacticSlotIdx(BattleWorldSnapshot snapshot, int teamId, out int idx0, out int idx1, out int idx2)
		{
			int num = 0;
			BattleWorldTeam battleWorldTeam = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (battleWorldTeam.TacticCount > (1))
					{
						num = 1;
						continue;
					}
					goto IL_00fa;
				case 3:
					idx0 = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((battleWorldTeam.TacticStart)).idx;
					goto IL_00e4;
				case 2:
					idx2 = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((battleWorldTeam.TacticStart + 2)).idx;
					return;
				case 4:
					if (battleWorldTeam.TacticCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 6:
					if (battleWorldTeam.TacticCount > 2)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					{
						idx1 = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((battleWorldTeam.TacticStart + ExprUtility.Xor((-2097817526), (-2097817525)))).idx;
						goto IL_00fa;
					}
					IL_00e4:
					num = 5;
					continue;
					IL_00fa:
					num = 6;
					continue;
				}
				idx0 = -1;
				idx1 = -1;
				idx2 = -1;
				if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(snapshot), (teamId), out battleWorldTeam))
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		internal static int TacticSlotOrder(int tacticIdx, int idx0, int idx1, int idx2)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((tacticIdx != idx0) ? 5 : 2);
					continue;
				case 2:
					return 0;
				case 1:
					return 1;
				case 5:
					num = ((tacticIdx == idx1) ? 1 : 0);
					continue;
				case 0:
					if (tacticIdx == idx2)
					{
						return 2;
					}
					return -1;
				}
				if (tacticIdx >= 0)
				{
					num = 3;
					continue;
				}
				return -1;
			}
		}

		internal unsafe static bool HasCompleteFirstPositionIntel(BattleWorldSnapshot snapshot, int teamId)
		{
			int num = 0;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return battleWorldUnit.HasAttackVals;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (YIUI_BattleTeamEditorComponentSystem.TryGetMainUnit((BattleWorldSnapshot)(snapshot), (teamId), out battleWorldUnit) ? 1 : 2);
			}
		}

		internal unsafe static bool TryGetAgainstValue(BattleWorldSnapshot snapshot, int teamId, EAgainstTag tacticType, out FP value)
		{
			int num = 6;
			cfg.numeric.ENumericId eNumericId = default;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					eNumericId = (cfg.numeric.ENumericId)(185);
					goto IL_00cc;
				case 5:
					return (byte)(0) != 0;
				case 2:
					if (battleWorldUnit.NumericStart < 0)
					{
						goto IL_0131;
					}
					num = 9;
					break;
				case 0:
					eNumericId = (cfg.numeric.ENumericId)186;
					goto IL_00cc;
				case 8:
					eNumericId = (cfg.numeric.ENumericId)184;
					goto IL_00cc;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					eNumericId = (cfg.numeric.ENumericId)187;
					goto IL_00cc;
				case 9:
					num = (tacticType - (1)) switch
					{
						EAgainstTag.Dodge => 8, 
						EAgainstTag.Block => 7, 
						EAgainstTag.Focus => 3, 
						EAgainstTag.Nan => 0, 
						_ => 5, 
					};
					break;
				default:
					value = FP.Zero;
					if (YIUI_BattleTeamEditorComponentSystem.TryGetMainUnit((BattleWorldSnapshot)(snapshot), (teamId), out battleWorldUnit))
					{
						num = 2;
						break;
					}
					goto IL_0131;
				case 4:
					{
						value = ((BattleWorldSnapshot)(snapshot)).Numeric((battleWorldUnit.NumericStart), (cfg.numeric.ENumericId)((int)eNumericId));
						return (byte)(1) != 0;
					}
					IL_0131:
					num = 1;
					break;
					IL_00cc:
					num = 4;
					break;
				}
			}
		}

		internal unsafe static bool TryGetRecommendedTactic(BattleWorldSnapshot snapshot, int myTeamId, int curRound, int enemyTeamId, out TacticInfo recommendedTactic)
		{
			int num = 22;
			TacticInfo tacticInfo3 = default;
			BattleWorldTeam battleWorldTeam = default;
			FP fP2 = default;
			BattleTeamBuild battleTeamBuild = default;
			TacticInfo tacticInfo2 = default;
			bool result = default;
			bool flag = default;
			int num2 = default;
			FP zero = default;
			BattleBuildConf battleBuildConf = default;
			int num4 = default;
			object obj2 = default;
			int num3 = default;
			BattleWorldTeam battleWorldTeam2 = default;
			TacticInfo tacticInfo = default;
			FP fP = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 14:
					tacticInfo3 = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((battleWorldTeam.BackUpTacticStart));
					if (YIUI_BattleTeamEditorComponentSystem.TryGetAgainstValue((BattleWorldSnapshot)(snapshot), (myTeamId), (EAgainstTag)((int)tacticInfo3.type), out fP2))
					{
						num = 4;
						continue;
					}
					break;
				case 17:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 7:
					obj = ((BattleTeamBuild)(battleTeamBuild)).Conf;
					goto IL_04e0;
				case 19:
					if (tacticInfo2.idx >= 0)
					{
						num = 20;
						continue;
					}
					goto IL_00e1;
				case 24:
				{
					BattleTeamBuild build = battleWorldTeam.Build;
					if (build == null)
					{
						battleTeamBuild = build;
						num = 25;
					}
					else
					{
						battleTeamBuild = build;
						num = 7;
					}
					continue;
				}
				case 0:
					return (byte)(0) != 0;
				case 11:
					if (battleWorldTeam.BackUpTacticCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						continue;
					}
					break;
				case 8:
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = -1;
					zero = FP.Zero;
					battleBuildConf = ((BattleTeamBuild)(battleWorldTeam.Build)).Conf;
					num4 = curRound;
					goto IL_0160;
				default:
					recommendedTactic = new TacticInfo((EAgainstTag)ExprUtility.Multiply((-1691519837), (0)), -1);
					if (snapshot != null)
					{
						num = 13;
						continue;
					}
					goto IL_022f;
				case 12:
					if (obj2 != null)
					{
						num = 21;
						continue;
					}
					goto IL_022f;
				case 13:
					if (curRound >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 23;
						continue;
					}
					goto IL_022f;
				case 10:
					num4 += 1;
					goto IL_0160;
				case 2:
					num = (YIUI_BattleTeamEditorComponentSystem.IsEnemyStrategyIntelUnlocked((num3)) ? 9 : 5);
					continue;
				case 3:
					if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(snapshot), (enemyTeamId), out battleWorldTeam2))
					{
						num = 24;
						continue;
					}
					goto IL_022f;
				case 21:
					num3 = ExprUtility.Add((curRound), (1));
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 26;
						continue;
					}
					goto IL_0331;
				case 1:
					tacticInfo = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((battleWorldTeam.TacticStart + num4));
					if (YIUI_BattleTeamEditorComponentSystem.TryGetAgainstValue((BattleWorldSnapshot)(snapshot), (myTeamId), (EAgainstTag)((int)tacticInfo.type), out fP))
					{
						num = 18;
						continue;
					}
					goto IL_0478;
				case 15:
					num = ((num4 < battleWorldTeam.TacticCount) ? 1 : 11);
					continue;
				case 9:
					tacticInfo2 = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((ExprUtility.Add((battleWorldTeam2.TacticStart), (num3)) - (1)));
					if (tacticInfo2.type != EAgainstTag.Nan)
					{
						num = 19;
						continue;
					}
					goto IL_00e1;
				case 4:
					YIUI_BattleTeamEditorComponentSystem.ConsiderRecommendedTactic((BattleBuildConf)(battleBuildConf), (tacticInfo3), (EAgainstTag)((int)tacticInfo2.type), ((YIUI_BattleTeamEditorComponentSystem.CanWinAgainst((BattleWorldSnapshot)(snapshot), (myTeamId), (EAgainstTag)((int)tacticInfo3.type), (EAgainstTag)((int)tacticInfo2.type), (enemyTeamId)) ? ((byte)1) : ((byte)0))) != 0, (fP2), ref result, ref flag, ref num2, ref zero, ref recommendedTactic);
					break;
				case 6:
					if (YIUI_BattleTeamEditorComponentSystem.HasCompleteFirstPositionIntel((BattleWorldSnapshot)(snapshot), (enemyTeamId)))
					{
						num = 8;
						continue;
					}
					goto IL_00e1;
				case 26:
					if (battleWorldTeam2.TacticCount >= num3)
					{
						num = 2;
						continue;
					}
					goto IL_0331;
				case 18:
					YIUI_BattleTeamEditorComponentSystem.ConsiderRecommendedTactic((BattleBuildConf)(battleBuildConf), (tacticInfo), (EAgainstTag)((int)tacticInfo2.type), ((YIUI_BattleTeamEditorComponentSystem.CanWinAgainst((BattleWorldSnapshot)(snapshot), (myTeamId), (EAgainstTag)((int)tacticInfo.type), (EAgainstTag)((int)tacticInfo2.type), (enemyTeamId)) ? ((byte)1) : ((byte)0))) != 0, (fP), ref result, ref flag, ref num2, ref zero, ref recommendedTactic);
					goto IL_0478;
				case 23:
					if (YIUI_BattleTeamEditorComponentSystem.TryGetTeam((BattleWorldSnapshot)(snapshot), (myTeamId), out battleWorldTeam))
					{
						num = 3;
						continue;
					}
					goto IL_022f;
				case 20:
					if (YIUI_BattleTeamEditorComponentSystem.HasCompleteFirstPositionIntel((BattleWorldSnapshot)(snapshot), (myTeamId)))
					{
						num = 6;
						continue;
					}
					goto IL_00e1;
				case 25:
					obj = null;
					goto IL_04e0;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_022f:
					num = 0;
					continue;
					IL_0160:
					num = 15;
					continue;
					IL_04e0:
					obj2 = obj;
					num = 12;
					continue;
					IL_0478:
					num = 10;
					continue;
					IL_0331:
					num = 16;
					continue;
					IL_00e1:
					num = 17;
					continue;
				}
				break;
			}
			return result;
		}

		private static void ConsiderRecommendedTactic(BattleBuildConf myBattleConf, TacticInfo candidateTactic, EAgainstTag enemyTacticType, bool canWin, FP attrValue, ref bool hasRecommendedTactic, ref bool recommendedCounters, ref int recommendedFeatureCount, ref FP recommendedAttrValue, ref TacticInfo recommendedTactic)
		{
			int num = 4;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				bool flag2;
				switch (num)
				{
				case 10:
					flag2 = (byte)(0) != 0;
					goto IL_0143;
				case 2:
					flag2 = (byte)(1) != 0;
					goto IL_0143;
				case 8:
					if (candidateTactic.idx < ExprUtility.Multiply((-1691519837), (0)) || !canWin)
					{
						return;
					}
					num = 7;
					break;
				case 9:
					flag2 = (attrValue) > (recommendedAttrValue);
					goto IL_0143;
				case 6:
					flag2 = num2 > recommendedFeatureCount;
					goto IL_0143;
				case 5:
					num = ((num2 == recommendedFeatureCount) ? 9 : 6);
					break;
				case 1:
					if (!recommendedCounters)
					{
						goto IL_0056;
					}
					goto IL_00c4;
				case 0:
					num = ((!(recommendedCounters | flag)) ? 5 : 10);
					break;
				default:
					if (candidateTactic.type == EAgainstTag.Nan)
					{
						return;
					}
					num = 8;
					break;
				case 7:
					flag = YIUI_BattleTeamEditorComponentSystem.IsCounterAgainst((EAgainstTag)((int)candidateTactic.type), (EAgainstTag)((int)enemyTacticType));
					num2 = YIUI_BattleTeamEditorComponentSystem.GetTacticFeatureCount((BattleBuildConf)(myBattleConf), (EAgainstTag)((int)candidateTactic.type));
					if (!hasRecommendedTactic)
					{
						goto IL_0056;
					}
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_00c4;
				case 3:
					{
						hasRecommendedTactic = (byte)(1) != 0;
						recommendedCounters = flag;
						recommendedFeatureCount = num2;
						recommendedAttrValue = attrValue;
						recommendedTactic = candidateTactic;
						return;
					}
					IL_0056:
					num = 2;
					break;
					IL_00c4:
					num = 0;
					break;
					IL_0143:
					if (!flag2)
					{
						return;
					}
					num = 3;
					break;
				}
			}
		}

		private unsafe static bool CanWinAgainst(BattleWorldSnapshot snapshot, int myTeamId, EAgainstTag myTacticType, EAgainstTag enemyTacticType, int enemyTeamId)
		{
			FP fP2 = default;
			FP fP = default;
						goto __obf_state_980_default;
			__obf_state_980_1:
				if (!YIUI_BattleTeamEditorComponentSystem.TryGetAgainstValue((BattleWorldSnapshot)(snapshot), (enemyTeamId), (EAgainstTag)((int)enemyTacticType), out fP2))
				{
					goto IL_003a;
				}
				goto __obf_state_980_0;
			__obf_state_980_2:
				return (byte)(0) != 0;
			__obf_state_980_default:
				if (YIUI_BattleTeamEditorComponentSystem.TryGetAgainstValue((BattleWorldSnapshot)(snapshot), (myTeamId), (EAgainstTag)((int)myTacticType), out fP))
				{
					goto __obf_state_980_1;
				}
				goto IL_003a;
			__obf_state_980_0:
				{
					return YIUI_BattleTeamEditorComponentSystem.CanWinAgainst((fP), (fP2), (EAgainstTag)((int)myTacticType), (EAgainstTag)((int)enemyTacticType));
				}
			IL_003a:
				goto __obf_state_980_2;


		}

		private static bool CanWinAgainst(FP myValue, FP enemyValue, EAgainstTag myTacticType, EAgainstTag enemyTacticType)
		{
			myValue = (myValue) * (YIUI_BattleTeamEditorComponentSystem.GetAgainstMultiplier((EAgainstTag)((int)myTacticType), (EAgainstTag)((int)enemyTacticType)));
			enemyValue = (enemyValue) * (YIUI_BattleTeamEditorComponentSystem.GetAgainstMultiplier((EAgainstTag)((int)enemyTacticType), (EAgainstTag)((int)myTacticType)));
			return (myValue) > (enemyValue);
		}

		private static FP GetAgainstMultiplier(EAgainstTag myTacticType, EAgainstTag enemyTacticType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (FP)(2);
				case 1:
					return (FP)(1);
				}
				num = ((!YIUI_BattleTeamEditorComponentSystem.IsCounterAgainst((EAgainstTag)((int)myTacticType), (EAgainstTag)((int)enemyTacticType))) ? 1 : 0);
			}
		}

		private static int GetTacticFeatureCount(BattleBuildConf battleConf, EAgainstTag tacticType)
		{
			object obj = battleConf?.TacticFeatureDic;
			List<int> value = default;
						goto __obf_state_981_default;
			__obf_state_981_default:
				if (obj != null)
				{
					goto __obf_state_981_3;
				}
				goto IL_0038;
			__obf_state_981_3:
				if (battleConf.TacticFeatureDic.TryGetValue(tacticType, out value) && value != null)
				{
					goto __obf_state_981_0;
				}
				goto IL_0038;
			__obf_state_981_2:
				return ExprUtility.Multiply((-1691519837), (0));
			__obf_state_981_0:
				{
					return value.Count;
				}
			IL_0038:
				goto __obf_state_981_2;


		}

		public unsafe static bool TryGetOutOfBattleRecommendedTactic(this YIUI_BattleTeamEditorComponent self, BattleTeamEditorPageData pageData, out TacticInfo recommendedTactic)
		{
			int num = 2;
			BattleBuildConf battleBuildConf = default;
			object obj = default;
			object obj2 = default;
			int num7 = default;
			object obj3 = default;
			BattleBuildConf battleBuildConf2 = default;
			TacticInfo tacticInfo = default;
			float num5 = default;
			bool result = default;
			bool flag2 = default;
			int num6 = default;
			FP zero = default;
			int num4 = default;
			int num8 = default;
			BattleTeamEditorStrategyData battleTeamEditorStrategyData = default;
			int num9 = default;
			bool? flag = default;
			while (true)
			{
				int num3;
				bool? flag3;
				int num2;
				switch (num)
				{
				case 20:
					battleBuildConf = (BattleBuildConf)obj;
					obj2 = self?.EnemyBattleConf;
					num = 0;
					continue;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					if (battleBuildConf.Tactic.Count >= 3)
					{
						num3 = 3;
						goto IL_0555;
					}
					num = 10;
					continue;
				case 22:
					num = ((!DungeonComponentSystem.IsEnemyStrategyVisibleByIntel((EBattleIntelType)((int)self.EnemyUnlockStatus), (ExprUtility.Xor((-2097817526), (-2097817525))))) ? 3 : 4);
					continue;
				case 1:
					if (num7 == 0)
					{
						obj3 = battleBuildConf2?.Tactic;
						num = 11;
						continue;
					}
					goto IL_0150;
				case 8:
					YIUI_BattleTeamEditorComponentSystem.ConsiderPageRecommendedTactic((BattleBuildConf)(battleBuildConf), (battleBuildConf.BackUpTactic[ExprUtility.Multiply((-1691519837), (0))]), (EAgainstTag)((int)tacticInfo.type), (BattleTeamEditorTeamData)(pageData.MyTeam), (num5), ref result, ref flag2, ref num6, ref zero, ref recommendedTactic);
					break;
				case 26:
					if (YIUI_BattleTeamEditorComponentSystem.HasPageFirstPositionAgainstValues((BattleTeamEditorTeamData)(pageData.EnemyTeam)))
					{
						num = 9;
						continue;
					}
					goto IL_0087;
				case 17:
					if (tacticInfo.idx >= 0)
					{
						num = 14;
						continue;
					}
					goto IL_0087;
				case 28:
					if (battleBuildConf.BackUpTactic.Count > 0)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					battleBuildConf2 = (BattleBuildConf)obj2;
					if (battleBuildConf != null)
					{
						num = ((pageData == null) ? 7 : 19);
						continue;
					}
					goto IL_0150;
				case 5:
					if (num4 < num8)
					{
						num = 12;
						continue;
					}
					goto IL_00db;
				case 27:
					flag3 = battleTeamEditorStrategyData.HasData;
					goto IL_052b;
				case 15:
					num8 = num9;
					num4 = 0;
					goto IL_01ed;
				case 13:
					if (battleBuildConf.BackUpTactic != null)
					{
						num = 28;
						continue;
					}
					break;
				case 18:
					result = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num6 = -1;
					zero = FP.Zero;
					if (battleBuildConf.Tactic != null)
					{
						num = 21;
						continue;
					}
					goto IL_00db;
				case 23:
					if (battleBuildConf2.Tactic.Count == 0)
					{
						goto IL_0150;
					}
					num = 22;
					continue;
				case 11:
					if (obj3 != null)
					{
						num = 23;
						continue;
					}
					goto IL_0150;
				case 4:
					tacticInfo = battleBuildConf2.Tactic[0];
					if (tacticInfo.type != EAgainstTag.Nan)
					{
						num = 17;
						continue;
					}
					goto IL_0087;
				case 16:
					flag3 = null;
					goto IL_052b;
				case 7:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0539;
				case 9:
					if (YIUI_BattleTeamEditorComponentSystem.TryGetPageAgainstValue((BattleTeamEditorTeamData)(pageData.EnemyTeam), (EAgainstTag)((int)tacticInfo.type), out num5))
					{
						num = 18;
						continue;
					}
					goto IL_0087;
				case 14:
					if (YIUI_BattleTeamEditorComponentSystem.HasPageFirstPositionAgainstValues((BattleTeamEditorTeamData)(pageData.MyTeam)))
					{
						num = 26;
						continue;
					}
					goto IL_0087;
				case 19:
				{
					BattleTeamEditorStrategyData enemyStrategy = pageData.EnemyStrategy;
					if (enemyStrategy == null)
					{
						battleTeamEditorStrategyData = enemyStrategy;
						num = 16;
					}
					else
					{
						battleTeamEditorStrategyData = enemyStrategy;
						num = 27;
					}
					continue;
				}
				case 12:
					YIUI_BattleTeamEditorComponentSystem.ConsiderPageRecommendedTactic((BattleBuildConf)(battleBuildConf), (battleBuildConf.Tactic[num4]), (EAgainstTag)((int)tacticInfo.type), (BattleTeamEditorTeamData)(pageData.MyTeam), (num5), ref result, ref flag2, ref num6, ref zero, ref recommendedTactic);
					num4 += 1;
					goto IL_01ed;
				case 10:
					num3 = battleBuildConf.Tactic.Count;
					goto IL_0555;
				default:
					recommendedTactic = new TacticInfo((EAgainstTag)(0), -1);
					obj = self?.MyBattleConf;
					num = 20;
					continue;
				case 24:
					{
						num2 = (((((int?)flag == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0) ? 1 : 0);
						goto IL_0539;
					}
					IL_0539:
					num7 = num2;
					num = 1;
					continue;
					IL_0150:
					num = 25;
					continue;
					IL_0087:
					num = 6;
					continue;
					IL_01ed:
					num = 5;
					continue;
					IL_052b:
					flag = flag3;
					num = 24;
					continue;
					IL_00db:
					num = 13;
					continue;
					IL_0555:
					num9 = num3;
					num = 15;
					continue;
				}
				break;
			}
			return result;
		}

		private unsafe static void ConsiderPageRecommendedTactic(BattleBuildConf myBattleConf, TacticInfo candidateTactic, EAgainstTag enemyTacticType, BattleTeamEditorTeamData myTeam, float enemyValue, ref bool hasRecommendedTactic, ref bool recommendedCounters, ref int recommendedFeatureCount, ref FP recommendedAttrValue, ref TacticInfo recommendedTactic)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!YIUI_BattleTeamEditorComponentSystem.TryGetPageAgainstValue((BattleTeamEditorTeamData)(myTeam), (EAgainstTag)((int)candidateTactic.type), out num2))
					{
						return;
					}
					break;
				case 1:
				{
					bool flag = YIUI_BattleTeamEditorComponentSystem.CanWinAgainst(((FP)(num2)), ((FP)(enemyValue)), (EAgainstTag)((int)candidateTactic.type), (EAgainstTag)((int)enemyTacticType));
					YIUI_BattleTeamEditorComponentSystem.ConsiderRecommendedTactic((BattleBuildConf)(myBattleConf), (candidateTactic), (EAgainstTag)((int)enemyTacticType), ((flag ? ((byte)1) : ((byte)0))) != 0, ((FP)(num2)), ref hasRecommendedTactic, ref recommendedCounters, ref recommendedFeatureCount, ref recommendedAttrValue, ref recommendedTactic);
					return;
				}
				}
				num = 1;
			}
		}

		private unsafe static bool HasPageFirstPositionAgainstValues(BattleTeamEditorTeamData team)
		{
			float num2 = default;
						goto __obf_state_982_default;
			__obf_state_982_4:
				if (YIUI_BattleTeamEditorComponentSystem.TryGetPageAgainstValue((BattleTeamEditorTeamData)(team), (EAgainstTag)(ExprUtility.Add((2018297415), (-2018297411))), out num2))
				{
					goto __obf_state_982_3;
				}
				goto IL_007e;
			__obf_state_982_3:
				return YIUI_BattleTeamEditorComponentSystem.TryGetPageAgainstValue((BattleTeamEditorTeamData)(team), (EAgainstTag)(1), out num2);
			__obf_state_982_default:
				if (YIUI_BattleTeamEditorComponentSystem.TryGetPageAgainstValue((BattleTeamEditorTeamData)(team), (EAgainstTag)(3), out num2))
				{
					goto __obf_state_982_2;
				}
				goto IL_007e;
			__obf_state_982_2:
				if (YIUI_BattleTeamEditorComponentSystem.TryGetPageAgainstValue((BattleTeamEditorTeamData)(team), (EAgainstTag)(2), out num2))
				{
					goto __obf_state_982_4;
				}
				goto IL_007e;
			__obf_state_982_0:
				{
					return (byte)(0) != 0;
				}
			IL_007e:
				goto __obf_state_982_0;


		}

		private static bool TryGetPageAgainstValue(BattleTeamEditorTeamData team, EAgainstTag tacticType, out float value)
		{
			int num = 14;
			List<BattleTeamEditorAttributeData> attributes = default;
			int num2 = default;
			cfg.numeric.ENumericId eNumericId = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					attributes = team.Roles[0].Attributes;
					num2 = 0;
					goto IL_00a2;
				case 9:
					eNumericId = (cfg.numeric.ENumericId)110;
					goto IL_0159;
				case 3:
					num = ((num2 < attributes.Count) ? 15 : 2);
					break;
				case 1:
					if (team.Roles.Count != 0)
					{
						num = 12;
						break;
					}
					goto IL_0180;
				case 5:
					num2 += 1;
					goto IL_00a2;
				case 13:
					num = (tacticType - ExprUtility.Xor((-2097817526), (-2097817525))) switch
					{
						EAgainstTag.Block => 11, 
						EAgainstTag.Focus => 8, 
						EAgainstTag.Dodge => 9, 
						EAgainstTag.Nan => 7, 
						_ => 6, 
					};
					break;
				case 15:
					num = ((attributes[num2].NumericId == eNumericId) ? 4 : 5);
					break;
				case 11:
					eNumericId = (cfg.numeric.ENumericId)(112);
					goto IL_0159;
				case 7:
					eNumericId = (cfg.numeric.ENumericId)(114);
					goto IL_0159;
				case 12:
					if (team.Roles[0].IsUnlocked)
					{
						num = 13;
						break;
					}
					goto IL_0180;
				case 8:
					eNumericId = (cfg.numeric.ENumericId)ExprUtility.Multiply((279410775), (1201556140));
					goto IL_0159;
				case 4:
					value = attributes[num2].RawValue;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					value = 1913848805;
					if (team != null)
					{
						num = 1;
						break;
					}
					goto IL_0180;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00a2:
					num = 3;
					break;
					IL_0159:
					num = 10;
					break;
					IL_0180:
					num = 0;
					break;
				}
			}
		}

		public static bool IsCounterAgainst(EAgainstTag myTag, EAgainstTag enemyTag)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					return myTag == (EAgainstTag)2;
				case 1:
					return myTag == (EAgainstTag)ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					return myTag == (EAgainstTag)(4);
				case 4:
					return myTag == (EAgainstTag)3;
				case 0:
					return (byte)(0) != 0;
				}
				num = ExprUtility.Subtract(((int)enemyTag), (1)) switch
				{
					2 => 1, 
					1 => 4, 
					0 => 3, 
					3 => 2, 
					_ => 0, 
				};
			}
		}
	}
}
