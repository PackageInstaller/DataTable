namespace Spine.Unity
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Animator))]
	[HelpURL("https://esotericsoftware.com/spine-unity-main-components#SkeletonMecanim-Component")]
	public class SkeletonMecanim : SkeletonAnimationBase, IUpgradable
	{
		[Serializable]
		public class MecanimTranslator
		{
			public delegate void OnClipAppliedDelegate(Animation clip, int layerIndex, float weight, float time, float lastTime, bool playsBackward);

			public enum MixMode
			{
				AlwaysMix,
				MixNext,
				Hard,
				Match
			}

			protected struct ClipInfo
			{
				public Animation animation;

				public float weight;

				public float length;

				public bool isLooping;
			}

			protected class ClipInfos
			{
				public bool isInterruptionActive;

				public bool isLastFrameOfInterruption;

				public int clipInfoCount;

				public int nextClipInfoCount;

				public int interruptingClipInfoCount;

				public readonly List<ClipInfo> clipInfos = new List<ClipInfo>();

				public readonly List<ClipInfo> nextClipInfos = new List<ClipInfo>();

				public readonly List<ClipInfo> interruptingClipInfos = new List<ClipInfo>();

				public float[] clipResolvedWeights = new float[0];

				public float[] nextClipResolvedWeights = new float[0];

				public float[] interruptingClipResolvedWeights = new float[0];

				public AnimatorStateInfo stateInfo;

				public AnimatorStateInfo nextStateInfo;

				public AnimatorStateInfo interruptingStateInfo;

				public float interruptingClipTimeAddition;

				public float layerWeight;
			}

			private class AnimationClipEqualityComparer : IEqualityComparer<AnimationClip>
			{
				internal static readonly IEqualityComparer<AnimationClip> Instance = new AnimationClipEqualityComparer();

				public bool Equals(AnimationClip x, AnimationClip y)
				{
					return x.GetInstanceID() == y.GetInstanceID();
				}

				public int GetHashCode(AnimationClip o)
				{
					return o.GetInstanceID();
				}
			}

			private class IntEqualityComparer : IEqualityComparer<int>
			{
				internal static readonly IEqualityComparer<int> Instance = new IntEqualityComparer();

				public bool Equals(int x, int y)
				{
					return x == y;
				}

				public int GetHashCode(int o)
				{
					return o;
				}
			}

			private const float WeightEpsilon = 0.0001f;

			public bool autoReset = true;

			public bool useCustomMixMode = true;

			public MixMode[] layerMixModes = new MixMode[0];

			public bool[] layerIsAdditive = new bool[0];

			[FormerlySerializedAs("layerBlendModes")]
			[SerializeField]
			private int[] layerBlendModesDeprecated = new int[0];

			private readonly Dictionary<int, Animation> animationTable = new Dictionary<int, Animation>(IntEqualityComparer.Instance);

			private readonly Dictionary<AnimationClip, int> clipNameHashCodeTable = new Dictionary<AnimationClip, int>(AnimationClipEqualityComparer.Instance);

			private readonly List<Animation> previousAnimations = new List<Animation>();

			protected ClipInfos[] layerClipInfos = new ClipInfos[0];

			protected int layerCount;

			private Animator animator;

			public Animator Animator => animator;

			public int MecanimLayerCount
			{
				get
				{
					if (!animator)
					{
						return 0;
					}
					if (!animator.isInitialized || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
					{
						return 0;
					}
					return animator.layerCount;
				}
			}

			public string[] MecanimLayerNames
			{
				get
				{
					if (!animator)
					{
						return new string[0];
					}
					string[] array = new string[animator.layerCount];
					for (int i = 0; i < animator.layerCount; i++)
					{
						array[i] = animator.GetLayerName(i);
					}
					return array;
				}
			}

			protected event OnClipAppliedDelegate _OnClipApplied;

			public event OnClipAppliedDelegate OnClipApplied
			{
				add
				{
					_OnClipApplied += value;
				}
				remove
				{
					_OnClipApplied -= value;
				}
			}

			public void Initialize(Animator animator, SkeletonDataAsset skeletonDataAsset)
			{
				this.animator = animator;
				previousAnimations.Clear();
				animationTable.Clear();
				foreach (Animation animation in skeletonDataAsset.GetSkeletonData(quiet: true).Animations)
				{
					animationTable.Add(animation.Name.GetHashCode(), animation);
				}
				clipNameHashCodeTable.Clear();
				ClearClipInfosForLayers();
			}

			private bool ApplyAnimation(Skeleton skeleton, ClipInfo info, AnimatorStateInfo stateInfo, int layerIndex, float layerWeight, bool layerIsAdditive, ref int appliedCount, bool useCustomClipWeight = false, float customClipWeight = 1f)
			{
				float num = info.weight * layerWeight;
				if (num < 0.0001f)
				{
					return false;
				}
				if (info.animation == null)
				{
					return false;
				}
				float time = AnimationTime(stateInfo.normalizedTime, info.length, info.isLooping, stateInfo.speed < 0f);
				num = (useCustomClipWeight ? (layerWeight * customClipWeight) : num);
				MixFrom mixFrom = GetMixFrom(layerIndex, layerIsAdditive, appliedCount);
				info.animation.Apply(skeleton, 0f, time, info.isLooping, null, num, mixFrom, layerIsAdditive, mixOut: false, appliedPose: false);
				appliedCount++;
				if (_OnClipApplied != null)
				{
					OnClipAppliedCallback(info.animation, stateInfo, layerIndex, time, info.isLooping, num);
				}
				return true;
			}

			private bool ApplyInterruptionAnimation(Skeleton skeleton, bool interpolateWeightTo1, ClipInfo info, AnimatorStateInfo stateInfo, int layerIndex, float layerWeight, bool layerIsAdditive, ref int appliedCount, float interruptingClipTimeAddition, bool useCustomClipWeight = false, float customClipWeight = 1f)
			{
				float num = (interpolateWeightTo1 ? ((info.weight + 1f) * 0.5f) : info.weight) * layerWeight;
				if (num < 0.0001f)
				{
					return false;
				}
				if (info.animation == null)
				{
					return false;
				}
				float time = AnimationTime(stateInfo.normalizedTime + interruptingClipTimeAddition, info.length, stateInfo.speed < 0f);
				num = (useCustomClipWeight ? (layerWeight * customClipWeight) : num);
				MixFrom mixFrom = GetMixFrom(layerIndex, layerIsAdditive, appliedCount);
				info.animation.Apply(skeleton, 0f, time, info.isLooping, null, num, mixFrom, layerIsAdditive, mixOut: false, appliedPose: false);
				appliedCount++;
				if (_OnClipApplied != null)
				{
					OnClipAppliedCallback(info.animation, stateInfo, layerIndex, time, info.isLooping, num);
				}
				return true;
			}

			private void OnClipAppliedCallback(Animation animation, AnimatorStateInfo stateInfo, int layerIndex, float time, bool isLooping, float weight)
			{
				float num = stateInfo.speedMultiplier * stateInfo.speed;
				float num2 = time - Time.deltaTime * num;
				if (isLooping && animation.Duration != 0f)
				{
					time %= animation.Duration;
					num2 %= animation.Duration;
				}
				_OnClipApplied(animation, layerIndex, weight, time, num2, num < 0f);
			}

			public void GatherAnimatorState()
			{
				layerCount = animator.layerCount;
				MigrateLayerBlendModes();
				if (layerIsAdditive.Length < layerCount)
				{
					Array.Resize(ref layerIsAdditive, layerCount);
				}
				if (layerMixModes.Length < layerCount)
				{
					int num = layerMixModes.Length;
					Array.Resize(ref layerMixModes, layerCount);
					for (int i = num; i < layerCount; i++)
					{
						layerMixModes[i] = ((!layerIsAdditive[i]) ? MixMode.MixNext : MixMode.AlwaysMix);
					}
				}
				InitClipInfosForLayers();
				int j = 0;
				for (int num2 = layerCount; j < num2; j++)
				{
					GetStateUpdatesFromAnimator(j);
				}
			}

			public void Apply(Skeleton skeleton)
			{
				if (autoReset)
				{
					List<Animation> list = previousAnimations;
					int i = 0;
					for (int count = list.Count; i < count; i++)
					{
						list[i].Apply(skeleton, 0f, 0f, loop: false, null, 0f, MixFrom.Setup, add: false, mixOut: true, appliedPose: false);
					}
					list.Clear();
					int j = 0;
					for (int num = layerCount; j < num; j++)
					{
						ClipInfos clipInfos = layerClipInfos[j];
						float layerWeight = clipInfos.layerWeight;
						if (layerWeight <= 0f)
						{
							continue;
						}
						AnimatorStateInfo nextStateInfo = clipInfos.nextStateInfo;
						bool flag = nextStateInfo.fullPathHash != 0;
						GetAnimatorClipInfos(j, out var isInterruptionActive, out var clipInfoCount, out var nextClipInfoCount, out var interruptingClipInfoCount, out var clipInfo, out var nextClipInfo, out var interruptingClipInfo, out var shallInterpolateWeightTo);
						for (int k = 0; k < clipInfoCount; k++)
						{
							ClipInfo clipInfo2 = clipInfo[k];
							if (!(clipInfo2.weight * layerWeight < 0.0001f) && clipInfo2.animation != null)
							{
								list.Add(clipInfo2.animation);
							}
						}
						if (flag)
						{
							for (int l = 0; l < nextClipInfoCount; l++)
							{
								ClipInfo clipInfo3 = nextClipInfo[l];
								if (!(clipInfo3.weight * layerWeight < 0.0001f) && clipInfo3.animation != null)
								{
									list.Add(clipInfo3.animation);
								}
							}
						}
						if (!isInterruptionActive)
						{
							continue;
						}
						for (int m = 0; m < interruptingClipInfoCount; m++)
						{
							ClipInfo clipInfo4 = interruptingClipInfo[m];
							if (!((shallInterpolateWeightTo ? ((clipInfo4.weight + 1f) * 0.5f) : clipInfo4.weight) * layerWeight < 0.0001f) && clipInfo4.animation != null)
							{
								list.Add(clipInfo4.animation);
							}
						}
					}
				}
				int appliedCount = 0;
				int n = 0;
				for (int num2 = layerCount; n < num2; n++)
				{
					float layerWeight2 = layerClipInfos[n].layerWeight;
					GetAnimatorStateInfos(n, out var isInterruptionActive2, out var stateInfo, out var nextStateInfo2, out var interruptingStateInfo, out var interruptingClipTimeAddition);
					bool flag2 = nextStateInfo2.fullPathHash != 0;
					GetAnimatorClipInfos(n, out isInterruptionActive2, out var clipInfoCount2, out var nextClipInfoCount2, out var interruptingClipInfoCount2, out var clipInfo5, out var nextClipInfo2, out var interruptingClipInfo2, out var shallInterpolateWeightTo2);
					bool flag3 = layerIsAdditive[n];
					MixMode mixMode = GetMixMode(n, flag3);
					switch (mixMode)
					{
					case MixMode.AlwaysMix:
					{
						for (int num3 = 0; num3 < clipInfoCount2; num3++)
						{
							ApplyAnimation(skeleton, clipInfo5[num3], stateInfo, n, layerWeight2, flag3, ref appliedCount);
						}
						if (flag2)
						{
							for (int num4 = 0; num4 < nextClipInfoCount2; num4++)
							{
								ApplyAnimation(skeleton, nextClipInfo2[num4], nextStateInfo2, n, layerWeight2, flag3, ref appliedCount);
							}
						}
						if (isInterruptionActive2)
						{
							for (int num5 = 0; num5 < interruptingClipInfoCount2; num5++)
							{
								ApplyInterruptionAnimation(skeleton, shallInterpolateWeightTo2, interruptingClipInfo2[num5], interruptingStateInfo, n, layerWeight2, flag3, ref appliedCount, interruptingClipTimeAddition);
							}
						}
						continue;
					}
					case MixMode.Match:
					{
						MatchWeights(layerClipInfos[n], flag2, isInterruptionActive2, clipInfoCount2, nextClipInfoCount2, interruptingClipInfoCount2, clipInfo5, nextClipInfo2, interruptingClipInfo2);
						float[] clipResolvedWeights = layerClipInfos[n].clipResolvedWeights;
						for (int num6 = 0; num6 < clipInfoCount2; num6++)
						{
							ApplyAnimation(skeleton, clipInfo5[num6], stateInfo, n, layerWeight2, flag3, ref appliedCount, useCustomClipWeight: true, clipResolvedWeights[num6]);
						}
						if (flag2)
						{
							clipResolvedWeights = layerClipInfos[n].nextClipResolvedWeights;
							for (int num7 = 0; num7 < nextClipInfoCount2; num7++)
							{
								ApplyAnimation(skeleton, nextClipInfo2[num7], nextStateInfo2, n, layerWeight2, flag3, ref appliedCount, useCustomClipWeight: true, clipResolvedWeights[num7]);
							}
						}
						if (isInterruptionActive2)
						{
							clipResolvedWeights = layerClipInfos[n].interruptingClipResolvedWeights;
							for (int num8 = 0; num8 < interruptingClipInfoCount2; num8++)
							{
								ApplyInterruptionAnimation(skeleton, shallInterpolateWeightTo2, interruptingClipInfo2[num8], interruptingStateInfo, n, layerWeight2, flag3, ref appliedCount, interruptingClipTimeAddition, useCustomClipWeight: true, clipResolvedWeights[num8]);
							}
						}
						continue;
					}
					}
					int num9;
					for (num9 = 0; num9 < clipInfoCount2; num9++)
					{
						if (ApplyAnimation(skeleton, clipInfo5[num9], stateInfo, n, layerWeight2, flag3, ref appliedCount, useCustomClipWeight: true))
						{
							num9++;
							break;
						}
					}
					for (; num9 < clipInfoCount2; num9++)
					{
						ApplyAnimation(skeleton, clipInfo5[num9], stateInfo, n, layerWeight2, flag3, ref appliedCount);
					}
					num9 = 0;
					if (flag2)
					{
						if (mixMode == MixMode.Hard)
						{
							for (; num9 < nextClipInfoCount2; num9++)
							{
								if (ApplyAnimation(skeleton, nextClipInfo2[num9], nextStateInfo2, n, layerWeight2, flag3, ref appliedCount, useCustomClipWeight: true))
								{
									num9++;
									break;
								}
							}
						}
						for (; num9 < nextClipInfoCount2; num9++)
						{
							ApplyAnimation(skeleton, nextClipInfo2[num9], nextStateInfo2, n, layerWeight2, flag3, ref appliedCount);
						}
					}
					num9 = 0;
					if (!isInterruptionActive2)
					{
						continue;
					}
					if (mixMode == MixMode.Hard)
					{
						for (; num9 < interruptingClipInfoCount2; num9++)
						{
							if (ApplyInterruptionAnimation(skeleton, shallInterpolateWeightTo2, interruptingClipInfo2[num9], interruptingStateInfo, n, layerWeight2, flag3, ref appliedCount, interruptingClipTimeAddition, useCustomClipWeight: true))
							{
								num9++;
								break;
							}
						}
					}
					for (; num9 < interruptingClipInfoCount2; num9++)
					{
						ApplyInterruptionAnimation(skeleton, shallInterpolateWeightTo2, interruptingClipInfo2[num9], interruptingStateInfo, n, layerWeight2, flag3, ref appliedCount, interruptingClipTimeAddition);
					}
				}
			}

			protected void MatchWeights(ClipInfos clipInfos, bool hasNext, bool isInterruptionActive, int clipInfoCount, int nextClipInfoCount, int interruptingClipInfoCount, IList<ClipInfo> clipInfo, IList<ClipInfo> nextClipInfo, IList<ClipInfo> interruptingClipInfo)
			{
				if (clipInfos.clipResolvedWeights.Length < clipInfoCount)
				{
					Array.Resize(ref clipInfos.clipResolvedWeights, clipInfoCount);
				}
				if (hasNext && clipInfos.nextClipResolvedWeights.Length < nextClipInfoCount)
				{
					Array.Resize(ref clipInfos.nextClipResolvedWeights, nextClipInfoCount);
				}
				if (isInterruptionActive && clipInfos.interruptingClipResolvedWeights.Length < interruptingClipInfoCount)
				{
					Array.Resize(ref clipInfos.interruptingClipResolvedWeights, interruptingClipInfoCount);
				}
				float num = 1f;
				if (isInterruptionActive)
				{
					for (int num2 = interruptingClipInfoCount - 1; num2 >= 0; num2--)
					{
						float weight = interruptingClipInfo[num2].weight;
						clipInfos.interruptingClipResolvedWeights[num2] = interruptingClipInfo[num2].weight * num;
						num /= 1f - weight;
					}
				}
				if (hasNext)
				{
					for (int num3 = nextClipInfoCount - 1; num3 >= 0; num3--)
					{
						float weight2 = nextClipInfo[num3].weight;
						clipInfos.nextClipResolvedWeights[num3] = nextClipInfo[num3].weight * num;
						num /= 1f - weight2;
					}
				}
				for (int num4 = clipInfoCount - 1; num4 >= 0; num4--)
				{
					float weight3 = clipInfo[num4].weight;
					clipInfos.clipResolvedWeights[num4] = ((num4 == 0) ? 1f : (clipInfo[num4].weight * num));
					num /= 1f - weight3;
				}
			}

			public KeyValuePair<Animation, float> GetActiveAnimationAndTime(int layer)
			{
				if (layer >= layerClipInfos.Length)
				{
					return new KeyValuePair<Animation, float>(null, 0f);
				}
				ClipInfos clipInfos = layerClipInfos[layer];
				ClipInfo clipInfo;
				AnimatorStateInfo animatorStateInfo;
				if (clipInfos.isInterruptionActive && clipInfos.interruptingClipInfoCount > 0)
				{
					clipInfo = clipInfos.interruptingClipInfos[0];
					animatorStateInfo = clipInfos.interruptingStateInfo;
				}
				else
				{
					if (clipInfos.clipInfoCount <= 0)
					{
						return new KeyValuePair<Animation, float>(null, 0f);
					}
					clipInfo = clipInfos.clipInfos[0];
					animatorStateInfo = clipInfos.stateInfo;
				}
				Animation animation = clipInfo.animation;
				float value = AnimationTime(animatorStateInfo.normalizedTime, clipInfo.length, clipInfo.isLooping, animatorStateInfo.speed < 0f);
				return new KeyValuePair<Animation, float>(animation, value);
			}

			private static float AnimationTime(float normalizedTime, float clipLength, bool loop, bool reversed)
			{
				float num = AnimationTime(normalizedTime, clipLength, reversed);
				if (loop)
				{
					return num;
				}
				if (!(clipLength - num < 1f / 30f))
				{
					return num;
				}
				return clipLength;
			}

			private static float AnimationTime(float normalizedTime, float clipLength, bool reversed)
			{
				if (reversed)
				{
					normalizedTime = 1f - normalizedTime;
				}
				if (normalizedTime < 0f)
				{
					normalizedTime = normalizedTime % 1f + 1f;
				}
				return normalizedTime * clipLength;
			}

			private void InitClipInfosForLayers()
			{
				if (layerClipInfos.Length >= layerCount)
				{
					return;
				}
				Array.Resize(ref layerClipInfos, layerCount);
				int i = 0;
				for (int num = layerCount; i < num; i++)
				{
					if (layerClipInfos[i] == null)
					{
						layerClipInfos[i] = new ClipInfos();
					}
				}
			}

			private void ClearClipInfosForLayers()
			{
				int i = 0;
				for (int num = layerClipInfos.Length; i < num; i++)
				{
					if (layerClipInfos[i] == null)
					{
						layerClipInfos[i] = new ClipInfos();
						continue;
					}
					layerClipInfos[i].isInterruptionActive = false;
					layerClipInfos[i].isLastFrameOfInterruption = false;
					layerClipInfos[i].clipInfos.Clear();
					layerClipInfos[i].nextClipInfos.Clear();
					layerClipInfos[i].interruptingClipInfos.Clear();
				}
			}

			private MixMode GetMixMode(int layer, bool layerIsAdditive)
			{
				if (useCustomMixMode)
				{
					MixMode mixMode = layerMixModes[layer];
					if (layerIsAdditive && mixMode == MixMode.MixNext)
					{
						mixMode = MixMode.AlwaysMix;
						layerMixModes[layer] = mixMode;
					}
					return mixMode;
				}
				if (!layerIsAdditive)
				{
					return MixMode.MixNext;
				}
				return MixMode.AlwaysMix;
			}

			private static MixFrom GetMixFrom(int layerIndex, bool add, int appliedCount)
			{
				if (add)
				{
					return MixFrom.Current;
				}
				if (appliedCount == 0)
				{
					return MixFrom.Setup;
				}
				if (layerIndex != 0)
				{
					return MixFrom.Current;
				}
				return MixFrom.First;
			}

			private void MigrateLayerBlendModes()
			{
				if (layerIsAdditive.Length == 0 && layerBlendModesDeprecated.Length != 0)
				{
					layerIsAdditive = new bool[layerBlendModesDeprecated.Length];
					for (int i = 0; i < layerBlendModesDeprecated.Length; i++)
					{
						layerIsAdditive[i] = layerBlendModesDeprecated[i] == 3;
					}
					layerBlendModesDeprecated = new int[0];
				}
			}

			private void GetStateUpdatesFromAnimator(int layer)
			{
				ClipInfos clipInfos = layerClipInfos[layer];
				clipInfos.layerWeight = ((layer == 0) ? 1f : animator.GetLayerWeight(layer));
				int currentAnimatorClipInfoCount = animator.GetCurrentAnimatorClipInfoCount(layer);
				int nextAnimatorClipInfoCount = animator.GetNextAnimatorClipInfoCount(layer);
				List<ClipInfo> clipInfos2 = clipInfos.clipInfos;
				List<ClipInfo> nextClipInfos = clipInfos.nextClipInfos;
				List<ClipInfo> interruptingClipInfos = clipInfos.interruptingClipInfos;
				clipInfos.isInterruptionActive = currentAnimatorClipInfoCount == 0 && clipInfos2.Count != 0 && nextAnimatorClipInfoCount == 0 && nextClipInfos.Count != 0;
				if (clipInfos.isInterruptionActive)
				{
					AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(layer);
					clipInfos.isLastFrameOfInterruption = nextAnimatorStateInfo.fullPathHash == 0;
					if (!clipInfos.isLastFrameOfInterruption)
					{
						List<AnimatorClipInfo> list = new List<AnimatorClipInfo>();
						animator.GetNextAnimatorClipInfo(layer, list);
						interruptingClipInfos.Clear();
						for (int i = 0; i < list.Count; i++)
						{
							AnimatorClipInfo animatorClipInfo = list[i];
							interruptingClipInfos.Add(new ClipInfo
							{
								animation = GetAnimation(animatorClipInfo.clip),
								weight = animatorClipInfo.weight,
								length = animatorClipInfo.clip.length,
								isLooping = animatorClipInfo.clip.isLooping
							});
						}
						clipInfos.interruptingClipInfoCount = interruptingClipInfos.Count;
						float normalizedTime = clipInfos.interruptingStateInfo.normalizedTime;
						float normalizedTime2 = nextAnimatorStateInfo.normalizedTime;
						clipInfos.interruptingClipTimeAddition = normalizedTime2 - normalizedTime;
						clipInfos.interruptingStateInfo = nextAnimatorStateInfo;
					}
					return;
				}
				clipInfos.clipInfoCount = currentAnimatorClipInfoCount;
				clipInfos.nextClipInfoCount = nextAnimatorClipInfoCount;
				clipInfos.interruptingClipInfoCount = 0;
				clipInfos.isLastFrameOfInterruption = false;
				if (clipInfos2.Capacity < currentAnimatorClipInfoCount)
				{
					clipInfos2.Capacity = currentAnimatorClipInfoCount;
				}
				if (nextClipInfos.Capacity < nextAnimatorClipInfoCount)
				{
					nextClipInfos.Capacity = nextAnimatorClipInfoCount;
				}
				List<AnimatorClipInfo> list2 = new List<AnimatorClipInfo>();
				animator.GetCurrentAnimatorClipInfo(layer, list2);
				clipInfos2.Clear();
				for (int j = 0; j < list2.Count; j++)
				{
					AnimatorClipInfo animatorClipInfo2 = list2[j];
					clipInfos2.Add(new ClipInfo
					{
						animation = GetAnimation(animatorClipInfo2.clip),
						weight = animatorClipInfo2.weight,
						length = animatorClipInfo2.clip.length,
						isLooping = animatorClipInfo2.clip.isLooping
					});
				}
				List<AnimatorClipInfo> list3 = new List<AnimatorClipInfo>();
				animator.GetNextAnimatorClipInfo(layer, list3);
				nextClipInfos.Clear();
				for (int k = 0; k < list3.Count; k++)
				{
					AnimatorClipInfo animatorClipInfo3 = list3[k];
					nextClipInfos.Add(new ClipInfo
					{
						animation = GetAnimation(animatorClipInfo3.clip),
						weight = animatorClipInfo3.weight,
						length = animatorClipInfo3.clip.length,
						isLooping = animatorClipInfo3.clip.isLooping
					});
				}
				clipInfos.stateInfo = animator.GetCurrentAnimatorStateInfo(layer);
				clipInfos.nextStateInfo = animator.GetNextAnimatorStateInfo(layer);
			}

			private void GetAnimatorClipInfos(int layer, out bool isInterruptionActive, out int clipInfoCount, out int nextClipInfoCount, out int interruptingClipInfoCount, out IList<ClipInfo> clipInfo, out IList<ClipInfo> nextClipInfo, out IList<ClipInfo> interruptingClipInfo, out bool shallInterpolateWeightTo1)
			{
				ClipInfos clipInfos = layerClipInfos[layer];
				isInterruptionActive = clipInfos.isInterruptionActive;
				clipInfoCount = clipInfos.clipInfoCount;
				nextClipInfoCount = clipInfos.nextClipInfoCount;
				interruptingClipInfoCount = clipInfos.interruptingClipInfoCount;
				clipInfo = clipInfos.clipInfos;
				nextClipInfo = clipInfos.nextClipInfos;
				interruptingClipInfo = (isInterruptionActive ? clipInfos.interruptingClipInfos : null);
				shallInterpolateWeightTo1 = clipInfos.isLastFrameOfInterruption;
			}

			private void GetAnimatorStateInfos(int layer, out bool isInterruptionActive, out AnimatorStateInfo stateInfo, out AnimatorStateInfo nextStateInfo, out AnimatorStateInfo interruptingStateInfo, out float interruptingClipTimeAddition)
			{
				ClipInfos clipInfos = layerClipInfos[layer];
				isInterruptionActive = clipInfos.isInterruptionActive;
				stateInfo = clipInfos.stateInfo;
				nextStateInfo = clipInfos.nextStateInfo;
				interruptingStateInfo = clipInfos.interruptingStateInfo;
				interruptingClipTimeAddition = (clipInfos.isLastFrameOfInterruption ? clipInfos.interruptingClipTimeAddition : 0f);
			}

			private Animation GetAnimation(AnimationClip clip)
			{
				if (!clipNameHashCodeTable.TryGetValue(clip, out var value))
				{
					value = clip.name.GetHashCode();
					clipNameHashCodeTable.Add(clip, value);
				}
				animationTable.TryGetValue(value, out var value2);
				return value2;
			}
		}

		public MecanimTranslator translator;

		public MecanimTranslator Translator => translator;

		public Animator AnimatorComponent => GetComponent<Animator>();

		public override bool IsValid
		{
			get
			{
				if (skeletonRenderer != null && skeletonRenderer.IsValid && translator != null && (bool)translator.Animator)
				{
					return translator.Animator.isInitialized;
				}
				return false;
			}
		}

		public override void InitializeAnimationComponent()
		{
			base.InitializeAnimationComponent();
			if (skeletonRenderer.IsValid)
			{
				if (translator == null)
				{
					translator = new MecanimTranslator();
				}
				translator.Initialize(AnimatorComponent, skeletonRenderer.SkeletonDataAsset);
			}
		}

		protected override void UpdateAnimationStatus(float deltaTime)
		{
			skeleton.Update(deltaTime);
		}

		public override void MainThreadBeforeUpdateInternal()
		{
			base.MainThreadBeforeUpdateInternal();
			translator.GatherAnimatorState();
		}

		protected override void ApplyStateToSkeleton(bool calledFromMainThread)
		{
			translator.Apply(skeletonRenderer.Skeleton);
		}
	}
}
