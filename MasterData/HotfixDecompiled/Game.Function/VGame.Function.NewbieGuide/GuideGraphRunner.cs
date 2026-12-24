namespace VGame.Function.NewbieGuide
{
	public sealed class GuideGraphRunner<TGraph> where TGraph : GuideGraph
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideGraphRunner<TGraph> <>4__this;

			public TGraph graph;

			public int guideId;

			public Action<bool> onFinish;

			private string <typeName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				GuideGraphRunner<TGraph> guideGraphRunner = <>4__this;
				try
				{
					ETTask<bool> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_024c;
					}
					GuideGraphRunner<TGraph> guideGraphRunner2 = <>4__this;
					TGraph graph = this.graph;
					<typeName>5__2 = typeof(TGraph).Name;
					if (graph == null)
					{
						Log.Error((string)(ZString.Format((string)("[新手引导] {0}为空，无法执行 guideId:{1}"), (string)(<typeName>5__2), (guideId))));
						onFinish?.Invoke((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					}
					else
					{
						if (SceneUtil.FirstClientScene() != null)
						{
							Log.Info((string)(ZString.Format((string)("[新手引导] 开始执行引导{0} guideId:{1}"), (string)(<typeName>5__2), (guideId))));
							IUniAgent uniAgent = ((Entity)(SceneUtil.FirstClientScene())).GetComponent<NewbieGuideComponent>();
							graph.GuideId = guideId;
							guideGraphRunner.RunningGraph = graph;
							ETTask<bool> tcs = ETTask<bool>.Create((((byte)(1))) != 0);
							guideGraphRunner._runningTcs = tcs;
							TGraph val = graph;
							int num2 = 3;
							Action<bool> action = (bool success) =>
							{
								if (guideGraphRunner2.RunningGraph == graph)
								{
									guideGraphRunner2.RunningGraph = null;
								}
								if (guideGraphRunner2._runningTcs == tcs)
								{
									guideGraphRunner2._runningTcs = null;
								}
								((ETTask<bool>)(tcs)).SetResult(((success ? ((byte)1) : ((byte)0))) != 0);
							};
							int num3 = 0;
							TraceRt.ViewEnter((289637783));
							((Graph)(val)).StartGraph((IUniAgent)(uniAgent), (IBlackboard)(null), (Graph.UpdateMode)(num2), (Action<bool>)(action), (ETCancellationToken)(null), (((byte)num3)) != 0);
							TraceRt.ViewExit();
							awaiter = ((ETTask<bool>)(tcs)).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_024c;
						}
						Log.Error((string)(ZString.Format((string)("[新手引导] {0} clientscene 为空，无法执行 guideId:{1}"), (string)(<typeName>5__2), (guideId))));
						onFinish?.Invoke((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					}
					goto end_IL_000e;
					IL_024c:
					bool flag = ((ETTask<bool>)(awaiter)).GetResult();
					Log.Info((string)(ZString.Format((string)("[新手引导] 引导{0}执行完毕 guideId:{1} success:{2}"), (string)(<typeName>5__2), (guideId), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					onFinish?.Invoke(flag);
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<typeName>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<typeName>5__2 = null;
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

		public TGraph RunningGraph;

		private ETTask<bool> _runningTcs;

		private int _generation;

		public bool IsRunning => RunningGraph != null;

		public int Generation => _generation;

		public bool IsGenerationCurrent(int generation)
		{
			return _generation == generation;
		}

		public void Run(TGraph graph, int guideId, Action<bool> onFinish)
		{
			if (RunningGraph != null)
			{
				Log.Error((string)(ZString.Format((string)("[新手引导] {0} 已有运行中的图 guideId:{1}，拒绝重复运行(新 guideId:{2})"), (string)(typeof(TGraph).Name), (RunningGraph.GuideId), (guideId))));
				onFinish?.Invoke((byte)(0) != 0);
			}
			else
			{
				((ETTask)(RunAsync(graph, guideId, onFinish))).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(GuideGraphRunner<>.<RunAsync>d__9))]
		private unsafe ETTask RunAsync(TGraph graph, int guideId, Action<bool> onFinish)
		{
			<RunAsync>d__9 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.graph = graph;
			stateMachine.guideId = guideId;
			stateMachine.onFinish = onFinish;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		public void ForceStop()
		{
			_generation = ExprUtility.Add((_generation), (ExprUtility.Xor((-2097817526), (-2097817525))));
			TGraph runningGraph = RunningGraph;
			if (runningGraph != null)
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				TraceRt.ViewEnter((187746328));
				((Graph)(runningGraph)).Stop((((byte)num)) != 0);
				TraceRt.ViewExit();
				RunningGraph = null;
			}
			ETTask<bool> runningTcs = _runningTcs;
			_runningTcs = null;
			if (runningTcs != null && !((ETTask<bool>)(runningTcs)).IsCompleted)
			{
				((ETTask<bool>)(runningTcs)).SetResult((((byte)(0))) != 0);
			}
		}
	}
}
