namespace VGame.UniScript.Impl
{
	public class SetVariableHandler<T> : AFlowNodeHandler<SetVariable<T>> where T : StoryVariable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow flow;

			private SetVariable<T> <node>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0270;
					}
					<node>5__2 = ((Flow*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this.flow)))->node as SetVariable<T>;
					if (<node>5__2 != null)
					{
						if (!Enum.TryParse<GlobalStoryFieldType>(((BBParameter)(<node>5__2.targetVariable)).name, out var result))
						{
							Log.Error((string)(ZString.Format((string)("[Story][Variable]Variable not exist Name:{0}"), (string)(((BBParameter)(<node>5__2.targetVariable)).name))));
							FlowOutput outPort = <node>5__2.outPort;
							Flow flow = this.flow;
							TraceRt.ViewEnter((133658788));
							((FlowOutput)(outPort)).Call((flow));
							TraceRt.ViewExit();
						}
						SetVariable<T> setVariable = <node>5__2;
						T value = <node>5__2.v.value;
						TraceRt.ViewEnter((ExprUtility.Xor((1194730117), (1370071191))));
						setVariable.DoSet(value);
						TraceRt.ViewExit();
						string text = ((BBParameter)(<node>5__2.targetVariable)).name;
						BBParameter<T> targetVariable = <node>5__2.targetVariable;
						TraceRt.ViewEnter((ExprUtility.Xor((-1523887523), (-1148298665))));
						T value2 = targetVariable.value;
						TraceRt.ViewExit();
						Log.Info((string)(ZString.Format((string)("[Story][Variable]FireEvent Name:{0}, Value:{1}"), (string)(text), (value2.Value))));
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = ((Node)(<node>5__2)).ClientScene();
						Evt_StoryVariable evt_StoryVariable = new Evt_StoryVariable
						{
							Name = result
						};
						BBParameter<T> targetVariable2 = <node>5__2.targetVariable;
						TraceRt.ViewEnter((410891635));
						T value3 = targetVariable2.value;
						TraceRt.ViewExit();
						evt_StoryVariable.Value = value3.Value;
						Evt_StoryVariable evt_StoryVariable2 = evt_StoryVariable;
						TraceRt.ViewEnter((ExprUtility.Add((1857791258), (-1657162217))));
						ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_StoryVariable2));
						TraceRt.ViewExit();
						awaiter = ((ETTask)(eTTask)).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0270;
					}
					goto end_IL_0007;
					IL_0270:
					((ETTask)(awaiter)).GetResult();
					FlowOutput outPort2 = <node>5__2.outPort;
					Flow flow2 = this.flow;
					TraceRt.ViewEnter((213372048));
					((FlowOutput)(outPort2)).Call((flow2));
					TraceRt.ViewExit();
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<node>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<node>5__2 = null;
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

		public override void RegisterPorts(SetVariable<T> flowNode)
		{
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((307135845));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private void Exec(Flow flow)
		{
			Log.Info((string)("[Story][Variable]Node exec"));
			System.Action action = () =>
			{
				((ETTask)(ExecAsync(flow))).Coroutine();
			};
			int num = ExprUtility.Xor((-2097817526), (-2097817525));
			TraceRt.ViewEnter((310202863));
			BattlePresentationDispatch.Dispatch((System.Action)(action), (((byte)num)) != 0);
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(SetVariableHandler<>.<ExecAsync>d__2))]
		private unsafe ETTask ExecAsync(Flow flow)
		{
			<ExecAsync>d__2 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.flow = flow;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}
	}
}
