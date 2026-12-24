namespace VGame.YIUI
{
	public class CultivationBubbleStoryPlayer : CultivationStoryPlayerBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<CultivationUnitStoryData> <>9__3_0;

			internal bool <OnPlayLogicStoryEnd>b__3_0(CultivationUnitStoryData unit)
			{
				return (unit.Completed ? 1 : 0) == 0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnPlayLogicStoryEnd>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationLogicStoryData logicData;

			public CultivationBubbleStoryPlayer <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubbleStoryPlayer cultivationBubbleStoryPlayer = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 14);
					CultivationUnitStoryData cultivationUnitStoryData = default;
					List<CultivationUnitStoryData> list2 = default;
					Predicate<CultivationUnitStoryData> match = default;
					ETTask eTTask = default;
					while (true)
					{
						List<CultivationUnitStoryData> list;
						Predicate<CultivationUnitStoryData> predicate;
						switch (num2)
						{
						case 3:
							cultivationUnitStoryData = list2.FindLast(match);
							if (cultivationBubbleStoryPlayer._fromOverview)
							{
								num2 = 0;
								continue;
							}
							goto IL_01e9;
						case 7:
							if (!((Entity)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).IsDisposed)
							{
								num2 = 6;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							((ETTask)(eTTask)).GetResult();
							list = ((ICultivationLogicStoryData)(logicData)).Stories;
							predicate = <>c.<>9__3_0;
							if (predicate == null)
							{
								match = predicate;
								list2 = list;
								num2 = 10;
								continue;
							}
							goto IL_0388;
						case 4:
							if (!((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).IsInterruptedByServer())
							{
								num2 = 11;
								continue;
							}
							goto IL_01e9;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01dd;
						case 12:
							eTTask = ((ETTask)(CultivationStoryUtil.ReloadStandbyStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0325;
						case 13:
							if (cultivationUnitStoryData.EndType == 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_01e9;
						case 0:
							if (!((Entity)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).IsDisposed && cultivationUnitStoryData != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_01e9;
						case 16:
							((ETTask)(eTTask)).GetResult();
							goto IL_01e9;
						default:
							num2 = ((num != (1)) ? 12 : 9);
							continue;
						case 6:
							if (((CultivationComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).CultivationComp())).GetScheduleStage() == cultivationBubbleStoryPlayer.CurrentStage)
							{
								num2 = 1;
								continue;
							}
							break;
						case 10:
							list = list2;
							predicate = (<>c.<>9__3_0 = (CultivationUnitStoryData unit) => (unit.Completed ? 1 : 0) == 0);
							goto IL_0388;
						case 11:
							eTTask = ((ETTask)(((CultivationBubbleStoryPlayer)(cultivationBubbleStoryPlayer)).WaitForOverviewCamera())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01dd;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0325;
						case 1:
							{
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								bool flag = ((CultivationScheduleComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).ScheduleComp())).IsEditingCharacter();
								((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).SetCharactersInteractTriggerEnable(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_01e9:
							num2 = 7;
							continue;
							IL_0388:
							match = predicate;
							list2 = list;
							num2 = 3;
							continue;
							IL_0325:
							num2 = 15;
							continue;
							IL_01dd:
							num2 = 16;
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
		private struct <OnPlayLogicStoryStart>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ICultivationLogicStoryData logicData;

			public CultivationBubbleStoryPlayer <>4__this;

			private CultivationCharacterData <character>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubbleStoryPlayer cultivationBubbleStoryPlayer = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					ETTask eTTask = default;
					ICultivationCharacterOwnedLogicTag cultivationCharacterOwnedLogicTag = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c4;
						case 5:
							((ETTask)(eTTask)).GetResult();
							CultivationStoryUtil.ReleaseStandbyGlobalCutscene();
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetCultivationInteractIdleState
							{
								StoryCharacterID = <character>5__2.StoryCharacterID,
								CharacterPosition = <character>5__2.Position,
								IsSpecial = ((byte)(1) != 0)
							}));
							goto IL_00fd;
						case 2:
							eTTask = ((ETTask)(CultivationBlendCutsceneUtil.PlayEnterBlend((<character>5__2.Position), (<character>5__2.StoryCharacterID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01c4;
						case 1:
							<character>5__2 = ((CultivationScriptComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((ICultivationCharacterOwnedLogicTag)(cultivationCharacterOwnedLogicTag)).Owner));
							if (<character>5__2 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fd;
						case 6:
							<character>5__2 = null;
							break;
						default:
							((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).SetCharactersInteractTriggerEnable((((byte)(0))) != 0);
							cultivationCharacterOwnedLogicTag = logicData as ICultivationCharacterOwnedLogicTag;
							if (cultivationCharacterOwnedLogicTag != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_00fd:
							num2 = 6;
							continue;
							IL_01c4:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <Play>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public ICultivationLogicStoryData logicData;

			public CultivationBubbleStoryPlayer <>4__this;

			public ECultivationStorySourceType sourceType;

			public EStoryDisposeMode disposeMode;

			private StoryComponent <storyComp>5__2;

			private RectTransform <entries>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubbleStoryPlayer cultivationBubbleStoryPlayer = <>4__this;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					if (num != 0)
					{
						int num2 = 5;
						ref <Play>d__1 reference8 = default;
						object obj4 = default;
						Scene scene = default;
						ref <Play>d__1 reference5 = default;
						ref <Play>d__1 reference7 = default;
						object obj3 = default;
						ICultivationCharacterOwnedLogicTag cultivationCharacterOwnedLogicTag = default;
						ref <Play>d__1 reference2 = default;
						ref <Play>d__1 reference3 = default;
						CultivationBubblePanel cultivationBubblePanel2 = default;
						CultivationCharacterData cultivationCharacterData = default;
						while (true)
						{
							ref <Play>d__1 reference4;
							object obj2;
							ref <Play>d__1 reference;
							object obj;
							switch (num2)
							{
							case 12:
								reference8.<entries>5__3 = (RectTransform)obj4;
								if ((UnityEngine.Object)(<entries>5__3) != (UnityEngine.Object)(null))
								{
									num2 = 0;
									continue;
								}
								break;
							default:
							{
								Scene clientScene = YIUIComponent.ClientScene;
								if (clientScene == null)
								{
									scene = clientScene;
									reference5 = ref this;
									num2 = 11;
								}
								else
								{
									scene = clientScene;
									reference5 = ref this;
									num2 = 4;
								}
								continue;
							}
							case 0:
								((GameObject)(((UnityEngine.Component)(<entries>5__3)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							case 10:
								reference7.<storyComp>5__2 = (StoryComponent)obj3;
								if (<storyComp>5__2 != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_0227;
							case 13:
								cultivationCharacterOwnedLogicTag = logicData as ICultivationCharacterOwnedLogicTag;
								if (cultivationCharacterOwnedLogicTag != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0227;
							case 2:
								cultivationBubbleStoryPlayer._fromOverview = (((CultivationScheduleComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).ScheduleComp())).IsEditingCharacter() ? 1 : 0) == 0;
								if (!cultivationBubbleStoryPlayer._fromOverview)
								{
									reference2 = ref this;
									num2 = 6;
								}
								else
								{
									reference2 = ref this;
									num2 = 1;
								}
								continue;
							case 11:
								reference4 = ref reference5;
								obj2 = null;
								goto IL_026b;
							case 9:
								reference = ref reference3;
								obj = ((CultivationBubblePanelBase)(cultivationBubblePanel2)).u_ComEntryRootRectTransform;
								goto IL_02b7;
							case 1:
							{
								ref <Play>d__1 reference6 = ref reference2;
								CultivationBubblePanel cultivationBubblePanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CultivationBubblePanel>();
								if (cultivationBubblePanel == null)
								{
									cultivationBubblePanel2 = cultivationBubblePanel;
									reference3 = ref reference6;
									num2 = 7;
								}
								else
								{
									cultivationBubblePanel2 = cultivationBubblePanel;
									reference3 = ref reference6;
									num2 = 9;
								}
								continue;
							}
							case 3:
								cultivationCharacterData = ((CultivationScriptComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((ICultivationCharacterOwnedLogicTag)(cultivationCharacterOwnedLogicTag)).Owner));
								if (cultivationCharacterData != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_0227;
							case 4:
								reference4 = ref reference5;
								obj2 = ((Entity)(scene)).GetComponent<StoryComponent>();
								goto IL_026b;
							case 7:
								reference = ref reference3;
								obj = null;
								goto IL_02b7;
							case 6:
								reference = ref reference2;
								obj = null;
								goto IL_02b7;
							case 8:
								{
									<storyComp>5__2.TakenOverCharacterPosition = cultivationCharacterData.Position;
									goto IL_0227;
								}
								IL_02b7:
								obj4 = obj;
								reference8 = ref reference;
								num2 = 12;
								continue;
								IL_026b:
								obj3 = obj2;
								reference7 = ref reference4;
								num2 = 10;
								continue;
								IL_0227:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 3);
						ETTask<ECultivationStoryEndType> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationBubbleStoryPlayer)(cultivationBubbleStoryPlayer)).<>n__0((ICultivationLogicStoryData)(logicData), (ECultivationStorySourceType)((int)sourceType), (EStoryDisposeMode)((int)disposeMode)))).GetAwaiter();
								if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_02ea;
							case 2:
								eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ea;
							case 1:
								{
									eCultivationStoryEndType = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
									break;
								}
								IL_02ea:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (<storyComp>5__2 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 4:
								((GameObject)(((UnityEngine.Component)(<entries>5__3)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								goto IL_0443;
							default:
								if (num < 0)
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
								if ((UnityEngine.Object)(<entries>5__3) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_0443;
							case 1:
								{
									<storyComp>5__2.TakenOverCharacterPosition = -1;
									break;
								}
								IL_0443:
								num2 = 0;
								continue;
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
					<storyComp>5__2 = null;
					<entries>5__3 = null;
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<storyComp>5__2 = null;
				<entries>5__3 = null;
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ECultivationStoryEndType)((int)eCultivationStoryEndType));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitForOverviewCamera>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationBubbleStoryPlayer <>4__this;

			private CinemachineBrain <brain>5__2;

			private string <overviewPrefix>5__3;

			private float <deadline>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationBubbleStoryPlayer cultivationBubbleStoryPlayer = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 9);
					CEditorCameraAsset cEditorCameraAsset = default;
					object obj2 = default;
					ETTask eTTask = default;
					ICinemachineCamera cinemachineCamera = default;
					CinemachineBlendListCamera cinemachineBlendListCamera = default;
					CCultivationStandby cCultivationStandby = default;
					object obj3 = default;
					while (true)
					{
						object obj4;
						object obj;
						switch (num2)
						{
						case 1:
							if (!(Time.realtimeSinceStartup < <deadline>5__4))
							{
								goto end_IL_0037;
							}
							num2 = 5;
							continue;
						case 18:
							cEditorCameraAsset = (CEditorCameraAsset)obj2;
							if (cEditorCameraAsset == null)
							{
								goto end_IL_0037;
							}
							num2 = 20;
							continue;
						case 8:
							if (!((Entity)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).IsDisposed)
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0037;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 16:
							if (((ICinemachineCamera)(cinemachineCamera)).Name.StartsWith(<overviewPrefix>5__3, (StringComparison)(4)))
							{
								goto end_IL_0037;
							}
							goto IL_02e0;
						case 0:
							obj4 = ((CinemachineBlendListCamera)(cinemachineBlendListCamera)).LiveChild;
							break;
						case 3:
							<overviewPrefix>5__3 = ((CEditorCameraAsset)(cEditorCameraAsset)).UnityName + "<Clone>";
							<deadline>5__4 = ExprUtility.Add((Time.realtimeSinceStartup), (-649406715));
							goto IL_0097;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_0097;
						case 19:
							if (!((CultivationScheduleComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).ScheduleComp())).IsEditingCharacter())
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 14:
							obj = ((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).GetOrDefault((((CCultivationStandby)(cCultivationStandby)).InitialCamID));
							goto IL_045d;
						case 10:
							if (((CultivationComponent)(((CultivationStoryComponent)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Owner)).CultivationComp())).GetScheduleStage() == cultivationBubbleStoryPlayer.CurrentStage)
							{
								num2 = 19;
								continue;
							}
							goto end_IL_0037;
						case 20:
							if (!(UnityEngine.Object)(Camera.main) == (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 11:
							if (((CinemachineBlendListCamera)(cinemachineBlendListCamera)).IsBlending)
							{
								obj4 = null;
								break;
							}
							num2 = 0;
							continue;
						case 17:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00c5;
						case 5:
							cinemachineCamera = ((CinemachineBrain)(<brain>5__2)).ActiveVirtualCamera;
							cinemachineBlendListCamera = cinemachineCamera as CinemachineBlendListCamera;
							if ((object)cinemachineBlendListCamera != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0451;
						case 6:
							if (!((CinemachineBrain)(<brain>5__2)).IsBlending && cinemachineCamera != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_02e0;
						case 2:
							if ((UnityEngine.Object)(<brain>5__2) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0037;
						case 15:
							cinemachineCamera = (ICinemachineCamera)obj3;
							goto IL_0451;
						case 7:
							if (!((UnityEngine.Component)(Camera.main)).TryGetComponent(out <brain>5__2))
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						default:
							cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
							if (cCultivationStandby == null)
							{
								obj = null;
								goto IL_045d;
							}
							num2 = 14;
							continue;
						case 13:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0097:
							num2 = 2;
							continue;
							IL_0451:
							num2 = 6;
							continue;
							IL_02e0:
							num2 = 17;
							continue;
							IL_00c5:
							num2 = 12;
							continue;
							IL_045d:
							obj2 = obj;
							num2 = 18;
							continue;
						}
						obj3 = obj4;
						num2 = 15;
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
					<brain>5__2 = null;
					<overviewPrefix>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<brain>5__2 = null;
				<overviewPrefix>5__3 = null;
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

		private bool _fromOverview;

		[AsyncStateMachine(typeof(<Play>d__1))]
		public unsafe override ETTask<ECultivationStoryEndType> Play(ICultivationLogicStoryData logicData, ECultivationStorySourceType sourceType, EStoryDisposeMode disposeMode = EStoryDisposeMode.None)
		{
			<Play>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.sourceType = sourceType;
			obj.disposeMode = disposeMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayLogicStoryStart>d__2))]
		protected unsafe override ETTask OnPlayLogicStoryStart(ICultivationLogicStoryData logicData)
		{
			<OnPlayLogicStoryStart>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayLogicStoryEnd>d__3))]
		protected unsafe override ETTask OnPlayLogicStoryEnd(ICultivationLogicStoryData logicData)
		{
			<OnPlayLogicStoryEnd>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.logicData = logicData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitForOverviewCamera>d__4))]
		private unsafe ETTask WaitForOverviewCamera()
		{
			<WaitForOverviewCamera>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
