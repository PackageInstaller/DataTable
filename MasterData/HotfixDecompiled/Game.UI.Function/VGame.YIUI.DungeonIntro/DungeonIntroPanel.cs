namespace VGame.YIUI.DungeonIntro
{
	[PanelEvent]
	public sealed class DungeonIntroPanel : DungeonIntroPanelBase, IYIUIOpen<DungeonIntroOpenParam>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__3 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0046;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0046;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0046:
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
					<>1__state = -2;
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
		private struct <OnOpen>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonIntroPanel <>4__this;

			public DungeonIntroOpenParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonIntroPanel dungeonIntroPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 2);
					ETTask eTTask = default;
					DungeonIntroOpenParam dungeonIntroOpenParam2 = default;
					DungeonIntroPanel dungeonIntroPanel3 = default;
					DungeonIntroPanel dungeonIntroPanel2 = default;
					object context = default;
					while (true)
					{
						DungeonIntroPanel dungeonIntroPanel4;
						object obj;
						switch (num2)
						{
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							DungeonIntroOpenParam dungeonIntroOpenParam = param;
							if (dungeonIntroOpenParam == null)
							{
								dungeonIntroOpenParam2 = dungeonIntroOpenParam;
								dungeonIntroPanel3 = dungeonIntroPanel;
								num2 = 4;
							}
							else
							{
								dungeonIntroOpenParam2 = dungeonIntroOpenParam;
								dungeonIntroPanel3 = dungeonIntroPanel;
								num2 = 5;
							}
							continue;
						}
						case 5:
							dungeonIntroPanel4 = dungeonIntroPanel3;
							obj = dungeonIntroOpenParam2.Context;
							goto IL_0165;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 4:
							dungeonIntroPanel4 = dungeonIntroPanel3;
							obj = null;
							goto IL_0165;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012d;
						case 3:
							{
								dungeonIntroPanel2._context = (DungeonFlowContext)context;
								flag = (byte)(1) != 0;
								break;
							}
							IL_012d:
							num2 = 1;
							continue;
							IL_0165:
							context = obj;
							dungeonIntroPanel2 = dungeonIntroPanel4;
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
		private struct <OnTeamCompleteAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonIntroPanel <>4__this;

			public List<IPCharacterData> team;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DungeonIntroPanel dungeonIntroPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ScenarioComponent scenarioComponent3 = default;
					List<IPCharacterData> list2 = default;
					ScenarioComponent scenarioComponent2 = default;
					ETTask eTTask = default;
					while (true)
					{
						ScenarioComponent scenarioComponent;
						List<IPCharacterData> list;
						switch (num2)
						{
						case 9:
							scenarioComponent3 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							scenarioComponent = scenarioComponent3;
							list = team;
							if (list == null)
							{
								list2 = list;
								scenarioComponent2 = scenarioComponent;
								num2 = 7;
								continue;
							}
							goto IL_02fc;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							scenarioComponent = scenarioComponent2;
							list = new List<IPCharacterData>();
							goto IL_02fc;
						case 8:
							((ScenarioComponent)(scenarioComponent2)).SetStartupIPCharacters((List<IPCharacterData>)(list2));
							dungeonIntroPanel._context.Data = DungeonPrepFlow.BuildDungeonPrepData((ScenarioComponent)(scenarioComponent3), (List<ReflectionBagData>)(dungeonIntroPanel._context.BagList));
							eTTask = ((ETTask)(DungeonPrepFlow.OpenPrep((DungeonFlowContext)(dungeonIntroPanel._context), (Item_PrgTabBase.ETabSeq)(ExprUtility.Multiply((-1691519837), (0))), (DungeonPrepNavMode)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0126;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 6);
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterCreatTeamPanel>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00d1;
						case 6:
							if (dungeonIntroPanel._context == null)
							{
								break;
							}
							num2 = 9;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0126;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
							num2 = 2;
							continue;
							IL_02fc:
							list2 = list;
							scenarioComponent2 = scenarioComponent;
							num2 = 8;
							continue;
							IL_0126:
							num2 = 4;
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

		private const string SfxEnter = "Play_ui_system_team_enter";

		private DungeonFlowContext _context;

		protected override void Initialize()
		{
			((Panel_Back)(((DungeonIntroPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnBackClick)));
			((Btn_Common_Big)(((DungeonIntroPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnStartTeamClick)));
			((Btn_Common_Big)(((DungeonIntroPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((ExprUtility.Multiply((1966246577), (1069259934))));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__3))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__4))]
		public unsafe ETTask<bool> OnOpen(DungeonIntroOpenParam param)
		{
			<OnOpen>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_team_enter"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
		}

		private void OnStartTeamClick()
		{
			DungeonNewbieGuide.FireComplete((string)("DungeonIntro_startBtn_click"));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterCreatTeamPanel, CharacterCreatTeamParam>((CharacterCreatTeamParam)(new CharacterCreatTeamParam
			{
				InitialTeam = null,
				OnComplete = OnTeamComplete,
				CloseAfterComplete = ((byte)(0) != 0)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void OnTeamComplete(List<IPCharacterData> team)
		{
			((ETTask)(((DungeonIntroPanel)(this)).OnTeamCompleteAsync((List<IPCharacterData>)(team)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnTeamCompleteAsync>d__8))]
		private unsafe ETTask OnTeamCompleteAsync(List<IPCharacterData> team)
		{
			<OnTeamCompleteAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.team = team;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBackClick()
		{
						goto __obf_state_691_default;
			__obf_state_691_default:
				if (_context != null)
				{
					goto __obf_state_691_3;
				}
				goto IL_0026;
			__obf_state_691_1:
				DungeonPrepFlow.ReturnToLobby();
				return;
			__obf_state_691_3:
				if (_context.ReturnToLobbyOnBack)
				{
					goto __obf_state_691_1;
				}
				goto IL_0026;
			__obf_state_691_0:
				{
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
			IL_0026:
				goto __obf_state_691_0;


		}
	}
}
