namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class UnloadSceneEvent : AAsyncEvent<Evt_UnloadScene>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_UnloadScene args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						0 => 15, 
						2 => 3, 
						3 => 1, 
						1 => 23, 
						4 => 13, 
						_ => 0, 
					};
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					StoryComponent storyComponent = default;
					UILoadingComponent uILoadingComponent2 = default;
					YIUIComponent yIUIComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0248;
						case 23:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023c;
						case 17:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((ExprUtility.Xor((-2097817526), (-2097817525))), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_041a;
						case 18:
							((StoryComponent)(storyComponent)).ReleaseAll();
							goto case 11;
						case 11:
							num2 = 8;
							continue;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0155;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 20:
							Log.Error((string)("[UnloadSceneEvent] Loader recycle wait failed; clear the currently safe cached resources, while late returns will use normal TTL and capacity eviction."));
							goto IL_01ed;
						case 9:
						{
							((ETTask)(eTTask)).GetResult();
							StoryComponent storyComponent2 = ((Entity)(this.scene)).GetComponent<StoryComponent>();
							if (storyComponent2 == null)
							{
								storyComponent = storyComponent2;
								num2 = 11;
							}
							else
							{
								storyComponent = storyComponent2;
								num2 = 18;
							}
							continue;
						}
						case 22:
							VGameSceneTagReport.End();
							eTTask = ((AsyncOperation)(Resources.UnloadUnusedAssets())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0155;
						case 5:
							((ETTask)(eTTask)).GetResult();
							AssetCache.ClearCachedPool();
							TraceRt.ViewEnter((ExprUtility.Xor((883738321), (625429135))));
							JSONSerializer.FlushMem();
							TraceRt.ViewExit();
							StationTemplateManager.DestroyInstance();
							StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.DestroyInstance();
							DirectorCamera.DestroyCurrent();
							DialogueManager.DestroyInstance();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_0135;
						case 10:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 20;
								continue;
							}
							goto IL_01ed;
						default:
							VGameSceneTagReport.Stop();
							BattleSettleSceneHelper.DestorySettleScene();
							eTTask = ((ETTask)(((SceneLoaderComponent)(((Entity)(this.scene)).GetComponent<SceneLoaderComponent>())).UnloadAllScenesAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0248;
						case 24:
							((UILoadingComponent)(uILoadingComponent2)).TrimDynamicFontAtlasesIfCovered();
							goto case 6;
						case 21:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
						case 19:
							num2 = 22;
							continue;
						case 25:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_041a;
						case 14:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
						{
							UILoadingComponent uILoadingComponent = ((YIUIComponent)(yIUIComponent)).GetUIComponent<UILoadingComponent>();
							if (uILoadingComponent == null)
							{
								uILoadingComponent2 = uILoadingComponent;
								num2 = 19;
							}
							else
							{
								uILoadingComponent2 = uILoadingComponent;
								num2 = 24;
							}
							continue;
						}
						case 8:
						{
							BattleCutsceneStreaming.EndBattle();
							((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).Clear();
							DialogueUtil.ClearObjCache((((byte)(0))) != 0);
							DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).Clear();
							GameObjectPoolHelper.ReleaseAll();
							AssetScopeBinder.ReleaseAllLoaders((GameObject)(UnloadSceneEvent.GetKeepPanelRoot((string)(args.KeepPanelName))));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Entity)(this.scene)).ClientScene();
							TraceRt.ViewEnter((117113664));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Entity)(this.scene)).ClientScene();
							TraceRt.ViewEnter((ExprUtility.Xor((1649333362), (1960801467))));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
							TraceRt.ViewExit();
							((LoaderManageComponent)(ET.Singleton<LoaderManageComponent>.Instance)).UnloadAll();
							eTTask2 = ((ETTask<bool>)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).WaitForAllRecyclesAsync((10000)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 25;
								continue;
							}
							goto IL_023c;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						case 7:
						{
							((ETTask)(eTTask)).GetResult();
							ShaderPreLoader.ReleaseBattleShaders();
							ShaderPreLoader.InvalidateWarmedVariants((string)("卸载场景后卸载未使用资源"));
							YIUIComponent instance = YIUIComponent.Instance;
							if (instance == null)
							{
								yIUIComponent = instance;
								num2 = 6;
							}
							else
							{
								yIUIComponent = instance;
								num2 = 16;
							}
							continue;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								GC.Collect();
								ShaderPreLoader.InvalidateWarmedVariants((string)("RenderManager 清理未使用资源"));
								break;
							}
							IL_0155:
							num2 = 2;
							continue;
							IL_0248:
							num2 = 9;
							continue;
							IL_041a:
							num2 = 5;
							continue;
							IL_0135:
							num2 = 7;
							continue;
							IL_023c:
							num2 = 10;
							continue;
							IL_01ed:
							num2 = 17;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_UnloadScene args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnloadSceneEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static GameObject GetKeepPanelRoot(string panelName)
		{
			int num = 1;
			PanelMgr panelMgr2 = default;
			BasePanel basePanel = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return null;
				case 0:
					return null;
				case 3:
				{
					BasePanel basePanel2 = ((PanelMgr)(panelMgr2)).GetPanel((string)(panelName));
					if (basePanel2 == null)
					{
						basePanel = basePanel2;
						num = 4;
					}
					else
					{
						basePanel = basePanel2;
						num = 5;
					}
					break;
				}
				default:
					if (!string.IsNullOrWhiteSpace(panelName))
					{
						num = 2;
						break;
					}
					return null;
				case 2:
				{
					PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr == null)
					{
						panelMgr2 = panelMgr;
						num = 0;
					}
					else
					{
						panelMgr2 = panelMgr;
						num = 3;
					}
					break;
				}
				case 5:
					return basePanel.OwnerGameObject;
				}
			}
		}
	}
}
