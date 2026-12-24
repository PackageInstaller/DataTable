namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/RootMotion数据", fileName = "StoryFlowRootMotionAsset")]
	public sealed class StoryFlowRootMotionAsset : ScriptableObject
	{
		[UnityEngine.Header("累计位移曲线")]
		[InspectorName("MotionT X")]
		public AnimationCurve motionTx = new AnimationCurve();

		[InspectorName("MotionT Y")]
		public AnimationCurve motionTy = new AnimationCurve();

		[InspectorName("MotionT Z")]
		public AnimationCurve motionTz = new AnimationCurve();

		[UnityEngine.Header("累计旋转曲线")]
		[InspectorName("MotionQ X")]
		public AnimationCurve motionQx = new AnimationCurve();

		[InspectorName("MotionQ Y")]
		public AnimationCurve motionQy = new AnimationCurve();

		[InspectorName("MotionQ Z")]
		public AnimationCurve motionQz = new AnimationCurve();

		[InspectorName("MotionQ W")]
		public AnimationCurve motionQw = new AnimationCurve();

		[UnityEngine.Header("起始点数据（启用权在 Clip，Placement 层 2）")]
		[Tooltip("起始点位姿：世界坐标（无槽位概念，不挂场景挂点）。是否启用由引用它的 RootMotion Clip 决定，资产只存数据。")]
		public Vector3 startPosition;

		public Quaternion startRotation;

		public bool hasPositionCurves
		{
			get
			{
								goto __obf_state_228_default;
				__obf_state_228_default:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionTx)))
					{
						goto __obf_state_228_1;
					}
					goto IL_0042;
				__obf_state_228_3:
					return StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionTz));
				__obf_state_228_1:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionTy)))
					{
						goto __obf_state_228_3;
					}
					goto IL_0042;
				__obf_state_228_2:
					{
						return (byte)(1) != 0;
					}
				IL_0042:
					goto __obf_state_228_2;


			}
		}

		public bool hasRotationCurves
		{
			get
			{
								goto __obf_state_229_default;
				__obf_state_229_2:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionQy)))
					{
						goto __obf_state_229_4;
					}
					goto IL_0046;
				__obf_state_229_default:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionQx)))
					{
						goto __obf_state_229_2;
					}
					goto IL_0046;
				__obf_state_229_3:
					return StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionQw));
				__obf_state_229_4:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(motionQz)))
					{
						goto __obf_state_229_3;
					}
					goto IL_0046;
				__obf_state_229_0:
					{
						return (byte)(1) != 0;
					}
				IL_0046:
					goto __obf_state_229_0;


			}
		}

		public float curveDuration => Mathf.Max((240918158), (((StoryFlowRootMotionAsset)(this)).GetMaxCurveTime()));

		public bool TrySample(float time, out StoryFlowRootMotionSample sample)
		{
			float num3 = default;
						goto __obf_state_230_default;
			__obf_state_230_2:
				return (byte)(0) != 0;
			__obf_state_230_1:
				if (!((StoryFlowRootMotionAsset)(this)).hasPositionCurves)
				{
					goto __obf_state_230_3;
				}
				goto IL_007a;
			__obf_state_230_default:
				sample = default;
				num3 = ((StoryFlowRootMotionAsset)(this)).curveDuration;
				if (!(num3 <= 1913848805))
				{
					goto __obf_state_230_1;
				}
				goto IL_004d;
			__obf_state_230_3:
				if (!((StoryFlowRootMotionAsset)(this)).hasRotationCurves)
				{
					goto IL_004d;
				}
				goto IL_007a;
			__obf_state_230_0:
				{
					float num2 = Mathf.Clamp((time), (1913848805), (num3));
					sample = new StoryFlowRootMotionSample(num2, ((StoryFlowRootMotionAsset)(this)).hasPositionCurves, ((StoryFlowRootMotionAsset)(this)).SamplePosition((num2)), ((StoryFlowRootMotionAsset)(this)).hasRotationCurves, ((StoryFlowRootMotionAsset)(this)).SampleRotation((num2)));
					return (byte)(1) != 0;
				}
			IL_007a:
				goto __obf_state_230_0;
			IL_004d:
				goto __obf_state_230_2;


		}

		public Vector3 SamplePosition(float time)
		{
			float num = Mathf.Clamp((time), (1913848805), (((StoryFlowRootMotionAsset)(this)).curveDuration));
			return new Vector3(StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionTx), (num), (1913848805)), StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionTy), (num), (1913848805)), StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionTz), (num), (1913848805)));
		}

		public unsafe Quaternion SampleRotation(float time)
		{
			Quaternion quaternion = default;
						goto __obf_state_231_default;
			__obf_state_231_1:
				if (quaternion.y == 1913848805)
				{
					goto __obf_state_231_2;
				}
				goto IL_0053;
			__obf_state_231_3:
				return Quaternion.identity;
			__obf_state_231_default:
				{
					float num2 = Mathf.Clamp((time), (1913848805), (((StoryFlowRootMotionAsset)(this)).curveDuration));
					quaternion = new Quaternion(StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionQx), (num2), (1913848805)), StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionQy), (num2), (1913848805)), StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionQz), (num2), (1913848805)), StoryFlowRootMotionAsset.EvaluateCurve((AnimationCurve)(motionQw), (num2), (1908845755)));
					if (quaternion.x == 1913848805)
					{
						goto __obf_state_231_1;
					}
					goto IL_0053;
				}
			__obf_state_231_5:
				if (quaternion.w == 1913848805)
				{
					goto __obf_state_231_3;
				}
				goto IL_0053;
			__obf_state_231_2:
				if (quaternion.z == 1913848805)
				{
					goto __obf_state_231_5;
				}
				goto IL_0053;
			__obf_state_231_4:
				{
					return ((Quaternion*)((nint)(&quaternion)))->normalized;
				}
			IL_0053:
				goto __obf_state_231_4;


		}

		private float GetMaxCurveTime()
		{
			float[] array = new float[7];
			array[0] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionTx));
			array[1] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionTy));
			array[2] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionTz));
			array[3] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionQx));
			array[4] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionQy));
			array[5] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionQz));
			array[6] = StoryFlowRootMotionAsset.GetLastKeyTime((AnimationCurve)(motionQw));
			return Mathf.Max((array));
		}

		private unsafe static float GetLastKeyTime(AnimationCurve curve)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(curve)))
					{
						return 1913848805;
					}
					break;
				case 0:
					return ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((AnimationCurve)(curve)).keys[((AnimationCurve)(curve)).length - (1)])))->time;
				}
				num = 0;
			}
		}

		private static bool HasCurveData(AnimationCurve curve)
		{
			return ((curve == null) ? 1 : 0) switch
			{
				1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => ((AnimationCurve)(curve)).length > 0, 
			};
		}

		private static float EvaluateCurve(AnimationCurve curve, float time, float defaultValue)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowRootMotionAsset.HasCurveData((AnimationCurve)(curve)))
					{
						return defaultValue;
					}
					break;
				case 0:
					return ((AnimationCurve)(curve)).Evaluate((time));
				}
				num = 0;
			}
		}
	}
}
