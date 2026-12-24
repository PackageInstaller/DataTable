namespace VGame.Battle.Model
{
	public class DeserializeJobBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitForComplete>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public DeserializeJobBase <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DeserializeJobBase deserializeJobBase = <>4__this;
				try
				{
					if (num != 0)
					{
						goto IL_0100;
					}
					int num2 = 1;
					goto IL_0034;
					IL_0034:
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00cb;
						default:
							awaiter = System.Threading.Tasks.Task.Delay(16).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cb;
						case 3:
							{
								if (Volatile.Read(ref deserializeJobBase._isCompleted) == 0)
								{
									num2 = 0;
									continue;
								}
								goto end_IL_0034;
							}
							IL_00cb:
							awaiter.GetResult();
							break;
						}
						goto IL_0100;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0100:
					num2 = 3;
					goto IL_0034;
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private int _isCompleted;

		public System.Action onProgressUpdate;

		public string ProfilerTag = "Default Deserialize Job";

		public virtual bool AllowParallelExecution => (byte)(1) != 0;

		public bool IsCompleted => (uint)Volatile.Read(ref _isCompleted) > (uint)ExprUtility.Multiply((-1691519837), (0));

		public void Deserialize()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((113224780));
			}
			try
			{
				switch (0)
				{
				}
				((DeserializeJobBase)(this)).OnDeserialize();
			}
			finally
			{
				switch (0)
				{
				default:
					Volatile.Write(ref _isCompleted, 1);
					((DeserializeJobBase)(this)).OnCompleted();
					break;
				}
			}
		}

		public void ScheduleParallel()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				DeserializeJobThread.AddJob((DeserializeJobBase)(this));
				return;
			}
			TraceRt.E0((99394701));
			goto IL_0031;
		}

		[AsyncStateMachine(typeof(<WaitForComplete>d__9))]
		public System.Threading.Tasks.Task WaitForComplete()
		{
			<WaitForComplete>d__9 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		internal void PrepareForSchedule()
		{
			Volatile.Write(ref _isCompleted, 0);
		}

		protected virtual void OnDeserialize()
		{
		}

		protected virtual void OnCompleted()
		{
		}
	}
}
