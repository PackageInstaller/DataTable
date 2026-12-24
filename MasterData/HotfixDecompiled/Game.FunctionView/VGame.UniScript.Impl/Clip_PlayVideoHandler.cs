namespace VGame.UniScript.Impl
{
	public class Clip_PlayVideoHandler : AActionClipHandler<Clip_PlayVideo>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public Scene clientScene;

			internal void <Play>b__0()
			{
				int num = 1;
				Scene scene = default;
				EventDispatcherComponent eventDispatcherComponent = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						return;
					default:
					{
						Scene scene2 = clientScene;
						if (scene2 == null)
						{
							scene = scene2;
							num = 4;
						}
						else
						{
							scene = scene2;
							num = 3;
						}
						break;
					}
					case 0:
						return;
					case 3:
					{
						EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).RootDispatcher();
						if (eventDispatcherComponent2 == null)
						{
							eventDispatcherComponent = eventDispatcherComponent2;
							num = 0;
						}
						else
						{
							eventDispatcherComponent = eventDispatcherComponent2;
							num = 2;
						}
						break;
					}
					case 2:
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
						return;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Clip_PlayVideo clip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 11 : 6);
					<>c__DisplayClass1_0 obj6 = default;
					object clientScene2 = default;
					<>c__DisplayClass1_0 obj = default;
					Scene scene = default;
					<>c__DisplayClass1_0 obj3 = default;
					ETTask eTTask = default;
					Scene scene3 = default;
					EventDispatcherComponent eventDispatcherComponent2 = default;
					while (true)
					{
						<>c__DisplayClass1_0 obj2;
						object obj4;
						switch (num2)
						{
						case 10:
						{
							obj6.clientScene = (Scene)clientScene2;
							Scene scene4 = obj.clientScene;
							if (scene4 == null)
							{
								scene = scene4;
								num2 = 7;
							}
							else
							{
								scene = scene4;
								num2 = 1;
							}
							continue;
						}
						case 5:
							obj2 = obj3;
							obj4 = null;
							goto IL_025d;
						case 4:
						case 7:
							num2 = 3;
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 0:
							obj2 = obj3;
							obj4 = ((Entity)(scene3)).ClientScene();
							goto IL_025d;
						default:
						{
							obj = new <>c__DisplayClass1_0();
							<>c__DisplayClass1_0 obj5 = obj;
							Scene scene2 = BattleViewActor.Scene;
							if (scene2 == null)
							{
								scene3 = scene2;
								obj3 = obj5;
								num2 = 5;
							}
							else
							{
								scene3 = scene2;
								obj3 = obj5;
								num2 = 0;
							}
							continue;
						}
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((default));
							goto case 4;
						case 1:
						{
							EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).RootDispatcher();
							if (eventDispatcherComponent == null)
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 4;
							}
							else
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 2;
							}
							continue;
						}
						case 3:
						{
							LiveRoomData p = new LiveRoomData
							{
								videoUrl = clip.VideoUrl
							};
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LiveRoomData, System.Action> evt_ShowUIPanel = new Evt_ShowUIPanel<LiveRoomData, System.Action>
							{
								PanelName = "BattleVideoPanel",
								p1 = p,
								p2 = obj.<Play>b__0
							};
							TraceRt.ViewEnter((0x1266BC5 ^ 455126167));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_009b;
						}
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009b:
							num2 = 8;
							continue;
							IL_025d:
							clientScene2 = obj4;
							obj6 = obj2;
							num2 = 10;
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

		public override void OnEnter(Clip_PlayVideo clip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (clip.IsReplayingIntro)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((Clip_PlayVideoHandler)(this)).Play((Clip_PlayVideo)(clip)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<Play>d__1))]
		private unsafe ETTask Play(Clip_PlayVideo clip)
		{
			<Play>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clip = clip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Clip_PlayVideoHandler.<Play>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
