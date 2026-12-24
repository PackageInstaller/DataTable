namespace VGame.YIUI.TeamInfoDetail
{
	[PanelEvent]
	public sealed class TeamInfoDetailPanel : TeamInfoDetailPanelBase, IYIUIOpen<int>, IYIUIOpen, IYIUIOpen<int, int>, IYIUIOpen<int, int, int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamInfoDetailPanel <>4__this;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamInfoDetailPanel teamInfoDetailPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							((TeamInfoDetailPanel)(teamInfoDetailPanel)).Open((p1), (0), (-1));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_008f:
							num2 = 1;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamInfoDetailPanel <>4__this;

			public int p1;

			public int p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamInfoDetailPanel teamInfoDetailPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						default:
							((TeamInfoDetailPanel)(teamInfoDetailPanel)).Open((p1), (p2), (-1));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fb;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00fb:
							num2 = 1;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamInfoDetailPanel <>4__this;

			public int p1;

			public int p2;

			public int p3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamInfoDetailPanel teamInfoDetailPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((TeamInfoDetailPanel)(teamInfoDetailPanel)).Open((p1), (p2), (p3));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_009a;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009a;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_009a:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a3:
							num2 = 2;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BasePanel)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_SkillCard.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExpCard.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_Buff_2.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CharaHead.prefab");
			lstRes.Add("VGameUI/TeamInfoDetail/Prefabs/Item/Item_Value.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_StyleTxtContent.prefab");
		}

		protected override void Initialize()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent4;
				switch (num)
				{
				case 3:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					goto IL_008e;
				case 4:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					((EventDispatcherComponent)(eventDispatcherComponent6)).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnRoundEnd)), (((byte)(0))) != 0);
					goto IL_008e;
				case 0:
					return;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent2 = eventDispatcherComponent3;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					continue;
				}
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnSwitchUI)), (((byte)(0))) != 0);
						return;
					}
					IL_008e:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					num = 5;
					continue;
				}
				EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent7 == null)
				{
					eventDispatcherComponent6 = eventDispatcherComponent7;
					eventDispatcherComponent5 = eventDispatcherComponent7;
					num = 3;
				}
				else
				{
					eventDispatcherComponent6 = eventDispatcherComponent7;
					eventDispatcherComponent5 = eventDispatcherComponent7;
					num = 4;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((TeamInfoDetailPanel)(this)).HideTipsCallback();
		}

		protected override void OnDestroy()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				switch (num)
				{
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent4 = eventDispatcherComponent2;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 1;
					}
					continue;
				}
				case 0:
					eventDispatcherComponent3 = eventDispatcherComponent5;
					goto IL_0080;
				case 4:
					eventDispatcherComponent3 = eventDispatcherComponent5;
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnRoundEnd)));
					goto IL_0080;
				case 5:
					return;
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnSwitchUI)));
						return;
					}
					IL_0080:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					num = 2;
					continue;
				}
				EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent7 == null)
				{
					eventDispatcherComponent6 = eventDispatcherComponent7;
					eventDispatcherComponent5 = eventDispatcherComponent7;
					num = 0;
				}
				else
				{
					eventDispatcherComponent6 = eventDispatcherComponent7;
					eventDispatcherComponent5 = eventDispatcherComponent7;
					num = 4;
				}
			}
		}

		private void OnRoundEnd(Evt_OnRoundEnd argv)
		{
			((TeamInfoDetailPanel)(this)).HideAll();
		}

		private void OnSwitchUI(Evt_SwitchUI argv)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TeamInfoDetailPanel)(this)).HideAll();
					return;
				}
				if (!argv.bOpen)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void HideAll()
		{
			((TeamInfoDetailPanel)(this)).HideTipsCallback();
			((ETTask)(((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopup)).Hide())).Coroutine();
			((ETTask)(((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopupEnemy)).Hide())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(int p1)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(int p1, int p2)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(int p1, int p2, int p3)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.p3 = p3;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Open(int team, int page = 0, int headIndex = -1)
		{
			int num = 2;
			TeamMemberDataSource teamMemberDataSource = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopup)).SetShowTipCallback((Action<RectTransform, string, string, bool>)(new Action<RectTransform, string, string, bool>(ShowMyTipsCallback)));
					((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopup)).SetHideTipCallback((System.Action)(new System.Action(HideTipsCallback)));
					((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopup)).Show((TeamMemberDataSource)(teamMemberDataSource), (((byte)(0))) != 0, (page), (headIndex));
					return;
				case 1:
					if (team != (1))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopupEnemy)).SetShowTipCallback((Action<RectTransform, string, string, bool>)(new Action<RectTransform, string, string, bool>(ShowEnemyTipsCallback)));
					((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopupEnemy)).SetHideTipCallback((System.Action)(new System.Action(HideTipsCallback)));
					((BattleDetailsPopup)(((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopupEnemy)).Show((TeamMemberDataSource)(teamMemberDataSource), (((byte)(1))) != 0, (page), (headIndex));
					return;
				}
				teamMemberDataSource = TeamInfoDetailPanel.BuildSource((((team == 0) ? ((byte)1) : ((byte)0))) != 0);
				if (teamMemberDataSource == null)
				{
					return;
				}
				num = ((team == 0) ? 3 : 1);
			}
		}

		private unsafe static TeamMemberDataSource BuildSource(bool isPlayer)
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			BattleWorldTeam battleWorldTeam = default;
			int num2 = default;
			TeamMemberDataSource result = default;
			int num4 = default;
			DungeonComponent dungeonComponent = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					goto IL_0193;
				case 3:
					return new TeamMemberDataSource(num5, battleWorldTeam.Build);
				case 4:
					num5 = num2;
					if (num5 != 0)
					{
						num = 5;
						break;
					}
					goto IL_0187;
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((278360976));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (!TeamInfoDetailPanel.TryBuildFromCultivationSave(((isPlayer ? ((byte)1) : ((byte)0))) != 0, (BattleWorldSnapshot)(battleWorldSnapshot), out result))
					{
						if (battleWorldSnapshot != null)
						{
							num = (isPlayer ? 6 : 0);
							break;
						}
						goto IL_0187;
					}
					return result;
				}
				case 0:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
					goto IL_0193;
				case 7:
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num4));
					if (battleWorldTeam.Build != null)
					{
						num = 3;
						break;
					}
					goto IL_0187;
				case 5:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num5));
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_0187;
				case 1:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData(((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					if (teamSaveData == null)
					{
						return null;
					}
					num = 8;
					break;
				case 8:
					{
						VGame.Battle.Model.TeamExtraBuildData extraData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData(((isPlayer ? ((byte)1) : ((byte)0))) != 0);
						return new TeamMemberDataSource(teamSaveData, extraData);
					}
					IL_0193:
					num2 = num3;
					num = 4;
					break;
					IL_0187:
					num = 1;
					break;
				}
			}
		}

		private static bool TryBuildFromCultivationSave(bool isPlayer, BattleWorldSnapshot snapshot, out TeamMemberDataSource source)
		{
			int num = 4;
			CultivationComponent cultivationComponent = default;
			Scene scene = default;
			DungeonComponent dungeonComponent = default;
			object obj2 = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 14:
				{
					Scene scene2 = ((Entity)(cultivationComponent)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 12;
					}
					else
					{
						scene = scene2;
						num = 1;
					}
					break;
				}
				case 5:
					dungeonComponent = (DungeonComponent)obj2;
					if (dungeonComponent != null)
					{
						num = 11;
						break;
					}
					goto IL_0148;
				case 11:
					if (((DungeonComponent)(dungeonComponent)).GetDungeonType() == (EDungeonType)(1))
					{
						num = 3;
						break;
					}
					goto IL_0148;
				case 2:
					return (byte)(0) != 0;
				case 1:
					obj = ((Entity)(scene)).GetComponent<DungeonComponent>();
					goto IL_01d9;
				case 0:
					return (byte)(0) != 0;
				case 7:
					obj = null;
					goto IL_01d9;
				case 6:
				{
					CultivationComponent cultivationComponent2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					if (cultivationComponent2 == null)
					{
						cultivationComponent = cultivationComponent2;
						num = 7;
					}
					else
					{
						cultivationComponent = cultivationComponent2;
						num = 14;
					}
					break;
				}
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					source = null;
					if (isPlayer)
					{
						num = 2;
						break;
					}
					if (snapshot != null)
					{
						num = 8;
						break;
					}
					goto IL_00fd;
				case 12:
					obj = null;
					goto IL_01d9;
				case 3:
					teamSaveData = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(0))) != 0);
					num = ((teamSaveData == null) ? 10 : 9);
					break;
				case 8:
					if (((BattleWorldSnapshot)(snapshot)).InBattle)
					{
						num = 0;
						break;
					}
					goto IL_00fd;
				case 9:
					{
						VGame.Battle.Model.TeamExtraBuildData extraData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(0))) != 0);
						source = new TeamMemberDataSource(teamSaveData, extraData);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01d9:
					obj2 = obj;
					num = 5;
					break;
					IL_00fd:
					num = 6;
					break;
					IL_0148:
					num = 13;
					break;
				}
			}
		}

		private void HideTipsCallback()
		{
			int num = 2;
			Panel_SmallTipsPanel panel_SmallTipsPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((UIBase)(panel_SmallTipsPanel)).ActiveSelf)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<Panel_SmallTipsPanel>((((byte)(0))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
				panel_SmallTipsPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<Panel_SmallTipsPanel>();
				if (panel_SmallTipsPanel != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ShowMyTipsCallback(RectTransform rect, string name, string desc, bool isSkill)
		{
			((TeamInfoDetailPanel)(this)).OpenSkillTips((RectTransform)(rect), (string)(name), (string)(desc), (TipsAlignCorner)(2), (TipsAlignDir)(ExprUtility.Add((2018297415), (-2018297411))), ((isSkill ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ShowEnemyTipsCallback(RectTransform rect, string name, string desc, bool isSkill)
		{
			((TeamInfoDetailPanel)(this)).OpenSkillTips((RectTransform)(rect), (string)(name), (string)(desc), (TipsAlignCorner)(3), (TipsAlignDir)(1), ((isSkill ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OpenSkillTips(RectTransform rect, string name, string desc, TipsAlignCorner corner, TipsAlignDir dir, bool useSkillDetail)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(rect) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsParagraphData>((Panel_SmallTipsParagraphData)(new Panel_SmallTipsParagraphData
					{
						target = rect,
						title = name,
						content = desc,
						corner = corner,
						dir = dir,
						useSkillDetail = useSkillDetail
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}
	}
}
