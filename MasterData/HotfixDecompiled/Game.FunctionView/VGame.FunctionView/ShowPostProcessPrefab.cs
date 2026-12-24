namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ShowPostProcessPrefab : EventWithRes<Evt_ShowPostProcessPrefab>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_ShowPostProcessPrefab argv;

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
						default:
							((UIPostProcessComponent)(UIPostProcessComponentSystem.GetOrAdd((Scene)(scene)))).AddVolumePrefab((VolumePrefabAssetPathType)((int)argv.PathType), (string)(argv.Path), (argv.Duration), (argv.Params));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0130;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0130:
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

		protected override void GetDependentRes(Scene scene, Evt_ShowPostProcessPrefab argv, List<string> lstRes)
		{
			string value = default;
						goto __obf_state_336_default;
			__obf_state_336_0:
				value = argv.Path;
				goto IL_007d;
			__obf_state_336_default:
				{
					Evt_ShowPostProcessPrefab evt_ShowPostProcessPrefab = argv;
					TraceRt.ViewEnter((0x412D8BFB ^ 1506379139));
					((EventWithRes<Evt_ShowPostProcessPrefab>)(this)).GetDependentRes((Scene)(scene), (evt_ShowPostProcessPrefab), (List<string>)(lstRes));
					TraceRt.ViewExit();
					UIPostProcessComponent.VolumePrefabPathByType.TryGetValue(argv.PathType, out value);
					if (string.IsNullOrEmpty(value))
					{
						goto __obf_state_336_0;
					}
					goto IL_007d;
				}
			__obf_state_336_2:
				{
					lstRes.Add(value);
					return;
				}
			IL_007d:
				goto __obf_state_336_2;


		}

		[AsyncStateMachine(typeof(<Run>d__1))]
		protected unsafe override ETTask Run(Scene scene, Evt_ShowPostProcessPrefab argv)
		{
			<Run>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.argv = argv;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowPostProcessPrefab.<Run>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
