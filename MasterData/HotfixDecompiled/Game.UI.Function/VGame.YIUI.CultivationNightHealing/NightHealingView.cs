namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class NightHealingView : NightHealingViewBase
	{
		public enum BtnState
		{
			None,
			Expand,
			Confirm,
			Ready
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterStatusData, bool> <>9__60_0;

			internal bool <BuildPressureItemDataList>b__60_0(CultivationCharacterStatusData x)
			{
				return x.IsStatusVisible;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AsyncCellBoxAction>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private DungeonComponent <dungeon>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					NewbieGuideComponent newbieGuideComponent = default;
					ETTask<bool> eTTask = default;
					PanelMgr panelMgr3 = default;
					TeamSaveData teamSaveData3 = default;
					int num6 = default;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = default;
					PanelMgr panelMgr = default;
					TeamSaveData teamSaveData = default;
					int num3 = default;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
					int num4 = default;
					while (true)
					{
						PanelMgr panelMgr2;
						TeamSaveData teamSaveData2;
						int num5;
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2;
						int num7;
						switch (num2)
						{
						case 7:
						{
							string text = Lang.GetText((1420096), (((byte)(0))) != 0);
							int num9 = ExprUtility.Multiply((-1691519837), (0));
							int num10 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-636024523), (1045236717))));
							UIHelper.ShowTips((string)(text), (TipsMode)(num9), (num10));
							TraceRt.ViewExit();
							break;
						}
						default:
							newbieGuideComponent = ((Entity)(SceneUtil.FirstClientScene())).NewbieGuideComp();
							if (newbieGuideComponent != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f7;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							if (((NewbieGuideComponent)(newbieGuideComponent)).IsCellBoxEditLocked())
							{
								num2 = 7;
								continue;
							}
							goto IL_00f7;
						case 9:
							panelMgr2 = panelMgr3;
							teamSaveData2 = teamSaveData3;
							num5 = num6;
							teamExtraBuildData2 = teamExtraBuildData3;
							num7 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02ea;
						case 6:
						{
							((ETTask<bool>)(eTTask)).GetResult();
							bool flag = CultivationHudUnlockUtil.CanShowShop();
							PanelMgr panelMgr4 = YIUIFramework.Singleton<PanelMgr>.Inst;
							TeamSaveData teamSaveData4 = ((DungeonComponent)(<dungeon>5__2)).GetTeamSaveData((((byte)(1))) != 0);
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData4 = ((DungeonComponent)(<dungeon>5__2)).GetTeamExtraBuildData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (!flag)
							{
								teamExtraBuildData3 = teamExtraBuildData4;
								num6 = num8;
								teamSaveData3 = teamSaveData4;
								panelMgr3 = panelMgr4;
								num2 = 9;
							}
							else
							{
								teamExtraBuildData3 = teamExtraBuildData4;
								num6 = num8;
								teamSaveData3 = teamSaveData4;
								panelMgr3 = panelMgr4;
								num2 = 5;
							}
							continue;
						}
						case 5:
							panelMgr2 = panelMgr3;
							teamSaveData2 = teamSaveData3;
							num5 = num6;
							teamExtraBuildData2 = teamExtraBuildData3;
							num7 = 1;
							goto IL_02ea;
						case 8:
							<dungeon>5__2 = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							eTTask = ((ETTask<bool>)(((ReflectionCardShopComponent)(((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp())).RequestReflectionCardShopInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0168;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0168;
						case 1:
							{
								((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<BoardEditorPanelPanel, TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, string>((TeamSaveData)(teamSaveData), (num3), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (eBoardEditorOpenMode)(num4), (string)("NightHealingView"), (EWindowOpenOption)(0)))).Coroutine();
								break;
							}
							IL_0168:
							num2 = 6;
							continue;
							IL_02ea:
							num4 = num7;
							teamExtraBuildData = teamExtraBuildData2;
							num3 = num5;
							teamSaveData = teamSaveData2;
							panelMgr = panelMgr2;
							num2 = 1;
							continue;
							IL_00f7:
							num2 = 8;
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
					<dungeon>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dungeon>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickStatusCallback>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			public PressureValueAndStatusItem cur;

			public CultivationStatusBrief currentBriefNightHealing;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f7;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0103;
						default:
							if (((NightHealingView)(nightHealingView))._currentPressureValueAndStatusItem != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0103;
						case 1:
							eTTask = ((ETTask)(((PressureValueAndStatusItem)(((NightHealingView)(nightHealingView))._currentPressureValueAndStatusItem)).CloseDetails())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f7;
						case 2:
							{
								((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(nightHealingView)).u_ComClickableButton)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((NightHealingView)(nightHealingView))._currentPressureValueAndStatusItem = (PressureValueAndStatusItem)(cur);
								nightHealingView._currentBriefNightHealing = currentBriefNightHealing;
								break;
							}
							IL_00f7:
							num2 = 5;
							continue;
							IL_0103:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GoToBattle>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			public NightScheduleBattleData battleData;

			private CultivationScheduleComponent <scheduleComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 8, 
						2 => 7, 
						0 => 5, 
						_ => 6, 
					};
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0034;
						case 2:
							((ETTask)(eTTask2)).GetResult();
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							eTTask2 = ((ETTask)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStageAsync((cfg.Cultivation.EScheduleStageType)(90)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_036a;
						case 0:
						{
							((ETTask)(eTTask2)).GetResult();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_TriggerCultivationSignal evt_TriggerCultivationSignal = new Evt_TriggerCultivationSignal
							{
								signal = (AudioSignal)(100028)
							};
							TraceRt.ViewEnter((357982431));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_TriggerCultivationSignal));
							TraceRt.ViewExit();
							if (((CultivationComponent)(nightHealingView._cultivationComp)).GetScheduleStage() == (cfg.Cultivation.EScheduleStageType)90)
							{
								num2 = 9;
								break;
							}
							goto end_IL_0034;
						}
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 9:
							((CultivationScheduleComponent)(<scheduleComp>5__2)).SetNightBattleInstanceID((0));
							eTTask = ((ETTask<bool>)(((BaseView)(nightHealingView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_006c;
						case 8:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_036a;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							<scheduleComp>5__2 = ((CultivationComponent)(nightHealingView._cultivationComp)).ScheduleComp();
							((CultivationScheduleComponent)(<scheduleComp>5__2)).SetNightBattleInstanceID((battleData.InstanceID));
							eTTask2 = ((ETTask)(((BaseView)(nightHealingView)).CloseAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_0075;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							{
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_006c:
							num2 = 3;
							break;
							IL_0075:
							num2 = 2;
							break;
							IL_036a:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0034:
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
					<scheduleComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scheduleComp>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GoToEmotion>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightScheduleEmotionData emotionData;

			public NightHealingView <>4__this;

			private cfg.ip_character.IPCharacterEnum <characterIP>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 9, 
						2 => 14, 
						0 => 4, 
						3 => 8, 
						_ => 13, 
					};
					ETTask<bool> eTTask3 = default;
					ETTask eTTask2 = default;
					ETTask<(ECultivationStoryEndType, int)> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((ETTask<bool>)(eTTask3)).GetResult();
							break;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						default:
							<characterIP>5__2 = emotionData.CharacterIP;
							((CultivationScheduleComponent)(((CultivationComponent)(nightHealingView._cultivationComp)).ScheduleComp())).SetNightHealingCharacterIP((cfg.ip_character.IPCharacterEnum)((int)<characterIP>5__2));
							Log.LogInfo((string)("[Cultivation] 设置邀请角色为 {0}"), (cfg.ip_character.IPCharacterEnum)((int)<characterIP>5__2));
							eTTask2 = ((ETTask)(((BaseView)(nightHealingView)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_038b;
						case 10:
							eTTask3 = ((ETTask<bool>)(((BaseView)(nightHealingView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_03d5;
						case 8:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03d5;
						case 11:
							num = (<>1__state = 3);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 14:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009a;
						case 0:
							num2 = ((!((ETTask<bool>)(eTTask3)).GetResult()) ? 10 : 3);
							continue;
						case 9:
							eTTask = (ETTask<(ECultivationStoryEndType, int)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020a;
						case 2:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<(ECultivationStoryEndType, int)>)(CultivationStoryUtil.PlayNightInviteStory((cfg.ip_character.IPCharacterEnum)((int)<characterIP>5__2)))).GetAwaiter();
							if (!((ETTask<(ECultivationStoryEndType, int)>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_020a;
						case 12:
							((ETTask<(ECultivationStoryEndType, int)>)(eTTask)).GetResult();
							eTTask3 = ((ETTask<bool>)(((NightHealingView)(nightHealingView)).RequestNightHealingCharacter())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_009a;
						case 4:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_038b;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(ECultivationStoryEndType, int)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(90));
								break;
							}
							IL_020a:
							num2 = 12;
							continue;
							IL_038b:
							num2 = 2;
							continue;
							IL_009a:
							num2 = 0;
							continue;
							IL_03d5:
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GoToParty>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private CultivationScheduleComponent <scheduleComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 4, 
						2 => 7, 
						0 => 2, 
						_ => 6, 
					};
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0083;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f3;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (((CultivationComponent)(nightHealingView._cultivationComp)).GetScheduleStage() == (cfg.Cultivation.EScheduleStageType)90)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0034;
						default:
							<scheduleComp>5__2 = ((CultivationComponent)(nightHealingView._cultivationComp)).ScheduleComp();
							((CultivationScheduleComponent)(<scheduleComp>5__2)).SetNightMeetingFlag((((byte)(1))) != 0);
							eTTask = ((ETTask)(((BaseView)(nightHealingView)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0083;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0278;
						case 1:
							((CultivationScheduleComponent)(<scheduleComp>5__2)).SetNightMeetingFlag((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask2 = ((ETTask<bool>)(((BaseView)(nightHealingView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_0278;
						case 9:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto end_IL_0034;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								eTTask = ((ETTask)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStageAsync((cfg.Cultivation.EScheduleStageType)(90)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_01f3;
							}
							IL_0278:
							num2 = 9;
							break;
							IL_0083:
							num2 = 5;
							break;
							IL_01f3:
							num2 = 10;
							break;
						}
						continue;
						end_IL_0034:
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
					<scheduleComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scheduleComp>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseDetailsTipAction>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(nightHealingView)).u_ComClickableButton)).gameObject)).SetActive((((byte)(0))) != 0);
							eTTask = ((ETTask)(((PressureValueAndStatusItem)(((NightHealingView)(nightHealingView))._currentPressureValueAndStatusItem)).CloseDetails())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							if (((NightHealingView)(nightHealingView))._currentPressureValueAndStatusItem != null)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						}
						num2 = 2;
						continue;
						end_IL_0037:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NightHealingView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0077;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0077;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((NightHealingView)(nightHealingView)).UpdateGradeItem();
								((NightHealingView)(nightHealingView)).RefreshHudUnlock();
								((NightHealingView)(nightHealingView)).BuildTopOptionList();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0077:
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
		private struct <PlayChatArrangementStandbyStory>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(CultivationStoryUtil.PlayChatArrangementStandbyStory((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((NightHealingView)(nightHealingView)).RefreshPressureItemsAsync())).Coroutine();
								break;
							}
							IL_004d:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayChatArrangementStandbyStoryWithCallback>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public System.Action completeCallback;

			public NightHealingView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 4);
					System.Action action = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							System.Action action2 = completeCallback;
							if (action2 == null)
							{
								action = action2;
								num2 = 2;
							}
							else
							{
								action = action2;
								num2 = 1;
							}
							continue;
						}
						case 3:
							eTTask = ((ETTask)(((NightHealingView)(nightHealingView)).PlayChatArrangementStandbyStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e2;
						case 2:
							num2 = 3;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e2;
						case 1:
							action();
							goto case 2;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e2:
							num2 = 5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCloseAnimation>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((UIBase)(((NightHealingViewBase)(nightHealingView)).u_UIItem_TeamInfoBoard)).SetActive((((byte)(0))) != 0);
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((Animator)(((NightHealingViewBase)(nightHealingView)).u_ComNightHealingViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0));
								list.Add(((CultivationHeaderComp)(((NightHealingViewBase)(nightHealingView)).u_UICultivationHeaderComp)).HideHeader((((byte)(1))) != 0));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_014a;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_014a;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_014a:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0204;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0204:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOpenAnimation>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					HeaderCultivationViewData headerCultivationViewData = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((NightHealingView)(nightHealingView)).RefreshHudUnlock();
						((UIBase)(((NightHealingViewBase)(nightHealingView)).u_UIItem_TeamInfoBoard)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						headerCultivationViewData = CultivationViewUtil.ConstructHeaderViewDataForNightPanel();
						headerCultivationViewData.ShowHomeButton = (CultivationHudUnlockUtil.IsNewbieFirstScript() ? 1 : 0) == 0;
						headerCultivationViewData.ShowBackButton = (byte)(0) != 0;
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ff;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((Animator)(((NightHealingViewBase)(nightHealingView)).u_ComNightHealingViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								list.Add(((CultivationHeaderComp)(((NightHealingViewBase)(nightHealingView)).u_UICultivationHeaderComp)).ShowHeader((HeaderCultivationViewData)(headerCultivationViewData)));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00ff;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00ff:
								num2 = 0;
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
									goto IL_028a;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_028a:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySubEmotionsHideAnim>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private int <version>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (nightHealingView._subEmotionAnimationVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
						nightHealingView._subAnimCancellationToken = new ETCancellationToken();
						<__taskList>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 10 : 8);
						ETTask eTTask = default;
						int num3 = default;
						Item_SubEmotionOption item_SubEmotionOption = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ea;
							case 9:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_02ea;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								num3 = ExprUtility.Add((num3), (1));
								break;
							case 4:
								if ((UnityEngine.Object)(((NightHealingViewBase)(nightHealingView)).u_ComSubEmotionOptionsRectTransform) != (UnityEngine.Object)(null))
								{
									num2 = 1;
									continue;
								}
								goto end_IL_00a5;
							case 6:
								((ETTask)(eTTask)).GetResult();
								if (<version>5__2 == nightHealingView._subEmotionAnimationVersion)
								{
									num2 = 4;
									continue;
								}
								goto end_IL_00a5;
							default:
								num3 = ((YIUILoopScroll<NightScheduleEmotionData, Item_SubEmotionOption>)(nightHealingView._subEmotionOptionLoopScroll)).ItemStart;
								break;
							case 2:
								num2 = ((num3 < ((YIUILoopScroll<NightScheduleEmotionData, Item_SubEmotionOption>)(nightHealingView._subEmotionOptionLoopScroll)).ItemEnd) ? 3 : 9);
								continue;
							case 7:
								list.Add(((Item_SubEmotionOption)(item_SubEmotionOption)).PlayHideAnimation((ETCancellationToken)(nightHealingView._subAnimCancellationToken)));
								goto IL_018f;
							case 3:
								item_SubEmotionOption = ((YIUILoopScroll<NightScheduleEmotionData, Item_SubEmotionOption>)(nightHealingView._subEmotionOptionLoopScroll)).GetItemByIndex((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								if (item_SubEmotionOption != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_018f;
							case 1:
								{
									((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(nightHealingView)).u_ComSubEmotionOptionsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									goto end_IL_00a5;
								}
								IL_018f:
								num2 = 0;
								continue;
								IL_02ea:
								num2 = 6;
								continue;
							}
							num2 = 2;
							continue;
							end_IL_00a5:
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<__taskList>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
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
					<__taskList>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__3 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySubNightBattleHideAnim>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private int <version>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = (nightHealingView._subBattleAnimationVersion += 1);
						nightHealingView._subAnimCancellationToken = new ETCancellationToken();
						<__taskList>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						Item_SubNightBattleOption item_SubNightBattleOption = default;
						int num3 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								item_SubNightBattleOption = ((YIUILoopScroll<NightScheduleBattleData, Item_SubNightBattleOption>)(nightHealingView._subNightBattleOptionLoopScroll)).GetItemByIndex((num3), (((byte)(0))) != 0);
								if (item_SubNightBattleOption != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_012a;
							case 5:
								list.Add(((Item_SubNightBattleOption)(item_SubNightBattleOption)).PlayHideAnimation((ETCancellationToken)(nightHealingView._subAnimCancellationToken)));
								goto IL_012a;
							case 10:
								num2 = ((num3 >= ((YIUILoopScroll<NightScheduleBattleData, Item_SubNightBattleOption>)(nightHealingView._subNightBattleOptionLoopScroll)).ItemEnd) ? 9 : 8);
								continue;
							case 3:
								((ETTask)(eTTask)).GetResult();
								if (<version>5__2 == nightHealingView._subBattleAnimationVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							case 6:
								num3 += 1;
								goto IL_0198;
							default:
								num3 = ((YIUILoopScroll<NightScheduleBattleData, Item_SubNightBattleOption>)(nightHealingView._subNightBattleOptionLoopScroll)).ItemStart;
								goto IL_0198;
							case 4:
								((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(nightHealingView)).u_ComSubBattleOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							case 7:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_00fc;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00fc;
							case 0:
								{
									if ((UnityEngine.Object)(((NightHealingViewBase)(nightHealingView)).u_ComSubBattleOptionsRectTransform) != (UnityEngine.Object)(null))
									{
										num2 = 4;
										continue;
									}
									break;
								}
								IL_012a:
								num2 = 6;
								continue;
								IL_00fc:
								num2 = 3;
								continue;
								IL_0198:
								num2 = 10;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<__taskList>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__taskList>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__3 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTopHideAnim>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						nightHealingView._topToken = (byte)(1) != 0;
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 9);
						Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = default;
						int num3 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 7:
								item_NightScheduleTopOptionGroup = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).GetItemByIndex((num3), (((byte)(1))) != 0);
								if (item_NightScheduleTopOptionGroup != null)
								{
									num2 = 4;
									continue;
								}
								break;
							case 8:
								((ETTask)(eTTask)).GetResult();
								if (nightHealingView._topToken)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0081;
							case 6:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_012c;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0249;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0249;
							case 3:
								num2 = ((num3 >= ((Transform)(((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).Content)).childCount) ? 0 : 7);
								continue;
							case 2:
								((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(nightHealingView)).u_ComTopOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								goto end_IL_0081;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_012c;
							case 4:
								{
									list.Add(((Item_NightScheduleTopOptionGroup)(item_NightScheduleTopOptionGroup)).PlayHideAnimation());
									break;
								}
								IL_012c:
								num2 = 3;
								continue;
								IL_0249:
								num2 = 8;
								continue;
							}
							num2 = 6;
							continue;
							end_IL_0081:
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayTopShowAnim>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private List<ETTask> <taskList>5__3;

			private object <>u__1;

			private int <j>5__4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					ETTask eTTask = default;
					int num3 = default;
					Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask)(((NightHealingView)(nightHealingView)).WaitTopOptionsMatchCompleted())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_006b;
						case 4:
							<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out <taskList>5__3);
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 7:
							num3 += 1;
							goto IL_007d;
						case 0:
							num2 = ((num3 < ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).ItemEnd) ? 8 : 4);
							continue;
						case 9:
							((ETTask)(eTTask)).GetResult();
							nightHealingView._topToken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(nightHealingView)).u_ComTopOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							num3 = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).ItemStart;
							goto IL_007d;
						case 3:
							((Item_NightScheduleTopOptionGroup)(item_NightScheduleTopOptionGroup)).PrepareShowAnimation();
							goto IL_01b6;
						case 8:
							item_NightScheduleTopOptionGroup = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).GetItemByIndex((num3), (((byte)(1))) != 0);
							if (item_NightScheduleTopOptionGroup != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_01b6;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								if ((uint)(num - (1)) > (uint)(1))
								{
									num2 = 6;
									continue;
								}
								break;
							}
							IL_01b6:
							num2 = 7;
							continue;
							IL_006b:
							num2 = 9;
							continue;
							IL_007d:
							num2 = 0;
							continue;
						}
						break;
					}
					try
					{
						num2 = 9;
						Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup2 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_02f0;
							case 8:
								item_NightScheduleTopOptionGroup2 = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).GetItemByIndex((<j>5__4), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								if (item_NightScheduleTopOptionGroup2 != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_03ed;
							case 3:
								num2 = ((num == 2) ? 13 : 12);
								continue;
							case 10:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 13:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03e1;
							case 4:
								<taskList>5__3.Add(((Item_NightScheduleTopOptionGroup)(item_NightScheduleTopOptionGroup2)).PlayShowAnimation());
								goto IL_03ed;
							case 6:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								num2 = ((<j>5__4 >= ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).ItemStart) ? 8 : 11);
								continue;
							default:
								num2 = ((num != (1)) ? 3 : 7);
								continue;
							case 11:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(<taskList>5__3)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_03e1;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02f0;
							case 0:
							{
								((ETTask)(eTTask)).GetResult();
								int num4 = <j>5__4;
								<j>5__4 = ExprUtility.Subtract((num4), (1));
								goto IL_0512;
							}
							case 12:
								<j>5__4 = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).ItemEnd - (1);
								goto IL_0512;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0512:
								num2 = 2;
								continue;
								IL_03ed:
								num2 = 1;
								continue;
								IL_02f0:
								num2 = 0;
								continue;
								IL_03e1:
								num2 = 5;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_056a;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_056a:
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
					<__taskList>5__2 = default;
					<taskList>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
				<taskList>5__3 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshPressureItemsAsync>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private List<PressureValueAndStatusItemData> <dataList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if ((UnityEngine.Object)(nightHealingView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 2:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016e;
						default:
							<dataList>5__2 = ((NightHealingView)(nightHealingView)).BuildPressureItemDataList();
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<PressureValueAndStatusItemData>)(<dataList>5__2), (PooledUIElementCollection<PressureValueAndStatusItem>)(nightHealingView._pressureItems), (Action<PressureValueAndStatusItemData, PressureValueAndStatusItem, int>)(new Action<PressureValueAndStatusItemData, PressureValueAndStatusItem, int>(nightHealingView.SetPressureItemData)), (RectTransform)(((NightHealingViewBase)(nightHealingView)).u_ComNode_pressureValueRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_016e;
						case 3:
							{
								((NightHealingView)(nightHealingView)).RefreshPressureItemsData((List<PressureValueAndStatusItemData>)(<dataList>5__2));
								break;
							}
							IL_016e:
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
					<dataList>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dataList>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestNightHealingCharacter>d__66 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NightHealingView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask<bool> eTTask = default;
					CultivationComponent cultivationComponent = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivateSetNightHealingCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0101;
						case 6:
							num4 = num3;
							((NightHealingView)(nightHealingView)).CancelNightHealingCharacter();
							goto IL_01bd;
						case 1:
							num4 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0);
							if (num4 == 0)
							{
								num3 = num4;
								num2 = 6;
								continue;
							}
							goto IL_01bd;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0101;
						default:
							cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							iPCharacterEnum = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetNightHealingCharacterIP();
							num2 = ((iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None) ? 3 : 2);
							continue;
						case 2:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_0101:
							num2 = 1;
							continue;
							IL_01bd:
							num3 = num4;
							num2 = 7;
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
		private struct <ShowPreBattle>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PreBattleViewComponent)(((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<PreBattleViewComponent>())).OpenCultivation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0087;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0087:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitTopOptionsMatchCompleted>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightHealingView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightHealingView nightHealingView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 8 : 1);
						ETTask eTTask = default;
						Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								list.Add(((Item_NightScheduleTopOptionGroup)(item_NightScheduleTopOptionGroup)).WaitMatchCompleted());
								goto IL_014b;
							case 2:
								num3 += 1;
								goto IL_00e5;
							case 7:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00a0;
							default:
								num3 = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).ItemStart;
								goto IL_00e5;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a0;
							case 4:
								num2 = ((num3 >= ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).ItemEnd) ? 7 : 6);
								continue;
							case 6:
								item_NightScheduleTopOptionGroup = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(nightHealingView._topOptionLoopScroll)).GetItemByIndex((num3), (((byte)(1))) != 0);
								if (item_NightScheduleTopOptionGroup != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_014b;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00e5:
								num2 = 4;
								continue;
								IL_014b:
								num2 = 2;
								continue;
								IL_00a0:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_024c;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_024c:
							num2 = 1;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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

		private PooledUIElementCollection<PressureValueAndStatusItem> _pressureItems;

		private List<UIDataValueFloat> _pressureOffset;

		private List<UIDataValueFloat> _pressureOffsetX;

		private CultivationComponent _cultivationComp;

		private CultivationStatusBrief _currentBriefNightHealing;

		private int _nightPhoneStoryId;

		private YIUI_PhoneComponent phoneComp;

		private readonly int LimitInviteTextID = 300620;

		private readonly int AlreadyInviteTextID = 300621;

		private readonly int FinishedEmojiTextID = 0xF163721 ^ 252879215;

		private CultivationScheduleComponent _scheduleComp;

		private List<List<INightScheduleDetailData>> _topOptionList = new List<List<INightScheduleDetailData>>();

		private YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup> _topOptionLoopScroll;

		private const int UnSelectTopFlag = -1;

		private int selectTopOption = -1;

		private bool cellBoxUnlockEffectPlayed;

		private bool _topToken;

		private ETCancellationToken _subAnimCancellationToken;

		private int _subEmotionAnimationVersion;

		private int _subBattleAnimationVersion;

		private BtnState _btnState;

		private YIUILoopScroll<NightScheduleEmotionData, Item_SubEmotionOption> _subEmotionOptionLoopScroll;

		private List<NightScheduleEmotionData> _emotionList = new List<NightScheduleEmotionData>();

		private YIUILoopScroll<NightScheduleBattleData, Item_SubNightBattleOption> _subNightBattleOptionLoopScroll;

		private List<NightScheduleBattleData> _nightBattles;

		public PressureValueAndStatusItem _currentPressureValueAndStatusItem { get; private set; }

		public BtnState btnState
		{
			get
			{
				return _btnState;
			}
			set
			{
				_btnState = value;
				((NightHealingView)(this)).UpdateBtnState();
			}
		}

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((UnityEngine.Events.UnityEvent)(((Button)(((NightHealingViewBase)(this)).u_ComCloseSubPopUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnCloseSubPopClick)));
			((ClickEventPenetration)(((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration)).SetEventPenetration((((byte)(1))) != 0);
			((ClickEventPenetration)(((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration)).SetPenetrationLayer((1));
			_pressureItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<PressureValueAndStatusItem>((UIBase)(this));
			_pressureOffset = new List<UIDataValueFloat>
			{
				((NightHealingViewBase)(this)).u_DataPressureOffset1,
				((NightHealingViewBase)(this)).u_DataPressureOffset2,
				((NightHealingViewBase)(this)).u_DataPressureOffset3,
				((NightHealingViewBase)(this)).u_DataPressureOffset4
			};
			_pressureOffsetX = new List<UIDataValueFloat>
			{
				((NightHealingViewBase)(this)).u_DataPressureOffsetX1,
				((NightHealingViewBase)(this)).u_DataPressureOffsetX2,
				((NightHealingViewBase)(this)).u_DataPressureOffsetX3,
				((NightHealingViewBase)(this)).u_DataPressureOffsetX4
			};
			((Item_NightScheduleTopOption)(((NightHealingViewBase)(this)).u_UIItem_NightScheduleTopOption)).SetSpecialCallback((System.Action)((System.Action)(() =>
			{
				((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSelectOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((ETTask)(((NightHealingView)(this)).PlayTopShowAnim())).Coroutine();
				((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(2);
			})));
			((TMP_Text)(((NightHealingViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300636), (((byte)(0))) != 0));
			_cultivationComp = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			_scheduleComp = ((CultivationComponent)(_cultivationComp)).ScheduleComp();
			phoneComp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
			((BindableProperty<bool>)(phoneComp.HasRedPoint)).RegisterWithInitValue((Action<bool>)(new Action<bool>(OnPhoneRedPointChange)));
			((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickBtn)));
			((Btn_Common_BigBase)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).ApplyStateWithNumber((Btn_Common_BigBase.EWithNumber)(0));
			((ETTask)(((NightHealingView)(this)).RefreshPressureItemsAsync())).Coroutine();
			((NightHealingView)(this)).SetClickableBtn((((byte)(0))) != 0);
			((NightHealingView)(this)).InitLoopScroll();
			((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnNewbieGuideNotifyFinish)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnNewbieGuideFlowStart)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AfterCloseBoardEditor>)(new Action<Evt_AfterCloseBoardEditor>(OnAfterCloseBoardEditor)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AfterCloseStoreUpgrade>)(new Action<Evt_AfterCloseStoreUpgrade>(OnAfterCloseStoreUpgrade)), (((byte)(0))) != 0);
		}

		private void OnPhoneRedPointChange(bool isOn)
		{
			int num;
			if (isOn)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_receive_outside), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					break;
				default:
					if (!phoneComp.IsOpen)
					{
						goto IL_0079;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComImgPhoneRedPointImage)).gameObject)).SetActive(((isOn ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
				IL_0079:
				num = 0;
			}
			goto IL_0069;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((NightHealingView)(this)).RefreshSubOptionsCloseBoard();
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationRatingChanged>)(new Action<Evt_CultivationRatingChanged>(OnRatingChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCharacterAttributesChangedRefreshCellboxTip)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CellboxCellUnlocked>)(new Action<Evt_CellboxCellUnlocked>(OnCellboxCellUnlocked)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterStatusesChanged>)(new Action<Evt_CultivationCharacterStatusesChanged>(OnCharacterStatusChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNightArrangementProtocolGuideFinished)), (((byte)(0))) != 0);
			((NightHealingView)(this)).UpdateCellboxClickTip();
		}

		private void Update()
		{
			((NightHealingView)(this)).RefreshPressureUIPosition();
		}

		protected override void OnDisable()
		{
			((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationRatingChanged>)(new Action<Evt_CultivationRatingChanged>(OnRatingChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCharacterAttributesChangedRefreshCellboxTip)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CellboxCellUnlocked>)(new Action<Evt_CellboxCellUnlocked>(OnCellboxCellUnlocked)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterStatusesChanged>)(new Action<Evt_CultivationCharacterStatusesChanged>(OnCharacterStatusChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNightArrangementProtocolGuideFinished)));
		}

		protected override void OnDestroy()
		{
						goto __obf_state_771_default;
			__obf_state_771_default:
				if (phoneComp != null)
				{
					goto __obf_state_771_1;
				}
				goto IL_0024;
			__obf_state_771_1:
				((BindableProperty<bool>)(phoneComp.HasRedPoint)).UnRegister((Action<bool>)(new Action<bool>(OnPhoneRedPointChange)));
				goto IL_0024;
			__obf_state_771_0:
				{
					((UnityEngine.Events.UnityEvent)(((Button)(((NightHealingViewBase)(this)).u_ComCloseSubPopUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnCloseSubPopClick)));
					((ClickEventPenetration)(((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration)).ClearBlockRoots();
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickBtn)));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnNewbieGuideNotifyFinish)));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnNewbieGuideFlowStart)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AfterCloseBoardEditor>)(new Action<Evt_AfterCloseBoardEditor>(OnAfterCloseBoardEditor)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AfterCloseStoreUpgrade>)(new Action<Evt_AfterCloseStoreUpgrade>(OnAfterCloseStoreUpgrade)));
					return;
				}
			IL_0024:
				goto __obf_state_771_0;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__27))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshHudUnlock()
		{
			int num = 2;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 0:
					gameObject2 = gameObject3;
					num3 = (cellBoxUnlockEffectPlayed ? 1 : 0);
					goto IL_007d;
				case 1:
					gameObject2 = gameObject3;
					num3 = 1;
					goto IL_007d;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComBtn_PrepareUIButton)).gameObject)).SetActive(((CultivationHudUnlockUtil.IsPrepareUnlocked() ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComBtn_PhoneUIButton)).gameObject)).SetActive(((CultivationHudUnlockUtil.IsPhoneUnlocked() ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_TeamInfoBoardBase)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).u_ComLeagueRatingUIButton)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_TeamInfoBoardBase)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).u_ComTeamBoardUIButton)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((NightHealingView)(this)).UpdateCellboxClickTip();
						return;
					}
					IL_007d:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					continue;
				}
				flag = CultivationHudUnlockUtil.IsNewbieFirstScript();
				GameObject gameObject4 = ((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComBtn_CellboxRectTransform)).gameObject;
				if (!CultivationHudUnlockUtil.IsCellBoxUnlocked())
				{
					gameObject3 = gameObject4;
					num = 0;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 1;
				}
			}
		}

		protected override void OnEventExperienceAction()
		{
		}

		protected override void OnEventPrepareAction()
		{
			((ETTask)(((NightHealingView)(this)).ShowPreBattle())).Coroutine();
		}

		protected override void OnEventPhoneAction()
		{
			PhoneOpenHelper.OpenPhone();
		}

		[AsyncStateMachine(typeof(<OnEventCloseDetailsTipAction>d__32))]
		protected unsafe override ETTask OnEventCloseDetailsTipAction()
		{
			<OnEventCloseDetailsTipAction>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCellboxAction()
		{
			((ETTask)(((NightHealingView)(this)).AsyncCellBoxAction())).Coroutine();
		}

		[AsyncStateMachine(typeof(<AsyncCellBoxAction>d__34))]
		protected unsafe ETTask AsyncCellBoxAction()
		{
			<AsyncCellBoxAction>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitTopOptionsMatchCompleted>d__35))]
		private unsafe ETTask WaitTopOptionsMatchCompleted()
		{
			<WaitTopOptionsMatchCompleted>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayTopShowAnim>d__37))]
		private unsafe ETTask PlayTopShowAnim()
		{
			<PlayTopShowAnim>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayTopHideAnim>d__38))]
		private unsafe ETTask PlayTopHideAnim()
		{
			<PlayTopHideAnim>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitLoopScroll()
		{
			_topOptionLoopScroll = new YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>(((NightHealingViewBase)(this)).u_ComTopOptionsLoopVerticalScrollRect, TopOptionRender);
			_subEmotionOptionLoopScroll = new YIUILoopScroll<NightScheduleEmotionData, Item_SubEmotionOption>(((NightHealingViewBase)(this)).u_ComSubEmotionOptionsLoopVerticalScrollRect, SubEmotionOptionRender);
			_subNightBattleOptionLoopScroll = new YIUILoopScroll<NightScheduleBattleData, Item_SubNightBattleOption>(((NightHealingViewBase)(this)).u_ComSubBattleOptionsLoopVerticalScrollRect, SubNightBattleOptionRender);
			((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSelectOptionsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void BuildTopOptionList()
		{
			int num = 1;
			List<INightScheduleDetailData> list = default;
			INightScheduleDetailData nightScheduleDetailData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_scheduleComp.NightSchedules == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					_topOptionList.Clear();
					if (_scheduleComp != null)
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					IEnumerator enumerator = Enum.GetValues(typeof(ENightScheduleCategory)).GetEnumerator();
					try
					{
						while (true)
						{
							IL_01c4:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_0198;
									}
									switch (0)
									{
									}
									ENightScheduleCategory eNightScheduleCategory = (ENightScheduleCategory)enumerator.Current;
									list = null;
									IEnumerator enumerator2 = Enum.GetValues(typeof(ENightScheduleType)).GetEnumerator();
									try
									{
										while (true)
										{
											IL_00ed:
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 2:
													if (((INightScheduleDetailData)(nightScheduleDetailData)).ScheduleCategory == eNightScheduleCategory)
													{
														if (list == null)
														{
															list = new List<INightScheduleDetailData>();
														}
														num = 0;
														continue;
													}
													break;
												case 0:
													list.Add(nightScheduleDetailData);
													break;
												default:
												{
													ENightScheduleType eNightScheduleType = (ENightScheduleType)enumerator2.Current;
													nightScheduleDetailData = ((NightHealingView)(this)).GetScheduleData((ENightScheduleType)((int)eNightScheduleType));
													if (nightScheduleDetailData != null)
													{
														num = 2;
														continue;
													}
													break;
												}
												case 3:
													if (enumerator2.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_00c2;
												}
												goto IL_00ed;
												continue;
												end_IL_00c2:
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
											if (enumerator2 is IDisposable disposable)
											{
												disposable.Dispose();
											}
											break;
										}
									}
									if (list != null)
									{
										goto IL_01bb;
									}
									break;
								}
								default:
									_topOptionList.Add(list);
									break;
								}
								goto IL_01c4;
								IL_01bb:
								num = 1;
								continue;
								end_IL_0198:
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
							if (enumerator is IDisposable disposable2)
							{
								disposable2.Dispose();
							}
							break;
						}
					}
					switch (0)
					{
					}
					GameObject gameObject = ((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComTopOptionsRectTransform)).gameObject;
					bool flag = ((GameObject)(gameObject)).activeSelf;
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(_topOptionLoopScroll)).SetDataRefresh((IList<List<INightScheduleDetailData>>)(_topOptionList));
					CultivationViewUtil.AdaptTopOptionsContent((List<List<INightScheduleDetailData>>)(_topOptionList), (RectTransform)(((NightHealingViewBase)(this)).u_ComTopOptionsRectTransform), (RectTransform)(((NightHealingViewBase)(this)).u_ComContentRectTransform), (ContentSizeFitter)(((NightHealingViewBase)(this)).u_ComContentContentSizeFitter), (1913848805));
					((GameObject)(gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
			}
		}

		private INightScheduleDetailData GetScheduleData(ENightScheduleType scheduleType)
		{
			int num = 5;
			List<NightSchedulePartyData> list2 = default;
			List<NightScheduleBattleData> list = default;
			List<NightScheduleEmotionData> list3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list2 = new List<NightSchedulePartyData>();
					((CultivationScheduleComponent)(_scheduleComp)).GetNightArrangeList((List<NightSchedulePartyData>)(list2), (Func<NightSchedulePartyData, bool>)(null));
					if (list2.Count <= 0)
					{
						return null;
					}
					num = 6;
					continue;
				case 6:
					return list2[0];
				case 4:
					return list[0];
				case 1:
					return list3[0];
				case 0:
					list3 = new List<NightScheduleEmotionData>();
					((CultivationScheduleComponent)(_scheduleComp)).GetNightArrangeList((List<NightScheduleEmotionData>)(list3), (Func<NightScheduleEmotionData, bool>)(null));
					if (list3.Count <= 0)
					{
						return null;
					}
					num = 1;
					continue;
				case 3:
					list = new List<NightScheduleBattleData>();
					((CultivationScheduleComponent)(_scheduleComp)).GetNightArrangeList((List<NightScheduleBattleData>)(list), (Func<NightScheduleBattleData, bool>)(null));
					if (list.Count > 0)
					{
						num = 4;
						continue;
					}
					return null;
				}
				switch (scheduleType - (1))
				{
				case ENightScheduleType.None:
					num = 0;
					break;
				case ENightScheduleType.Emotion:
					num = 3;
					break;
				case ENightScheduleType.NightBattle:
					num = 2;
					break;
				default:
					return null;
				}
			}
		}

		private void TopOptionRender(int arg, List<INightScheduleDetailData> data, Item_NightScheduleTopOptionGroup item, bool arg2)
		{
			((Item_NightScheduleTopOptionGroup)(item)).Update((List<INightScheduleDetailData>)(data), (Action<INightScheduleDetailData, RectTransform>)(new Action<INightScheduleDetailData, RectTransform>(OnClickTopOption)), (System.Action)(new System.Action(RefreshSubOptionsBlockRoots)));
		}

		private void OnClickTopOption(INightScheduleDetailData data, RectTransform rect)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					selectTopOption = -1;
					goto IL_0033;
				case 4:
					selectTopOption = (int)((INightScheduleDetailData)(data)).ScheduleType;
					((NightHealingView)(this)).RefreshSubOptionsLoop((INightScheduleDetailData)(data), (RectTransform)(rect));
					goto IL_0033;
				case 3:
					selectTopOption = (int)((INightScheduleDetailData)(data)).ScheduleType;
					((NightHealingView)(this)).RefreshSubOptionsLoop((INightScheduleDetailData)(data), (RectTransform)(rect));
					goto IL_0033;
				default:
					((NightHealingView)(this)).HideSubOptionsLoop();
					num = ((selectTopOption == -1) ? 3 : 1);
					break;
				case 1:
					num = ((((INightScheduleDetailData)(data)).ScheduleType != (ENightScheduleType)selectTopOption) ? 4 : 5);
					break;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_NightScheduleTopOptionChange
						{
							TopOption = selectTopOption
						}));
						return;
					}
					IL_0033:
					num = 2;
					break;
				}
			}
		}

		private void RefreshSubOptionsLoop(INightScheduleDetailData data, RectTransform target)
		{
			int num = 0;
			ENightScheduleType eNightScheduleType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (eNightScheduleType == (ENightScheduleType)2)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					((NightHealingView)(this)).RefreshSubEmotionOptions((RectTransform)(target));
					return;
				case 2:
					((NightHealingView)(this)).RefreshSubNightBattleOptions((RectTransform)(target));
					return;
				default:
					eNightScheduleType = ((INightScheduleDetailData)(data)).ScheduleType;
					num = ((eNightScheduleType == (ENightScheduleType)(1)) ? 1 : 3);
					break;
				}
			}
		}

		private unsafe void AdjustSubOptionsLoop(UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect scroll, RectTransform target)
		{
			RectTransform rectTransform = default;
						goto __obf_state_772_default;
			__obf_state_772_default:
				rectTransform = ((UnityEngine.Component)(scroll)).transform as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_772_1;
			__obf_state_772_2:
				{
					Vector2 vector = (Vector2)(((Transform)(((Transform)(rectTransform)).parent)).InverseTransformPoint((((Transform)(target)).position)));
					((Transform)(rectTransform)).localPosition = (new Vector3(((Transform)(rectTransform)).localPosition.x, vector.y, 1913848805));
					goto IL_0020;
				}
			__obf_state_772_1:
				{
					float num2 = -1047749749;
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).content));
					Rect rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).content)).rect;
					float y = Mathf.Min((((Rect*)((nint)(&rect)))->height), (num2));
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(((RectTransform)(rectTransform)).sizeDelta.x, y));
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						goto __obf_state_772_2;
					}
					goto IL_0020;
				}
			__obf_state_772_3:
				{
					((NightHealingView)(this)).ClampSubOptionsToScreen((RectTransform)(rectTransform));
					return;
				}
			IL_0020:
				goto __obf_state_772_3;


		}

		private void ClampSubOptionsToScreen(RectTransform scrollRect)
		{
			RectTransform rectTransform = default;
						goto __obf_state_773_default;
			__obf_state_773_2:
				rectTransform = ((NightHealingViewBase)(this)).u_UIBtn_Common_Big.OwnerRectTransform;
				goto IL_002a;
			__obf_state_773_default:
				rectTransform = null;
				if (((NightHealingViewBase)(this)).u_UIBtn_Common_Big != null)
				{
					goto __obf_state_773_2;
				}
				goto IL_002a;
			__obf_state_773_0:
				{
					CultivationViewUtil.ClampVerticalToScreen((RectTransform)(scrollRect), (Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera), (RectTransform)(rectTransform));
					return;
				}
			IL_002a:
				goto __obf_state_773_0;


		}

		private void OnCloseSubPopClick()
		{
			((NightHealingView)(this)).RefreshSubOptionsBlockRoots();
			((NightHealingView)(this)).RestTopOptionSelect();
			((NightHealingView)(this)).HideSubOptionsLoop();
		}

		private void RefreshSubOptionsBlockRoots()
		{
			Item_NightScheduleTopOptionGroup item_NightScheduleTopOptionGroup = default;
			int num2 = default;
						goto __obf_state_774_default;
			__obf_state_774_4:
				if ((UnityEngine.Object)(((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_774_0;
			__obf_state_774_2:
				item_NightScheduleTopOptionGroup = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(_topOptionLoopScroll)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (item_NightScheduleTopOptionGroup != null)
				{
					goto __obf_state_774_1;
				}
				goto IL_007b;
			__obf_state_774_0:
				((ClickEventPenetration)(((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration)).ClearBlockRoots();
				num2 = ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(_topOptionLoopScroll)).ItemStart;
				goto IL_00d8;
			__obf_state_774_1:
				((Item_NightScheduleTopOptionGroup)(item_NightScheduleTopOptionGroup)).AddTopOptionBlockRoots((ClickEventPenetration)(((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration));
				goto IL_007b;
			__obf_state_774_default:
				if (_topOptionLoopScroll == null)
				{
					return;
				}
				goto __obf_state_774_4;
			__obf_state_774_6:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00d8;
			__obf_state_774_5:
				{
					if (num2 < ((YIUILoopScroll<List<INightScheduleDetailData>, Item_NightScheduleTopOptionGroup>)(_topOptionLoopScroll)).ItemEnd)
					{
						goto __obf_state_774_2;
					}
					return;
				}
			IL_007b:
				goto __obf_state_774_6;
			IL_00d8:
				goto __obf_state_774_5;


		}

		private void RefreshSubOptionsCloseBoard()
		{
			int num = 2;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = 0;
					goto IL_012c;
				case 1:
					flag = (byte)num2 != 0;
					if (flag)
					{
						num = 8;
						break;
					}
					goto IL_0095;
				case 7:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012c;
				case 4:
					num3 = (((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSubBattleOptionsRectTransform)).gameObject)).activeInHierarchy ? 1 : 0);
					goto IL_012c;
				case 0:
					if (((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSubEmotionOptionsRectTransform)).gameObject)).activeInHierarchy)
					{
						num = 7;
						break;
					}
					goto IL_00fc;
				default:
					if (selectTopOption == (1))
					{
						num = 0;
						break;
					}
					goto IL_00fc;
				case 5:
					num = ((selectTopOption == 2) ? 4 : 3);
					break;
				case 8:
					((NightHealingView)(this)).RefreshSubOptionsBlockRoots();
					goto IL_0095;
				case 6:
					{
						((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_012c:
					num2 = num3;
					num = 1;
					break;
					IL_0095:
					num = 6;
					break;
					IL_00fc:
					num = 5;
					break;
				}
			}
		}

		private void HideSubOptionsLoop()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((NightHealingView)(this)).PlaySubNightBattleHideAnim())).Coroutine();
					return;
				case 3:
					if (((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSubBattleOptionsRectTransform)).gameObject)).activeInHierarchy)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((ETTask)(((NightHealingView)(this)).PlaySubEmotionsHideAnim())).Coroutine();
					break;
				default:
					((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComCloseSubPopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if (((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSubEmotionOptionsRectTransform)).gameObject)).activeInHierarchy)
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		private void PlaySubEmotionsShowAnim()
		{
			int num = 3;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 2;
				case 1:
					((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSubEmotionOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((NightHealingView)(this)).RefreshSubOptionsCloseBoard();
					return;
				}
				_subEmotionAnimationVersion += ExprUtility.Xor((-2097817526), (-2097817525));
				ETCancellationToken subAnimCancellationToken = _subAnimCancellationToken;
				if (subAnimCancellationToken == null)
				{
					eTCancellationToken = subAnimCancellationToken;
					num = 2;
				}
				else
				{
					eTCancellationToken = subAnimCancellationToken;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySubEmotionsHideAnim>d__55))]
		private unsafe ETTask PlaySubEmotionsHideAnim()
		{
			<PlaySubEmotionsHideAnim>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlaySubNightBattleShowAnim()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSubBattleOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((NightHealingView)(this)).RefreshSubOptionsCloseBoard();
					return;
				}
				_subBattleAnimationVersion += ExprUtility.Xor((-2097817526), (-2097817525));
				ETCancellationToken subAnimCancellationToken = _subAnimCancellationToken;
				if (subAnimCancellationToken == null)
				{
					eTCancellationToken = subAnimCancellationToken;
					num = 0;
				}
				else
				{
					eTCancellationToken = subAnimCancellationToken;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySubNightBattleHideAnim>d__57))]
		private unsafe ETTask PlaySubNightBattleHideAnim()
		{
			<PlaySubNightBattleHideAnim>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetClickableBtn(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComClickableButton)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private unsafe void RefreshPressureUIPosition()
		{
			int num = 0;
			PressureValueAndStatusItem current = default;
			CultivationCharacterData cultivationCharacterData = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((PooledUIElementCollection<PressureValueAndStatusItem>)(_pressureItems)).Count == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (_pressureItems == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
				{
					YIUI_CultivationMainComponent yIUI_CultivationMainComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>();
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(_cultivationComp)).ScriptComp();
					using IEnumerator<PressureValueAndStatusItem> enumerator = _pressureItems.GetEnumerator();
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByPosition((((PressureValueAndStatusItem)(current)).Position));
								if (cultivationCharacterData != null)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
							{
								((UIBase)(current)).SetActive(((((GameObject)(gameObject)).activeSelf ? ((byte)1) : ((byte)0))) != 0);
								Vector3 vector = ((Camera)(Camera.main)).WorldToScreenPoint(((((Transform)(((GameObject)(gameObject)).transform)).position) + (new Vector3(((UIDataValueBase<float>)(_pressureOffsetX[((PressureValueAndStatusItem)(current)).Position])).GetValue(), ((UIDataValueBase<float>)(_pressureOffset[((PressureValueAndStatusItem)(current)).Position])).GetValue(), 1913848805))));
								Vector3 vector2 = Vector3.zero;
								RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)(current.OwnerRectTransform), ((Vector2)(vector)), (Camera)(YIUIFramework.Singleton<PanelMgr>.Inst.UICamera), out vector2);
								((Transform)(current.OwnerRectTransform)).position = (vector2);
								break;
							}
							case 3:
								gameObject = ((YIUI_CultivationMainComponent)(yIUI_CultivationMainComponent)).GetCharacterModelByID((cultivationCharacterData.StoryCharacterID));
								if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				}
			}
		}

		private List<PressureValueAndStatusItemData> BuildPressureItemDataList()
		{
			switch (0)
			{
			default:
			{
				List<PressureValueAndStatusItemData> list = new List<PressureValueAndStatusItemData>();
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(_cultivationComp)).ScriptComp())).GetVisibleCharacters().GetEnumerator();
				CultivationCharacterData cultivationCharacterData2 = default;
				List<CultivationCharacterStatusData> list4 = default;
				CultivationCharacterData current = default;
				List<CultivationCharacterStatusData> list2 = default;
				Func<CultivationCharacterStatusData, bool> func2 = default;
				while (true)
				{
					int num = 1;
					while (true)
					{
						CultivationCharacterData cultivationCharacterData;
						List<CultivationCharacterStatusData> list3;
						Func<CultivationCharacterStatusData, bool> func;
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return list;
						case 3:
							goto end_IL_004f;
						case 2:
							cultivationCharacterData = cultivationCharacterData2;
							list3 = list4;
							func = (<>c.<>9__60_0 = (CultivationCharacterStatusData x) => x.IsStatusVisible);
							break;
						default:
							current = enumerator.Current;
							list2 = new List<CultivationCharacterStatusData>();
							cultivationCharacterData = current;
							list3 = list2;
							func = <>c.<>9__60_0;
							if (func == null)
							{
								func2 = func;
								list4 = list3;
								cultivationCharacterData2 = cultivationCharacterData;
								num = 2;
								continue;
							}
							break;
						}
						func2 = func;
						list4 = list3;
						cultivationCharacterData2 = cultivationCharacterData;
						num = 3;
						continue;
						end_IL_004f:
						break;
					}
					((CultivationCharacterData)(cultivationCharacterData2)).GetStatusList((List<CultivationCharacterStatusData>)(list4), (Func<CultivationCharacterStatusData, bool>)(func2));
					list.Add(new PressureValueAndStatusItemData
					{
						Position = current.Position,
						Pressure = current.Pressure,
						PressureMax = current.PressureMax,
						StatusDatas = list2
					});
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<RefreshPressureItemsAsync>d__61))]
		private unsafe ETTask RefreshPressureItemsAsync()
		{
			<RefreshPressureItemsAsync>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetPressureItemData(PressureValueAndStatusItemData data, PressureValueAndStatusItem item, int index)
		{
			((PressureValueAndStatusItem)(item)).InitData((NightHealingView)(this), (Func<PressureValueAndStatusItem, CultivationStatusBrief, ETTask>)(new Func<PressureValueAndStatusItem, CultivationStatusBrief, ETTask>(ClickStatusCallback)), (data.Position));
		}

		private void RefreshPressureItemsData(List<PressureValueAndStatusItemData> dataList)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ((PooledUIElementCollection<PressureValueAndStatusItem>)(_pressureItems)).Count)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					if (num2 < dataList.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
				{
					PressureValueAndStatusItemData pressureValueAndStatusItemData = dataList[num2];
					((PressureValueAndStatusItem)(((PooledUIElementCollection<PressureValueAndStatusItem>)(_pressureItems))[(num2)])).RefreshData((pressureValueAndStatusItemData.Pressure), (pressureValueAndStatusItemData.PressureMax), (List<CultivationCharacterStatusData>)(pressureValueAndStatusItemData.StatusDatas));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		private void OnCharacterStatusChanged(Evt_CultivationCharacterStatusesChanged evt)
		{
			((ETTask)(((NightHealingView)(this)).RefreshPressureItemsAsync())).Coroutine();
		}

		private void CancelNightHealingCharacter()
		{
			Log.LogInfo((string)("[Cultivation] 重置邀请角色"));
			((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).SetNightHealingCharacterIP((cfg.ip_character.IPCharacterEnum)(ExprUtility.Multiply((-1691519837), (0))));
			((CultivationScheduleComponent)(_scheduleComp)).SetNightArrangeTarget((0), (0));
		}

		[AsyncStateMachine(typeof(<RequestNightHealingCharacter>d__66))]
		private unsafe ETTask<bool> RequestNightHealingCharacter()
		{
			<RequestNightHealingCharacter>d__66 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateGradeItem()
		{
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			var (text, text2) = CultivationUtil.GetTeamNameConfig((((CultivationComponent)(cultivationComponent)).GetTeamID()));
			((Item_TeamInfoBoard)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateTeamNameAndIcon((string)(text), (string)(text2));
			CultivationRatingData cultivationRatingData = ((CultivationComponent)(cultivationComponent)).GetRating();
			((Item_TeamInfoBoard)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingGradeName((cultivationRatingData.NameTextID), (cultivationRatingData.Level));
			((Item_TeamInfoBoard)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingScore((cultivationRatingData.Score));
		}

		private unsafe void OnRatingChanged(Evt_CultivationRatingChanged evt)
		{
			((Item_TeamInfoBoard)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingGradeName((((Evt_CultivationRatingChanged*)((nint)(&evt)))->ChangeInfo.NextRatingGradeName), (((Evt_CultivationRatingChanged*)((nint)(&evt)))->ChangeInfo.NextRatingGradeLevel));
			((Item_TeamInfoBoard)(((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingScore((((Evt_CultivationRatingChanged*)((nint)(&evt)))->ChangeInfo.NextRatingScore));
		}

		[AsyncStateMachine(typeof(<ClickStatusCallback>d__69))]
		private unsafe ETTask ClickStatusCallback(PressureValueAndStatusItem cur, CultivationStatusBrief currentBriefNightHealing)
		{
			<ClickStatusCallback>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cur = cur;
			obj.currentBriefNightHealing = currentBriefNightHealing;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimation>d__70))]
		public unsafe ETTask PlayOpenAnimation()
		{
			<PlayOpenAnimation>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCloseAnimation>d__71))]
		public unsafe ETTask PlayCloseAnimation()
		{
			<PlayCloseAnimation>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPreBattle>d__72))]
		private unsafe ETTask ShowPreBattle()
		{
			<ShowPreBattle>d__72 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RestTopOptionSelect()
		{
			selectTopOption = -1;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_NightScheduleTopOptionChange
			{
				TopOption = selectTopOption
			}));
		}

		private void OnClickBtn()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NightHealingView)(this)).RestTopOptionSelect();
					((ETTask)(((NightHealingView)(this)).PlayTopHideAnim())).Coroutine();
					((NightHealingView)(this)).HideSubOptionsLoop();
					((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(0);
					return;
				case 4:
					((ETTask)(((NightHealingView)(this)).PlayTopShowAnim())).Coroutine();
					((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(1);
					return;
				case 2:
					((NightHealingView)(this)).RestTopOptionSelect();
					((ETTask)(((NightHealingView)(this)).PlayTopHideAnim())).Coroutine();
					((NightHealingView)(this)).HideSubOptionsLoop();
					((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(3);
					((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComSelectOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 3:
					((NightHealingView)(this)).Go();
					return;
				}
				switch (((NightHealingView)(this)).btnState)
				{
				case BtnState.Expand:
					num = 1;
					break;
				default:
					return;
				case BtnState.Confirm:
					num = 2;
					break;
				case BtnState.Ready:
					num = 3;
					break;
				case BtnState.None:
					num = 4;
					break;
				}
			}
		}

		private void Go()
		{
			int num = 3;
			NightScheduleBattleData nightScheduleBattleData = default;
			INightScheduleDetailData nightScheduleDetailData = default;
			NightSchedulePartyData nightSchedulePartyData = default;
			NightScheduleEmotionData nightScheduleEmotionData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					nightScheduleBattleData = nightScheduleDetailData as NightScheduleBattleData;
					num = ((nightScheduleBattleData != null) ? 1 : 0);
					break;
				case 2:
					((ETTask)(((NightHealingView)(this)).GoToParty((NightSchedulePartyData)(nightSchedulePartyData)))).Coroutine();
					return;
				case 5:
					((ETTask)(((NightHealingView)(this)).GoToEmotion((NightScheduleEmotionData)(nightScheduleEmotionData)))).Coroutine();
					return;
				case 1:
					((ETTask)(((NightHealingView)(this)).GoToBattle((NightScheduleBattleData)(nightScheduleBattleData)))).Coroutine();
					return;
				default:
					nightScheduleDetailData = ((CultivationScheduleComponent)(_scheduleComp)).GetCurrentNightArrange();
					nightScheduleEmotionData = nightScheduleDetailData as NightScheduleEmotionData;
					num = ((nightScheduleEmotionData != null) ? 5 : 4);
					break;
				case 0:
					nightSchedulePartyData = nightScheduleDetailData as NightSchedulePartyData;
					if (nightSchedulePartyData != null)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<GoToEmotion>d__76))]
		private unsafe ETTask GoToEmotion(NightScheduleEmotionData emotionData)
		{
			<GoToEmotion>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.emotionData = emotionData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GoToBattle>d__77))]
		private unsafe ETTask GoToBattle(NightScheduleBattleData battleData)
		{
			<GoToBattle>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.battleData = battleData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GoToParty>d__78))]
		private unsafe ETTask GoToParty(NightSchedulePartyData partyData)
		{
			<GoToParty>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnNightArrangementProtocolGuideFinished(Evt_NewbieGuideFinished evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!CultivationAssistGuideUtil.IsNightProtocolGuide((evt.GuideId)))
					{
						return;
					}
					break;
				case 1:
					CultivationAssistGuideUtil.TryStartNightArrangementProtocolGuides();
					return;
				}
				num = 1;
			}
		}

		private void OnNewbieGuideNotifyFinish(Evt_NewbieGuideNotifyFinish evt)
		{
						goto __obf_state_775_default;
			__obf_state_775_2:
				if (!cellBoxUnlockEffectPlayed)
				{
					goto __obf_state_775_1;
				}
				return;
			__obf_state_775_1:
				cellBoxUnlockEffectPlayed = (byte)(1) != 0;
				((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComBtn_CellboxRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				return;
			__obf_state_775_default:
				if (evt.GuideID == 2000021)
				{
					goto __obf_state_775_2;
				}
				return;


		}

		[AsyncStateMachine(typeof(<PlayChatArrangementStandbyStory>d__81))]
		private unsafe ETTask PlayChatArrangementStandbyStory()
		{
			<PlayChatArrangementStandbyStory>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnNewbieGuideFlowStart(Evt_NewbieGuideFlowStart evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.GuideId != 2000031)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((NightHealingView)(this)).PlayChatArrangementStandbyStoryWithCallback((System.Action)(evt.CompleteCallback)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayChatArrangementStandbyStoryWithCallback>d__83))]
		private unsafe ETTask PlayChatArrangementStandbyStoryWithCallback(System.Action completeCallback)
		{
			<PlayChatArrangementStandbyStoryWithCallback>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.completeCallback = completeCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateCellboxClickTip()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(((NightHealingViewBase)(this)).u_ComImgCellboxRedPointRectTransform) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 2:
					Log.Warning((string)("[NightHealingView] u_ComImgCellboxRedPointRectTransform is null, skip UpdateCellboxClickTip"));
					return;
				case 1:
					CultivationViewUtil.UpdateCellboxClickTip((GameObject)(((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComImgCellboxRedPointRectTransform)).gameObject));
					return;
				}
			}
		}

		private void OnCharacterAttributesChangedRefreshCellboxTip(Evt_CultivationCharacterAttributesChanged evt)
		{
			((NightHealingView)(this)).UpdateCellboxClickTip();
		}

		private void OnCellboxCellUnlocked(Evt_CellboxCellUnlocked evt)
		{
			((NightHealingView)(this)).UpdateCellboxClickTip();
		}

		private void OnNightScheduleChanged(Evt_CultivationNightScheduleChanged evt)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(2);
					goto IL_006c;
				case 1:
					((NightHealingView)(this)).btnState = (NightHealingView.BtnState)(1);
					goto IL_006c;
				default:
					num = ((!((CultivationScheduleComponent)(_scheduleComp)).HasSelectedNightArrange()) ? 1 : 3);
					break;
				case 0:
					{
						((Item_NightScheduleTopOption)(((NightHealingViewBase)(this)).u_UIItem_NightScheduleTopOption)).SetData((INightScheduleDetailData)(((CultivationScheduleComponent)(_scheduleComp)).GetCurrentNightArrange()));
						return;
					}
					IL_006c:
					num = 0;
					break;
				}
			}
		}

		private void OnAfterCloseBoardEditor(Evt_AfterCloseBoardEditor evt)
		{
			((NightHealingView)(this)).UpdateCellboxClickTip();
			((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp())).RequestCultivateCellBoxCalTask())).Coroutine();
		}

		private void OnAfterCloseStoreUpgrade(Evt_AfterCloseStoreUpgrade evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!evt.UpgradedAny)
					{
						return;
					}
					break;
				case 0:
					((NightHealingView)(this)).UpdateCellboxClickTip();
					((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp())).RequestCultivateCellBoxCalTask())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void UpdateBtnState()
		{
			int num = 1;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 0:
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((300639), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30008));
					goto IL_029e;
				case 2:
					gameObject2 = gameObject3;
					num3 = 1;
					goto IL_0326;
				case 6:
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((ExprUtility.Add((-205159162), (205459799))), (((byte)(0))) != 0)));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(1));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30014));
					goto IL_029e;
				case 3:
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((ExprUtility.Xor((-1702074159), (-1702297969))), (((byte)(0))) != 0)));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30027));
					goto IL_029e;
				default:
					switch (((NightHealingView)(this)).btnState)
					{
					case BtnState.Confirm:
						num = 0;
						goto end_IL_0007;
					case BtnState.Ready:
						num = 8;
						goto end_IL_0007;
					case BtnState.None:
						num = 6;
						goto end_IL_0007;
					case BtnState.Expand:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_029e;
				case 8:
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(Lang.GetText((ExprUtility.Xor((-1457736957), (-1458035357))), (((byte)(0))) != 0)));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(0));
					((Btn_Common_Big)(((NightHealingViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((ExprUtility.Multiply((-1048512837), (-636274648))));
					goto IL_029e;
				case 5:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((NightHealingViewBase)(this)).u_ComContainer_ButtonGroupRightRectTransform)).gameObject;
					if (((NightHealingView)(this)).btnState != BtnState.None)
					{
						gameObject3 = gameObject4;
						num = 7;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 2;
					}
					break;
				}
				case 7:
					gameObject2 = gameObject3;
					num3 = ((((NightHealingView)(this)).btnState == (BtnState)3) ? 1 : 0);
					goto IL_0326;
				case 4:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_029e:
					num = 5;
					break;
					IL_0326:
					num2 = num3;
					gameObject = gameObject2;
					num = 4;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void RefreshSubEmotionOptions(RectTransform target)
		{
						goto __obf_state_776_default;
			__obf_state_776_2:
				((NightHealingView)(this)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((NightHealingViewBase)(this)).u_ComSubEmotionOptionsLoopVerticalScrollRect), (RectTransform)(target));
				return;
			__obf_state_776_0:
				_emotionList = new List<NightScheduleEmotionData>();
				goto IL_005a;
			__obf_state_776_3:
				((CultivationScheduleComponent)(_scheduleComp)).GetNightArrangeList((List<NightScheduleEmotionData>)(_emotionList), (Func<NightScheduleEmotionData, bool>)(null));
				((YIUILoopScroll<NightScheduleEmotionData, Item_SubEmotionOption>)(_subEmotionOptionLoopScroll)).SetDataRefresh((IList<NightScheduleEmotionData>)(_emotionList));
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_776_2;
				}
				return;
			__obf_state_776_default:
				{
					((NightHealingView)(this)).PlaySubEmotionsShowAnim();
					if (_emotionList == null)
					{
						goto __obf_state_776_0;
					}
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_776_3;


		}

		private void SubEmotionOptionRender(int arg, NightScheduleEmotionData data, Item_SubEmotionOption item, bool arg2)
		{
			((Item_SubEmotionOption)(item)).Update((NightScheduleEmotionData)(data), (Action<NightScheduleEmotionData>)(new Action<NightScheduleEmotionData>(OnClickSubEmotionOption)));
		}

		private void OnClickSubEmotionOption(NightScheduleEmotionData data)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((CultivationScheduleComponent)(_scheduleComp)).IsNightArrangeTargetSelected((ENightScheduleType)(1), (((NightScheduleEmotionData)(data)).ID))) ? 3 : 0);
					break;
				case 0:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_CultivationNightScheduleSelected evt_CultivationNightScheduleSelected2 = new Evt_CultivationNightScheduleSelected
					{
						ScheduleType = 0,
						ScheduleID = 0
					};
					TraceRt.ViewEnter((463425907));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CultivationNightScheduleSelected2));
					TraceRt.ViewExit();
					return;
				}
				case 1:
				{
					string text = ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((-324120849), (-208725164))), (((byte)(0))) != 0)), (string)(CultivationViewUtil.GetNightScheduleInfo((ENightScheduleType)((int)((NightScheduleEmotionData)(data)).ScheduleType)).Item1));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((41536889));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					goto IL_0162;
				}
				case 3:
					if (((CultivationScheduleComponent)(_scheduleComp)).HasSelectedNightArrange())
					{
						num = 4;
						break;
					}
					goto IL_0162;
				case 4:
					if (_scheduleComp.CurrentNightArrangeType != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0162;
				case 2:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CultivationNightScheduleSelected evt_CultivationNightScheduleSelected = new Evt_CultivationNightScheduleSelected
						{
							ScheduleType = (int)((NightScheduleEmotionData)(data)).ScheduleType,
							ScheduleID = ((NightScheduleEmotionData)(data)).ID
						};
						TraceRt.ViewEnter((462332470));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationNightScheduleSelected));
						TraceRt.ViewExit();
						return;
					}
					IL_0162:
					num = 2;
					break;
				}
			}
		}

		private void SubNightBattleOptionRender(int arg, NightScheduleBattleData data, Item_SubNightBattleOption item, bool arg2)
		{
			((Item_SubNightBattleOption)(item)).Update((NightScheduleBattleData)(data), (Action<NightScheduleBattleData>)(new Action<NightScheduleBattleData>(OnClickSubNightBattleOption)));
		}

		private void OnClickSubNightBattleOption(NightScheduleBattleData data)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_CultivationNightScheduleSelected evt_CultivationNightScheduleSelected2 = new Evt_CultivationNightScheduleSelected
					{
						ScheduleType = 0,
						ScheduleID = ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((190603080));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CultivationNightScheduleSelected2));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((!((CultivationScheduleComponent)(_scheduleComp)).IsNightArrangeTargetSelected((ENightScheduleType)(2), (((NightScheduleBattleData)(data)).ID))) ? 1 : 0);
					break;
				case 2:
					if (_scheduleComp.CurrentNightArrangeType != 2)
					{
						num = 3;
						break;
					}
					goto IL_0031;
				case 3:
				{
					string text = ZString.Format((string)(Lang.GetText((400236), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(CultivationViewUtil.GetNightScheduleInfo((ENightScheduleType)((int)((NightScheduleBattleData)(data)).ScheduleType)).Item1));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((272236032));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					goto IL_0031;
				}
				case 1:
					if (((CultivationScheduleComponent)(_scheduleComp)).HasSelectedNightArrange())
					{
						num = 2;
						break;
					}
					goto IL_0031;
				case 4:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CultivationNightScheduleSelected evt_CultivationNightScheduleSelected = new Evt_CultivationNightScheduleSelected
						{
							ScheduleType = (int)((NightScheduleBattleData)(data)).ScheduleType,
							ScheduleID = ((NightScheduleBattleData)(data)).ID
						};
						TraceRt.ViewEnter((378487583));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationNightScheduleSelected));
						TraceRt.ViewExit();
						return;
					}
					IL_0031:
					num = 4;
					break;
				}
			}
		}

		private void RefreshSubNightBattleOptions(RectTransform target)
		{
						goto __obf_state_777_default;
			__obf_state_777_3:
				_nightBattles = new List<NightScheduleBattleData>();
				goto IL_00ba;
			__obf_state_777_2:
				((CultivationScheduleComponent)(_scheduleComp)).GetNightArrangeList((List<NightScheduleBattleData>)(_nightBattles), (Func<NightScheduleBattleData, bool>)(null));
				((YIUILoopScroll<NightScheduleBattleData, Item_SubNightBattleOption>)(_subNightBattleOptionLoopScroll)).SetDataRefresh((IList<NightScheduleBattleData>)(_nightBattles));
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_777_1;
				}
				return;
			__obf_state_777_1:
				((NightHealingView)(this)).AdjustSubOptionsLoop((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((NightHealingViewBase)(this)).u_ComSubBattleOptionsLoopVerticalScrollRect), (RectTransform)(target));
				return;
			__obf_state_777_default:
				{
					((NightHealingView)(this)).PlaySubNightBattleShowAnim();
					if (_nightBattles == null)
					{
						goto __obf_state_777_3;
					}
					goto IL_00ba;
				}
			IL_00ba:
				goto __obf_state_777_2;


		}
	}
}
