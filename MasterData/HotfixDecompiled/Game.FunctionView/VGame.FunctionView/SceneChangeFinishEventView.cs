namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SceneChangeFinishEventView : AAsyncEvent<Evt_SceneChangeFinishView>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_SceneChangeFinishView args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask eTTask = default;
					RenderManager renderManager = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						case 0:
							SceneChangeFinishEventView.ApplySceneSettings((Scene)(scene), (args));
							eTTask = ((ETTask)(((TerrainViewComponent)(((Entity)(scene)).GetComponent<TerrainViewComponent>())).WaitComplete())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00cf;
						default:
						{
							RenderManager renderManager2 = RenderManager.Instance;
							if ((object)renderManager2 == null)
							{
								renderManager = renderManager2;
								num2 = 2;
							}
							else
							{
								renderManager = renderManager2;
								num2 = 3;
							}
							continue;
						}
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							num2 = 0;
							continue;
						case 3:
							((RenderManager)(renderManager)).TryGetPlanarReflections();
							goto case 2;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cf:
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_SceneChangeFinishView args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeFinishEventView.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ApplySceneSettings(Scene scene, Evt_SceneChangeFinishView args)
		{
			int num = 2;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					PerformanceManager.EnableShippingMode(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_012e;
				case 1:
					PerformanceManager.EnableShippingMode((((byte)(1))) != 0);
					goto IL_012e;
				case 0:
					{
						PerformanceManager.InBattleOptimize();
						((EventDispatcherSystem)(EventDispatcherSystem.Instance)).FireEventGlobal((default));
						VivoGameSdkController.AutoInitialize();
						return;
					}
					IL_012e:
					num = 0;
					continue;
				}
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene scene2 = ((Entity)(scene)).ClientScene();
				Evt_UILayerActive evt_UILayerActive = new Evt_UILayerActive
				{
					layer = ExprUtility.Add((2018297415), (-2018297411))
				};
				TraceRt.ViewEnter((495561181));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_UILayerActive));
				TraceRt.ViewExit();
				RenderManager.isInBattleScene = args.gameSceneType == 4;
				FPSSetting.SetBootScene((((args.gameSceneType == 2) ? ((byte)1) : ((byte)0))) != 0);
				((DeviceProfileManager)(DeviceProfileManager.Instance)).OnDeviceGradeChange((-1));
				flag = (GameOptions.EnableDebug ? 1 : 0) == 0;
				num = ((!UwaManager.GetUwaTestEnabled()) ? 3 : 1);
			}
		}
	}
}
