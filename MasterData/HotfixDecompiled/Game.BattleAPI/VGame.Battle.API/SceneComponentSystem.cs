namespace VGame.Battle.API
{
	public static class SceneComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeforeLoadingTasksFinish>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneComponentSystem.<BeforeLoadingTasksFinish>d__8*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							((ETTask)(eTTask)).GetResult();
							self.BeforeLoadingTask = null;
							goto end_IL_002c;
						default:
							if (self.BeforeLoadingTask != null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_002c;
						case 4:
							eTTask = ((ETTask)(self.BeforeLoadingTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						num2 = 2;
						continue;
						end_IL_002c:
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
				<>1__state = -2;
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

		public static int? GetCurrentSceneID(this SceneComponent self)
		{
			return self.CurrentSceneID;
		}

		public static ESceneType GetCurrentSceneType(this SceneComponent self)
		{
			return self.CurrentSceneType;
		}

		public static void SetCurrentSceneID(this SceneComponent self, int sceneId)
		{
			self.CurrentSceneID = sceneId;
		}

		public static void SetCurrentSceneType(this SceneComponent self, ESceneType sceneType)
		{
			self.CurrentSceneType = sceneType;
		}

		public static bool GetIsLoading(this SceneComponent self)
		{
			return self.IsLoading;
		}

		public static void SetIsLoading(this SceneComponent self, bool value)
		{
						goto __obf_state_106_default;
			__obf_state_106_0:
				self.BeforeLoadingTask = null;
				self.BeforeLoadingEndHandlers.Clear();
				self.bCollecting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
				self.bCollecting = (byte)(0) != 0;
				if (self.BeforeLoadingEndHandlers.Count > 0)
				{
					goto __obf_state_106_1;
				}
				return;
			__obf_state_106_default:
				self.IsLoading = value;
				if (!value)
				{
					goto __obf_state_106_0;
				}
				return;
			__obf_state_106_1:
				self.BeforeLoadingTask = ETTask.Create((((byte)(0))) != 0);
				return;


		}

		public static int RegisterBeforeLoadingEndHandler(this SceneComponent self)
		{
			self.MaxHandler += 1;
			self.BeforeLoadingEndHandlers.Add(self.MaxHandler);
			return self.MaxHandler;
		}

		public static void UnRegisterBeforeLoadingEndHandler(this SceneComponent self, int handler)
		{
						goto __obf_state_107_default;
			__obf_state_107_1:
				if (self.BeforeLoadingEndHandlers.Count == 0)
				{
					goto __obf_state_107_0;
				}
				return;
			__obf_state_107_3:
				self.BeforeLoadingEndHandlers.Remove(handler);
				if (!self.bCollecting)
				{
					goto __obf_state_107_4;
				}
				return;
			__obf_state_107_default:
				if (self.BeforeLoadingEndHandlers.Contains(handler))
				{
					goto __obf_state_107_3;
				}
				return;
			__obf_state_107_0:
				((ETTask)(self.BeforeLoadingTask)).SetResult();
				return;
			__obf_state_107_4:
				if (self.BeforeLoadingTask != null)
				{
					goto __obf_state_107_1;
				}
				return;


		}

		[AsyncStateMachine(typeof(<BeforeLoadingTasksFinish>d__8))]
		public unsafe static ETTask BeforeLoadingTasksFinish(this SceneComponent self)
		{
			<BeforeLoadingTasksFinish>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneComponentSystem.<BeforeLoadingTasksFinish>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
