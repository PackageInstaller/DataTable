namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Encapsulates a SubGraph able to control independently.", "")]
	public abstract class FlowNestedBase<T> : FlowNodeNested<T>, IDropedReferenceNode, IGraphElement, IUpdatable where T : Graph
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public FlowNestedBase<T> <>4__this;

			public Flow f;

			internal void <StartAsync>b__0(bool result)
			{
				if (TraceRt.On)
				{
					TraceRt.E1((294270318), (result ? 1 : 0));
				}
				FlowNestedBase<T> flowNestedBase = <>4__this;
				int num = (result ? 1 : 0);
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (493307833));
				}
				flowNestedBase.endResult = (byte)num != 0;
				<>4__this.OnStop(f);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FlowNestedBase<T> <>4__this;

			public Flow f;

			private <>c__DisplayClass18_0 <>8__1;

			private string <path>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				FlowNestedBase<T> flowNestedBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						<>8__1 = new <>c__DisplayClass18_0();
						<>8__1.<>4__this = <>4__this;
						<>8__1.f = f;
						int num2 = 0;
						if (TraceRt.On)
						{
							num2 = TraceRt.WI((num2), (419436948));
						}
						flowNestedBase.paused = (byte)num2 != 0;
						((Node)(flowNestedBase)).status = (Status)(2);
						<path>5__2 = GameCfgPath.Key((string)(((BBParameter<string>)(flowNestedBase.graphName)).value));
						ALoader aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("FlowNestedBase"), (((byte)(1))) != 0, (((byte)(0))) != 0);
						((ALoader)(aLoader)).AddLoadTask((string)(<path>5__2));
						awaiter = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					((ETTask)(awaiter)).GetResult();
					string json = AssetCache.GetCachedAssetAutoLoad<string>((string)(<path>5__2));
					flowNestedBase._subGraph.value = JSONSerializer.Deserialize<T>(json);
					((IGraphAssignable)(flowNestedBase)).TryStartSubGraph((IUniAgent)(((ValueInput<IUniAgent>)(flowNestedBase.targetAgent)).value), (Action<bool>)((Action<bool>)((bool result) =>
					{
						if (TraceRt.On)
						{
							TraceRt.E1((294270318), (result ? 1 : 0));
						}
						FlowNestedBase<T> flowNestedBase2 = <>8__1.<>4__this;
						int num3 = (result ? 1 : 0);
						if (TraceRt.On)
						{
							num3 = TraceRt.WI((num3), (493307833));
						}
						flowNestedBase2.endResult = (byte)num3 != 0;
						<>8__1.<>4__this.OnStop(<>8__1.f);
					})));
					((Flow*)((nint)Unsafe.AsPointer(ref <>8__1.f)))->Call((FlowOutput)(flowNestedBase.onStart));
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<path>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<>8__1 = null;
				<path>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public BBParameter<string> graphName;

		public BBParameter<T> _subGraph;

		private ValueInput<IUniAgent> targetAgent;

		private FlowOutput onStart;

		private FlowOutput onUpdate;

		public FlowOutput onFinish;

		public FlowInput start;

		private bool paused;

		private bool endResult;

		public override T subGraph
		{
			get
			{
				return _subGraph.value;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((141596512));
				}
				_subGraph.value = value;
			}
		}

		public override BBParameter subGraphParameter => _subGraph;

		public override Alignment2x2 iconAlignment => (Alignment2x2)(4);

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((315241670));
			}
			ValueInput<IUniAgent> valueInput = ((FlowNode)(this)).AddValueInput<IUniAgent>((string)("Agent"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (510399004));
			}
			targetAgent = valueInput;
			FlowInput flowInput = ((FlowNode)(this)).AddFlowInput((string)("Start"), (FlowHandler)(new FlowHandler(Start)), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowInput), (485191599));
			}
			start = flowInput;
			((FlowNode)(this)).AddFlowInput((string)("Stop"), (FlowHandler)(new FlowHandler(Stop)), (string)(""));
			((FlowNode)(this)).AddFlowInput((string)("Pause"), (FlowHandler)(new FlowHandler(Pause)), (string)(""));
			((FlowNode)(this)).AddFlowInput((string)("Resume"), (FlowHandler)(new FlowHandler(Resume)), (string)(""));
			FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Start"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput), (496049414));
			}
			onStart = flowOutput;
			FlowOutput flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Update"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput2), (423139202));
			}
			onUpdate = flowOutput2;
			FlowOutput flowOutput3 = ((FlowNode)(this)).AddFlowOutput((string)("Finish"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput3), (199454417));
			}
			onFinish = flowOutput3;
			((FlowNode)(this)).AddValueOutput((string)("Runtime"), (ValueHandler<FP>)((ValueHandler<FP>)(() => ((Graph)(currentInstance)).elapsedTime)), (string)(""));
			((FlowNode)(this)).AddValueOutput((string)("Result"), (ValueHandler<bool>)((ValueHandler<bool>)(() => endResult)), (string)(""));
		}

		private void Start(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((353390231));
			}
			((ETTask)(StartAsync(f))).Coroutine();
		}

		[AsyncStateMachine(typeof(FlowNestedBase<>.<StartAsync>d__18))]
		private unsafe ETTask StartAsync(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((478409777));
			}
			<StartAsync>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.f = f;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private void Stop(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((318715455));
			}
			((IGraphAssignable)(this)).TryStopSubGraph();
		}

		private unsafe void OnStop(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((430321256));
			}
			((Node)(this)).status = (Status)(3);
			((Flow*)((nint)(&f)))->Call((FlowOutput)(onFinish));
		}

		private void Pause(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((116587313));
			}
			int num = 1;
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (128846101));
			}
			paused = (byte)num != 0;
			((IGraphAssignable)(this)).TryPauseSubGraph();
		}

		private void Resume(Flow f)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((-2076993235), (-1719131561))));
			}
			int num = 0;
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (36174980));
			}
			paused = (byte)num != 0;
			((IGraphAssignable)(this)).TryResumeSubGraph();
		}

		void IUpdatable.Update()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((446063176));
			}
			if (!paused && ((IGraphAssignable)(this)).TryUpdateSubGraph() && ((Graph)(currentInstance)).isRunning)
			{
				((FlowOutput)(onUpdate)).Call((default));
			}
		}
	}
}
