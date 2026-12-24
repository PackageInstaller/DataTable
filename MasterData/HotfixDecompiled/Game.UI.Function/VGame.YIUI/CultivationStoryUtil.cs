namespace VGame.YIUI
{
	public static class CultivationStoryUtil
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationStageLogicStoryData, bool> <>9__1_0;

			public static Func<CultivationStageLogicStoryData, bool> <>9__2_0;

			public static Func<CultivationStageLogicStoryData, bool> <>9__7_0;

			internal bool <PlayStageStory>b__1_0(CultivationStageLogicStoryData x)
			{
				return (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}

			internal bool <EnterArrangementStage>b__2_0(CultivationStageLogicStoryData x)
			{
				return (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0;
			}

			internal bool <PlayPhoneStory>b__7_0(CultivationStageLogicStoryData x)
			{
				return (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public int logicId;

			internal bool <ShouldHideForStageStory>b__0(CultivationStageLogicStoryData x)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((((CultivationStageLogicStoryData)(x)).LogicID == logicId) ? 1 : 0);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public cfg.Cultivation.EBubbleType bubbleType;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterArrangementStage>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public System.Action completeCallback;

			private YIUI_CultivationMainComponent <uiComp>5__2;

			private bool <hasPendingStories>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 2);
					ETTask<ECultivationStoryEndType> eTTask2 = default;
					ref <EnterArrangementStage>d__2 reference2 = default;
					CultivationStoryComponent cultivationStoryComponent3 = default;
					ETTask eTTask = default;
					System.Action action = default;
					Func<CultivationStageLogicStoryData, bool> func2 = default;
					while (true)
					{
						ref <EnterArrangementStage>d__2 reference;
						CultivationStoryComponent cultivationStoryComponent2;
						Func<CultivationStageLogicStoryData, bool> func;
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 15:
							if (!CultivationStoryUtil.TryResumeStandbyStory())
							{
								num2 = 9;
								continue;
							}
							goto IL_020a;
						case 4:
							Log.LogInfo((string)("[Cultivation][Story] 待机剧情已在运行/准备中，跳过本次 Reload"));
							goto IL_020a;
						case 12:
							reference = ref reference2;
							cultivationStoryComponent2 = cultivationStoryComponent3;
							func = (<>c.<>9__2_0 = (CultivationStageLogicStoryData x) => (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == 0);
							goto IL_03cc;
						case 9:
							eTTask = ((ETTask)(CultivationStoryUtil.ReloadStandbyStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0310;
						case 13:
							action();
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0310;
						case 16:
							((ETTask<ECultivationStoryEndType>)(eTTask2)).GetResult();
							if (<hasPendingStories>5__3)
							{
								num2 = 8;
								continue;
							}
							goto IL_00d5;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask2 = (ETTask<ECultivationStoryEndType>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_031c;
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto IL_020a;
						case 10:
						{
							((ETTask)(CultivationStoryUtil.OpenBubblePanel())).Coroutine();
							((YIUI_CultivationMainComponent)(<uiComp>5__2)).SetCharactersInteractTriggerEnable((((byte)(1))) != 0);
							System.Action action2 = completeCallback;
							if (action2 == null)
							{
								action = action2;
								num2 = 3;
							}
							else
							{
								action = action2;
								num2 = 13;
							}
							continue;
						}
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 0);
							continue;
						case 3:
							break;
						case 14:
							reference2.<hasPendingStories>5__3 = ((CultivationStoryComponent)(cultivationStoryComponent3)).GetStageLogicStoryList((Func<CultivationStageLogicStoryData, bool>)(func2)).Count > 0;
							eTTask2 = ((ETTask<ECultivationStoryEndType>)(CultivationStoryUtil.PlayPhoneStory())).GetAwaiter();
							if (!((ETTask<ECultivationStoryEndType>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_031c;
						case 6:
						{
							<uiComp>5__2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>();
							((YIUI_CultivationMainComponent)(<uiComp>5__2)).SetCharactersInteractTriggerEnable((((byte)(0))) != 0);
							CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp();
							reference = ref this;
							cultivationStoryComponent2 = cultivationStoryComponent;
							func = <>c.<>9__2_0;
							if (func == null)
							{
								func2 = func;
								cultivationStoryComponent3 = cultivationStoryComponent2;
								reference2 = ref reference;
								num2 = 12;
								continue;
							}
							goto IL_03cc;
						}
						case 8:
							if (!CultivationStoryUtil.IsStandbyStoryActive())
							{
								num2 = 15;
								continue;
							}
							goto IL_00d5;
						case 11:
							{
								if (<hasPendingStories>5__3)
								{
									num2 = 4;
									continue;
								}
								goto IL_020a;
							}
							IL_020a:
							num2 = 10;
							continue;
							IL_0310:
							num2 = 17;
							continue;
							IL_03cc:
							func2 = func;
							cultivationStoryComponent3 = cultivationStoryComponent2;
							reference2 = ref reference;
							num2 = 14;
							continue;
							IL_031c:
							num2 = 16;
							continue;
							IL_00d5:
							num2 = 11;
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
					<uiComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<uiComp>5__2 = null;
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
		private struct <OpenBubblePanel>d__19 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CultivationBubblePanel, bool>((((byte)(1))) != 0, (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0056;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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
		private struct <PlayBubbleStory>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public cfg.Cultivation.EBubbleType bubbleType;

			public cfg.ip_character.IPCharacterEnum characterIP;

			public System.Action onAccepted;

			private CultivationStoryComponent <comp>5__2;

			private long <playbackToken>5__3;

			private CultivationBubbleLogicStoryData <story>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					if (num == 0)
					{
						goto IL_022f;
					}
					int num2 = 5;
					object obj2 = default;
					int num4 = default;
					int num6 = default;
					ref <PlayBubbleStory>d__9 reference2 = default;
					ref <PlayBubbleStory>d__9 reference4 = default;
					object obj4 = default;
					<>c__DisplayClass9_0 CS$<>8__locals3 = default;
					Scene scene = default;
					object obj6 = default;
					int num10 = default;
					int num9 = default;
					object obj5 = default;
					ref <PlayBubbleStory>d__9 reference3 = default;
					CultivationComponent cultivationComponent2 = default;
					while (true)
					{
						object obj3;
						int num7;
						int num8;
						string text;
						ref <PlayBubbleStory>d__9 reference5;
						object obj7;
						object obj;
						int num3;
						int num5;
						switch (num2)
						{
						case 1:
							obj3 = obj2;
							num7 = num4;
							num8 = num6;
							text = "已有气泡剧情流程在处理";
							goto IL_021a;
						case 10:
							reference5 = ref reference2;
							obj7 = null;
							goto IL_01d4;
						case 8:
							reference4.<comp>5__2 = (CultivationStoryComponent)obj4;
							if (!((CultivationStoryComponent)(<comp>5__2)).TryAcquireBubbleStoryPlayback(out <playbackToken>5__3))
							{
								num2 = 0;
								continue;
							}
							break;
						case 7:
							obj3 = obj2;
							num7 = num4;
							num8 = num6;
							text = "养成剧情组件不可用";
							goto IL_021a;
						default:
						{
							CS$<>8__locals3 = new <>c__DisplayClass9_0();
							CS$<>8__locals3.bubbleType = bubbleType;
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								reference2 = ref this;
								num2 = 10;
							}
							else
							{
								scene = clientScene;
								reference2 = ref this;
								num2 = 2;
							}
							continue;
						}
						case 4:
							Log.LogInfo((string)(obj6), (cfg.ip_character.IPCharacterEnum)(num10), (cfg.Cultivation.EBubbleType)(num9), (string)(obj5));
							eCultivationStoryEndType = (ECultivationStoryEndType)ExprUtility.Multiply((-1691519837), (0));
							goto end_IL_0030;
						case 9:
							reference5 = ref reference3;
							obj7 = null;
							goto IL_01d4;
						case 0:
							obj = "[Cultivation][Story] 忽略气泡剧情播放请求，角色={0}，气泡类型={1}，原因={2}";
							num3 = (int)characterIP;
							num5 = (int)CS$<>8__locals3.bubbleType;
							if (<comp>5__2 != null)
							{
								num6 = num5;
								num4 = num3;
								obj2 = obj;
								num2 = 6;
								continue;
							}
							goto IL_0208;
						case 3:
							reference5 = ref reference3;
							obj7 = ((CultivationComponent)(cultivationComponent2)).StoryComp();
							goto IL_01d4;
						case 2:
						{
							ref <PlayBubbleStory>d__9 reference = ref reference2;
							CultivationComponent cultivationComponent = ((Entity)(scene)).CultivationComp();
							if (cultivationComponent == null)
							{
								cultivationComponent2 = cultivationComponent;
								reference3 = ref reference;
								num2 = 9;
							}
							else
							{
								cultivationComponent2 = cultivationComponent;
								reference3 = ref reference;
								num2 = 3;
							}
							continue;
						}
						case 6:
							{
								obj = obj2;
								num3 = num4;
								num5 = num6;
								if (!((Entity)(<comp>5__2)).IsDisposed)
								{
									num6 = num5;
									num4 = num3;
									obj2 = obj;
									num2 = 1;
									continue;
								}
								goto IL_0208;
							}
							IL_021a:
							obj5 = text;
							num9 = num8;
							num10 = num7;
							obj6 = obj3;
							num2 = 4;
							continue;
							IL_0208:
							num6 = num5;
							num4 = num3;
							obj2 = obj;
							num2 = 7;
							continue;
							IL_01d4:
							obj4 = obj7;
							reference4 = ref reference5;
							num2 = 8;
							continue;
						}
						goto IL_022f;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_022f:
					try
					{
						if (num == 0)
						{
							goto IL_03cd;
						}
						num2 = 2;
						System.Action action = default;
						CultivationBubbleStoryPlayer cultivationBubbleStoryPlayer = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								eCultivationStoryEndType = (ECultivationStoryEndType)(0);
								goto end_IL_0238;
							case 6:
								num2 = 3;
								continue;
							case 0:
								if (((CultivationBubbleLogicStoryData)(<story>5__4)).LogicID != 0)
								{
									num2 = 7;
									continue;
								}
								goto IL_03a4;
							case 4:
								<story>5__4 = ((CultivationStoryComponent)(<comp>5__2)).GetBubbleLogicStory((cfg.ip_character.IPCharacterEnum)((int)characterIP), (Func<CultivationBubbleLogicStoryData, bool>)(new Func<CultivationBubbleLogicStoryData, bool>(IsPendingBubble)));
								if (<story>5__4 != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_03a4;
							case 7:
							{
								System.Action action2 = onAccepted;
								if (action2 == null)
								{
									action = action2;
									num2 = 6;
								}
								else
								{
									action = action2;
									num2 = 1;
								}
								continue;
							}
							case 3:
								Log.LogInfo((string)("[Cultivation][PanelStack] Bubble剧情冻结，LogicID={0}"), (((CultivationBubbleLogicStoryData)(<story>5__4)).LogicID));
								((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).FreezePanelStackManagement((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								break;
							case 1:
								action();
								goto case 6;
							case 5:
								eCultivationStoryEndType = (ECultivationStoryEndType)(0);
								goto end_IL_0238;
							default:
								{
									cultivationBubbleStoryPlayer = ((CultivationStoryComponent)(<comp>5__2)).GetOrCreateStoryPlayer<CultivationBubbleStoryPlayer>();
									num2 = ((cultivationBubbleStoryPlayer != null) ? 4 : 5);
									continue;
								}
								IL_03a4:
								num2 = 8;
								continue;
							}
							goto IL_03cd;
							continue;
							end_IL_0238:
							break;
						}
						goto end_IL_022f;
						IL_03cd:
						try
						{
							num2 = ((num == 0) ? 1 : 0);
							ETTask<ECultivationStoryEndType> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_04b7;
								default:
									eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationBubbleStoryPlayer)).Play((ICultivationLogicStoryData)(<story>5__4), (ECultivationStorySourceType)(3), (EStoryDisposeMode)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
									if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_04b7;
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 3:
									{
										eCultivationStoryEndType = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
										break;
									}
									IL_04b7:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_050f;
									}
									break;
								case 0:
									Log.LogInfo((string)("[Cultivation][PanelStack] Bubble剧情解冻，LogicID={0}"), (((CultivationBubbleLogicStoryData)(<story>5__4)).LogicID));
									((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).UnfreezePanelStackManagement();
									break;
								}
								break;
								IL_050f:
								num2 = 0;
							}
						}
						end_IL_022f:;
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
									goto IL_0598;
								}
								break;
							case 0:
								((CultivationStoryComponent)(<comp>5__2)).ReleaseBubbleStoryPlayback((<playbackToken>5__3));
								break;
							}
							break;
							IL_0598:
							num2 = 0;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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
		private struct <PlayChatArrangementStandbyStory>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool showCharacters;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 6);
					List<VGame.Model.StoryCharacterData> list2 = default;
					int num4 = default;
					ETTask eTTask = default;
					int num5 = default;
					List<VGame.Model.StoryCharacterData> list3 = default;
					while (true)
					{
						int num3;
						List<VGame.Model.StoryCharacterData> list;
						switch (num2)
						{
						default:
						{
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(cultivationComponent)).StoryComp();
							CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
							int num6 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
							list2 = ((CultivationStoryComponent)(cultivationStoryComponent)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters()));
							if (!showCharacters)
							{
								num4 = num6;
								num2 = 2;
							}
							else
							{
								num4 = num6;
								num2 = 4;
							}
							continue;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(CultivationStoryUtil.PlayClientStory((num5), (List<VGame.Model.StoryCharacterData>)(list3), (EStoryPlayMode)(1), (EStoryDisposeMode)(1), (string)("夜晚待机")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0138;
						case 4:
							num3 = num4;
							list = list2;
							goto IL_01ba;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0138;
						case 2:
							num3 = num4;
							list = new List<VGame.Model.StoryCharacterData>();
							goto IL_01ba;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ba:
							list3 = list;
							num5 = num3;
							num2 = 5;
							continue;
							IL_0138:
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
		private struct <PlayClientStory>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int logicID;

			public string tag;

			public List<VGame.Model.StoryCharacterData> characters;

			public EStoryPlayMode playMode;

			public EStoryDisposeMode disposeMode;

			private VGame.Core.Pool.PooledObject<List<int>> <__preloadCharacterIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<int> list = default;
					if (num != 0)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								standbyGlobalCutsceneReleased = (byte)(0) != 0;
								goto IL_00a3;
							default:
								Log.LogInfo((string)("[Cultivation][Story] 养成系统剧情 {0} 播放开始，剧情类型：{1}，纯客户端表现，不上报服务端"), (logicID), (string)(tag));
								if (logicID == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID)
								{
									num2 = 2;
									continue;
								}
								goto IL_00a3;
							case 0:
								break;
								IL_00a3:
								num2 = 0;
								continue;
							}
							break;
						}
						StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
						((StoryComponent)(storyComponent)).SetStoryCharacterSlots((List<VGame.Model.StoryCharacterData>)(characters));
						cfg.Cultivation.SceneSubLevel sceneSubLevel = ((CultivationStoryComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp())).GetSceneSubLevel();
						((StoryComponent)(storyComponent)).SetCurSceneSubLevel((cfg.Cultivation.SceneSubLevel)((int)sceneSubLevel));
						<__preloadCharacterIds>5__2 = VGame.Core.Pool.ListPool<int>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							List<VGame.Model.StoryCharacterData>.Enumerator enumerator = characters.GetEnumerator();
							try
							{
								VGame.Model.StoryCharacterData current = default;
								while (true)
								{
									IL_01c8:
									num2 = 2;
									while (true)
									{
										switch (num2)
										{
										case 2:
											if (enumerator.MoveNext())
											{
												num2 = 1;
												continue;
											}
											goto end_IL_015d;
										case 0:
											list.Add(current.CharacterID);
											break;
										default:
											current = enumerator.Current;
											if (current.CharacterID > ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 0;
												continue;
											}
											break;
										}
										goto IL_01c8;
										continue;
										end_IL_015d:
										break;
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
											goto IL_0204;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0204:
									num2 = 0;
								}
							}
							num2 = 2;
						}
						else
						{
							num2 = 3;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0279;
							default:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(new LogicStartArgs(logicID, (ESystemType)ExprUtility.Multiply((-1691519837), (0)), 0, 0, null, null, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0), list)
								{
									PlayMode = playMode,
									DisposeMode = disposeMode
								};
								TraceRt.ViewEnter((ExprUtility.Multiply((508483231), (2023925963))));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0279;
							}
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0279:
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
									goto IL_03e2;
								}
								break;
							case 0:
								((IDisposable)<__preloadCharacterIds>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_03e2:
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
					<__preloadCharacterIds>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__preloadCharacterIds>5__2 = default;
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
		private struct <PlayNightInviteStory>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)> <>t__builder;

			public cfg.ip_character.IPCharacterEnum characterIP;

			private CultivationNightInviteLogicStoryData <story>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(ECultivationStoryEndType, int) tuple;
				try
				{
					int num2 = ((num == 0) ? 7 : 2);
					CultivationCommonStoryPlayer cultivationCommonStoryPlayer = default;
					ETTask<ECultivationStoryEndType> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							cultivationCommonStoryPlayer = CultivationStoryUtil.GetCommonStoryPlayer((ECultivationStoryCharacterRegisterMode)(0), (System.Action)(null), (System.Action)(null));
							num2 = ((cultivationCommonStoryPlayer == null) ? 0 : 3);
							continue;
						case 0:
							tuple = ((ECultivationStoryEndType)(0), 0);
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Play((ICultivationLogicStoryData)(<story>5__2), (ECultivationStorySourceType)(ExprUtility.Xor((-2097817526), (-2097817525))), (EStoryDisposeMode)(0)))).GetAwaiter();
							if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00fa;
						case 3:
						{
							CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp();
							<story>5__2 = ((CultivationStoryComponent)(cultivationStoryComponent)).GetNightInviteLogicStory((cfg.ip_character.IPCharacterEnum)((int)characterIP));
							num2 = ((<story>5__2 == null) ? 5 : 6);
							continue;
						}
						case 5:
							tuple = ((ECultivationStoryEndType)(0), ExprUtility.Multiply((-1691519837), (0)));
							break;
						case 7:
							eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fa;
						case 4:
							{
								tuple = (((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult(), ((CultivationNightInviteLogicStoryData)(<story>5__2)).LogicID);
								break;
							}
							IL_00fa:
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
					<>1__state = -2;
					<story>5__2 = null;
					((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<story>5__2 = null;
				((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayOptionalStory>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)> <>t__builder;

			public EnumZoneCultiavteStoryOriginType originType;

			private CultivationOptionalLogicStoryData <story>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(ECultivationStoryEndType, int) tuple;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<ECultivationStoryEndType> eTTask = default;
					CultivationCommonStoryPlayer cultivationCommonStoryPlayer = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Play((ICultivationLogicStoryData)(<story>5__2), (ECultivationStorySourceType)(4), (EStoryDisposeMode)(0)))).GetAwaiter();
							if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0159;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							cultivationCommonStoryPlayer = CultivationStoryUtil.GetCommonStoryPlayer((ECultivationStoryCharacterRegisterMode)(2), (System.Action)(null), (System.Action)(null));
							num2 = ((cultivationCommonStoryPlayer == null) ? 6 : 0);
							continue;
						case 0:
						{
							CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp();
							<story>5__2 = ((CultivationStoryComponent)(cultivationStoryComponent)).GetOptionalLogicStory((EnumZoneCultiavteStoryOriginType)((int)originType));
							num2 = ((<story>5__2 != null) ? 7 : 5);
							continue;
						}
						case 5:
							tuple = ((ECultivationStoryEndType)(0), ExprUtility.Multiply((-1691519837), (0)));
							break;
						case 6:
							tuple = ((ECultivationStoryEndType)ExprUtility.Multiply((-1691519837), (0)), 0);
							break;
						case 2:
							eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0159;
						case 1:
							{
								tuple = (((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult(), ((CultivationOptionalLogicStoryData)(<story>5__2)).LogicID);
								break;
							}
							IL_0159:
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
					<story>5__2 = null;
					((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<story>5__2 = null;
				((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayPhoneStory>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			private int <frozenLogicId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					CultivationPhoneStoryPlayer cultivationPhoneStoryPlayer = default;
					List<ICultivationLogicStoryData> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 3;
						CultivationStoryComponent cultivationStoryComponent3 = default;
						CultivationStoryComponent cultivationStoryComponent2 = default;
						Func<CultivationStageLogicStoryData, bool> func2 = default;
						while (true)
						{
							CultivationStoryComponent cultivationStoryComponent;
							Func<CultivationStageLogicStoryData, bool> func;
							switch (num2)
							{
							case 1:
								cultivationStoryComponent = cultivationStoryComponent3;
								func = (<>c.<>9__7_0 = (CultivationStageLogicStoryData x) => (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
								goto IL_0116;
							case 0:
								eCultivationStoryEndType = (ECultivationStoryEndType)ExprUtility.Multiply((-1691519837), (0));
								goto end_IL_0024;
							case 4:
								break;
							default:
								goto IL_00e5;
							case 5:
								cultivationStoryComponent = cultivationStoryComponent2;
								func = <>c.<>9__7_0;
								if (func == null)
								{
									func2 = func;
									cultivationStoryComponent3 = cultivationStoryComponent;
									num2 = 1;
									continue;
								}
								goto IL_0116;
							case 2:
								goto end_IL_002d;
								IL_0116:
								func2 = func;
								cultivationStoryComponent3 = cultivationStoryComponent;
								num2 = 2;
								continue;
							}
							cultivationStoryComponent2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp();
							cultivationPhoneStoryPlayer = ((CultivationStoryComponent)(cultivationStoryComponent2)).GetOrCreateStoryPlayer<CultivationPhoneStoryPlayer>();
							num2 = ((cultivationPhoneStoryPlayer == null) ? 0 : 5);
							continue;
							IL_00e5:
							if (num != (1))
							{
								num2 = 4;
								continue;
							}
							goto IL_038d;
							continue;
							end_IL_002d:
							break;
						}
						list = ((CultivationStoryComponent)(cultivationStoryComponent3)).GetStageLogicStoryList((Func<CultivationStageLogicStoryData, bool>)(func2));
						<frozenLogicId>5__2 = 0;
						List<ICultivationLogicStoryData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							ICultivationLogicStoryData current = default;
							while (true)
							{
								IL_01c3:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (CultivationStoryUtil.ShouldHideForStageStory((((ICultivationLogicStoryData)(current)).LogicID)))
										{
											num2 = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										goto end_IL_0159;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num2 = 0;
											continue;
										}
										break;
									case 2:
										<frozenLogicId>5__2 = ((ICultivationLogicStoryData)(current)).LogicID;
										goto end_IL_0159;
									}
									goto IL_01c3;
									continue;
									end_IL_0159:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_01fd;
									}
									break;
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_01fd:
								num2 = 1;
							}
						}
						num2 = 4;
					}
					else
					{
						num2 = 2;
					}
					ETTask<ECultivationStoryEndType> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eCultivationStoryEndType = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
							goto end_IL_023f;
						case 5:
							eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationPhoneStoryPlayer)).Play((List<ICultivationLogicStoryData>)(list), (ECultivationStorySourceType)(2), (EStoryDisposeMode)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_027e;
						case 2:
							eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027e;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							Log.LogInfo((string)("[Cultivation][PanelStack] Phone剧情冻结，LogicID={0}"), (<frozenLogicId>5__2));
							((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).FreezePanelStackManagement((((byte)(1))) != 0);
							break;
						default:
							{
								num2 = ((<frozenLogicId>5__2 == 0) ? 5 : 3);
								continue;
							}
							IL_027e:
							num2 = 1;
							continue;
						}
						goto IL_038d;
						continue;
						end_IL_023f:
						break;
					}
					goto end_IL_0024;
					IL_038d:
					try
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationPhoneStoryPlayer)).Play((List<ICultivationLogicStoryData>)(list), (ECultivationStorySourceType)(2), (EStoryDisposeMode)(0)))).GetAwaiter();
								if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_03b1;
							case 1:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num2 = ((num == (1)) ? 4 : 2);
								continue;
							case 4:
								eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03b1;
							case 3:
								{
									eCultivationStoryEndType = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
									break;
								}
								IL_03b1:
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
									goto IL_04bf;
								}
								break;
							case 0:
								Log.LogInfo((string)("[Cultivation][PanelStack] Phone剧情解冻，LogicID={0}"), (<frozenLogicId>5__2));
								((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).UnfreezePanelStackManagement();
								break;
							}
							break;
							IL_04bf:
							num2 = 0;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <PlayScheduleArrangeStandbyStory>d__15 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						default:
						{
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(cultivationComponent)).StoryComp();
							CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
							int num3 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
							List<VGame.Model.StoryCharacterData> list = ((CultivationStoryComponent)(cultivationStoryComponent)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters()));
							eTTask = ((ETTask)(CultivationStoryUtil.PlayClientStory((num3), (List<VGame.Model.StoryCharacterData>)(list), (EStoryPlayMode)(1), (EStoryDisposeMode)(1), (string)("白天待机")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b6;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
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
		private struct <PlayStageStory>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ECultivationStoryEndType> <>t__builder;

			public System.Action startCallback;

			public System.Action endCallback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ECultivationStoryEndType eCultivationStoryEndType;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					Func<CultivationStageLogicStoryData, bool> func = default;
					CultivationStoryComponent cultivationStoryComponent = default;
					CultivationCommonStoryPlayer cultivationCommonStoryPlayer = default;
					ETTask<ECultivationStoryEndType> eTTask = default;
					while (true)
					{
						CultivationStoryComponent cultivationStoryComponent2;
						Func<CultivationStageLogicStoryData, bool> func2;
						switch (num2)
						{
						case 3:
							cultivationStoryComponent2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp();
							func2 = <>c.<>9__1_0;
							if (func2 == null)
							{
								func = func2;
								cultivationStoryComponent = cultivationStoryComponent2;
								num2 = 0;
								continue;
							}
							goto IL_01e9;
						default:
							cultivationCommonStoryPlayer = CultivationStoryUtil.GetCommonStoryPlayer((ECultivationStoryCharacterRegisterMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (System.Action)(startCallback), (System.Action)(endCallback));
							num2 = ((cultivationCommonStoryPlayer == null) ? 6 : 3);
							continue;
						case 4:
							eTTask = (ETTask<ECultivationStoryEndType>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0101;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							cultivationStoryComponent2 = cultivationStoryComponent;
							func2 = (<>c.<>9__1_0 = (CultivationStageLogicStoryData x) => (((CultivationStageLogicStoryData)(x)).Completed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
							goto IL_01e9;
						case 1:
						{
							List<ICultivationLogicStoryData> list = ((CultivationStoryComponent)(cultivationStoryComponent)).GetStageLogicStoryList((Func<CultivationStageLogicStoryData, bool>)(func));
							eTTask = ((ETTask<ECultivationStoryEndType>)(((CultivationStoryPlayerBase)(cultivationCommonStoryPlayer)).Play((List<ICultivationLogicStoryData>)(list), (ECultivationStorySourceType)(0), (EStoryDisposeMode)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<ECultivationStoryEndType>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0101;
						}
						case 6:
							eCultivationStoryEndType = (ECultivationStoryEndType)(0);
							break;
						case 7:
							{
								eCultivationStoryEndType = ((ETTask<ECultivationStoryEndType>)(eTTask)).GetResult();
								break;
							}
							IL_01e9:
							func = func2;
							cultivationStoryComponent = cultivationStoryComponent2;
							num2 = 1;
							continue;
							IL_0101:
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
					((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <PrewarmBubbleItems>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.Cultivation.EActionStage actionStage;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_038c;
					}
					int num2 = 2;
					PanelMgr panelMgr2 = default;
					YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
					object obj2 = default;
					int num3 = default;
					int num4 = default;
					CultivationCharacterData current = default;
					int num5 = default;
					List<ETTask> list = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 4:
							obj = ((PanelMgr)(panelMgr2)).AsyncPoolMgr;
							goto IL_00aa;
						case 0:
							obj = null;
							goto IL_00aa;
						default:
						{
							PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
							if (panelMgr == null)
							{
								panelMgr2 = panelMgr;
								num2 = 0;
							}
							else
							{
								panelMgr2 = panelMgr;
								num2 = 4;
							}
							continue;
						}
						case 3:
							yIUIAsyncObjectPoolManager = (YIUIAsyncObjectPoolManager)obj2;
							if (yIUIAsyncObjectPoolManager == null)
							{
								goto end_IL_002d;
							}
							num2 = 1;
							continue;
						case 1:
							{
								CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
								CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(cultivationComponent)).StoryComp();
								CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
								num3 = 0;
								num4 = 0;
								IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetInteractableCharacters().GetEnumerator();
								try
								{
									while (true)
									{
										IL_0148:
										num2 = 2;
										while (true)
										{
											switch (num2)
											{
											case 4:
												num4 += 1;
												break;
											case 1:
												if (((CultivationStoryComponent)(cultivationStoryComponent)).GetBubbleLogicStory((cfg.ip_character.IPCharacterEnum)((int)current.IP), (Func<CultivationBubbleLogicStoryData, bool>)(new Func<CultivationBubbleLogicStoryData, bool>(IsPendingRPBubble))) != null)
												{
													num2 = 4;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												if (((CultivationStoryComponent)(cultivationStoryComponent)).GetBubbleLogicStory((cfg.ip_character.IPCharacterEnum)((int)current.IP), (Func<CultivationBubbleLogicStoryData, bool>)(new Func<CultivationBubbleLogicStoryData, bool>(IsPendingNormalBubble))) != null)
												{
													num2 = 3;
													continue;
												}
												goto IL_0134;
											case 3:
												num3 += ExprUtility.Xor((-2097817526), (-2097817525));
												goto IL_0134;
											case 2:
												{
													if (enumerator.MoveNext())
													{
														num2 = 0;
														continue;
													}
													goto end_IL_0117;
												}
												IL_0134:
												num2 = 1;
												continue;
											}
											goto IL_0148;
											continue;
											end_IL_0117:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								switch (0)
								{
								}
								num5 = ExprUtility.Multiply((-1691519837), (0));
								StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
								int num6 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
								enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters().GetEnumerator();
								try
								{
									while (true)
									{
										IL_02ee:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
											{
												CultivationCharacterData current2 = enumerator.Current;
												if (CultivationStoryUtil.HasDialogBubble((StoryComponent)(storyComponent), (CultivationCharacterData)(current2), (num6), (cfg.Cultivation.EActionStage)((int)actionStage)))
												{
													num2 = 2;
													continue;
												}
												break;
											}
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_02a0;
												}
												num2 = 1;
												continue;
											case 2:
												num5 += 1;
												break;
											}
											goto IL_02ee;
											continue;
											end_IL_02a0:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								switch (0)
								{
								}
								<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
								break;
							}
							IL_00aa:
							obj2 = obj;
							num2 = 3;
							continue;
						}
						goto IL_038c;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_038c:
					try
					{
						num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03ce;
							default:
								CultivationStoryUtil.AddPrewarmTask<CultivationStoryBubbleItem>((List<ETTask>)(list), (YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager), (num3));
								CultivationStoryUtil.AddPrewarmTask<CultivationRPStoryBubbleItem>((List<ETTask>)(list), (YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager), (num4));
								CultivationStoryUtil.AddPrewarmTask<CultivationDialogDetailItem>((List<ETTask>)(list), (YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager), (num5));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_03ce;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_03ce:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_04da;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_04da:
							num2 = 1;
						}
					}
					end_IL_0024:;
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
		private struct <ReloadStandbyStory>d__13 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0229;
						default:
							num2 = ((num == (1)) ? 7 : 9);
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021d;
						case 6:
							if (CultivationUtil.IsChatArrangeStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)))
							{
								num2 = 8;
								break;
							}
							goto end_IL_0030;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 10:
							eTTask = ((ETTask)(CultivationStoryUtil.PlayScheduleArrangeStandbyStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0229;
						case 8:
							eTTask = ((ETTask)(CultivationStoryUtil.PlayChatArrangementStandbyStory((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_021d;
						case 9:
							CultivationDisplayUtility.ClearCutNextGlobalCamera();
							eScheduleStageType = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleStage();
							num2 = ((!CultivationUtil.IsScheduleArrangeStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType))) ? 6 : 10);
							break;
						case 1:
							{
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_021d:
							num2 = 5;
							break;
							IL_0229:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0030:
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

		private static bool standbyGlobalCutsceneReleased;

		public static bool ShouldHideForStageStory(int logicId)
		{
			int num = 0;
			List<CultivationUnitStoryData> list = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData = default;
			object obj7 = default;
			<>c__DisplayClass0_0 obj3 = default;
			Scene clientScene = default;
			CultivationComponent cultivationComponent2 = default;
			object obj5 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 2:
					list = ((ICultivationLogicStoryData)(cultivationStageLogicStoryData)).GetPlayableUnitStories();
					if (list != null)
					{
						num = 6;
						break;
					}
					goto IL_00ff;
				case 3:
					obj = ((CultivationStoryComponent)(obj7)).GetLogicStageStory((Func<CultivationStageLogicStoryData, bool>)(new Func<CultivationStageLogicStoryData, bool>(obj3.<ShouldHideForStageStory>b__0)));
					goto IL_0179;
				default:
				{
					obj3 = new <>c__DisplayClass0_0();
					obj3.logicId = logicId;
					clientScene = YIUIComponent.ClientScene;
					CultivationComponent cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 10;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 4;
					}
					break;
				}
				case 11:
					obj = null;
					goto IL_0179;
				case 9:
				{
					object obj6 = obj5;
					if (obj6 == null)
					{
						obj7 = obj6;
						num = 11;
					}
					else
					{
						obj7 = obj6;
						num = 3;
					}
					break;
				}
				case 8:
					return (byte)(0) != 0;
				case 4:
					obj2 = ((CultivationComponent)(cultivationComponent2)).StoryComp();
					goto IL_014f;
				case 7:
					cultivationStageLogicStoryData = (CultivationStageLogicStoryData)obj4;
					num = ((cultivationStageLogicStoryData == null) ? 8 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					if (list.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_00ff;
				case 10:
					obj2 = null;
					goto IL_014f;
				case 1:
					{
						StoryComponent storyComponent = ((Entity)(clientScene)).GetComponent<StoryComponent>();
						List<CultivationUnitStoryData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0208:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01a5;
										}
										num = 0;
										continue;
									case 1:
										return (byte)(1) != 0;
									}
									CultivationUnitStoryData current = enumerator.Current;
									if (!((StoryComponent)(storyComponent)).IsPhoneStory((current.StoryID)))
									{
										num = 1;
										continue;
									}
									goto IL_0208;
									continue;
									end_IL_01a5:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_00ff:
					num = 5;
					break;
					IL_014f:
					obj5 = obj2;
					num = 9;
					break;
					IL_0179:
					obj4 = obj;
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayStageStory>d__1))]
		public unsafe static ETTask<ECultivationStoryEndType> PlayStageStory(System.Action startCallback = null, System.Action endCallback = null)
		{
			<PlayStageStory>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.startCallback = startCallback;
			obj.endCallback = endCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterArrangementStage>d__2))]
		public unsafe static ETTask EnterArrangementStage(System.Action completeCallback = null)
		{
			<EnterArrangementStage>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.completeCallback = completeCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool TryResumeStandbyStory()
		{
			int num = (standbyGlobalCutsceneReleased ? 11 : 1);
			CultivationStoryComponent cultivationStoryComponent = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			StoryComponent storyComponent = default;
			List<CStoryLogicParam> list = default;
			CultivationComponent cultivationComponent = default;
			CStoryLogicParam current = default;
			Story story = default;
			Story story2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogInfo((string)("[Cultivation][Story] 待机站位模板已被叠播剧情改写，放弃 Resume，走 Reload"));
					return (byte)(0) != 0;
				case 4:
				{
					List<VGame.Model.StoryCharacterData> list2 = ((CultivationStoryComponent)(cultivationStoryComponent)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters()));
					num = ((!CultivationStoryUtil.IsCharacterSlotsMatch((StoryComponent)(storyComponent), (List<VGame.Model.StoryCharacterData>)(list2))) ? 9 : 10);
					break;
				}
				case 7:
				{
					int num3 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
					list = ((StoryComponent)(storyComponent)).GetStoryListFormLogicId((num3));
					if (list != null)
					{
						num = 12;
						break;
					}
					goto IL_0191;
				}
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 12:
					if (list.Count == 0)
					{
						goto IL_0191;
					}
					num = 4;
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					cultivationStoryComponent = ((CultivationComponent)(cultivationComponent)).StoryComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					num = ((cultivationStoryComponent == null || cultivationScriptComponent == null) ? 2 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num = ((cultivationComponent == null || storyComponent == null) ? 0 : 5);
					break;
				case 5:
					num = ((!CultivationDisplayUtility.IsStandbyStationTemplateActive((StoryComponent)(storyComponent))) ? 3 : 8);
					break;
				case 10:
					{
						int num2 = 0;
						List<CStoryLogicParam>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_032d:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
										return (byte)(0) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0270;
									default:
										current = enumerator.Current;
										num = ((((StoryComponent)(storyComponent)).GetPrepareStory((((CStoryLogicParam)(current)).StoryID), (((byte)(0))) != 0) == null) ? 4 : 3);
										continue;
									case 5:
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 0:
										if (((Story)(story)).IsPaused())
										{
											num = 5;
											continue;
										}
										break;
									case 4:
										story = ((StoryComponent)(storyComponent)).GetStory((((CStoryLogicParam)(current)).StoryID));
										if (story != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_032d;
									continue;
									end_IL_0270:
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
						switch ((num2 == 0) ? 1 : 0)
						{
						default:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 0:
							((StoryComponent)(storyComponent)).SetCurSceneSubLevel((cfg.Cultivation.SceneSubLevel)((int)((CultivationStoryComponent)(cultivationStoryComponent)).GetSceneSubLevel()));
							DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_043b:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											((Story)(story2)).ResumeStory();
											break;
										default:
										{
											CStoryLogicParam current2 = enumerator.Current;
											story2 = ((StoryComponent)(storyComponent)).GetStory((((CStoryLogicParam)(current2)).StoryID));
											if (story2 != null)
											{
												num = 2;
												continue;
											}
											break;
										}
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_0426;
										}
										goto IL_043b;
										continue;
										end_IL_0426:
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
							switch (0)
							{
							default:
								Log.LogInfo((string)("[Cultivation][Story] 待机剧情仅被暂停，直接 Resume，跳过 Reload，GraphCount: {0}"), (num2));
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
						}
					}
					IL_0191:
					num = 6;
					break;
				}
			}
		}

		private static bool IsCharacterSlotsMatch(StoryComponent storyComp, List<VGame.Model.StoryCharacterData> characters)
		{
			int num = 9;
			CharacterTeamSlot characterTeamSlot = default;
			VGame.Model.StoryCharacterData storyCharacterData = default;
			List<CharacterTeamSlot> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((CharacterTeamSlot)(characterTeamSlot)).GetPosition() != storyCharacterData.Position)
					{
						goto IL_0049;
					}
					num = 1;
					break;
				default:
					list = ((StoryComponent)(storyComp)).CharacterSlots;
					if (list != null && characters != null)
					{
						num = 7;
						break;
					}
					goto IL_0176;
				case 10:
					storyCharacterData = characters[num2];
					characterTeamSlot = list[num2];
					num = ((storyCharacterData == null || characterTeamSlot == null) ? 6 : 11);
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0190;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((num2 >= characters.Count) ? 2 : 10);
					break;
				case 11:
					if (((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID() == storyCharacterData.CharacterID)
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 7:
					if (list.Count == characters.Count)
					{
						num = 8;
						break;
					}
					goto IL_0176;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 8:
					num2 = 0;
					goto IL_0190;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_0049:
					num = 4;
					break;
					IL_0176:
					num = 3;
					break;
					IL_0190:
					num = 0;
					break;
				}
			}
		}

		private static bool IsStandbyStoryActive()
		{
			int num = 1;
			StoryComponent storyComponent = default;
			List<CStoryLogicParam> list = default;
			CStoryLogicParam current2 = default;
			Story story = default;
			TriggerGraph current = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					int num2 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
					list = ((StoryComponent)(storyComponent)).GetStoryListFormLogicId((num2));
					num = ((list == null) ? 2 : 0);
					break;
				}
				case 2:
					return (byte)(0) != 0;
				case 0:
				{
					List<CStoryLogicParam>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator.Current;
										num = ((((StoryComponent)(storyComponent)).GetPrepareStory((((CStoryLogicParam)(current2)).StoryID), (((byte)(0))) != 0) != null) ? 0 : 1);
										continue;
									case 1:
										story = ((StoryComponent)(storyComponent)).GetStory((((CStoryLogicParam)(current2)).StoryID));
										if (story != null)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										return (byte)(1) != 0;
									case 2:
									{
										List<TriggerGroup>.Enumerator enumerator2 = ((Story)(story)).TriggerGroups.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
												{
													if (!enumerator2.MoveNext())
													{
														break;
													}
													switch (0)
													{
													}
													List<TriggerGraph>.Enumerator enumerator3 = ((TriggerGroup)(enumerator2.Current)).TriggerGraphs.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0205:
															num = 2;
															while (true)
															{
																switch (num)
																{
																default:
																	current = enumerator3.Current;
																	if (current != null)
																	{
																		num = 0;
																		continue;
																	}
																	break;
																case 1:
																	if (!((Graph)(current)).isPaused)
																	{
																		num = 4;
																		continue;
																	}
																	break;
																case 2:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_0191;
																	}
																	num = 3;
																	continue;
																case 0:
																	if (((Graph)(current)).isRunning)
																	{
																		num = 1;
																		continue;
																	}
																	break;
																case 4:
																	return (byte)(1) != 0;
																}
																goto IL_0205;
																continue;
																end_IL_0191:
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
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													continue;
												}
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
								}
								continue;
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayPhoneStory>d__7))]
		public unsafe static ETTask<ECultivationStoryEndType> PlayPhoneStory()
		{
			<PlayPhoneStory>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void StopPhoneStory()
		{
			int num = 1;
			CultivationPhoneStoryPlayer cultivationPhoneStoryPlayer = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((CultivationStoryPlayerBase)(cultivationPhoneStoryPlayer)).Stop();
					return;
				}
				CultivationPhoneStoryPlayer cultivationPhoneStoryPlayer2 = ((CultivationStoryComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp())).GetStoryPlayer<CultivationPhoneStoryPlayer>();
				if (cultivationPhoneStoryPlayer2 == null)
				{
					cultivationPhoneStoryPlayer = cultivationPhoneStoryPlayer2;
					num = 2;
				}
				else
				{
					cultivationPhoneStoryPlayer = cultivationPhoneStoryPlayer2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayBubbleStory>d__9))]
		public unsafe static ETTask<ECultivationStoryEndType> PlayBubbleStory(cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.EBubbleType bubbleType, System.Action onAccepted = null)
		{
			<PlayBubbleStory>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ECultivationStoryEndType>.Create();
			obj.characterIP = characterIP;
			obj.bubbleType = bubbleType;
			obj.onAccepted = onAccepted;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ECultivationStoryEndType>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayNightInviteStory>d__10))]
		public unsafe static ETTask<(ECultivationStoryEndType, int)> PlayNightInviteStory(cfg.ip_character.IPCharacterEnum characterIP)
		{
			<PlayNightInviteStory>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>.Create();
			obj.characterIP = characterIP;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayOptionalStory>d__11))]
		public unsafe static ETTask<(ECultivationStoryEndType, int)> PlayOptionalStory(EnumZoneCultiavteStoryOriginType originType)
		{
			<PlayOptionalStory>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>.Create();
			obj.originType = originType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<(ECultivationStoryEndType, int)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static CultivationCommonStoryPlayer GetCommonStoryPlayer(ECultivationStoryCharacterRegisterMode characterMode, System.Action startCallback = null, System.Action endCallback = null)
		{
			int num = 1;
			CultivationCommonStoryPlayer cultivationCommonStoryPlayer = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationCommonStoryPlayer = ((CultivationStoryComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).StoryComp())).GetOrCreateStoryPlayer<CultivationCommonStoryPlayer>();
					if (cultivationCommonStoryPlayer == null)
					{
						return null;
					}
					break;
				case 0:
					((CultivationCommonStoryPlayer)(cultivationCommonStoryPlayer)).CharacterMode = (ECultivationStoryCharacterRegisterMode)((int)characterMode);
					((CultivationCommonStoryPlayer)(cultivationCommonStoryPlayer)).StartCallback = (System.Action)(startCallback);
					((CultivationCommonStoryPlayer)(cultivationCommonStoryPlayer)).EndCallback = (System.Action)(endCallback);
					return cultivationCommonStoryPlayer;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ReloadStandbyStory>d__13))]
		public unsafe static ETTask ReloadStandbyStory()
		{
			<ReloadStandbyStory>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void MarkCutNextGlobalCamera(CultivationStageSwitchContext context)
		{
			CultivationDisplayUtility.MarkCutNextGlobalCamera((context));
		}

		[AsyncStateMachine(typeof(<PlayScheduleArrangeStandbyStory>d__15))]
		public unsafe static ETTask PlayScheduleArrangeStandbyStory()
		{
			<PlayScheduleArrangeStandbyStory>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayChatArrangementStandbyStory>d__16))]
		public unsafe static ETTask PlayChatArrangementStandbyStory(bool showCharacters = true)
		{
			<PlayChatArrangementStandbyStory>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.showCharacters = showCharacters;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ReleaseStandbyGlobalCutscene()
		{
			int num = 0;
			StoryComponent storyComponent = default;
			List<CStoryLogicParam> list = default;
			Story story = default;
			TriggerGroup current = default;
			TriggerGraph current2 = default;
			CultivationDisplayGlobalNode cultivationDisplayGlobalNode = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					int num3 = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
					list = ((StoryComponent)(storyComponent)).GetStoryListFormLogicId((num3));
					if (list == null)
					{
						return;
					}
					num = 2;
					break;
				}
				case 2:
				{
					List<CStoryLogicParam>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
								{
									CStoryLogicParam current3 = enumerator.Current;
									story = ((StoryComponent)(storyComponent)).GetStory((((CStoryLogicParam)(current3)).StoryID));
									if (story != null)
									{
										goto IL_00a0;
									}
									break;
								}
								case 0:
								{
									List<TriggerGroup>.Enumerator enumerator2 = ((Story)(story)).TriggerGroups.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												num = 0;
												while (true)
												{
													switch (num)
													{
													default:
														current = enumerator2.Current;
														if (current != null)
														{
															goto IL_0114;
														}
														break;
													case 1:
													{
														List<TriggerGraph>.Enumerator enumerator3 = ((TriggerGroup)(current)).TriggerGraphs.GetEnumerator();
														try
														{
															while (true)
															{
																switch (0)
																{
																default:
																	if (!enumerator3.MoveNext())
																	{
																		break;
																	}
																	num = 2;
																	while (true)
																	{
																		switch (num)
																		{
																		default:
																			current2 = enumerator3.Current;
																			if (current2 != null)
																			{
																				num = 0;
																				continue;
																			}
																			break;
																		case 0:
																			if (((Graph)(current2)).allNodes != null)
																			{
																				num = 1;
																				continue;
																			}
																			break;
																		case 1:
																		{
																			List<Node>.Enumerator enumerator4 = ((Graph)(current2)).allNodes.GetEnumerator();
																			try
																			{
																				while (true)
																				{
																					IL_01e8:
																					num = 1;
																					while (true)
																					{
																						switch (num)
																						{
																						case 1:
																							if (!enumerator4.MoveNext())
																							{
																								goto end_IL_01ca;
																							}
																							num = 0;
																							continue;
																						case 3:
																						{
																							Log.LogInfo((string)("[Cultivation][Story] 叠播前销毁养成全局镜头 Cutscene，StoryID：{0}"), (((Story)(story)).StoryId));
																							DialogueUtil.UnloadCutsceneNode((Scene)(YIUIComponent.ClientScene), (ICutsceneNode)(cultivationDisplayGlobalNode), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (-1));
																							((CutsceneNodeBase)(cultivationDisplayGlobalNode)).cutscene = (Cutscene)(null);
																							((CutsceneNodeBase)(cultivationDisplayGlobalNode)).hasEnter = (((byte)(0))) != 0;
																							CultivationDisplayGlobalNode cultivationDisplayGlobalNode2 = cultivationDisplayGlobalNode;
																							int num2 = 0;
																							TraceRt.ViewEnter((207470326));
																							((FlowNode)(cultivationDisplayGlobalNode2)).prepared = (((byte)num2)) != 0;
																							TraceRt.ViewExit();
																							standbyGlobalCutsceneReleased = (byte)(1) != 0;
																							break;
																						}
																						default:
																							cultivationDisplayGlobalNode = enumerator4.Current as CultivationDisplayGlobalNode;
																							if (cultivationDisplayGlobalNode != null)
																							{
																								num = 2;
																								continue;
																							}
																							break;
																						case 2:
																							if (!(UnityEngine.Object)(((CutsceneNodeBase)(cultivationDisplayGlobalNode)).cutscene) == (UnityEngine.Object)(null))
																							{
																								num = 3;
																								continue;
																							}
																							break;
																						}
																						goto IL_01e8;
																						continue;
																						end_IL_01ca:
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
																					((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																					break;
																				}
																			}
																			break;
																		}
																		}
																		break;
																	}
																	continue;
																}
																break;
															}
														}
														finally
														{
															switch (0)
															{
															default:
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
													IL_0114:
													num = 1;
												}
												continue;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
								}
								break;
								IL_00a0:
								num = 0;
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

		[AsyncStateMachine(typeof(<PlayClientStory>d__18))]
		private unsafe static ETTask PlayClientStory(int logicID, List<VGame.Model.StoryCharacterData> characters, EStoryPlayMode playMode, EStoryDisposeMode disposeMode = EStoryDisposeMode.None, string tag = "客户端剧情")
		{
			<PlayClientStory>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.logicID = logicID;
			obj.characters = characters;
			obj.playMode = playMode;
			obj.disposeMode = disposeMode;
			obj.tag = tag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenBubblePanel>d__19))]
		public unsafe static ETTask OpenBubblePanel()
		{
			<OpenBubblePanel>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void CloseBubblePanel()
		{
			int num = 0;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ETTask)(((PanelMgr)(panelMgr)).ClosePanelAsync<CultivationBubblePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
				PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
				if (panelMgr2 == null)
				{
					panelMgr = panelMgr2;
					num = 2;
				}
				else
				{
					panelMgr = panelMgr2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<PrewarmBubbleItems>d__21))]
		public unsafe static ETTask PrewarmBubbleItems(cfg.Cultivation.EActionStage actionStage)
		{
			<PrewarmBubbleItems>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.actionStage = actionStage;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsPendingNormalBubble(CultivationBubbleLogicStoryData bubble)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CultivationBubbleLogicStoryData)(bubble)).BubbleType == (cfg.Cultivation.EBubbleType)(0);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!((CultivationBubbleLogicStoryData)(bubble)).Completed) ? 1 : 0);
			}
		}

		public static bool IsPendingRPBubble(CultivationBubbleLogicStoryData bubble)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((CultivationBubbleLogicStoryData)(bubble)).BubbleType == (cfg.Cultivation.EBubbleType)(1)) ? 0 : 2);
					break;
				case 2:
					return ((CultivationBubbleLogicStoryData)(bubble)).BubbleType == (cfg.Cultivation.EBubbleType)2;
				default:
					num = ((!((CultivationBubbleLogicStoryData)(bubble)).Completed) ? 3 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		public static bool CanShowDialogBubble(CultivationCharacterData character, cfg.Cultivation.EActionStage actionStage)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CultivationCharacterData)(character)).IsDayAvailable();
				case 1:
					return ((CultivationCharacterData)(character)).IsVisible();
				}
				num = ((actionStage == (cfg.Cultivation.EActionStage)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
			}
		}

		private static bool HasDialogBubble(StoryComponent storyComp, CultivationCharacterData character, int scheduleID, cfg.Cultivation.EActionStage actionStage)
		{
			int num = ((storyComp != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (CultivationStoryUtil.CanShowDialogBubble((CultivationCharacterData)(character), (cfg.Cultivation.EActionStage)((int)actionStage)) ? 2 : 1);
					break;
				case 2:
				{
					List<BubbleDialogue>.Enumerator enumerator = ((StoryComponent)(storyComp)).GetCharacterTriggerBubble((scheduleID), (cfg.Cultivation.EActionStage)((int)actionStage), (CultivationCharacterData)(character)).GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c8:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									return (byte)(1) != 0;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0089;
								}
								if (enumerator.Current != null)
								{
									num = 2;
									continue;
								}
								goto IL_00c8;
								continue;
								end_IL_0089:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		private static void AddPrewarmTask<T>(List<ETTask> taskList, YIUIAsyncObjectPoolManager poolMgr, int count) where T : UIBase
		{
			if (count > ExprUtility.Multiply((-1691519837), (0)))
			{
				taskList.Add(poolMgr.PrewarmAsync<T>(count, count));
			}
		}
	}
}
