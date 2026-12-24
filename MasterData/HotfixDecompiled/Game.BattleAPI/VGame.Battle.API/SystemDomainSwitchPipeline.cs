namespace VGame.Battle.API
{
	internal abstract class SystemDomainSwitchPipeline : ISystemDomainSwitchPipeline
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExitDomainsPostprocess>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemDomainSwitchPipeline <>4__this;

			private int <i>5__2;

			private ISwitchableSystemDomainHandler <handler>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemDomainSwitchPipeline systemDomainSwitchPipeline = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							((SystemDomainComponent)(systemDomainSwitchPipeline.DomainComp)).PopDomain();
							<handler>5__3 = null;
							int num3 = <i>5__2 + (1);
							<i>5__2 = num3;
							goto IL_0102;
						}
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemDomainSwitchPipeline.<ExitDomainsPostprocess>d__16*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 7:
							<i>5__2 = 0;
							goto IL_0102;
						case 11:
							<handler>5__3 = ((SystemDomainComponent)(systemDomainSwitchPipeline.DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)((SystemDomainComponent)(systemDomainSwitchPipeline.DomainComp)).GetActiveDomain()));
							if (<handler>5__3 != null)
							{
								num2 = 5;
								break;
							}
							goto IL_00af;
						case 10:
							if (<i>5__2 < systemDomainSwitchPipeline._exitCount)
							{
								num2 = 11;
								break;
							}
							goto end_IL_0037;
						default:
							num2 = ((num != (1)) ? 7 : 13);
							break;
						case 12:
							eTTask = ((ETTask)(((ISwitchableSystemDomainHandler)(<handler>5__3)).ExitPreprocess((SystemDomainSwitchContext)(systemDomainSwitchPipeline.DomainContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_02e8;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ec;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_011a;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_00af;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e8;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemDomainSwitchPipeline.<ExitDomainsPostprocess>d__16*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							eTTask = ((ETTask)(((ISwitchableSystemDomainHandler)(<handler>5__3)).ExitPostprocess((SystemDomainSwitchContext)(systemDomainSwitchPipeline.DomainContext)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_01ec;
						case 5:
							{
								if (<i>5__2 != 0)
								{
									num2 = 12;
									break;
								}
								goto IL_011a;
							}
							IL_0102:
							num2 = 10;
							break;
							IL_011a:
							num2 = 0;
							break;
							IL_01ec:
							num2 = 8;
							break;
							IL_00af:
							num2 = 6;
							break;
							IL_02e8:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0037:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExitPrevDomain>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SystemDomainSwitchPipeline <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemDomainSwitchPipeline systemDomainSwitchPipeline = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 8);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask<bool>)(((SystemDomainSwitchPipeline)(systemDomainSwitchPipeline)).PrepareNextDomain())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01d3;
						case 8:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 5:
							((ETTask)(eTTask2)).GetResult();
							num2 = (systemDomainSwitchPipeline.DomainContext.IsNextDomainReentered ? 1 : 4);
							continue;
						case 4:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 7:
							eTTask2 = ((ETTask)(((SystemDomainSwitchPipeline)(systemDomainSwitchPipeline)).OnExitPrevDomain())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_006b;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref *(SystemDomainSwitchPipeline.<ExitPrevDomain>d__9*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d3;
						default:
							num2 = ((num != (1)) ? 7 : 0);
							continue;
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SystemDomainSwitchPipeline.<ExitPrevDomain>d__9*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01d3:
							num2 = 2;
							continue;
							IL_006b:
							num2 = 5;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SystemDomainSwitchPipeline <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemDomainSwitchPipeline systemDomainSwitchPipeline = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = ((ETTask<bool>)(((SystemDomainSwitchPipeline)(systemDomainSwitchPipeline)).PrepareNextDomain())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0089;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(SystemDomainSwitchPipeline.<Prepare>d__5*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						default:
							num2 = (systemDomainSwitchPipeline.DomainContext.IsNextDomainReentered ? 3 : 5);
							continue;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0089:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected readonly Scene ClientScene;

		protected readonly SystemDomainComponent DomainComp;

		protected readonly SystemDomainSwitchContext DomainContext;

		private readonly int _exitCount;

		protected SystemDomainSwitchPipeline(Scene clientScene, SystemDomainSwitchContext context)
		{
						goto __obf_state_108_default;
			__obf_state_108_default:
				base..ctor();
				ClientScene = clientScene;
				DomainComp = ((Entity)(clientScene)).SystemDomainComp();
				DomainContext = context;
				if (DomainComp.SwitchableHandlers != null)
				{
					goto __obf_state_108_0;
				}
				goto IL_006b;
			__obf_state_108_1:
				Log.LogError((string)("[System][Domain] 系统域处理程序未注册，请先调用 RegisterSystemDomain"));
				goto IL_001e;
			__obf_state_108_0:
				if (DomainComp.SwitchableHandlers.Count != 0)
				{
					goto IL_001e;
				}
				goto IL_006b;
			__obf_state_108_3:
				{
					_exitCount = ((SystemDomainSwitchPipeline)(this)).GetExitCount();
					return;
				}
			IL_001e:
				goto __obf_state_108_3;
			IL_006b:
				goto __obf_state_108_1;


		}

		[AsyncStateMachine(typeof(<Prepare>d__5))]
		public unsafe ETTask<bool> Prepare()
		{
			<Prepare>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemDomainSwitchPipeline.<Prepare>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void GatherNextDomainResources(List<string> lstRes)
		{
			((IResCollector)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).GatherResources((List<string>)(lstRes));
		}

		public ETTask PreloadNextDomainResources()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ETTask.CompletedTask;
				case 0:
					return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).PreloadResources();
				}
				num = ((!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed) ? 0 : 1);
			}
		}

		public abstract ETTask BeginExitPrevDomain(Func<ETTask> showLoading);

		[AsyncStateMachine(typeof(<ExitPrevDomain>d__9))]
		public unsafe ETTask<bool> ExitPrevDomain()
		{
			<ExitPrevDomain>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemDomainSwitchPipeline.<ExitPrevDomain>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public abstract ETTask EnterNextDomain(Func<ETTask> hideLoading);

		public void SwitchDomainType()
		{
			((SystemDomainSwitchPipeline)(this)).UpdateActiveDomain();
			((SystemDomainComponent)(DomainComp)).CommitCrossStaging((ESystemDomainType)((int)DomainContext.NextDomainType));
		}

		public abstract LoadingOptions GetLoadingOptions();

		protected abstract ETTask OnExitPrevDomain();

		protected abstract void UpdateActiveDomain();

		protected ETTask ExitDomainsPreprocess()
		{
			int num = 1;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ETTask.CompletedTask;
				case 4:
					switchableSystemDomainHandler = ((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)((SystemDomainComponent)(DomainComp)).GetActiveDomain()));
					num = ((switchableSystemDomainHandler != null) ? 2 : 3);
					break;
				default:
					num = ((_exitCount > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					break;
				case 3:
					return ETTask.CompletedTask;
				case 2:
					return ((ISwitchableSystemDomainHandler)(switchableSystemDomainHandler)).ExitPreprocess((SystemDomainSwitchContext)(DomainContext));
				}
			}
		}

		[AsyncStateMachine(typeof(<ExitDomainsPostprocess>d__16))]
		protected unsafe ETTask ExitDomainsPostprocess()
		{
			<ExitDomainsPostprocess>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemDomainSwitchPipeline.<ExitDomainsPostprocess>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetExitCount()
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((SystemDomainComponent)(DomainComp)).GetEnteredDomainCount();
					if (DomainContext.IsSceneLevelSwitch)
					{
						return num3;
					}
					num = 5;
					break;
				case 2:
					if (DomainContext.NextDomainCategory == ESystemDomainCategory.Base)
					{
						return num3;
					}
					num = 0;
					break;
				case 0:
					return 0;
				case 5:
					num = (DomainContext.IsNextDomainEntered ? 4 : 2);
					break;
				case 4:
					num2 = num3 - ((SystemDomainComponent)(DomainComp)).IndexOfEnteredDomain((ESystemDomainType)((int)DomainContext.NextDomainType));
					if (!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed)
					{
						return num2;
					}
					num = 3;
					break;
				case 3:
					return ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				}
			}
		}

		private ETTask<bool> PrepareNextDomain()
		{
			return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).Prepare((SystemDomainSwitchContext)(DomainContext));
		}
	}
}
