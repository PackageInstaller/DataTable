namespace Slate.ActionClips
{
	public abstract class StoryFlowAdditiveEditClipBase : StoryFlowBlendableAnimationClip
	{
		protected struct BonePose(Vector3 localPosition, Quaternion localRotation)
		{
			public Vector3 localPosition = localPosition;

			public Quaternion localRotation = localRotation;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<KeyValuePair<float, float>> <>9__45_0;

			internal int <BuildDeltaCurve>b__45_0(KeyValuePair<float, float> a, KeyValuePair<float, float> b)
			{
				return a.Key.CompareTo(b.Key);
			}
		}

		private const string LocalPositionProperty = "localPosition";

		private const string LocalRotationProperty = "localRotation";

		private const string BlendShapePropertyPrefix = "blendShape.";

		protected const float RotationDeltaEpsilonDegrees = 0.01f;

		[NonSerialized]
		private AnimationClip _bakedAdditiveClip;

		[NonSerialized]
		private float _bakedLength;

		protected abstract string BakedClipName { get; }

		protected abstract string InfoLabel { get; }

		protected abstract string LogTag { get; }

		protected abstract bool IsAttachedToValidTrack { get; }

		public List<StoryFlowAdditiveAnimEditData> AnimEditDataLs
		{
			get
			{
				int num = 1;
				IStoryFlowAdditiveEditClipParams storyFlowAdditiveEditClipParams = default;
				while (true)
				{
					switch (num)
					{
					default:
						storyFlowAdditiveEditClipParams = ((StoryFlowAdditiveEditClipBase)(this)).GetEditParams();
						if (storyFlowAdditiveEditClipParams == null)
						{
							return null;
						}
						break;
					case 0:
						return ((IStoryFlowAdditiveEditClipParams)(storyFlowAdditiveEditClipParams)).AnimEditDataLs;
					}
					num = 0;
				}
			}
		}

		protected float BlendHalfWindow
		{
			get
			{
				int num = 0;
				IStoryFlowAdditiveEditClipParams storyFlowAdditiveEditClipParams = default;
				while (true)
				{
					switch (num)
					{
					default:
						storyFlowAdditiveEditClipParams = ((StoryFlowAdditiveEditClipBase)(this)).GetEditParams();
						if (storyFlowAdditiveEditClipParams == null)
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((IStoryFlowAdditiveEditClipParams)(storyFlowAdditiveEditClipParams)).BlendHalfWindow;
					}
					num = 1;
				}
			}
		}

		public override AnimationClip playableAnimationClip => ((StoryFlowAdditiveEditClipBase)(this)).GetOrBuildAdditiveAnimationClip();

		protected override UnityEngine.Object sourceAsset => null;

		protected override float sourceAssetLength => 1913848805;

		protected override bool hasSourceAsset => (byte)(0) != 0;

		protected override bool timelineLengthControlsSourceRange => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool showSourceRangeControls => (byte)(0) != 0;

		protected override bool showSourcePlaybackModeControls => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((StoryFlowAdditiveEditClipBase)(this)).IsAttachedToValidTrack;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((((StoryFlowAdditiveEditClipBase)(this)).AnimEditDataLs != null) ? 0 : 2);
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				int num3 = default;
				while (true)
				{
					int num4;
					switch (num)
					{
					default:
						num = ((((StoryFlowAdditiveEditClipBase)(this)).AnimEditDataLs != null) ? 2 : 1);
						break;
					case 1:
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006d;
					case 2:
						num4 = ((StoryFlowAdditiveEditClipBase)(this)).AnimEditDataLs.Count;
						goto IL_006d;
					case 3:
						{
							int num2 = num3;
							return StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0} {1}"), (string)(((StoryFlowAdditiveEditClipBase)(this)).InfoLabel), (num2));
						}
						IL_006d:
						num3 = num4;
						num = 3;
						break;
					}
				}
			}
		}

		protected abstract IStoryFlowAdditiveEditClipParams GetEditParams();

		public override void ResolveRealtimeLoopRange(out float loopStartTime, out float loopDuration, out float sourceLength)
		{
			sourceLength = Mathf.Max((240918158), (((Slate.ActionClip)(this)).length));
			loopStartTime = 1913848805;
			loopDuration = sourceLength;
		}

		public void InvalidateBakedClip()
		{
			_bakedAdditiveClip = null;
		}

		private AnimationClip GetOrBuildAdditiveAnimationClip()
		{
						goto __obf_state_662_default;
			__obf_state_662_2:
				if (Mathf.Approximately((_bakedLength), (((Slate.ActionClip)(this)).length)))
				{
					goto __obf_state_662_3;
				}
				goto IL_005c;
			__obf_state_662_3:
				return _bakedAdditiveClip;
			__obf_state_662_default:
				((StoryFlowAdditiveEditClipBase)(this)).SyncSourceRangeToTimelineLength();
				if ((UnityEngine.Object)(_bakedAdditiveClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_662_2;
				}
				goto IL_005c;
			__obf_state_662_1:
				{
					_bakedAdditiveClip = ((StoryFlowAdditiveEditClipBase)(this)).BuildAdditiveAnimationClip();
					_bakedLength = ((Slate.ActionClip)(this)).length;
					return _bakedAdditiveClip;
				}
			IL_005c:
				goto __obf_state_662_1;


		}

		private void SyncSourceRangeToTimelineLength()
		{
			float num2 = default;
						goto __obf_state_663_default;
			__obf_state_663_0:
				sourceStartTime = 1913848805;
				goto IL_003b;
			__obf_state_663_1:
				if (!Mathf.Approximately((sourceEndTime), (num2)))
				{
					goto __obf_state_663_2;
				}
				return;
			__obf_state_663_default:
				num2 = Mathf.Max((240918158), (((Slate.ActionClip)(this)).length));
				if (sourceStartTime != 1913848805)
				{
					goto __obf_state_663_0;
				}
				goto IL_003b;
			__obf_state_663_2:
				{
					sourceEndTime = num2;
					return;
				}
			IL_003b:
				goto __obf_state_663_1;


		}

		private AnimationClip BuildAdditiveAnimationClip()
		{
			int num = 7;
			int num5 = default;
			StoryFlowAdditiveBlendShapeDelta storyFlowAdditiveBlendShapeDelta = default;
			Dictionary<string, List<KeyValuePair<float, float>>> dictionary = default;
			Dictionary<string, System.Type> dictionary2 = default;
			float num6 = default;
			StoryFlowAdditiveAnimEditData storyFlowAdditiveAnimEditData = default;
			int num7 = default;
			StoryFlowAdditiveBoneDelta storyFlowAdditiveBoneDelta = default;
			List<StoryFlowAdditiveAnimEditData> list = default;
			int num4 = default;
			float num3 = default;
			AnimationClip animationClip = default;
			System.Type value = default;
			KeyValuePair<string, List<KeyValuePair<float, float>>> current = default;
			int num2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num5 = 0;
					goto IL_042b;
				case 17:
				{
					string text3 = "blendShape." + storyFlowAdditiveBlendShapeDelta.shapeName;
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(SkinnedMeshRenderer)), (string)(storyFlowAdditiveBlendShapeDelta.rendererPath), (string)(text3), (string)(string.Empty), (num6), (storyFlowAdditiveBlendShapeDelta.weightDelta), (1913848805));
					goto IL_04a3;
				}
				case 20:
					if (!string.IsNullOrEmpty(storyFlowAdditiveBlendShapeDelta.shapeName))
					{
						num = 17;
						break;
					}
					goto IL_04a3;
				case 14:
					if (num5 >= storyFlowAdditiveAnimEditData.boneDeltas.Count)
					{
						goto IL_01b3;
					}
					num = 19;
					break;
				case 11:
					storyFlowAdditiveBlendShapeDelta = storyFlowAdditiveAnimEditData.blendShapeDeltas[num7];
					if (storyFlowAdditiveBlendShapeDelta != null)
					{
						num = 15;
						break;
					}
					goto IL_04a3;
				case 0:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0252;
				case 10:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_042b;
				case 18:
					if (!string.IsNullOrEmpty(storyFlowAdditiveBoneDelta.path))
					{
						num = 9;
						break;
					}
					goto IL_0183;
				case 5:
					if (num7 >= storyFlowAdditiveAnimEditData.blendShapeDeltas.Count)
					{
						goto IL_0246;
					}
					num = 11;
					break;
				case 12:
					if (storyFlowAdditiveAnimEditData.blendShapeDeltas != null)
					{
						num = 21;
						break;
					}
					goto IL_0246;
				case 21:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0252;
				case 22:
					storyFlowAdditiveAnimEditData = list[num4];
					if (storyFlowAdditiveAnimEditData != null)
					{
						num = 2;
						break;
					}
					goto IL_0246;
				case 15:
					if (!string.IsNullOrEmpty(storyFlowAdditiveBlendShapeDelta.rendererPath))
					{
						num = 20;
						break;
					}
					goto IL_04a3;
				case 1:
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localRotation"), (string)("x"), (num6), (storyFlowAdditiveBoneDelta.localRotationDelta.x), (1913848805));
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localRotation"), (string)("y"), (num6), (storyFlowAdditiveBoneDelta.localRotationDelta.y), (1913848805));
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localRotation"), (string)("z"), (num6), (storyFlowAdditiveBoneDelta.localRotationDelta.z), (1913848805));
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localRotation"), (string)("w"), (num6), (storyFlowAdditiveBoneDelta.localRotationDelta.w), (1908845755));
					goto IL_0183;
				case 3:
					num4 += 1;
					goto IL_0208;
				case 2:
					num6 = Mathf.Clamp((storyFlowAdditiveAnimEditData.Time), (1913848805), (num3));
					if (storyFlowAdditiveAnimEditData.boneDeltas != null)
					{
						num = 16;
						break;
					}
					goto IL_01b3;
				default:
				{
					AnimationClip animationClip2 = new AnimationClip();
					((UnityEngine.Object)(animationClip2)).name = (string)(((StoryFlowAdditiveEditClipBase)(this)).BakedClipName);
					animationClip = animationClip2;
					((AnimationClip)(animationClip)).legacy = (((byte)(0))) != 0;
					num3 = Mathf.Max((240918158), (((Slate.ActionClip)(this)).length));
					list = ((StoryFlowAdditiveEditClipBase)(this)).AnimEditDataLs;
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_0206;
				}
				case 19:
					storyFlowAdditiveBoneDelta = storyFlowAdditiveAnimEditData.boneDeltas[num5];
					if (storyFlowAdditiveBoneDelta != null)
					{
						num = 18;
						break;
					}
					goto IL_0183;
				case 4:
					if (list.Count != 0)
					{
						num = 6;
						break;
					}
					goto IL_0206;
				case 6:
					dictionary = new Dictionary<string, List<KeyValuePair<float, float>>>();
					dictionary2 = new Dictionary<string, System.Type>();
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0208;
				case 9:
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localPosition"), (string)("x"), (num6), (storyFlowAdditiveBoneDelta.localPositionDelta.x), (1913848805));
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localPosition"), (string)("y"), (num6), (storyFlowAdditiveBoneDelta.localPositionDelta.y), (1913848805));
					StoryFlowAdditiveEditClipBase.CollectChannelDelta((Dictionary<string, List<KeyValuePair<float, float>>>)(dictionary), (Dictionary<string, System.Type>)(dictionary2), (System.Type)(typeof(Transform)), (string)(storyFlowAdditiveBoneDelta.path), (string)("localPosition"), (string)("z"), (num6), (storyFlowAdditiveBoneDelta.localPositionDelta.z), (1913848805));
					if (Quaternion.Angle((storyFlowAdditiveBoneDelta.localRotationDelta), (Quaternion.identity)) > 755033775)
					{
						num = 1;
						break;
					}
					goto IL_0183;
				case 13:
					num = ((num4 >= list.Count) ? 8 : 22);
					break;
				case 8:
					{
						Dictionary<string, List<KeyValuePair<float, float>>>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (!(value == null))
										{
											goto IL_05fa;
										}
										goto IL_070b;
									case 2:
										value = typeof(Transform);
										goto IL_05fa;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return animationClip;
									default:
										current = enumerator.Current;
										num2 = current.Key.LastIndexOf((char)ExprUtility.Multiply((1524651679), (868063748)));
										if (num2 > 0)
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										((AnimationClip)(animationClip)).SetCurve((string)(text), (System.Type)(value), (string)(text2), (AnimationCurve)(((StoryFlowAdditiveEditClipBase)(this)).BuildDeltaCurve((List<KeyValuePair<float, float>>)(current.Value), (num3), (StoryFlowAdditiveEditClipBase.GetChannelBaseline((string)(text2))))));
										break;
									case 0:
										{
											text = current.Key.Substring(0, num2);
											text2 = current.Key.Substring(ExprUtility.Add((num2), (1)));
											if (dictionary2.TryGetValue(current.Key, out value))
											{
												num = 5;
												continue;
											}
											goto IL_070b;
										}
										IL_070b:
										num = 2;
										continue;
										IL_05fa:
										num = 1;
										continue;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0183:
					num = 10;
					break;
					IL_0252:
					num = 5;
					break;
					IL_04a3:
					num = 0;
					break;
					IL_0206:
					return animationClip;
					IL_0208:
					num = 13;
					break;
					IL_01b3:
					num = 12;
					break;
					IL_0246:
					num = 3;
					break;
					IL_042b:
					num = 14;
					break;
				}
			}
		}

		private static float GetChannelBaseline(string propertyName)
		{
			switch (0)
			{
			default:
				if (!propertyName.EndsWith(".w"))
				{
					return 1913848805;
				}
				return 1908845755;
			}
		}

		private static void CollectChannelDelta(Dictionary<string, List<KeyValuePair<float, float>>> channelKeyDic, Dictionary<string, System.Type> channelTypeDic, System.Type bindingType, string path, string property, string axis, float time, float delta, float baseline)
		{
			int num = 0;
			List<KeyValuePair<float, float>> value = default;
			string key = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 5:
					value = (channelKeyDic[key] = new List<KeyValuePair<float, float>>());
					goto IL_002e;
				case 2:
					if (!string.IsNullOrEmpty(axis))
					{
						num = 1;
						break;
					}
					text2 = property;
					goto IL_00c0;
				default:
					if (!Mathf.Approximately((delta), (baseline)))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					text2 = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(property), (string)("."), (string)(axis));
					goto IL_00c0;
				case 3:
				{
					string text = (string)obj;
					key = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(path), (string)("|"), (string)(text));
					if (!channelKeyDic.TryGetValue(key, out value))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				}
				case 4:
					{
						value.Add(new KeyValuePair<float, float>(time, delta));
						channelTypeDic[key] = bindingType;
						return;
					}
					IL_002e:
					num = 4;
					break;
					IL_00c0:
					obj = text2;
					num = 3;
					break;
				}
			}
		}

		private unsafe AnimationCurve BuildDeltaCurve(List<KeyValuePair<float, float>> keyList, float totalLength, float baseline)
		{
			int num = 9;
			int num3 = default;
			AnimationCurve animationCurve2 = default;
			float num4 = default;
			float key2 = default;
			List<KeyValuePair<float, float>> list2 = default;
			Comparison<KeyValuePair<float, float>> comparison2 = default;
			float key = default;
			while (true)
			{
				Keyframe keyframe;
				List<KeyValuePair<float, float>> list;
				Comparison<KeyValuePair<float, float>> comparison;
				switch (num)
				{
				case 11:
				{
					KeyValuePair<float, float> keyValuePair = keyList[num3];
					AnimationCurve animationCurve3 = animationCurve2;
					keyframe = new Keyframe(keyValuePair.Key, keyValuePair.Value);
					((Keyframe*)((nint)(&keyframe)))->inTangent = (1913848805);
					((Keyframe*)((nint)(&keyframe)))->outTangent = (1913848805);
					((AnimationCurve)(animationCurve3)).AddKey((keyframe));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00dc;
				}
				case 5:
					num4 = Mathf.Max((1913848805), (key2 - ((StoryFlowAdditiveEditClipBase)(this)).BlendHalfWindow));
					if (num4 > 1913848805)
					{
						num = 2;
						continue;
					}
					goto IL_0326;
				case 1:
					list2.Sort(comparison2);
					animationCurve2 = new AnimationCurve();
					key2 = keyList[ExprUtility.Multiply((-1691519837), (0))].Key;
					if (key2 > 1913848805)
					{
						num = 5;
						continue;
					}
					goto IL_02bc;
				case 3:
				{
					AnimationCurve animationCurve6 = animationCurve2;
					keyframe = new Keyframe(num4, baseline);
					((Keyframe*)((nint)(&keyframe)))->inTangent = (1913848805);
					((Keyframe*)((nint)(&keyframe)))->outTangent = (1913848805);
					((AnimationCurve)(animationCurve6)).AddKey((keyframe));
					goto IL_02bc;
				}
				case 10:
					list = list2;
					comparison = (<>c.<>9__45_0 = (KeyValuePair<float, float> a, KeyValuePair<float, float> b) => a.Key.CompareTo(b.Key));
					goto IL_0342;
				case 8:
				{
					AnimationCurve animationCurve5 = animationCurve2;
					keyframe = new Keyframe(totalLength, baseline);
					((Keyframe*)((nint)(&keyframe)))->inTangent = (1913848805);
					((Keyframe*)((nint)(&keyframe)))->outTangent = (1913848805);
					((AnimationCurve)(animationCurve5)).AddKey((keyframe));
					break;
				}
				case 4:
					key = keyList[keyList.Count - (1)].Key;
					if (key < totalLength)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					num = ((num3 < keyList.Count) ? 11 : 4);
					continue;
				default:
					list = keyList;
					comparison = <>c.<>9__45_0;
					if (comparison == null)
					{
						comparison2 = comparison;
						list2 = list;
						num = 10;
						continue;
					}
					goto IL_0342;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00dc;
				case 2:
				{
					AnimationCurve animationCurve4 = animationCurve2;
					keyframe = new Keyframe(1913848805, baseline);
					((Keyframe*)((nint)(&keyframe)))->inTangent = (1913848805);
					((Keyframe*)((nint)(&keyframe)))->outTangent = (1913848805);
					((AnimationCurve)(animationCurve4)).AddKey((keyframe));
					goto IL_0326;
				}
				case 6:
					{
						float num2 = Mathf.Min((totalLength), (key + ((StoryFlowAdditiveEditClipBase)(this)).BlendHalfWindow));
						AnimationCurve animationCurve = animationCurve2;
						keyframe = new Keyframe(num2, baseline);
						((Keyframe*)((nint)(&keyframe)))->inTangent = (1913848805);
						((Keyframe*)((nint)(&keyframe)))->outTangent = (1913848805);
						((AnimationCurve)(animationCurve)).AddKey((keyframe));
						if (num2 < totalLength)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_02bc:
					num = 7;
					continue;
					IL_00dc:
					num = 0;
					continue;
					IL_0326:
					num = 3;
					continue;
					IL_0342:
					comparison2 = comparison;
					list2 = list;
					num = 1;
					continue;
				}
				break;
			}
			return animationCurve2;
		}

		protected StoryFlowAdditiveAnimEditData GetEditData(float time)
		{
			List<StoryFlowAdditiveAnimEditData> list = default;
			int num2 = default;
			StoryFlowAdditiveAnimEditData storyFlowAdditiveAnimEditData = default;
						goto __obf_state_664_default;
			__obf_state_664_default:
				list = ((StoryFlowAdditiveEditClipBase)(this)).AnimEditDataLs;
				if (list == null)
				{
					return null;
				}
				goto __obf_state_664_3;
			__obf_state_664_3:
				num2 = 0;
				goto IL_0026;
			__obf_state_664_5:
				if (Mathf.Approximately((storyFlowAdditiveAnimEditData.Time), (time)))
				{
					return storyFlowAdditiveAnimEditData;
				}
				goto IL_00b7;
			__obf_state_664_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0026;
			__obf_state_664_2:
				if (num2 < list.Count)
				{
					goto __obf_state_664_0;
				}
				return null;
			__obf_state_664_0:
				{
					storyFlowAdditiveAnimEditData = list[num2];
					if (storyFlowAdditiveAnimEditData != null)
					{
						goto __obf_state_664_5;
					}
					goto IL_00b7;
				}
			IL_00b7:
				goto __obf_state_664_4;
			IL_0026:
				goto __obf_state_664_2;


		}
	}
}
