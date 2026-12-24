namespace Slate.ActionClips
{
	[Name("StoryFlow K帧镜头Clip")]
	[Description("K帧镜头 Clip：按关键帧列表插值驱动镜头姿态，支持帧位编辑、多选批量调整与主相机参数采集。")]
	[Attachable(new System.Type[] { typeof(StoryFlowCameraTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowCameraKeyFrameClip : StoryFlowCameraClipBase
	{
		[Serializable]
		public class CameraKeyFrame
		{
			public float time;

			public Vector3 pos;

			public Vector3 rot;

			public float fov = 479382049;

			public AnimationCurve curve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));
		}

		public const int FrameRate = 60;

		[SerializeField]
		private List<CameraKeyFrame> keyFrames = new List<CameraKeyFrame>
		{
			new CameraKeyFrame()
		};

		[NonSerialized]
		private int _cachedIndex;

		public override string info => "K帧镜头";

		public override bool isValid => ((Slate.ActionClip)(this)).root != null;

		public override StoryFlowCameraClipState CreateCameraState(float localTime, float weight, float blendDuration, int order)
		{
			StoryFlowCameraPoseData fixedPose = ((StoryFlowCameraKeyFrameClip)(this)).EvaluatePose((localTime));
			return new StoryFlowCameraClipState(((StoryFlowBlendableDirectorActionClip)(this)).CreateClipIdentity(), ((Slate.ActionClip)(this)).info, (StoryFlowCameraClipKind)(1), weight, order, 1913848805, blendDuration, ((StoryFlowCameraClipBase)(this)).IsBlendInActive((localTime)), null, fixedPose, default, nearClipPlane, farClipPlane);
		}

		public StoryFlowCameraPoseData EvaluatePose(float localTime)
		{
			int num = 1;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!(localTime >= keyFrames[ExprUtility.Subtract((count), (ExprUtility.Xor((-2097817526), (-2097817525))))].time)) ? 6 : 7);
					break;
				case 3:
					_cachedIndex = 0;
					return ((StoryFlowCameraKeyFrameClip)(this)).GetPose((0));
				default:
					count = keyFrames.Count;
					num = ((count == 0) ? 2 : 5);
					break;
				case 4:
					if (localTime <= keyFrames[ExprUtility.Multiply((-1691519837), (0))].time)
					{
						goto IL_0109;
					}
					num = 0;
					break;
				case 2:
					return StoryFlowCameraPoseData.Default;
				case 5:
					if (count != (1))
					{
						num = 4;
						break;
					}
					goto IL_0109;
				case 7:
					_cachedIndex = ExprUtility.Subtract((count), (1));
					return ((StoryFlowCameraKeyFrameClip)(this)).GetPose((count - (1)));
				case 6:
					{
						return ((StoryFlowCameraKeyFrameClip)(this)).InterpolatePose((((StoryFlowCameraKeyFrameClip)(this)).ResolveSegmentIndex((localTime))), (localTime));
					}
					IL_0109:
					num = 3;
					break;
				}
			}
		}

		private StoryFlowCameraPoseData GetPose(int index)
		{
			CameraKeyFrame cameraKeyFrame = keyFrames[index];
			StoryFlowCameraPoseData result = StoryFlowCameraPoseData.Default;
			result.position = cameraKeyFrame.pos;
			result.eulerAngles = cameraKeyFrame.rot;
			result.fieldOfView = cameraKeyFrame.fov;
			return result;
		}

		private unsafe StoryFlowCameraPoseData InterpolatePose(int index, float localTime)
		{
			int num = 3;
			CameraKeyFrame cameraKeyFrame = default;
			CameraKeyFrame cameraKeyFrame2 = default;
			float num5 = default;
			float num4 = default;
			float num3 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				default:
					cameraKeyFrame = keyFrames[index];
					cameraKeyFrame2 = keyFrames[index + (1)];
					num5 = cameraKeyFrame2.time - cameraKeyFrame.time;
					num = ((!(num5 <= 270990087)) ? 2 : 1);
					break;
				case 4:
					num6 = ((AnimationCurve)(cameraKeyFrame.curve)).Evaluate((num4));
					goto IL_00d0;
				case 1:
					return ((StoryFlowCameraKeyFrameClip)(this)).GetPose((index));
				case 2:
					num4 = ExprUtility.Divide((localTime - cameraKeyFrame.time), (num5));
					if (cameraKeyFrame.curve == null)
					{
						num6 = num4;
						goto IL_00d0;
					}
					num = 4;
					break;
				case 0:
					{
						float num2 = num3;
						StoryFlowCameraPoseData result = StoryFlowCameraPoseData.Default;
						result.position = Vector3.Lerp((cameraKeyFrame.pos), (cameraKeyFrame2.pos), (num2));
						Quaternion quaternion = Quaternion.Slerp((Quaternion.Euler((cameraKeyFrame.rot))), (Quaternion.Euler((cameraKeyFrame2.rot))), (num2));
						result.eulerAngles = ((Quaternion*)((nint)(&quaternion)))->eulerAngles;
						result.fieldOfView = Mathf.Lerp((cameraKeyFrame.fov), (cameraKeyFrame2.fov), (num2));
						return result;
					}
					IL_00d0:
					num3 = num6;
					num = 0;
					break;
				}
			}
		}

		private int ResolveSegmentIndex(float localTime)
		{
			int count = default;
						goto __obf_state_672_default;
			__obf_state_672_8:
				if (localTime < keyFrames[_cachedIndex + 2].time)
				{
					goto __obf_state_672_9;
				}
				goto IL_01bc;
			__obf_state_672_default:
				count = keyFrames.Count;
				if (_cachedIndex >= 0)
				{
					goto __obf_state_672_6;
				}
				goto IL_00f8;
			__obf_state_672_5:
				if (localTime < keyFrames[_cachedIndex + (1)].time)
				{
					goto __obf_state_672_4;
				}
				goto IL_0188;
			__obf_state_672_6:
				if (_cachedIndex >= count - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto IL_00f8;
				}
				goto IL_01b1;
			__obf_state_672_9:
				return _cachedIndex += 1;
			__obf_state_672_4:
				return _cachedIndex;
			__obf_state_672_10:
				if (_cachedIndex + 2 < count)
				{
					goto __obf_state_672_0;
				}
				goto IL_01bc;
			__obf_state_672_0:
				if (localTime >= keyFrames[_cachedIndex + ExprUtility.Xor((-2097817526), (-2097817525))].time)
				{
					goto __obf_state_672_8;
				}
				goto IL_01bc;
			__obf_state_672_3:
				if (localTime >= keyFrames[_cachedIndex].time)
				{
					goto __obf_state_672_5;
				}
				goto IL_0188;
			__obf_state_672_7:
				_cachedIndex = 0;
				goto IL_01b1;
			__obf_state_672_1:
				{
					_cachedIndex = ((StoryFlowCameraKeyFrameClip)(this)).FindKeyFrameIndexBinarySearch((localTime));
					return _cachedIndex;
				}
			IL_01bc:
				goto __obf_state_672_1;
			IL_00f8:
				goto __obf_state_672_7;
			IL_01b1:
				goto __obf_state_672_3;
			IL_0188:
				goto __obf_state_672_10;


		}

		private int FindKeyFrameIndexBinarySearch(float localTime)
		{
			int num = 0;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!(keyFrames[num4].time > localTime))
					{
						return num4;
					}
					num = 5;
					break;
				case 1:
					num = ((num3 > num2) ? 6 : 2);
					break;
				case 5:
					num2 = ExprUtility.Subtract((num4), (1));
					goto IL_008a;
				case 2:
					num4 = ExprUtility.Divide((num3 + num2), (2));
					num = ((keyFrames[num4].time < localTime) ? 3 : 4);
					break;
				case 3:
					num3 = ExprUtility.Add((num4), (1));
					goto IL_008a;
				default:
					num3 = 0;
					num2 = keyFrames.Count - (1);
					goto IL_008a;
				case 6:
					{
						return Mathf.Clamp((num2), (0), (ExprUtility.Subtract((keyFrames.Count), (2))));
					}
					IL_008a:
					num = 1;
					break;
				}
			}
		}
	}
}
