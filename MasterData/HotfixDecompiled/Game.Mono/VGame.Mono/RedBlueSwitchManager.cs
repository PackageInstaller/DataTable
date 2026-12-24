namespace VGame.Mono
{
	[ExecuteInEditMode]
	public class RedBlueSwitchManager : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SwitchBlueFunction>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RedBlueSwitchManager <>4__this;

			public bool isForward;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RedBlueSwitchManager redBlueSwitchManager = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 15);
					ETTask eTTask = default;
					float num4 = default;
					while (true)
					{
						float num5;
						switch (num2)
						{
						case 11:
							((Material)(redBlueSwitchManager.mat)).SetFloat((string)("_HorizontalBarToggle"), (1908845755));
							goto IL_00da;
						case 1:
							((RedBlueSwitchManager)(redBlueSwitchManager)).CleanupTempObjects(ref redBlueSwitchManager._tempRedScanLine, ref redBlueSwitchManager._tempRedStateSplit);
							if ((UnityEngine.Object)(redBlueSwitchManager._tempBlueScanLine) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_00e6;
						case 17:
							num5 = redBlueSwitchManager.waitEndTime;
							goto IL_0422;
						case 8:
							((RedBlueSwitchManager)(redBlueSwitchManager)).SetMaterialAndAnimator((RenderTexture)(redBlueSwitchManager.BlueRenderTexture), (RuntimeAnimatorController)(redBlueSwitchManager.BlueController), ((isForward ? ((byte)1) : ((byte)0))) != 0);
							if ((UnityEngine.Object)(redBlueSwitchManager.mat))
							{
								num2 = 11;
								continue;
							}
							goto IL_00da;
						default:
							num2 = ((num == (1)) ? 5 : 7);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c0;
						case 6:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01bc;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							if (isForward)
							{
								num5 = redBlueSwitchManager.waitStartTime;
								goto IL_0422;
							}
							num2 = 17;
							continue;
						case 4:
							((RedBlueSwitchManager)(redBlueSwitchManager)).PlayVideo((VideoPlayer)(redBlueSwitchManager.BlueVideoPlayer), (VideoPlayer)(redBlueSwitchManager.RedVideoPlayer));
							goto IL_0416;
						case 16:
						{
							float num3 = num4;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)ExprUtility.Multiply((num3), (-1748121018))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_02c0;
						}
						case 10:
							redBlueSwitchManager._tempBlueScanLine = UnityEngine.Object.Instantiate((GameObject)(redBlueSwitchManager.BlueScanLine));
							redBlueSwitchManager._tempAnimator = ((GameObject)(redBlueSwitchManager._tempBlueScanLine)).GetComponentInChildren<Animator>();
							goto IL_00e6;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bc;
						case 3:
							((RedBlueSwitchManager)(redBlueSwitchManager)).SetAnimatorState((Animator)(redBlueSwitchManager._tempAnimator), ((isForward ? ((byte)1) : ((byte)0))) != 0);
							if (!redBlueSwitchManager.dontNeedVideo)
							{
								num2 = 8;
								continue;
							}
							goto IL_00da;
						case 18:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(redBlueSwitchManager.BlueStateSplit) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_0212;
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							((RedBlueSwitchManager)(redBlueSwitchManager)).InitializeAnimator();
							if (!redBlueSwitchManager.dontNeedVideo)
							{
								num2 = 4;
								continue;
							}
							goto IL_0416;
						case 0:
							((RedBlueSwitchManager)(redBlueSwitchManager)).HandleStateSplit(((isForward ? ((byte)1) : ((byte)0))) != 0, (GameObject)(redBlueSwitchManager.BlueStateSplit));
							goto IL_0212;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00da:
							num2 = 9;
							continue;
							IL_00e6:
							num2 = 3;
							continue;
							IL_0212:
							num2 = 6;
							continue;
							IL_0416:
							num2 = 1;
							continue;
							IL_0422:
							num4 = num5;
							num2 = 16;
							continue;
							IL_01bc:
							num2 = 12;
							continue;
							IL_02c0:
							num2 = 18;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SwitchRedFunction>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RedBlueSwitchManager <>4__this;

			public bool isForward;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RedBlueSwitchManager redBlueSwitchManager = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 16 : 13);
					ETTask eTTask = default;
					float num4 = default;
					while (true)
					{
						float num5;
						switch (num2)
						{
						case 10:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_03f0;
						case 12:
							((RedBlueSwitchManager)(redBlueSwitchManager)).HandleStateSplit(((isForward ? ((byte)1) : ((byte)0))) != 0, (GameObject)(redBlueSwitchManager.RedStateSplit));
							goto IL_00cf;
						case 18:
							((RedBlueSwitchManager)(redBlueSwitchManager)).SetMaterialAndAnimator((RenderTexture)(redBlueSwitchManager.RedRenderTexture), (RuntimeAnimatorController)(redBlueSwitchManager.RedController), ((isForward ? ((byte)1) : ((byte)0))) != 0);
							if ((UnityEngine.Object)(redBlueSwitchManager.mat))
							{
								num2 = 8;
								continue;
							}
							goto IL_00db;
						case 14:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(redBlueSwitchManager.RedStateSplit) != (UnityEngine.Object)(null))
							{
								num2 = 12;
								continue;
							}
							goto IL_00cf;
						case 5:
							((RedBlueSwitchManager)(redBlueSwitchManager)).PlayVideo((VideoPlayer)(redBlueSwitchManager.RedVideoPlayer), (VideoPlayer)(redBlueSwitchManager.BlueVideoPlayer));
							goto IL_03ce;
						case 0:
							if (!isForward)
							{
								num2 = 6;
								continue;
							}
							num5 = redBlueSwitchManager.waitStartTime;
							goto IL_041c;
						case 6:
							num5 = redBlueSwitchManager.waitEndTime;
							goto IL_041c;
						case 2:
							((RedBlueSwitchManager)(redBlueSwitchManager)).SetAnimatorState((Animator)(redBlueSwitchManager._tempAnimator), ((isForward ? ((byte)1) : ((byte)0))) != 0);
							if (!redBlueSwitchManager.dontNeedVideo)
							{
								num2 = 18;
								continue;
							}
							goto IL_00db;
						case 8:
							((Material)(redBlueSwitchManager.mat)).SetFloat((string)("_HorizontalBarToggle"), (1908845755));
							goto IL_00db;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015f;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03f0;
						case 9:
						{
							float num3 = num4;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)((double)num3 * -1748121018)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_015f;
						}
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							redBlueSwitchManager._tempRedScanLine = UnityEngine.Object.Instantiate((GameObject)(redBlueSwitchManager.RedScanLine));
							redBlueSwitchManager._tempAnimator = ((GameObject)(redBlueSwitchManager._tempRedScanLine)).GetComponentInChildren<Animator>();
							goto IL_0215;
						case 17:
							((RedBlueSwitchManager)(redBlueSwitchManager)).InitializeAnimator();
							if (!redBlueSwitchManager.dontNeedVideo)
							{
								num2 = 5;
								continue;
							}
							goto IL_03ce;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((RedBlueSwitchManager)(redBlueSwitchManager)).CleanupTempObjects(ref redBlueSwitchManager._tempBlueScanLine, ref redBlueSwitchManager._tempBlueStateSplit);
							if ((UnityEngine.Object)(redBlueSwitchManager._tempRedScanLine) == (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_0215;
						default:
							num2 = ((num == (1)) ? 7 : 17);
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03ce:
							num2 = 1;
							continue;
							IL_0215:
							num2 = 2;
							continue;
							IL_03f0:
							num2 = 3;
							continue;
							IL_015f:
							num2 = 14;
							continue;
							IL_00db:
							num2 = 0;
							continue;
							IL_00cf:
							num2 = 10;
							continue;
							IL_041c:
							num4 = num5;
							num2 = 9;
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
		private struct <WaitForSeconds>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public float seconds;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						default:
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)ExprUtility.Multiply((seconds), (-1748121018))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 2:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_0044:
							num2 = 2;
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		public bool dontNeedVideo;

		public Animator animator;

		public RuntimeAnimatorController RedController;

		public VideoPlayer RedVideoPlayer;

		public RuntimeAnimatorController BlueController;

		public VideoPlayer BlueVideoPlayer;

		public RenderTexture BlueRenderTexture;

		public RenderTexture RedRenderTexture;

		public Material mat;

		public GameObject BlueScanLine;

		public GameObject RedScanLine;

		public float waitStartTime = -1889653745;

		public float waitEndTime = -1889653745;

		public GameObject BlueStateSplit;

		public GameObject RedStateSplit;

		private GameObject _tempBlueScanLine;

		private GameObject _tempRedScanLine;

		private GameObject _tempBlueStateSplit;

		private GameObject _tempRedStateSplit;

		private Animator _tempAnimator;

		[AsyncStateMachine(typeof(<SwitchRedFunction>d__20))]
		public unsafe ETTask SwitchRedFunction(bool isForward = false)
		{
			<SwitchRedFunction>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isForward = isForward;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RedBlueSwitchManager.<SwitchRedFunction>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SwitchBlueFunction>d__21))]
		public unsafe ETTask SwitchBlueFunction(bool isForward = false)
		{
			<SwitchBlueFunction>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isForward = isForward;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RedBlueSwitchManager.<SwitchBlueFunction>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnDisable()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(_tempBlueScanLine) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_tempBlueScanLine));
					_tempBlueScanLine = null;
					return;
				default:
					if ((UnityEngine.Object)(_tempRedScanLine) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_tempRedScanLine));
					_tempRedScanLine = null;
					break;
				}
				num = 0;
			}
		}

		private void InitializeAnimator()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Behaviour)(animator)).enabled)
					{
						break;
					}
					return;
				case 0:
					((Behaviour)(animator)).enabled = (((byte)(1))) != 0;
					return;
				}
				num = 0;
			}
		}

		private void PlayVideo(VideoPlayer playVideo, VideoPlayer stopVideo)
		{
						goto __obf_state_70_default;
			__obf_state_70_2:
				if (!((VideoPlayer)(playVideo)).isPlaying)
				{
					goto __obf_state_70_3;
				}
				return;
			__obf_state_70_default:
				if ((UnityEngine.Object)(playVideo) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_70_0;
			__obf_state_70_3:
				((VideoPlayer)(playVideo)).Play();
				((VideoPlayer)(stopVideo)).Stop();
				return;
			__obf_state_70_0:
				if ((UnityEngine.Object)(stopVideo) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_70_2;


		}

		private void CleanupTempObjects(ref GameObject scanLine, ref GameObject stateSplit)
		{
						goto __obf_state_71_default;
			__obf_state_71_2:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(stateSplit));
				stateSplit = null;
				return;
			__obf_state_71_3:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(scanLine));
				scanLine = null;
				goto IL_0072;
			__obf_state_71_default:
				if ((UnityEngine.Object)(scanLine) != (UnityEngine.Object)(null))
				{
					goto __obf_state_71_3;
				}
				goto IL_0072;
			__obf_state_71_1:
				{
					if ((UnityEngine.Object)(stateSplit) != (UnityEngine.Object)(null))
					{
						goto __obf_state_71_2;
					}
					return;
				}
			IL_0072:
				goto __obf_state_71_1;


		}

		private unsafe void SetAnimatorState(Animator targetAnimator, bool isForward)
		{
			int num = 1;
			AnimatorStateInfo animatorStateInfo = default;
			int num10 = default;
			int num8 = default;
			Animator animator6 = default;
			Animator animator2 = default;
			object obj = default;
			Animator animator3 = default;
			object obj2 = default;
			float num5 = default;
			Animator animator = default;
			int num2 = default;
			int num3 = default;
			float num4 = default;
			while (true)
			{
				Animator animator5;
				int num7;
				int num9;
				float num11;
				Animator animator4;
				object obj3;
				float num6;
				switch (num)
				{
				case 0:
				{
					animatorStateInfo = ((Animator)(targetAnimator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
					int num12 = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->fullPathHash;
					int num13 = 0;
					if (!isForward)
					{
						num10 = num13;
						num8 = num12;
						animator6 = targetAnimator;
						num = 4;
					}
					else
					{
						num10 = num13;
						num8 = num12;
						animator6 = targetAnimator;
						num = 10;
					}
					break;
				}
				case 3:
					((Behaviour)(targetAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_014d;
				case 10:
					animator5 = animator6;
					num7 = num8;
					num9 = num10;
					num11 = 1913848805;
					goto IL_01a2;
				case 8:
					if (!((Behaviour)(targetAnimator)).enabled)
					{
						num = 3;
						break;
					}
					goto IL_014d;
				default:
					if ((UnityEngine.Object)(targetAnimator) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_014d;
				case 4:
					animator5 = animator6;
					num7 = num8;
					num9 = num10;
					num11 = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->length;
					goto IL_01a2;
				case 7:
					animator4 = animator2;
					obj3 = obj;
					num6 = 943836882;
					goto IL_016f;
				case 2:
					animator4 = animator2;
					obj3 = obj;
					num6 = 1908845755;
					goto IL_016f;
				case 6:
					((Animator)(animator3)).SetFloat((string)(obj2), (num5));
					goto IL_0137;
				case 9:
					if (!isForward)
					{
						obj = "speed";
						animator2 = targetAnimator;
						num = 7;
					}
					else
					{
						obj = "speed";
						animator2 = targetAnimator;
						num = 2;
					}
					break;
				case 5:
					{
						((Animator)(animator)).Play((num2), (num3), (num4));
						return;
					}
					IL_014d:
					if ((object)targetAnimator != null)
					{
						num = 9;
						break;
					}
					goto IL_0137;
					IL_016f:
					num5 = num6;
					obj2 = obj3;
					animator3 = animator4;
					num = 6;
					break;
					IL_0137:
					num = 0;
					break;
					IL_01a2:
					num4 = num11;
					num3 = num9;
					num2 = num7;
					animator = animator5;
					num = 5;
					break;
				}
			}
		}

		private unsafe void SetMaterialAndAnimator(RenderTexture texture, RuntimeAnimatorController controller, bool isForward)
		{
			int num = 6;
			object obj2 = default;
			Animator animator3 = default;
			Animator animator6 = default;
			int num8 = default;
			int num10 = default;
			Animator animator4 = default;
			object obj3 = default;
			float num6 = default;
			AnimatorStateInfo animatorStateInfo = default;
			Animator animator = default;
			int num2 = default;
			int num3 = default;
			float num4 = default;
			while (true)
			{
				Animator animator5;
				int num7;
				int num9;
				float num11;
				Animator animator2;
				object obj;
				float num5;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(this.animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				default:
					if (!(UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (!(UnityEngine.Object)(controller) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 8:
				{
					((Material)(mat)).SetTexture((string)("_AddTexutre2"), (Texture)(texture));
					((Animator)(this.animator)).runtimeAnimatorController = (RuntimeAnimatorController)(controller);
					Animator animator8 = this.animator;
					if (!isForward)
					{
						obj2 = "speed";
						animator3 = animator8;
						num = 9;
					}
					else
					{
						obj2 = "speed";
						animator3 = animator8;
						num = 7;
					}
					break;
				}
				case 5:
					animator5 = animator6;
					num7 = num8;
					num9 = num10;
					num11 = 1913848805;
					goto IL_01e2;
				case 3:
				{
					((Animator)(animator4)).SetFloat((string)(obj3), (num6));
					animatorStateInfo = ((Animator)(this.animator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
					Animator animator7 = this.animator;
					int num12 = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->fullPathHash;
					int num13 = ExprUtility.Multiply((-1691519837), (0));
					if (!isForward)
					{
						num10 = num13;
						num8 = num12;
						animator6 = animator7;
						num = 10;
					}
					else
					{
						num10 = num13;
						num8 = num12;
						animator6 = animator7;
						num = 5;
					}
					break;
				}
				case 1:
					if (!(UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 10:
					animator5 = animator6;
					num7 = num8;
					num9 = num10;
					num11 = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->length;
					goto IL_01e2;
				case 7:
					animator2 = animator3;
					obj = obj2;
					num5 = 1908845755;
					goto IL_01af;
				case 9:
					animator2 = animator3;
					obj = obj2;
					num5 = 943836882;
					goto IL_01af;
				case 0:
					{
						((Animator)(animator)).Play((num2), (num3), (num4));
						return;
					}
					IL_01af:
					num6 = num5;
					obj3 = obj;
					animator4 = animator2;
					num = 3;
					break;
					IL_01e2:
					num4 = num11;
					num3 = num9;
					num2 = num7;
					animator = animator5;
					num = 0;
					break;
				}
			}
		}

		private void HandleStateSplit(bool isForward, GameObject splitObj)
		{
			switch (isForward ? 0 : 1)
			{
			default:
				((GameObject)(splitObj)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				break;
			case 1:
				((GameObject)(splitObj)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			}
		}

		[AsyncStateMachine(typeof(<WaitForSeconds>d__29))]
		private Task WaitForSeconds(float seconds)
		{
			<WaitForSeconds>d__29 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.seconds = seconds;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
