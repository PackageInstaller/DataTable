namespace VGame.Function.FairPVP
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.FairPVP)]
	public class FairPVPDomainHandler : SwitchableSystemDomainHandler<PVPArenaComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b6;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
							num2 = 3;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPreprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FairPVPDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FairPVPDomainHandler fairPVPDomainHandler = <>4__this;
				try
				{
					int num2 = num switch
					{
						3 => 4, 
						2 => 20, 
						0 => 7, 
						1 => 10, 
						4 => 23, 
						_ => 22, 
					};
					bool flag = default;
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					ZoneArenaMainInfo.Types.Status status = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							Log.LogInfo((string)("[FairPVP] 服务端 status=ENTER，恢复到角色选择阶段"));
							if (flag)
							{
								num2 = 12;
								break;
							}
							goto IL_039a;
						case 7:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0209;
						case 14:
							Log.LogInfo((string)("[FairPVP] 服务端 status=FIGHT，恢复到天平赛主界面"));
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).TrySwitchPhase((EPVPArenaPhase)(5)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 18;
								break;
							}
							goto IL_0502;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 4:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_054c;
						case 1:
							if (((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GetCurrentPhase() != (EPVPArenaPhase)9)
							{
								goto end_IL_0037;
							}
							num2 = 13;
							break;
						case 26:
							num2 = ((status != (ZoneArenaMainInfo.Types.Status)ExprUtility.Xor((-2097817526), (-2097817525))) ? 14 : 19);
							break;
						case 17:
							num2 = ((((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GameMode == (EPVPGameMode)(1)) ? 1 : 8);
							break;
						case 9:
							status = ((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GetArenaStatus();
							num2 = ((status != ZoneArenaMainInfo.Types.Status.EStatusInit) ? 26 : 6);
							break;
						case 15:
						{
							((ETTask)(eTTask2)).GetResult();
							Log.LogInfo((string)("[PVPResume][Domain] EnterPreprocess phase={0} mode={1} arenaStatus={2}"), (EPVPArenaPhase)((int)((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GetCurrentPhase()), (EPVPGameMode)((int)((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GameMode), (ZoneArenaMainInfo.Types.Status)((int)((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GetArenaStatus()));
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).ClientScene();
							TraceRt.ViewEnter((203368390));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GetCurrentPhase() != EPVPArenaPhase.None)
							{
								num2 = 17;
								break;
							}
							goto IL_057e;
						}
						case 21:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 12:
							((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).RebuildBalanceRuntimeData();
							goto IL_039a;
						case 5:
							((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0037;
						case 24:
							eTTask2 = ((ETTask)(((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).SwitchPhase((EPVPArenaPhase)(4)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 21;
								break;
							}
							goto IL_054c;
						case 8:
							Log.LogWarning((string)(ZString.Format((string)("[FairPVP] 丢弃残留阶段 {0}({1})，按服务端状态重新决策"), (EPVPArenaPhase)((int)((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GetCurrentPhase()), (EPVPGameMode)((int)((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).GameMode))));
							((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).ResetArenaData();
							flag = (byte)(1) != 0;
							goto IL_057e;
						case 13:
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).TrySwitchPhase((EPVPArenaPhase)(5)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_038e;
						case 20:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_050e;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_038e;
						case 18:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask2 = ((ETTask)(((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).SwitchPhase((EPVPArenaPhase)(ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 16;
								break;
							}
							goto IL_050e;
						case 23:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0502;
						case 25:
							((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0037;
						case 11:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 16:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						default:
							eTTask2 = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0209;
						case 0:
							{
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_0209:
							num2 = 15;
							break;
							IL_050e:
							num2 = 11;
							break;
							IL_038e:
							num2 = 25;
							break;
							IL_054c:
							num2 = 3;
							break;
							IL_057e:
							num2 = 9;
							break;
							IL_039a:
							num2 = 24;
							break;
							IL_0502:
							num2 = 5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnExitPreprocess>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemDomainSwitchContext context;

			public FairPVPDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FairPVPDomainHandler fairPVPDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0143;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (context.NextDomainType != (ESystemDomainType)201)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							if (context.NextDomainType == (ESystemDomainType)5)
							{
								break;
							}
							num2 = 5;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							{
								((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).ExitArena();
								break;
							}
							IL_0143:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnPrepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FairPVPDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FairPVPDomainHandler fairPVPDomainHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						default:
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).PVPArenaMainInfoReq((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008e;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							Log.LogError((string)("[FairPVP] 拉取 ArenaMainInfo 失败，取消进入天平赛"));
							flag = (byte)(0) != 0;
							break;
						case 3:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 4 : 0);
							continue;
						case 4:
							{
								((ReflectionCardShopComponent)(((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner)).ReflectionCardShopComp())).SetShopType((EReflectionCardShopType)(2));
								flag = (byte)(1) != 0;
								break;
							}
							IL_008e:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<OnPrepare>d__0))]
		protected unsafe override ETTask<bool> OnPrepare(SystemDomainSwitchContext context)
		{
			<OnPrepare>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(FairPVPDomainHandler.<OnPrepare>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__1))]
		protected unsafe override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPreprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FairPVPDomainHandler.<OnEnterPreprocess>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__2))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FairPVPDomainHandler.<OnEnterPostprocess>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExitPreprocess>d__3))]
		protected unsafe override ETTask OnExitPreprocess(SystemDomainSwitchContext context)
		{
			<OnExitPreprocess>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FairPVPDomainHandler.<OnExitPreprocess>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnAssembleComponents()
		{
			((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(this)).Owner)).AssembleDomainComponents();
		}

		protected override void OnDisassembleComponents()
		{
			((PVPArenaComponent)(((SwitchableSystemDomainHandler<PVPArenaComponent>)(this)).Owner)).DisassembleDomainComponents();
		}
	}
}
