namespace VGame.YIUI
{
	public abstract class CultivationStageStoryStage : CultivationCommonStoryStage
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationStageLogicStoryData, bool> <>9__0_0;

			public static Func<CultivationStageLogicStoryData, bool> <>9__2_0;

			internal bool <HasUnCompletedStory>b__0_0(CultivationStageLogicStoryData x)
			{
				return (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0;
			}

			internal bool <PreloadExtraResources>b__2_0(CultivationStageLogicStoryData x)
			{
				return (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadExtraResources>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStageStoryStage <>4__this;

			private CultivationStoryComponent <storyComp>5__2;

			private ICultivationLogicStoryData <logicData>5__3;

			private VGame.Core.Pool.PooledObject<List<List<VGame.Model.StoryCharacterData>>> <__storyCharacterDatas>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStageStoryStage cultivationStageStoryStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<bool> eTTask = default;
					ref <PreloadExtraResources>d__2 reference2 = default;
					CultivationStoryComponent cultivationStoryComponent2 = default;
					Func<CultivationStageLogicStoryData, bool> func2 = default;
					List<CultivationUnitStoryData> list = default;
					List<List<int>> storyIdsList = default;
					List<List<VGame.Model.StoryCharacterData>> list2 = default;
					ETTask eTTask2 = default;
					while (true)
					{
						ref <PreloadExtraResources>d__2 reference;
						CultivationStoryComponent cultivationStoryComponent;
						Func<CultivationStageLogicStoryData, bool> func;
						switch (num2)
						{
						case 6:
							<logicData>5__3 = ((CultivationStoryComponent)(<storyComp>5__2)).GetLogicStoryByInstanceID((((ICultivationLogicStoryData)(<logicData>5__3)).InstanceID));
							if (<logicData>5__3 == null)
							{
								goto end_IL_0037;
							}
							goto IL_0091;
						case 1:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 12 : 6);
							continue;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f7;
						case 14:
							reference2.<logicData>5__3 = ((CultivationStoryComponent)(cultivationStoryComponent2)).GetLogicStageStory((Func<CultivationStageLogicStoryData, bool>)(func2));
							if (<logicData>5__3 == null)
							{
								goto end_IL_0037;
							}
							num2 = 7;
							continue;
						case 0:
						{
							bool flag = ((SettingsComponent)(((Entity)(YIUIComponent.ClientScene)).SettingsComp())).GetAutoJumpReadPlot();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationStageStoryStage)).Owner)).NetworkComp())).RequestCultivateExpandLogic((ICultivationLogicStoryData)(<logicData>5__3), ((flag ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f7;
						}
						case 9:
							reference = ref reference2;
							cultivationStoryComponent = cultivationStoryComponent2;
							func = (<>c.<>9__2_0 = (CultivationStageLogicStoryData x) => (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0);
							goto IL_03b4;
						case 8:
							if (list.Count == 0)
							{
								goto end_IL_0037;
							}
							num2 = 13;
							continue;
						case 11:
							if (!((ICultivationLogicStoryData)(<logicData>5__3)).Expanded)
							{
								num2 = 0;
								continue;
							}
							goto IL_0091;
						case 10:
							list = ((ICultivationLogicStoryData)(<logicData>5__3)).GetPlayableUnitStories();
							if (list != null)
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0037;
						case 13:
						{
							int storyID = list[ExprUtility.Multiply((-1691519837), (0))].StoryID;
							storyIdsList = new List<List<int>>
							{
								new List<int> { storyID }
							};
							<__storyCharacterDatas>5__4 = VGame.Core.Pool.ListPool<List<VGame.Model.StoryCharacterData>>.Get(out list2);
							break;
						}
						default:
							if (num != (1))
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							<logicData>5__3 = ((CultivationStoryComponent)(<storyComp>5__2)).GetLogicStoryByInstanceID((((ICultivationLogicStoryData)(<logicData>5__3)).InstanceID));
							if (<logicData>5__3 == null)
							{
								goto end_IL_0037;
							}
							num2 = 11;
							continue;
						case 12:
							Log.Error((string)(ZString.Format((string)("[Cultivation][Story] 阶段剧情预载：剧情组 {0} 展开失败"), (((ICultivationLogicStoryData)(<logicData>5__3)).LogicID))));
							goto end_IL_0037;
						case 5:
							<storyComp>5__2 = ((CultivationComponent)(((CultivationScheduleStage)(cultivationStageStoryStage)).Owner)).StoryComp();
							reference = ref this;
							cultivationStoryComponent = <storyComp>5__2;
							func = <>c.<>9__2_0;
							if (func == null)
							{
								func2 = func;
								cultivationStoryComponent2 = cultivationStoryComponent;
								reference2 = ref reference;
								num2 = 9;
								continue;
							}
							goto IL_03b4;
						case 2:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0091:
							num2 = 10;
							continue;
							IL_01f7:
							num2 = 1;
							continue;
							IL_03b4:
							func2 = func;
							cultivationStoryComponent2 = cultivationStoryComponent;
							reference2 = ref reference;
							num2 = 14;
							continue;
						}
						try
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 4:
								{
									List<VGame.Model.StoryCharacterData> item = ((CultivationStoryComponent)(<storyComp>5__2)).GetStoryCharacters((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((ICultivationLogicStoryData)(<logicData>5__3)).Characters));
									list2.Add(item);
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_PreloadStoryResources evt_PreloadStoryResources = new Evt_PreloadStoryResources
									{
										StoryIdsList = storyIdsList,
										StoryCharacterDatas = list2
									};
									TraceRt.ViewEnter((58983646));
									ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PreloadStoryResources));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0505;
								}
								default:
									num2 = ((num != (1)) ? 4 : 1);
									continue;
								case 0:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 1:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0505;
								case 3:
									{
										((ETTask)(eTTask2)).GetResult();
										break;
									}
									IL_0505:
									num2 = 3;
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
										goto IL_0580;
									}
									break;
								case 0:
									((IDisposable)<__storyCharacterDatas>5__4/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0580:
								num2 = 0;
							}
						}
						break;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<storyComp>5__2 = null;
					<logicData>5__3 = null;
					<__storyCharacterDatas>5__4 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<storyComp>5__2 = null;
				<logicData>5__3 = null;
				<__storyCharacterDatas>5__4 = default;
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

		protected override bool HasUnCompletedStory()
		{
			int num = 1;
			Func<CultivationStageLogicStoryData, bool> func = default;
			CultivationStoryComponent cultivationStoryComponent = default;
			while (true)
			{
				CultivationStoryComponent cultivationStoryComponent2;
				Func<CultivationStageLogicStoryData, bool> func2;
				switch (num)
				{
				default:
					cultivationStoryComponent2 = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).StoryComp();
					func2 = <>c.<>9__0_0;
					if (func2 == null)
					{
						func = func2;
						cultivationStoryComponent = cultivationStoryComponent2;
						num = 2;
						break;
					}
					goto IL_0066;
				case 2:
					cultivationStoryComponent2 = cultivationStoryComponent;
					func2 = (<>c.<>9__0_0 = (CultivationStageLogicStoryData x) => (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0);
					goto IL_0066;
				case 0:
					{
						return ((CultivationStoryComponent)(cultivationStoryComponent)).GetLogicStageStory((Func<CultivationStageLogicStoryData, bool>)(func)) != null;
					}
					IL_0066:
					func = func2;
					cultivationStoryComponent = cultivationStoryComponent2;
					num = 0;
					break;
				}
			}
		}

		protected override void StartStoryPlay()
		{
			((ETTask<ECultivationStoryEndType>)(CultivationStoryUtil.PlayStageStory((System.Action)(null), (System.Action)(null)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PreloadExtraResources>d__2))]
		public unsafe override ETTask PreloadExtraResources()
		{
			<PreloadExtraResources>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
