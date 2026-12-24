namespace VGame.YIUI
{
	public class CultivationCommonStoryPlayer : CultivationStoryPlayerBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnPlayLogicStoryEnd>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryPlayer <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryPlayer cultivationCommonStoryPlayer = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 5);
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							System.Action action2 = ((CultivationCommonStoryPlayer)(cultivationCommonStoryPlayer)).EndCallback;
							if (action2 == null)
							{
								action = action2;
								num2 = 2;
							}
							else
							{
								action = action2;
								num2 = 4;
							}
							continue;
						}
						case 4:
							{
								action();
								break;
							}
							IL_0116:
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
		private struct <OnPlayLogicStoryStart>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCommonStoryPlayer <>4__this;

			public ICultivationLogicStoryData logicData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationCommonStoryPlayer cultivationCommonStoryPlayer = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					StoryComponent storyComponent = default;
					System.Action action2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((StoryComponent)(storyComponent)).SetStoryCharacterSlots((List<VGame.Model.StoryCharacterData>)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Owner)).GetStoryCharacters((Func<CultivationCharacterData, bool>)(null))));
							goto IL_024e;
						case 8:
							action2();
							break;
						case 9:
							break;
						case 5:
							((StoryComponent)(storyComponent)).SetStoryCharacterSlots((List<VGame.Model.StoryCharacterData>)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Owner)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Owner)).ScriptComp())).GetVisibleCharacters()))));
							goto IL_024e;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							ECultivationStoryCharacterRegisterMode eCultivationStoryCharacterRegisterMode = ((CultivationCommonStoryPlayer)(cultivationCommonStoryPlayer)).CharacterMode;
							switch (eCultivationStoryCharacterRegisterMode - (1))
							{
							case ECultivationStoryCharacterRegisterMode.None:
								num2 = 0;
								continue;
							case ECultivationStoryCharacterRegisterMode.Bounded:
								num2 = 4;
								continue;
							case ECultivationStoryCharacterRegisterMode.AllInteractable:
								num2 = 5;
								continue;
							case ECultivationStoryCharacterRegisterMode.AllVisible:
								num2 = 2;
								continue;
							}
							goto IL_024e;
						}
						case 4:
							((StoryComponent)(storyComponent)).SetStoryCharacterSlots((List<VGame.Model.StoryCharacterData>)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Owner)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Owner)).ScriptComp())).GetInteractableCharacters()))));
							goto IL_024e;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0242;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0242;
						case 0:
							((StoryComponent)(storyComponent)).SetStoryCharacterSlots((List<VGame.Model.StoryCharacterData>)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Owner)).GetStoryCharacters((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((ICultivationLogicStoryData)(logicData)).Characters))));
							goto IL_024e;
						case 10:
							{
								System.Action action = ((CultivationCommonStoryPlayer)(cultivationCommonStoryPlayer)).StartCallback;
								if (action == null)
								{
									action2 = action;
									num2 = 9;
								}
								else
								{
									action2 = action;
									num2 = 8;
								}
								continue;
							}
							IL_024e:
							num2 = 10;
							continue;
							IL_0242:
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
		private struct <OnPlayUnitStoryEnd>d__14 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b2;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b2:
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

		public ECultivationStoryCharacterRegisterMode CharacterMode { get; set; }

		public System.Action StartCallback { get; set; }

		public System.Action EndCallback { get; set; }

		[AsyncStateMachine(typeof(<OnPlayLogicStoryStart>d__12))]
		protected unsafe override ETTask OnPlayLogicStoryStart(ICultivationLogicStoryData logicData)
		{
			<OnPlayLogicStoryStart>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnUnitStoryLoadFinish(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
			CultivationStageLogicStoryData cultivationStageLogicStoryData = default;
						goto __obf_state_137_default;
			__obf_state_137_default:
				cultivationStageLogicStoryData = logicData as CultivationStageLogicStoryData;
				if (cultivationStageLogicStoryData != null)
				{
					goto __obf_state_137_0;
				}
				return;
			__obf_state_137_1:
				{
					CultivationWatchTitleData cultivationWatchTitleData = CultivationViewUtil.GetCultivationWatchTitleData((cfg.ip_character.IPCharacterEnum)((int)((CultivationScheduleComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(this)).Owner)).ScheduleComp())).GetScheduleWatchingCharacterIP()), (cfg.Cultivation.ECharacterScheduleType)((int)cultivationStageLogicStoryData.ScheduleType));
					List<ICultivationWatchItemData> cultivationWatchItemDatas = CultivationViewUtil.GetScheduleWatchItems((cfg.Cultivation.ECharacterScheduleType)((int)cultivationStageLogicStoryData.ScheduleType));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationWatchShowItems
					{
						ScheduleType = cultivationStageLogicStoryData.ScheduleType,
						cultivationWatchTitleData = cultivationWatchTitleData,
						cultivationWatchItemDatas = cultivationWatchItemDatas
					}));
					return;
				}
			__obf_state_137_0:
				if (cultivationStageLogicStoryData.IsScheduleWatch)
				{
					goto __obf_state_137_1;
				}
				return;


		}

		[AsyncStateMachine(typeof(<OnPlayUnitStoryEnd>d__14))]
		protected unsafe override ETTask OnPlayUnitStoryEnd(ICultivationLogicStoryData logicData, CultivationUnitStoryData unitData)
		{
			<OnPlayUnitStoryEnd>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayLogicStoryEnd>d__15))]
		protected unsafe override ETTask OnPlayLogicStoryEnd(ICultivationLogicStoryData logicData)
		{
			<OnPlayLogicStoryEnd>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
