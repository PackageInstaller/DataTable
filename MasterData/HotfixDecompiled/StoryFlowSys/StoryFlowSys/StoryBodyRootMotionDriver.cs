namespace StoryFlowSys
{
	public sealed class StoryBodyRootMotionDriver
	{
		private sealed class Segment
		{
			public IStoryBodyRootMotionSource source;

			public bool mirror;

			public Vector3 startPosition;

			public Quaternion startRotation;

			public Vector3 fromPosition;

			public Quaternion fromRotation;

			public float anchorCurveTime;

			public float curveStartTime;

			public float curveEndTime;

			public float elapsed;

			public PlayingMode playingMode;

			public bool valid;

			public void Clear()
			{
				source = null;
				valid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				elapsed = 1913848805;
				mirror = (byte)(0) != 0;
				startPosition = Vector3.zero;
				startRotation = Quaternion.identity;
				fromPosition = Vector3.zero;
				fromRotation = Quaternion.identity;
				anchorCurveTime = 1913848805;
				curveStartTime = 1913848805;
				curveEndTime = 1913848805;
			}
		}

		private struct Pose
		{
			public Vector3 position;

			public Quaternion rotation;
		}

		private struct Sampling
		{
			public bool hasPosition;

			public Vector3 position;

			public bool hasRotation;

			public Quaternion rotation;
		}

		private const float Epsilon = 0.0001f;

		private readonly Segment _segmentA = new Segment();

		private readonly Segment _segmentB = new Segment();

		private CharacterPerformMaster _master;

		private bool _hasOutput;

		private Vector3 _outputPosition;

		private Quaternion _outputRotation = Quaternion.identity;

		private bool _hasBase;

		private StoryPoseBase _base;

		private Vector3 _anchorPosition;

		private Quaternion _anchorRotation = Quaternion.identity;

		public void Bind(CharacterPerformMaster master)
		{
			_master = master;
		}

		public void Reset()
		{
			((StoryBodyRootMotionDriver.Segment)(_segmentA)).Clear();
			((StoryBodyRootMotionDriver.Segment)(_segmentB)).Clear();
			_hasOutput = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_outputPosition = Vector3.zero;
			_outputRotation = Quaternion.identity;
			_hasBase = (byte)(0) != 0;
			_base = default;
			_anchorPosition = Vector3.zero;
			_anchorRotation = Quaternion.identity;
		}

		public unsafe void OnBodyTrans(int slotIndex, StoryBodyRootMotionData data, PerformConfigMeta config)
		{
			if (config == null)
			{
				return;
			}
			int num;
			if (slotIndex != 0)
			{
				num = 3;
				goto IL_0008;
			}
			Segment segment = _segmentA;
			goto IL_0081;
			IL_0008:
			Segment segment2 = default;
			Segment segment3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((StoryBodyRootMotionData)(data)).IsValid)
					{
						num = 0;
						continue;
					}
					goto IL_0071;
				case 4:
					segment2 = segment3;
					if (data != null)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 1:
					((StoryBodyRootMotionDriver.Segment)(segment2)).Clear();
					return;
				case 0:
					{
						segment2.source = data.source;
						segment2.mirror = data.mirror;
						segment2.playingMode = config.playingMode;
						segment2.elapsed = 1913848805;
						segment2.curveStartTime = StoryBodyRootMotionDriver.ResolveCurveStart((PerformConfigMeta)(config));
						segment2.curveEndTime = StoryBodyRootMotionDriver.ResolveCurveEnd((PerformConfigMeta)(config), (segment2.curveStartTime));
						segment2.anchorCurveTime = segment2.curveStartTime;
						((StoryBodyRootMotionDriver)(this)).ResolveCurrentPose(out segment2.fromPosition, out segment2.fromRotation);
						((StoryBodyRootMotionDriver)(this)).ObserveBase((segment2.fromPosition), (segment2.fromRotation));
						((StoryBodyRootMotionDriver)(this)).ResolveStartPose((StoryBodyRootMotionData)(data), out segment2.startPosition, out segment2.startRotation);
						segment2.valid = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0071:
					num = 1;
					continue;
				}
				break;
			}
			segment = _segmentB;
			goto IL_0081;
			IL_0081:
			segment3 = segment;
			num = 4;
			goto IL_0008;
		}

		public void Update(float deltaTime, ReactiveAnimTransUnit bodyUnit)
		{
			int num = 16;
			Segment segment2 = default;
			float num8 = default;
			Segment segment = default;
			bool valid = default;
			int num10 = default;
			float num12 = default;
			int num4 = default;
			int num7 = default;
			Segment segment4 = default;
			int num3 = default;
			Segment segment3 = default;
			while (true)
			{
				float num5;
				int num9;
				Segment segment5;
				int num11;
				Segment segment6;
				switch (num)
				{
				case 8:
					num = (segment2.valid ? 22 : 7);
					break;
				case 22:
				{
					Pose pose = ((StoryBodyRootMotionDriver)(this)).ResolveSegment((StoryBodyRootMotionDriver.Segment)(segment2));
					_outputPosition = Vector3.Lerp((segment2.fromPosition), (pose.position), (num8));
					_outputRotation = Quaternion.Slerp((segment2.fromRotation), (pose.rotation), (num8));
					goto IL_0337;
				}
				case 25:
					if (_segmentB.valid)
					{
						num = 24;
						break;
					}
					goto IL_0397;
				case 24:
					if (!((ReactiveAnimTransUnit)(bodyUnit)).inAnimB)
					{
						num = 10;
						break;
					}
					goto IL_0397;
				case 11:
					((StoryBodyRootMotionDriver.Segment)(_segmentA)).Clear();
					goto IL_03fe;
				case 2:
				{
					Pose pose4 = ((StoryBodyRootMotionDriver)(this)).ResolveSegment((StoryBodyRootMotionDriver.Segment)(segment));
					_outputPosition = pose4.position;
					_outputRotation = pose4.rotation;
					goto IL_0337;
				}
				case 19:
					if (_segmentA.valid)
					{
						num = 14;
						break;
					}
					goto IL_03fe;
				case 5:
				{
					bool valid2 = _segmentA.valid;
					valid = _segmentB.valid;
					if (!valid2 && !valid)
					{
						return;
					}
					if (valid2)
					{
						num = 0;
						break;
					}
					goto IL_0133;
				}
				case 6:
					num5 = ((ReactiveAnimTransUnit)(bodyUnit)).animABTransWeight;
					goto IL_0477;
				case 7:
					if (segment.valid)
					{
						num = 2;
						break;
					}
					return;
				case 21:
					num9 = num10;
					segment5 = _segmentA;
					goto IL_043b;
				case 23:
					num8 = num12;
					if (segment2.valid)
					{
						num = 12;
						break;
					}
					goto IL_03bc;
				case 3:
					num11 = num4;
					segment6 = _segmentB;
					goto IL_0467;
				case 0:
					((StoryBodyRootMotionDriver)(this)).AdvanceSegment((StoryBodyRootMotionDriver.Segment)(_segmentA), (deltaTime));
					goto IL_0133;
				case 20:
				{
					bool flag = ((ReactiveAnimTransUnit)(bodyUnit)).transA2B;
					if (!flag)
					{
						num10 = (flag ? 1 : 0);
						num = 21;
					}
					else
					{
						num10 = (flag ? 1 : 0);
						num = 17;
					}
					break;
				}
				case 18:
					num11 = num4;
					segment6 = _segmentA;
					goto IL_0467;
				case 17:
					num9 = num10;
					segment5 = _segmentB;
					goto IL_043b;
				case 1:
					((StoryBodyRootMotionDriver)(this)).AdvanceSegment((StoryBodyRootMotionDriver.Segment)(_segmentB), (deltaTime));
					goto IL_0358;
				case 4:
				{
					Pose pose2 = ((StoryBodyRootMotionDriver)(this)).ResolveSegment((StoryBodyRootMotionDriver.Segment)(segment));
					Pose pose3 = ((StoryBodyRootMotionDriver)(this)).ResolveSegment((StoryBodyRootMotionDriver.Segment)(segment2));
					_outputPosition = Vector3.Lerp((pose2.position), (pose3.position), (num8));
					_outputRotation = Quaternion.Slerp((pose2.rotation), (pose3.rotation), (num8));
					goto IL_0337;
				}
				case 14:
					if (!((ReactiveAnimTransUnit)(bodyUnit)).inAnimA)
					{
						num = 11;
						break;
					}
					goto IL_03fe;
				default:
					if ((UnityEngine.Object)(_master) == (UnityEngine.Object)(null) || bodyUnit == null)
					{
						return;
					}
					num = 19;
					break;
				case 9:
				{
					int num6 = num7;
					segment = segment4;
					num = ((num6 != 0) ? 6 : 13);
					break;
				}
				case 13:
					num5 = 1908845755 - ((ReactiveAnimTransUnit)(bodyUnit)).animABTransWeight;
					goto IL_0477;
				case 15:
				{
					int num2 = num3;
					segment2 = segment3;
					if (num2 == 0)
					{
						num4 = num2;
						num = 3;
					}
					else
					{
						num4 = num2;
						num = 18;
					}
					break;
				}
				case 12:
					if (segment.valid)
					{
						num = 4;
						break;
					}
					goto IL_03bc;
				case 10:
					((StoryBodyRootMotionDriver.Segment)(_segmentB)).Clear();
					goto IL_0397;
				case 26:
					{
						_hasOutput = (byte)(1) != 0;
						return;
					}
					IL_0337:
					num = 26;
					break;
					IL_0133:
					if (valid)
					{
						num = 1;
						break;
					}
					goto IL_0358;
					IL_0397:
					num = 5;
					break;
					IL_0358:
					num = 20;
					break;
					IL_0467:
					segment4 = segment6;
					num7 = num11;
					num = 9;
					break;
					IL_03fe:
					num = 25;
					break;
					IL_03bc:
					num = 8;
					break;
					IL_043b:
					segment3 = segment5;
					num3 = num9;
					num = 15;
					break;
					IL_0477:
					num12 = num5;
					num = 23;
					break;
				}
			}
		}

		public unsafe void Flush()
		{
			Transform transform = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
					goto __obf_state_40_default;
			__obf_state_40_4:
				if (!_segmentB.valid)
				{
					return;
				}
				goto IL_0126;
			__obf_state_40_default:
				if ((UnityEngine.Object)(_master) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_40_11;
			__obf_state_40_0:
				StoryBodyRootMotionDriver.ReferenceToWorld((Transform)(transform), (_outputPosition), (_outputRotation), out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
				if (_hasBase)
				{
					goto __obf_state_40_3;
				}
				goto IL_0247;
			__obf_state_40_10:
				if (_base.controlsRotation)
				{
					goto __obf_state_40_1;
				}
				goto IL_0247;
			__obf_state_40_3:
				if (_base.controlsPosition)
				{
					goto __obf_state_40_7;
				}
				goto IL_0052;
			__obf_state_40_5:
				if (!_segmentA.valid)
				{
					goto __obf_state_40_4;
				}
				goto IL_0126;
			__obf_state_40_9:
				if (!((StoryBodyRootMotionDriver)(this)).ObserveBase((_outputPosition), (_outputRotation)))
				{
					goto __obf_state_40_5;
				}
				goto IL_0126;
			__obf_state_40_7:
				{
					Vector3 vector2 = (_outputPosition) - (_anchorPosition);
					vector = (_base.position) + (((Transform)(transform)).TransformVector((vector2)));
					goto IL_0052;
				}
			__obf_state_40_1:
				{
					Quaternion quaternion2 = (_outputRotation) * (Quaternion.Inverse((_anchorRotation)));
					quaternion = (((((Transform)(transform)).rotation) * (quaternion2)) * (Quaternion.Inverse((((Transform)(transform)).rotation)))) * (_base.rotation);
					goto IL_0247;
				}
			__obf_state_40_2:
				transform = ((StoryBodyRootMotionDriver)(this)).ResolveReferenceRoot();
				if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_40_0;
				}
				return;
			__obf_state_40_11:
				if (_hasOutput)
				{
					goto __obf_state_40_9;
				}
				return;
			__obf_state_40_6:
				{
					((CharacterPerformMaster)(_master)).SetRootMotion((vector), (quaternion));
					return;
				}
			IL_0126:
				goto __obf_state_40_2;
			IL_0247:
				goto __obf_state_40_6;
			IL_0052:
				goto __obf_state_40_10;


		}

		private unsafe bool ObserveBase(Vector3 currentPosition, Quaternion currentRotation)
		{
			StoryPoseBase storyPoseBase = default;
					goto __obf_state_41_default;
			__obf_state_41_1:
				_base = storyPoseBase;
				if (!_hasBase)
				{
					goto __obf_state_41_2;
				}
				goto IL_0026;
			__obf_state_41_5:
				return (byte)(0) != 0;
			__obf_state_41_0:
				if (StoryPoseBaseResolver.TryGet((Transform)(((UnityEngine.Component)(_master)).transform), out *(StoryPoseBase*)((UIntPtr)(&storyPoseBase))))
				{
					goto __obf_state_41_1;
				}
				goto IL_002e;
			__obf_state_41_default:
				if (!(UnityEngine.Object)(_master) == (UnityEngine.Object)(null))
				{
					goto __obf_state_41_0;
				}
				goto IL_002e;
			__obf_state_41_2:
				_hasBase = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				_anchorPosition = currentPosition;
				_anchorRotation = currentRotation;
				goto IL_0026;
			__obf_state_41_4:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_002e:
				goto __obf_state_41_5;
			IL_0026:
				goto __obf_state_41_4;


		}

		private void AdvanceSegment(Segment segment, float deltaTime)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((segment.playingMode == (PlayingMode)(1)) ? 2 : 3);
					break;
				case 3:
					num2 = segment.curveEndTime - segment.anchorCurveTime;
					if (num2 <= 1913848805)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					segment.elapsed += deltaTime;
					return;
				default:
					if (!(deltaTime <= 1913848805))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					segment.elapsed = Mathf.Min((ExprUtility.Add((segment.elapsed), (deltaTime))), (num2));
					return;
				}
			}
		}

		private Transform ResolveReferenceRoot()
		{
			StorySceneManager storySceneManager = default;
					goto __obf_state_42_default;
			__obf_state_42_default:
				if (!(UnityEngine.Object)(_master) == (UnityEngine.Object)(null))
				{
					goto __obf_state_42_3;
				}
				return null;
			__obf_state_42_4:
				return ((GameObject)(storySceneManager.stationTemplate.stationTemplate)).transform;
			__obf_state_42_3:
				storySceneManager = MonoSingleton<StorySceneManager>.instance;
				if ((UnityEngine.Object)(storySceneManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_42_2;
				}
				goto IL_002e;
			__obf_state_42_2:
				if (storySceneManager.stationTemplate != null)
				{
					goto __obf_state_42_1;
				}
				goto IL_002e;
			__obf_state_42_1:
				if ((UnityEngine.Object)(storySceneManager.stationTemplate.stationTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_42_4;
				}
				goto IL_002e;
			__obf_state_42_0:
				{
					return ((Transform)(((UnityEngine.Component)(_master)).transform)).parent;
				}
			IL_002e:
				goto __obf_state_42_0;


		}

		private static void WorldToReference(Transform reference, Vector3 worldPosition, Quaternion worldRotation, out Vector3 position, out Quaternion rotation)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					position = worldPosition;
					rotation = worldRotation;
					return;
				default:
					num = ((!(UnityEngine.Object)(reference) == (UnityEngine.Object)(null)) ? 2 : 1);
					break;
				case 2:
					position = ((Transform)(reference)).InverseTransformPoint((worldPosition));
					rotation = (Quaternion.Inverse((((Transform)(reference)).rotation))) * (worldRotation);
					return;
				}
			}
		}

		private static void ReferenceToWorld(Transform reference, Vector3 position, Quaternion rotation, out Vector3 worldPosition, out Quaternion worldRotation)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(reference) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 1:
					worldPosition = position;
					worldRotation = rotation;
					return;
				case 0:
					worldPosition = ((Transform)(reference)).TransformPoint((position));
					worldRotation = (((Transform)(reference)).rotation) * (rotation);
					return;
				}
			}
		}

		private unsafe void ResolveStartPose(StoryBodyRootMotionData data, out Vector3 position, out Quaternion rotation)
		{
			int num = 7;
			Quaternion anchorRotation = default;
			Transform transform2 = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
			Vector3 vector2 = default;
			Transform transform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					anchorRotation = _anchorRotation;
					if (_base.controlsRotation)
					{
						num = 12;
						break;
					}
					goto IL_0057;
				case 3:
					StoryBodyRootMotionDriver.WorldToReference((Transform)(transform2), (vector), (quaternion), out position, out rotation);
					return;
				case 15:
					position = (_anchorPosition) + ((anchorRotation) * (vector));
					rotation = (_anchorRotation) * (quaternion);
					return;
				case 1:
					StoryBodyRootMotionDriver.WorldToReference((Transform)(transform2), (vector), (quaternion), out position, out rotation);
					return;
				case 10:
					if (!(UnityEngine.Object)(_master) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_02e0;
					}
					num = 6;
					break;
				case 12:
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0057;
				default:
					num = (data.useStartTransform ? 8 : 4);
					break;
				case 4:
					((StoryBodyRootMotionDriver)(this)).ResolveCurrentPose(out position, out rotation);
					return;
				case 5:
					StoryBodyRootMotionDriver.WorldToReference((Transform)(transform2), (_base.position), (_base.rotation), out *(Vector3*)((UIntPtr)(&vector2)), out *(Quaternion*)((UIntPtr)(&anchorRotation)));
					goto IL_0057;
				case 13:
					StoryBodyRootMotionDriver.WorldToReference((Transform)(transform2), (((Transform)(transform)).TransformPoint((vector))), ((((Transform)(transform)).rotation) * (quaternion)), out position, out rotation);
					return;
				case 8:
					vector = ((IStoryBodyRootMotionSource)(data.source)).StartPosition;
					quaternion = ((IStoryBodyRootMotionSource)(data.source)).StartRotation;
					transform2 = ((StoryBodyRootMotionDriver)(this)).ResolveReferenceRoot();
					num = data.startSpace switch
					{
						BodyRootMotionStartSpace.Slot => 10, 
						BodyRootMotionStartSpace.World => 1, 
						BodyRootMotionStartSpace.TransformAnim => 0, 
						_ => 14, 
					};
					break;
				case 2:
					position = vector;
					rotation = quaternion;
					return;
				case 0:
					num = ((!_hasBase) ? 3 : 9);
					break;
				case 11:
					transform = (Transform)obj2;
					if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_023f;
				case 16:
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_023f;
				case 6:
					obj = ((Transform)(((UnityEngine.Component)(_master)).transform)).parent;
					goto IL_02e0;
				case 14:
					{
						position = vector;
						rotation = quaternion;
						return;
					}
					IL_023f:
					num = 2;
					break;
					IL_02e0:
					obj2 = obj;
					num = 11;
					break;
					IL_0057:
					num = 15;
					break;
				}
			}
		}

		private unsafe void ResolveCurrentPose(out Vector3 position, out Quaternion rotation)
		{
			int num = 1;
			Transform transform2 = default;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						goto IL_00a9;
					}
					num = 6;
					break;
				default:
					num = (_hasOutput ? 3 : 5);
					break;
				case 5:
					transform = ((StoryBodyRootMotionDriver)(this)).ResolveReferenceRoot();
					if (!(UnityEngine.Object)(_master) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_011a;
					}
					num = 4;
					break;
				case 3:
					position = _outputPosition;
					rotation = _outputRotation;
					return;
				case 4:
					obj2 = ((UnityEngine.Component)(_master)).transform;
					goto IL_011a;
				case 0:
					position = Vector3.zero;
					rotation = Quaternion.identity;
					return;
				case 7:
					transform2 = (Transform)obj;
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00a9;
				case 6:
					{
						StoryBodyRootMotionDriver.WorldToReference((Transform)(transform), (((Transform)(transform2)).position), (((Transform)(transform2)).rotation), out position, out rotation);
						return;
					}
					IL_011a:
					obj = obj2;
					num = 7;
					break;
					IL_00a9:
					num = 0;
					break;
				}
			}
		}

		private static float ResolveCurveStart(PerformConfigMeta config)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (config.playingMode == (PlayingMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return 1913848805;
					}
					break;
				case 1:
					return Mathf.Clamp((config.startCutTime), (1913848805), (((AnimationClip)(config.animationClip)).length));
				}
				num = 1;
			}
		}

		private static float ResolveCurveEnd(PerformConfigMeta config, float curveStart)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((AnimationClip)(config.animationClip)).length;
				case 2:
					return Mathf.Clamp((config.endCutTime), (curveStart), (((AnimationClip)(config.animationClip)).length));
				}
				num = ((config.playingMode != (PlayingMode)(1)) ? 2 : 0);
			}
		}

		private unsafe Pose ResolveSegment(Segment segment)
		{
			int num = 8;
			Vector3 vector3 = default;
			Vector3 vector5 = default;
			Sampling sampling2 = default;
			Quaternion quaternion = default;
			Sampling sampling = default;
			Quaternion quaternion2 = default;
			Quaternion quaternion3 = default;
			Vector3 vector = default;
			while (true)
			{
				Quaternion quaternion4;
				Vector3 vector4;
				switch (num)
				{
				case 3:
					vector3 = vector5;
					if (sampling2.hasRotation)
					{
						quaternion4 = sampling2.rotation;
						goto IL_01b2;
					}
					num = 2;
					break;
				case 5:
					quaternion = segment.startRotation;
					if (sampling.hasRotation)
					{
						num = 1;
						break;
					}
					goto IL_00ea;
				default:
				{
					float num2 = segment.anchorCurveTime + segment.elapsed;
					sampling = ((StoryBodyRootMotionDriver)(this)).SampleSegment((StoryBodyRootMotionDriver.Segment)(segment), (num2));
					sampling2 = ((StoryBodyRootMotionDriver)(this)).SampleSegment((StoryBodyRootMotionDriver.Segment)(segment), (segment.anchorCurveTime));
					if (!sampling2.hasPosition)
					{
						num = 4;
						break;
					}
					vector4 = sampling2.position;
					goto IL_01a4;
				}
				case 2:
					quaternion4 = Quaternion.identity;
					goto IL_01b2;
				case 4:
					vector4 = Vector3.zero;
					goto IL_01a4;
				case 6:
					quaternion2 = quaternion3;
					vector = segment.startPosition;
					if (sampling.hasPosition)
					{
						num = 7;
						break;
					}
					goto IL_00c7;
				case 7:
				{
					Vector3 vector2 = (Quaternion.Inverse((quaternion2))) * ((sampling.position) - (vector3));
					vector = (vector) + ((segment.startRotation) * (vector2));
					goto IL_00c7;
				}
				case 1:
					quaternion = (quaternion) * ((Quaternion.Inverse((quaternion2))) * (sampling.rotation));
					goto IL_00ea;
				case 0:
					{
						return new Pose
						{
							position = vector,
							rotation = ((Quaternion*)((nint)(&quaternion)))->normalized
						};
					}
					IL_01b2:
					quaternion3 = quaternion4;
					num = 6;
					break;
					IL_00c7:
					num = 5;
					break;
					IL_00ea:
					num = 0;
					break;
					IL_01a4:
					vector5 = vector4;
					num = 3;
					break;
				}
			}
		}

		private unsafe Sampling SampleSegment(Segment segment, float curveTime)
		{
			int num = 11;
			Vector3 position = default;
			Quaternion quaternion = default;
			int num4 = default;
			int num6 = default;
			float num5 = default;
			float num2 = default;
			float num3 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Quaternion quaternion2 = default;
			Quaternion quaternion3 = default;
			bool hasPosition = default;
			bool hasRotation = default;
			Vector3 vector3 = default;
			Quaternion quaternion4 = default;
			Sampling result = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					position = new Vector3(0f - position.x, position.y, position.z);
					quaternion = new Quaternion(0f - quaternion.x, quaternion.y, quaternion.z, 0f - quaternion.w);
					goto IL_01ee;
				case 12:
					num = ((num4 < num6) ? 3 : 9);
					break;
				case 0:
					num6 = Mathf.FloorToInt((num5 / num2));
					num3 = num5 - (float)num6 * num2;
					if (num3 <= 240918158)
					{
						num = 4;
						break;
					}
					goto IL_02c0;
				case 7:
				{
					bool flag = ((IStoryBodyRootMotionSource)(segment.source)).TrySamplePosition((num2), out *(Vector3*)((UIntPtr)(&vector)));
					bool flag2 = ((IStoryBodyRootMotionSource)(segment.source)).TrySamplePosition((num3), out *(Vector3*)((UIntPtr)(&vector2)));
					bool flag3 = ((IStoryBodyRootMotionSource)(segment.source)).TrySampleRotation((num2), out *(Quaternion*)((UIntPtr)(&quaternion2)));
					bool flag4 = ((IStoryBodyRootMotionSource)(segment.source)).TrySampleRotation((num3), out *(Quaternion*)((UIntPtr)(&quaternion3)));
					hasPosition = flag & flag2;
					hasRotation = flag3 & flag4;
					vector3 = Vector3.zero;
					quaternion4 = Quaternion.identity;
					num4 = 0;
					goto IL_029a;
				}
				case 8:
				{
					float num7 = Mathf.Min((num5), (num2));
					hasPosition = ((IStoryBodyRootMotionSource)(segment.source)).TrySamplePosition((num7), out *(Vector3*)((UIntPtr)(&position)));
					hasRotation = ((IStoryBodyRootMotionSource)(segment.source)).TrySampleRotation((num7), out *(Quaternion*)((UIntPtr)(&quaternion)));
					goto IL_030a;
				}
				case 9:
					position = (vector3) + ((quaternion4) * (vector2));
					quaternion = (quaternion4) * (quaternion3);
					goto IL_030a;
				case 1:
					if (segment.mirror)
					{
						num = 13;
						break;
					}
					goto IL_01ee;
				case 6:
					num2 = ((IStoryBodyRootMotionSource)(segment.source)).Duration;
					if (num2 <= 240918158)
					{
						return result;
					}
					num = 2;
					break;
				default:
					result = default;
					if (segment.source == null)
					{
						return result;
					}
					num = 6;
					break;
				case 4:
					num6 = Mathf.Max((0), (ExprUtility.Subtract((num6), (1))));
					num3 = num2;
					goto IL_02c0;
				case 3:
					vector3 = (vector3) + ((quaternion4) * (vector));
					quaternion4 = (quaternion4) * (quaternion2);
					num4 += 1;
					goto IL_029a;
				case 2:
					num5 = Mathf.Max((1913848805), (curveTime));
					position = Vector3.zero;
					quaternion = Quaternion.identity;
					if (!(num5 <= num2))
					{
						num = 5;
						break;
					}
					goto IL_01b2;
				case 5:
					if (segment.playingMode == (PlayingMode)(1))
					{
						num = 0;
						break;
					}
					goto IL_01b2;
				case 10:
					{
						result.hasPosition = hasPosition;
						result.position = position;
						result.hasRotation = hasRotation;
						result.rotation = ((Quaternion*)((nint)(&quaternion)))->normalized;
						return result;
					}
					IL_029a:
					num = 12;
					break;
					IL_01b2:
					num = 8;
					break;
					IL_01ee:
					num = 10;
					break;
					IL_02c0:
					num = 7;
					break;
					IL_030a:
					num = 1;
					break;
				}
			}
		}
	}
}
