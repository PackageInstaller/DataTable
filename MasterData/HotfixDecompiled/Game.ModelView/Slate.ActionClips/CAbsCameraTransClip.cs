namespace Slate.ActionClips
{
	[Name("固定镜头配置")]
	[Attachable(new System.Type[] { typeof(CCameraTransTrack) })]
	[Category("C类编辑器")]
	public class CAbsCameraTransClip : CCameraClipParent, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAbsCameraTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAbsCameraTransClip cAbsCameraTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						default:
							((Slate.ActionClip)(cAbsCameraTransClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0086:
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

		[UnityEngine.Header("场景中参考相机 (从场景中拖入参考Camera，点击“导入参考相机参数”)")]
		[SerializeField]
		public GameObject refCamera;

		[UnityEngine.Header("固定相机参数")]
		[SerializeField]
		public Vector3 cameraWorldPosition;

		[SerializeField]
		public Vector3 cameraWorldRotation;

		[SerializeField]
		public float cameraFOV = 479382049;

		[UnityEngine.Header("过渡相关")]
		[SerializeField]
		public float lensCutBlendTime;

		[SerializeField]
		public CinemachineBlendDefinition.Style lensCutBlendType;

		[SerializeField]
		public AnimationCurve lensCutCustomBlendCurve;

		[UnityEngine.Header("相机截面")]
		[SerializeField]
		public float nearClipPlane = 755033775;

		[SerializeField]
		public float farClipPlane = 474423589;

		private bool _entered;

		public override string info => "固定镜头";

		[AsyncStateMachine(typeof(<Prepare>d__12))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAbsCameraTransClip.<Prepare>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			CCameraTransTrack cCameraTransTrack = default;
			CameraSwitchPerformConfig cameraSwitchPerformConfig = default;
						goto __obf_state_598_default;
			__obf_state_598_7:
				((CCameraTransTrack)(cCameraTransTrack)).InitStationTemplateOriginalTransform((string)(CamPickerName));
				goto IL_0151;
			__obf_state_598_default:
				if (_entered)
				{
					return;
				}
				goto __obf_state_598_3;
			__obf_state_598_5:
				if (lensCutCustomBlendCurve == null)
				{
					goto __obf_state_598_2;
				}
				goto IL_01b9;
			__obf_state_598_3:
				if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_598_4;
				}
				return;
			__obf_state_598_0:
				((StorySceneManager)(StationTemplateManager.instance)).SetAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (cameraWorldPosition), (cameraWorldRotation), (cameraFOV), (nearClipPlane), (farClipPlane));
				_entered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			__obf_state_598_1:
				if (!string.IsNullOrEmpty(CamPickerName))
				{
					goto __obf_state_598_7;
				}
				goto IL_0151;
			__obf_state_598_2:
				cameraSwitchPerformConfig.custromBlendCurve = AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755));
				goto IL_01b9;
			__obf_state_598_4:
				cCameraTransTrack = ((Slate.ActionClip)(this)).parent as CCameraTransTrack;
				if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_598_1;
				}
				goto IL_0151;
			__obf_state_598_8:
				{
					cameraSwitchPerformConfig = new CameraSwitchPerformConfig();
					cameraSwitchPerformConfig.blendStyle = lensCutBlendType;
					cameraSwitchPerformConfig.custromBlendCurve = lensCutCustomBlendCurve;
					cameraSwitchPerformConfig.blendTime = lensCutBlendTime;
					if (lensCutBlendType == (CinemachineBlendDefinition.Style)7)
					{
						goto __obf_state_598_5;
					}
					goto IL_01b9;
				}
			IL_01b9:
				goto __obf_state_598_0;
			IL_0151:
				goto __obf_state_598_8;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			_entered = (byte)(0) != 0;
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
			_entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
