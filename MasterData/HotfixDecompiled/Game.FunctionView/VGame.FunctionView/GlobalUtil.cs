namespace VGame.FunctionView
{
	public static class GlobalUtil
	{
		[CompilerGenerated]
		private sealed class <RecordFrame>d__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <RecordFrame>d__4(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						num = ((num2 != 0) ? 4 : 3);
						break;
					case 2:
						return (byte)(0) != 0;
					case 3:
						<>1__state = -1;
						<>2__current = new WaitForEndOfFrame();
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 4:
						num = ((num2 != (1)) ? 2 : 0);
						break;
					case 0:
						<>1__state = -1;
						_lastScreenShot = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ScreenShot>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Texture2D> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Texture2D lastScreenShot;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0046;
						default:
							eTTask = ((ETTask)(((MonoBehaviour)(global::Index.Index.Instance)).StartCoroutineAsTask((IEnumerator)(GlobalUtil.RecordFrame())))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0046;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								lastScreenShot = _lastScreenShot;
								break;
							}
							IL_0046:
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
					((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Texture2D)(lastScreenShot));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static Texture2D _lastScreenShot;

		private const int WanUnitTextId = 20013;

		public static T ConvertType<T>(object obj)
		{
			System.Type typeFromHandle = typeof(T);
			if (typeFromHandle.IsPrimitive)
			{
				return (T)Convert.ChangeType(obj, typeFromHandle);
			}
			return (T)obj;
		}

		public static object ConvertType(System.Type type, object obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Convert.ChangeType(obj, type);
				}
				if (type.IsPrimitive)
				{
					num = 1;
					continue;
				}
				return obj;
			}
		}

		[AsyncStateMachine(typeof(<ScreenShot>d__3))]
		public unsafe static ETTask<Texture2D> ScreenShot()
		{
			<ScreenShot>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Texture2D>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Start(ref *(GlobalUtil.<ScreenShot>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[IteratorStateMachine(typeof(<RecordFrame>d__4))]
		private static IEnumerator RecordFrame()
		{
			return new <RecordFrame>d__4(ExprUtility.Multiply((-1691519837), (0)));
		}

		public static void SyncCameraShakeToGlobal(CinemachineVirtualCameraBase vc)
		{
			((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SyncCameraShakeToGlobal((CinemachineVirtualCameraBase)(vc));
		}

		public static void AlignRootToShakeFreePose(Transform root, CinemachineBrain brain, CinemachineVirtualCameraBase vc)
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
						goto __obf_state_377_default;
			__obf_state_377_4:
				cinemachineVirtualCamera = vc as CinemachineVirtualCamera;
				if ((object)cinemachineVirtualCamera != null)
				{
					goto __obf_state_377_2;
				}
				return;
			__obf_state_377_default:
				if (!(UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto __obf_state_377_1;
				}
				return;
			__obf_state_377_1:
				if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_377_4;
			__obf_state_377_2:
				if ((UnityEngine.Object)(((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>()) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_377_3;
			__obf_state_377_3:
				{
					CameraState cameraState = ((CinemachineBrain)(brain)).CurrentCameraState;
					((Transform)(root)).SetPositionAndRotation((cameraState.RawPosition), (cameraState.RawOrientation));
					return;
				}


		}

		public static string FormatCountText(int count)
		{
			int num = 0;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text = ((float)(count / (1000)) / -649406715).ToString("0.0");
					text2 = Lang.GetText((20013), (((byte)(0))) != 0);
					num = ((!string.IsNullOrEmpty(text2)) ? 1 : 2);
					break;
				case 4:
					return count.ToString();
				case 1:
					return ZString.Format((string)(text2), (string)(text));
				default:
					num = ((count < 10000) ? 4 : 3);
					break;
				case 2:
					return count.ToString();
				}
			}
		}
	}
}
