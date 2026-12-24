namespace Slate.ActionClips
{
	[Name("K帧镜头配置")]
	[Attachable(new System.Type[] { typeof(CCameraTransTrack) })]
	[Category("C类编辑器")]
	public class CKeyFrameCameraTransClip : CCameraClipParent, IPrepareAbleClip
	{
		public static class CameraHelper
		{
		}

		public struct CameraState
		{
			public Vector3 Position;

			public Quaternion Rotation;

			public float Fov;
		}

		[Serializable]
		public class KeyFrame
		{
			public float time;

			public Vector3 pos;

			public Vector3 rot;

			public float fov = 479382049;

			public AnimationCurve curve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<KeyFrame> <>9__13_0;

			internal int <SortKeyFrames>b__13_0(KeyFrame a, KeyFrame b)
			{
				return a.time.CompareTo(b.time);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CKeyFrameCameraTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CKeyFrameCameraTransClip cKeyFrameCameraTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Slate.ActionClip)(cKeyFrameCameraTransClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f0;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f0:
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

		public const int FrameRate = 60;

		private const float JumpThreshold = 0.1f;

		[SerializeField]
		public float blendInTime;

		[SerializeField]
		public List<KeyFrame> KeyFrames = new List<KeyFrame>
		{
			new KeyFrame()
		};

		private int _cachedIndex;

		[SerializeField]
		[HideInInspector]
		public float nearClipPlane = 1657413863;

		[SerializeField]
		[HideInInspector]
		public float farClipPlane = 474423589;

		private bool _entered;

		public override string info => "K帧镜头";

		public void SortKeyFrames()
		{
			int num = 0;
			List<KeyFrame> list = default;
			Comparison<KeyFrame> comparison = default;
			while (true)
			{
				List<KeyFrame> list2;
				Comparison<KeyFrame> comparison2;
				switch (num)
				{
				case 2:
					list2 = list;
					comparison2 = (<>c.<>9__13_0 = (KeyFrame a, KeyFrame b) => a.time.CompareTo(b.time));
					goto IL_0057;
				default:
					list2 = KeyFrames;
					comparison2 = <>c.<>9__13_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 1:
					{
						list.Sort(comparison);
						return;
					}
					IL_0057:
					comparison = comparison2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public CameraState Evaluate(float time)
		{
			int num = 11;
			int count = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (_cachedIndex + 2 < count)
					{
						num = 0;
						break;
					}
					goto IL_0121;
				case 5:
					_cachedIndex += 1;
					goto IL_023f;
				case 4:
					num2 = ((time < KeyFrames[ExprUtility.Add((_cachedIndex), (1))].time) ? 1 : 0);
					goto IL_036c;
				case 1:
					if (_cachedIndex >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0315;
				case 0:
					if (time >= KeyFrames[_cachedIndex + (1)].time)
					{
						num = 12;
						break;
					}
					goto IL_0121;
				default:
					count = KeyFrames.Count;
					num = ((count == 0) ? 14 : 7);
					break;
				case 7:
					num = ((!(time <= KeyFrames[ExprUtility.Multiply((-1691519837), (0))].time)) ? 8 : 16);
					break;
				case 16:
					_cachedIndex = 0;
					return ((CKeyFrameCameraTransClip)(this)).GetState((0));
				case 2:
					if (_cachedIndex >= ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						goto IL_0315;
					}
					goto IL_0320;
				case 10:
					_cachedIndex = ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return ((CKeyFrameCameraTransClip)(this)).GetState((ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525))))));
				case 17:
					_cachedIndex = ((CKeyFrameCameraTransClip)(this)).FindIndexBinarySearch((time));
					goto IL_023f;
				case 9:
					if (num3 == 0)
					{
						num = 6;
						break;
					}
					goto IL_023f;
				case 8:
					num = ((time >= KeyFrames[count - (1)].time) ? 10 : 1);
					break;
				case 12:
					if (time < KeyFrames[ExprUtility.Add((_cachedIndex), (2))].time)
					{
						num = 5;
						break;
					}
					goto IL_0121;
				case 14:
					return default;
				case 15:
					num = ((time >= KeyFrames[_cachedIndex].time) ? 4 : 3);
					break;
				case 3:
					num2 = 0;
					goto IL_036c;
				case 18:
					_cachedIndex = 0;
					goto IL_0320;
				case 13:
					{
						return ((CKeyFrameCameraTransClip)(this)).Interpolate((_cachedIndex), (time));
					}
					IL_023f:
					num = 13;
					break;
					IL_0121:
					num = 17;
					break;
					IL_0315:
					num = 18;
					break;
					IL_0320:
					num = 15;
					break;
					IL_036c:
					num3 = num2;
					num = 9;
					break;
				}
			}
		}

		private int FindIndexBinarySearch(float time)
		{
			int num = 3;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num4 = ExprUtility.Divide((num3 + num2), (2));
					num = ((!(KeyFrames[num4].time < time)) ? 4 : 5);
					break;
				default:
					num3 = 0;
					num2 = ExprUtility.Subtract((KeyFrames.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_010f;
				case 4:
					if (KeyFrames[num4].time > time)
					{
						num = 0;
						break;
					}
					return num4;
				case 5:
					num3 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_010f;
				case 0:
					num2 = num4 - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010f;
				case 6:
					num = ((num3 > num2) ? 1 : 2);
					break;
				case 1:
					{
						return Mathf.Clamp((num2), (0), (ExprUtility.Subtract((KeyFrames.Count), (2))));
					}
					IL_010f:
					num = 6;
					break;
				}
			}
		}

		private CameraState Interpolate(int index, float time)
		{
			int num = 1;
			KeyFrame keyFrame = default;
			KeyFrame keyFrame2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					keyFrame = KeyFrames[index];
					keyFrame2 = KeyFrames[index + (1)];
					num3 = keyFrame2.time - keyFrame.time;
					num = ((num3 <= 270990087) ? 0 : 2);
					break;
				case 0:
					return ((CKeyFrameCameraTransClip)(this)).GetState((index));
				case 2:
				{
					float num2 = ExprUtility.Divide((time - keyFrame.time), (num3));
					float num4 = ((AnimationCurve)(keyFrame.curve)).Evaluate((num2));
					Vector3 position = Vector3.Lerp((keyFrame.pos), (keyFrame2.pos), (num4));
					Quaternion rotation = Quaternion.Slerp((Quaternion.Euler((keyFrame.rot))), (Quaternion.Euler((keyFrame2.rot))), (num4));
					float fov = Mathf.Lerp((keyFrame.fov), (keyFrame2.fov), (num4));
					return new CameraState
					{
						Position = position,
						Rotation = rotation,
						Fov = fov
					};
				}
				}
			}
		}

		private KeyFrame GetKeyFrame(int index)
		{
			index = Mathf.Clamp((index), (0), (ExprUtility.Subtract((KeyFrames.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))));
			return KeyFrames[index];
		}

		private CameraState GetState(int index)
		{
			KeyFrame keyFrame = ((CKeyFrameCameraTransClip)(this)).GetKeyFrame((index));
			return new CameraState
			{
				Position = keyFrame.pos,
				Rotation = Quaternion.Euler((keyFrame.rot)),
				Fov = keyFrame.fov
			};
		}

		[AsyncStateMachine(typeof(<Prepare>d__19))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CKeyFrameCameraTransClip.<Prepare>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			CCameraTransTrack cCameraTransTrack = default;
						goto __obf_state_600_default;
			__obf_state_600_2:
				((CCameraTransTrack)(cCameraTransTrack)).InitStationTemplateOriginalTransform((string)(CamPickerName));
				goto IL_0164;
			__obf_state_600_0:
				cCameraTransTrack = ((Slate.ActionClip)(this)).parent as CCameraTransTrack;
				if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_600_2;
				}
				goto IL_0164;
			__obf_state_600_3:
				_cachedIndex = 0;
				if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_600_0;
				}
				return;
			__obf_state_600_1:
				{
					CameraSwitchPerformConfig cameraSwitchPerformConfig = new CameraSwitchPerformConfig();
					cameraSwitchPerformConfig.blendStyle = (CinemachineBlendDefinition.Style)(1);
					cameraSwitchPerformConfig.blendTime = blendInTime;
					CameraState cameraState = ((CKeyFrameCameraTransClip)(this)).GetState((0));
					((StorySceneManager)(StationTemplateManager.instance)).ForceSyncTemplateHistory();
					((StorySceneManager)(StationTemplateManager.instance)).SetAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (cameraState.Position), (cameraState.Rotation), (cameraState.Fov), (Mathf.Min((1657413863), (nearClipPlane))), (farClipPlane));
					_entered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			__obf_state_600_default:
				{
					if (_entered)
					{
						return;
					}
					goto __obf_state_600_3;
				}
			IL_0164:
				goto __obf_state_600_1;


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
			_entered = (byte)(0) != 0;
		}

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).startTime = (1913848805);
			((Slate.ActionClip)(this)).length = (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).length);
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 5;
			KeyFrame keyFrame = default;
			float num4 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if (time > keyFrame.time)
					{
						num = 4;
						break;
					}
					return;
				case 1:
				{
					KeyFrame keyFrame2 = ((CKeyFrameCameraTransClip)(this)).GetKeyFrame((_cachedIndex = ExprUtility.Add((_cachedIndex), (1))));
					CameraSwitchPerformConfig cameraSwitchPerformConfig = new CameraSwitchPerformConfig();
					cameraSwitchPerformConfig.blendStyle = (CinemachineBlendDefinition.Style)7;
					cameraSwitchPerformConfig.custromBlendCurve = keyFrame.curve;
					cameraSwitchPerformConfig.blendTime = keyFrame2.time - keyFrame.time;
					((StorySceneManager)(StationTemplateManager.instance)).ForceSyncTemplateHistory();
					((StorySceneManager)(StationTemplateManager.instance)).SetAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (keyFrame2.pos), (keyFrame2.rot), (keyFrame2.fov), (Mathf.Min((1657413863), (nearClipPlane))), (farClipPlane));
					return;
				}
				default:
					keyFrame = ((CKeyFrameCameraTransClip)(this)).GetKeyFrame((_cachedIndex));
					num4 = time - previousTime;
					num = ((!(num4 < 1913848805)) ? 0 : 7);
					break;
				case 0:
					num2 = ((num4 > 1657413863) ? 1 : 0);
					goto IL_0259;
				case 3:
				{
					CameraState cameraState = ((CKeyFrameCameraTransClip)(this)).Evaluate((time));
					CameraSwitchPerformConfig cameraSwitchPerformConfig2 = new CameraSwitchPerformConfig();
					cameraSwitchPerformConfig2.blendStyle = (CinemachineBlendDefinition.Style)(0);
					cameraSwitchPerformConfig2.blendTime = 1913848805;
					((StorySceneManager)(StationTemplateManager.instance)).ForceSyncTemplateHistory();
					((StorySceneManager)(StationTemplateManager.instance)).SetAbsCamera((CameraSwitchPerformConfig)(cameraSwitchPerformConfig2), (cameraState.Position), (cameraState.Rotation), (cameraState.Fov), (Mathf.Min((1657413863), (nearClipPlane))), (farClipPlane));
					return;
				}
				case 4:
					if (_cachedIndex < KeyFrames.Count - (1))
					{
						num = 1;
						break;
					}
					return;
				case 6:
					num = ((num3 == 0) ? 2 : 3);
					break;
				case 7:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0259;
					}
					IL_0259:
					num3 = num2;
					num = 6;
					break;
				}
			}
		}

		private void OnDestroy()
		{
		}

		protected override void OnRootDestroyed()
		{
		}
	}
}
