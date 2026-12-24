namespace VGame.YIUI
{
	public class StoryAct : IPresentationAct
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public bool finishedNaturally;

			internal void <Execute>b__0(LogicFinishInfo _)
			{
				finishedNaturally = (byte)(1) != 0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Execute>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public StoryAct <>4__this;

			private <>c__DisplayClass10_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryAct storyAct = <>4__this;
				EActResult eActResult;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0094;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							eActResult = (EActResult)(1);
							break;
						case 6:
							Log.LogWarning((string)("[Presentation] 剧情未自然播完（配置缺失或被打断）: logicId={0}"), (storyAct._logicId));
							eActResult = (EActResult)2;
							break;
						case 4:
							((ETTask)(eTTask2)).GetResult();
							num2 = ((!<>8__1.finishedNaturally) ? 6 : 3);
							continue;
						case 2:
						{
							<>8__1.finishedNaturally = (byte)(0) != 0;
							LogicStartArgs logicArgs = new LogicStartArgs(storyAct._logicId, (ESystemType)(0), 0, 0, null, (LogicFinishInfo _) =>
							{
								<>8__1.finishedNaturally = (byte)(1) != 0;
							}, null, null, null, (byte)(0) != 0);
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(logicArgs, storyAct._preloadCharacterIds)
							{
								PlayMode = (EStoryPlayMode)(0),
								DisposeMode = storyAct._disposeMode
							};
							TraceRt.ViewEnter((89695209));
							ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0094;
						}
						default:
							<>8__1 = new <>c__DisplayClass10_0();
							num2 = ((storyAct._logicId <= 0) ? 7 : 2);
							continue;
						case 3:
							{
								eActResult = (EActResult)(0);
								break;
							}
							IL_0094:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((EActResult)((int)eActResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly int _logicId;

		private readonly List<int> _preloadCharacterIds;

		private readonly EStoryDisposeMode _disposeMode;

		public string DebugName => ZString.Concat((string)("Story_"), (_logicId));

		public int TimeoutMs { get; set; } = 0x5D583F03 ^ 1566102883;

		public StoryAct(int logicId, List<int> preloadCharacterIds = null, EStoryDisposeMode disposeMode = EStoryDisposeMode.All)
		{
			_logicId = logicId;
			_preloadCharacterIds = preloadCharacterIds;
			_disposeMode = disposeMode;
		}

		[AsyncStateMachine(typeof(<Execute>d__10))]
		public unsafe ETTask<EActResult> Execute(PresentationContext context)
		{
			<Execute>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
