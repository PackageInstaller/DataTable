namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationLayerDescriptor(StoryFlowAnimationLayerType layerType, int defaultPriority, AnimationBlendMode defaultBlendMode, bool muteWhenScrubbing, bool useRuntimeWeightTransition, bool hasMaskFallbackLayer, StoryFlowAnimationLayerType maskFallbackLayer, bool alwaysResolveFrame, bool keepOutputPortWhenNoSubmission)
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private readonly struct DescriptorPriorityComparer : IComparer<StoryFlowAnimationLayerType>
		{
			public static readonly DescriptorPriorityComparer Instance;

			public int Compare(StoryFlowAnimationLayerType left, StoryFlowAnimationLayerType right)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int defaultPriority = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)left)).defaultPriority;
						int num2 = defaultPriority.CompareTo(StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)right)).defaultPriority);
						if (num2 == 0)
						{
							break;
						}
						return num2;
					}
					case 1:
						return left - right;
					}
					num = 1;
				}
			}
		}

		public readonly StoryFlowAnimationLayerType layerType = layerType;

		public readonly int defaultPriority = defaultPriority;

		public readonly AnimationBlendMode defaultBlendMode = defaultBlendMode;

		public readonly bool muteWhenScrubbing = muteWhenScrubbing;

		public readonly bool useRuntimeWeightTransition = useRuntimeWeightTransition;

		public readonly bool hasMaskFallbackLayer = hasMaskFallbackLayer;

		public readonly StoryFlowAnimationLayerType maskFallbackLayer = maskFallbackLayer;

		public readonly bool alwaysResolveFrame = alwaysResolveFrame;

		public readonly bool keepOutputPortWhenNoSubmission = keepOutputPortWhenNoSubmission;

		private static readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerDescriptor> Descriptors = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerDescriptor>
		{
			{
				(StoryFlowAnimationLayerType)(0),
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)(0), 0, (AnimationBlendMode)(0), (byte)(0) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)ExprUtility.Multiply((-1691519837), (0)), (byte)(1) != 0, (byte)(1) != 0)
			},
			{
				(StoryFlowAnimationLayerType)2,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)2, 50, (AnimationBlendMode)(1), (byte)(0) != 0, (byte)(1) != 0, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (StoryFlowAnimationLayerType)(0), (byte)(1) != 0, (byte)(1) != 0)
			},
			{
				(StoryFlowAnimationLayerType)ExprUtility.Xor((-2121671537), (-2121671549)),
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)(12), ExprUtility.Add((-2060908889), (2060908989)), (AnimationBlendMode)ExprUtility.Xor((-2097817526), (-2097817525)), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (byte)(1) != 0, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (StoryFlowAnimationLayerType)ExprUtility.Multiply((-1691519837), (0)), (byte)(1) != 0, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			},
			{
				(StoryFlowAnimationLayerType)3,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)3, 215, (AnimationBlendMode)(0), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)(0), (byte)(0) != 0, (byte)(0) != 0)
			},
			{
				(StoryFlowAnimationLayerType)(4),
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)ExprUtility.Add((2018297415), (-2018297411)), ExprUtility.Multiply((-1880000955), (1940949930)), (AnimationBlendMode)(1), (byte)(0) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)(0), (byte)(1) != 0, (byte)(1) != 0)
			},
			{
				(StoryFlowAnimationLayerType)5,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)5, 220, (AnimationBlendMode)ExprUtility.Xor((-2097817526), (-2097817525)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)ExprUtility.Multiply((-1691519837), (0)), (byte)(1) != 0, (byte)(1) != 0)
			},
			{
				(StoryFlowAnimationLayerType)6,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)6, 225, (AnimationBlendMode)(1), (byte)(0) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)(0), (byte)(1) != 0, (byte)(1) != 0)
			},
			{
				(StoryFlowAnimationLayerType)8,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)8, 150, (AnimationBlendMode)(0), (byte)(0) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)(0), (byte)(1) != 0, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			},
			{
				(StoryFlowAnimationLayerType)9,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)9, 160, (AnimationBlendMode)(0), (byte)(0) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)(0), (byte)(1) != 0, (byte)(1) != 0)
			},
			{
				(StoryFlowAnimationLayerType)7,
				new StoryFlowAnimationLayerDescriptor((StoryFlowAnimationLayerType)7, 230, (AnimationBlendMode)(0), (byte)(0) != 0, (byte)(0) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (StoryFlowAnimationLayerType)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, (byte)(1) != 0)
			}
		};

		private static int _descriptorsRevision;

		private static readonly List<StoryFlowAnimationLayerType> AlwaysResolvedLayerTypes = new List<StoryFlowAnimationLayerType>();

		private static int _alwaysResolvedRevision = -1;

		private static readonly List<StoryFlowAnimationLayerType> PersistentOutputLayerTypes = new List<StoryFlowAnimationLayerType>();

		private static int _persistentOutputRevision = -1;

		public static StoryFlowAnimationLayerDescriptor Get(StoryFlowAnimationLayerType layerType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (!Descriptors.TryGetValue(layerType, out var value))
					{
						break;
					}
					return value;
				}
				case 1:
					return new StoryFlowAnimationLayerDescriptor(layerType, ExprUtility.Multiply((-1691519837), (0)), (AnimationBlendMode)(0), (byte)(0) != 0, (byte)(0) != 0, (byte)(0) != 0, (StoryFlowAnimationLayerType)(0), (byte)(0) != 0, (byte)(0) != 0);
				}
				num = 1;
			}
		}

		public static void Register(StoryFlowAnimationLayerDescriptor descriptor)
		{
			Descriptors[descriptor.layerType] = descriptor;
			_descriptorsRevision += 1;
		}

		public static void CollectAlwaysResolvedLayerTypes(List<StoryFlowAnimationLayerType> results)
		{
						goto __obf_state_204_default;
			__obf_state_204_default:
				if (_alwaysResolvedRevision != _descriptorsRevision)
				{
					goto __obf_state_204_1;
				}
				goto IL_0030;
			__obf_state_204_1:
				StoryFlowAnimationLayerDescriptor.CollectByFlag((List<StoryFlowAnimationLayerType>)(AlwaysResolvedLayerTypes), (((byte)(1))) != 0);
				_alwaysResolvedRevision = _descriptorsRevision;
				goto IL_0030;
			__obf_state_204_0:
				{
					StoryFlowAnimationLayerDescriptor.CopyTo((List<StoryFlowAnimationLayerType>)(AlwaysResolvedLayerTypes), (List<StoryFlowAnimationLayerType>)(results));
					return;
				}
			IL_0030:
				goto __obf_state_204_0;


		}

		public static void CollectPersistentOutputLayerTypes(List<StoryFlowAnimationLayerType> results)
		{
						goto __obf_state_205_default;
			__obf_state_205_2:
				StoryFlowAnimationLayerDescriptor.CollectByFlag((List<StoryFlowAnimationLayerType>)(PersistentOutputLayerTypes), (((byte)(0))) != 0);
				_persistentOutputRevision = _descriptorsRevision;
				goto IL_0050;
			__obf_state_205_default:
				if (_persistentOutputRevision != _descriptorsRevision)
				{
					goto __obf_state_205_2;
				}
				goto IL_0050;
			__obf_state_205_0:
				{
					StoryFlowAnimationLayerDescriptor.CopyTo((List<StoryFlowAnimationLayerType>)(PersistentOutputLayerTypes), (List<StoryFlowAnimationLayerType>)(results));
					return;
				}
			IL_0050:
				goto __obf_state_205_0;


		}

		private static void CollectByFlag(List<StoryFlowAnimationLayerType> cache, bool alwaysResolveFrameFlag)
		{
			switch (0)
			{
			}
			cache.Clear();
			Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerDescriptor>.ValueCollection.Enumerator enumerator = Descriptors.Values.GetEnumerator();
			try
			{
				int num2 = default;
				StoryFlowAnimationLayerDescriptor current = default;
				while (true)
				{
					IL_0059:
					int num = 1;
					while (true)
					{
						bool flag;
						switch (num)
						{
						case 3:
							if (num2 != 0)
							{
								num = 0;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							if (!alwaysResolveFrameFlag)
							{
								num = 4;
								continue;
							}
							flag = current.alwaysResolveFrame;
							goto IL_00b1;
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0038;
							}
							num = 2;
							continue;
						case 0:
							cache.Add(current.layerType);
							break;
						case 4:
							{
								flag = current.keepOutputPortWhenNoSubmission;
								goto IL_00b1;
							}
							IL_00b1:
							num2 = (flag ? 1 : 0);
							num = 3;
							continue;
						}
						goto IL_0059;
						continue;
						end_IL_0038:
						break;
					}
					break;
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
			switch (0)
			{
			}
			StoryFlowAnimationLayerDescriptor.SortLayerTypesByDescriptorPriority((List<StoryFlowAnimationLayerType>)(cache));
		}

		private static void CopyTo(List<StoryFlowAnimationLayerType> source, List<StoryFlowAnimationLayerType> results)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					results.Add(source[num2]);
					num2 += 1;
					break;
				case 2:
					if (num2 >= source.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					results.Clear();
					num2 = 0;
					break;
				}
				num = 2;
			}
		}

		private static void SortLayerTypesByDescriptorPriority(List<StoryFlowAnimationLayerType> layerTypes)
		{
			layerTypes.Sort(DescriptorPriorityComparer.Instance);
		}

		public static StoryFlowAnimationLayerSettings CreateDisabledSettings(StoryFlowAnimationLayerType layerType)
		{
			StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)layerType));
			return new StoryFlowAnimationLayerSettings
			{
				layerType = layerType,
				priority = storyFlowAnimationLayerDescriptor.defaultPriority,
				weight = 1913848805,
				blendMode = storyFlowAnimationLayerDescriptor.defaultBlendMode
			};
		}
	}
}
