namespace VGame.FunctionView
{
	public static class BattleCutscenePlayback
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AcquireAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Cutscene> <>t__builder;

			public string path;

			public Scene scene;

			public bool finishCutscene;

			private bool <stream>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Cutscene cutscene;
				try
				{
					int num2 = ((num != 0) ? 7 : 2);
					ETTask<bool> eTTask = default;
					GameObject gameObject = default;
					Cutscene cutscene2 = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 4:
							flag = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0) == 0;
							goto IL_026b;
						case 0:
							gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(path));
							num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 5 : 8);
							continue;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0215;
						case 10:
							cutscene2 = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).GetCutscene((string)(path));
							num2 = ((!(UnityEngine.Object)(cutscene2) != (UnityEngine.Object)(null)) ? 1 : 11);
							continue;
						case 3:
							cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).InstantiateAndCacheCutscene((string)(path));
							break;
						case 1:
							num2 = (<stream>5__2 ? 3 : 0);
							continue;
						default:
							<stream>5__2 = BattleCutsceneStreaming.ShouldStream((string)(path));
							flag = <stream>5__2;
							if (flag)
							{
								num2 = 12;
								continue;
							}
							goto IL_026b;
						case 11:
							cutscene = cutscene2;
							break;
						case 12:
							eTTask = ((ETTask<bool>)(BattleCutsceneStreaming.PreparePlaybackAsync((Scene)(scene), (string)(path), ((finishCutscene ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0215;
						case 8:
							Log.Warning((string)(ZString.Format((string)("cutscene资源未加载: {0}"), (string)(path))));
							cutscene = null;
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							cutscene = null;
							break;
						case 5:
							{
								cutscene = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(((GlobalComponent)(GlobalComponent.Instance)).Unit), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetComponent<Cutscene>();
								break;
							}
							IL_026b:
							num2 = ((!flag) ? 10 : 9);
							continue;
							IL_0215:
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
					((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Cutscene)(cutscene));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<AcquireAsync>d__0))]
		public unsafe static ETTask<Cutscene> AcquireAsync(Scene scene, string path, bool finishCutscene)
		{
			<AcquireAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Cutscene>.Create();
			obj.scene = scene;
			obj.path = path;
			obj.finishCutscene = finishCutscene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleCutscenePlayback.<AcquireAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void Play(Cutscene cutscene, string path, float startTime, Action<Cutscene.StopMode> onStop)
		{
			BattleCutsceneStreaming.BindIfNeeded((Cutscene)(cutscene), (string)(path));
			BattleCutsceneStreaming.NotePlaybackStart((string)(path));
			((Cutscene)(cutscene)).Play((startTime), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
			{
				int num = 2;
				Action<Cutscene.StopMode> action = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = 1;
						break;
					default:
					{
						Action<Cutscene.StopMode> action2 = onStop;
						if (action2 == null)
						{
							action = action2;
							num = 3;
						}
						else
						{
							action = action2;
							num = 0;
						}
						break;
					}
					case 0:
						action(stopMode);
						goto case 3;
					case 1:
						BattleCutsceneStreaming.NotePlaybackEnd((string)(path));
						return;
					}
				}
			})));
		}
	}
}
