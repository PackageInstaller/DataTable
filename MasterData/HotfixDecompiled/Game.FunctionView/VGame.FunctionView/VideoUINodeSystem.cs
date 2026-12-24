namespace VGame.FunctionView
{
	public static class VideoUINodeSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnVideoFadeOutStart>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoUINode self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 7);
					VideoUINodeHandler videoUINodeHandler2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
						{
							VideoUINode videoUINode = self;
							TraceRt.ViewEnter((0x100F1B7F ^ 270332451));
							VideoUINodeHandler videoUINodeHandler = ((Node)(videoUINode)).GetHandler<VideoUINodeHandler>();
							TraceRt.ViewExit();
							videoUINodeHandler2 = videoUINodeHandler;
							if (self.DelayClose)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ab;
						}
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (self.triggerOutOnFadeOutStart)
							{
								num2 = 4;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d4;
						case 1:
							((VideoUINodeHandler)(videoUINodeHandler2)).StopAndDelayClose((VideoUINode)(self));
							goto IL_00ab;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							if (self.outputCalled)
							{
								break;
							}
							num2 = 8;
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d4;
						case 4:
							if (self.hasEnter)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							{
								self.outputCalled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								FlowOutput output = self.output;
								Flow cachedFlow = self.cachedFlow;
								TraceRt.ViewEnter((531217212));
								((FlowOutput)(output)).Call((cachedFlow));
								TraceRt.ViewExit();
								break;
							}
							IL_00ab:
							num2 = 3;
							continue;
							IL_00d4:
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
		private struct <OnVideoFinished>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoUINode self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 9 : 7);
					ETTask eTTask = default;
					FlowNode flowNode = default;
					VideoUINodeHandler videoUINodeHandler = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							flowNode = ((ATriggerNodeHandler)(videoUINodeHandler)).GetOutputNode<FlowNode>((FlowOutput)(self.output));
							((VideoUINodeHandler)(videoUINodeHandler)).OnNodeFinish((VideoUINode)(self), (FlowNode)(flowNode));
							if (self.DelayClose)
							{
								break;
							}
							num2 = 8;
							continue;
						case 5:
							if (!self.outputCalled)
							{
								num2 = 2;
								continue;
							}
							goto IL_0117;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0123;
						case 8:
							if (!(flowNode is ICutToNodeBase))
							{
								num2 = 0;
								continue;
							}
							break;
						case 10:
						{
							VideoUINode videoUINode = self;
							TraceRt.ViewEnter((274607776));
							VideoUINodeHandler videoUINodeHandler2 = ((Node)(videoUINode)).GetHandler<VideoUINodeHandler>();
							TraceRt.ViewExit();
							videoUINodeHandler = videoUINodeHandler2;
							self.hasEnter = (byte)(0) != 0;
							if (self.DelayClose)
							{
								num2 = 3;
								continue;
							}
							goto IL_01f1;
						}
						case 3:
							((VideoUINodeHandler)(videoUINodeHandler)).StopAndDelayClose((VideoUINode)(self));
							goto IL_01f1;
						case 2:
						{
							self.outputCalled = (byte)(1) != 0;
							FlowOutput output = self.output;
							Flow cachedFlow = self.cachedFlow;
							TraceRt.ViewEnter((440619173));
							((FlowOutput)(output)).Call((cachedFlow));
							TraceRt.ViewExit();
							goto IL_0117;
						}
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (!self.hasEnter)
							{
								break;
							}
							num2 = 10;
							continue;
						case 0:
							{
								((ETTask)(((VideoUINodeHandler)(videoUINodeHandler)).Close((VideoUINode)(self)))).Coroutine();
								break;
							}
							IL_0117:
							num2 = 1;
							continue;
							IL_01f1:
							num2 = 5;
							continue;
							IL_0123:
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
		private struct <OnVideoPrepared>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoUINode self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							Log.Info((string)("[VideoUINodeHandler] OnVideoPrepared"));
							VideoUINode videoUINode = self;
							TraceRt.ViewEnter((0x3D7F145 ^ 404088983));
							VideoUINodeHandler videoUINodeHandler = ((Node)(videoUINode)).GetHandler<VideoUINodeHandler>();
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((VideoUINodeHandler)(videoUINodeHandler)).OnExec())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e5;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e5:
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

		public static void OnPauseCutscene(this VideoUINode self, Evt_PauseCutscene param)
		{
			TraceRt.ViewEnter((384789529));
			VideoUINodeHandler videoUINodeHandler = ((Node)(self)).GetHandler<VideoUINodeHandler>();
			TraceRt.ViewExit();
			((VideoUINodeHandler)(videoUINodeHandler)).OnPauseCutscene((VideoUINode)(self), (param));
		}

		public static void OnResumeCutscene(this VideoUINode self, Evt_ResumeCutscene param)
		{
			TraceRt.ViewEnter((42119503));
			VideoUINodeHandler videoUINodeHandler = ((Node)(self)).GetHandler<VideoUINodeHandler>();
			TraceRt.ViewExit();
			((VideoUINodeHandler)(videoUINodeHandler)).OnResumeCutscene((VideoUINode)(self), (param));
		}

		[AsyncStateMachine(typeof(<OnVideoFinished>d__2))]
		public unsafe static ETTask OnVideoFinished(this VideoUINode self)
		{
			<OnVideoFinished>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeSystem.<OnVideoFinished>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnVideoFadeOutStart>d__3))]
		public unsafe static ETTask OnVideoFadeOutStart(this VideoUINode self)
		{
			<OnVideoFadeOutStart>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeSystem.<OnVideoFadeOutStart>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnVideoPrepared>d__4))]
		public unsafe static ETTask OnVideoPrepared(this VideoUINode self)
		{
			<OnVideoPrepared>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeSystem.<OnVideoPrepared>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
