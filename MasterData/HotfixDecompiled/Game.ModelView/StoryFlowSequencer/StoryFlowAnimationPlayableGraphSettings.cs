namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationPlayableGraphSettings
	{
		private static readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> EmptyLayers = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>();

		private readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> _layerSettings;

		public readonly StoryFlowAnimationGraphGlobalSettings globalSettings;

		public int layerSettingsCount
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return _layerSettings.Count;
					}
					num = ((_layerSettings == null) ? 1 : 0);
				}
			}
		}

		internal StoryFlowAnimationPlayableGraphSettings(StoryFlowAnimationGraphGlobalSettings globalSettings, Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> layers)
		{
			int num = 3;
			ref StoryFlowAnimationPlayableGraphSettings reference3 = default;
			ref StoryFlowAnimationPlayableGraphSettings reference = default;
			object layerSettings = default;
			while (true)
			{
				ref StoryFlowAnimationPlayableGraphSettings reference2;
				object obj;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					obj = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>(layers);
					goto IL_0062;
				case 2:
					reference2 = ref reference3;
					obj = null;
					goto IL_0062;
				case 0:
					{
						reference._layerSettings = (Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>)layerSettings;
						return;
					}
					IL_0062:
					layerSettings = obj;
					reference = ref reference2;
					num = 0;
					continue;
				}
				this.globalSettings = globalSettings;
				if (layers.Count <= 0)
				{
					reference3 = ref this;
					num = 2;
				}
				else
				{
					reference3 = ref this;
					num = 1;
				}
			}
		}

		public bool TryGetLayerSettings(StoryFlowAnimationLayerType layerType, out StoryFlowAnimationLayerSettings settings)
		{
						goto __obf_state_207_default;
			__obf_state_207_0:
				if (_layerSettings.TryGetValue(layerType, out settings))
				{
					goto __obf_state_207_1;
				}
				goto IL_004b;
			__obf_state_207_1:
				return (byte)(1) != 0;
			__obf_state_207_default:
				if (_layerSettings != null)
				{
					goto __obf_state_207_0;
				}
				goto IL_004b;
			__obf_state_207_3:
				{
					settings = default;
					return (byte)(0) != 0;
				}
			IL_004b:
				goto __obf_state_207_3;


		}

		public unsafe StoryFlowAnimationLayerSettings GetLayerSettingsOrDefault(StoryFlowAnimationLayerType layerType)
		{
			return ((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)((int)layerType), (StoryFlowAnimationLayerDescriptor.CreateDisabledSettings((StoryFlowAnimationLayerType)((int)layerType))));
		}

		public unsafe StoryFlowAnimationLayerSettings GetLayerSettingsOrDefault(StoryFlowAnimationLayerType layerType, StoryFlowAnimationLayerSettings defaultSettings)
		{
			switch (0)
			{
			default:
			{
				StoryFlowAnimationLayerSettings result = default;
				if (!((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->TryGetLayerSettings((StoryFlowAnimationLayerType)((int)layerType), out *(StoryFlowAnimationLayerSettings*)((UIntPtr)(&result))))
				{
					return defaultSettings;
				}
				return result;
			}
			}
		}

		public Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection GetConfiguredLayerSettings()
		{
			int num = 1;
			Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> dictionary = default;
			while (true)
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> dictionary2;
				switch (num)
				{
				case 2:
					dictionary2 = EmptyLayers;
					goto IL_003f;
				default:
					dictionary2 = _layerSettings;
					if (dictionary2 == null)
					{
						dictionary = dictionary2;
						num = 2;
						break;
					}
					goto IL_003f;
				case 0:
					{
						return dictionary.Values;
					}
					IL_003f:
					dictionary = dictionary2;
					num = 0;
					break;
				}
			}
		}

		internal unsafe bool Matches(StoryFlowAnimationGraphGlobalSettings global, Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> layers)
		{
			int num = 0;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			KeyValuePair<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings> current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (globalSettings.requiresRealtimeSampling == global.requiresRealtimeSampling)
					{
						num = 3;
						break;
					}
					goto IL_0069;
				default:
					if (globalSettings.keepAnimatorController == global.keepAnimatorController)
					{
						num = 4;
						break;
					}
					goto IL_0069;
				case 2:
					return (byte)(0) != 0;
				case 3:
					if (((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->layerSettingsCount == layers.Count)
					{
						num = 1;
						break;
					}
					goto IL_0069;
				case 1:
					{
						Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.Enumerator enumerator = layers.GetEnumerator();
						try
						{
							while (true)
							{
								IL_011b:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (StoryFlowAnimationPlayableGraphSettings.HasSameLayerValues((storyFlowAnimationLayerSettings), (current.Value)))
										{
											goto IL_011b;
										}
										goto IL_00f2;
									default:
										current = enumerator.Current;
										if (((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->TryGetLayerSettings((StoryFlowAnimationLayerType)((int)current.Key), out *(StoryFlowAnimationLayerSettings*)((UIntPtr)(&storyFlowAnimationLayerSettings))))
										{
											num = 2;
											continue;
										}
										goto IL_00f2;
									case 3:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 1:
										{
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											break;
										}
										IL_00f2:
										num = 3;
										continue;
									}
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
						return 0 switch
						{
							_ => (byte)(1) != 0, 
						};
					}
					IL_0069:
					num = 2;
					break;
				}
			}
		}

		private static bool HasSameLayerValues(StoryFlowAnimationLayerSettings left, StoryFlowAnimationLayerSettings right)
		{
						goto __obf_state_208_default;
			__obf_state_208_1:
				if ((object)left.mask == right.mask)
				{
					goto __obf_state_208_2;
				}
				goto IL_009f;
			__obf_state_208_3:
				return left.bodyFaceOverrideWeight.Equals(right.bodyFaceOverrideWeight);
			__obf_state_208_9:
				if (left.normalizeOverlappedClipWeights == right.normalizeOverlappedClipWeights)
				{
					goto __obf_state_208_6;
				}
				goto IL_009f;
			__obf_state_208_6:
				if ((object)left.faceBlendShapeMaskProfile == right.faceBlendShapeMaskProfile)
				{
					goto __obf_state_208_3;
				}
				goto IL_009f;
			__obf_state_208_0:
				if (left.priority == right.priority)
				{
					goto __obf_state_208_5;
				}
				goto IL_009f;
			__obf_state_208_default:
				if (left.layerType == right.layerType)
				{
					goto __obf_state_208_0;
				}
				goto IL_009f;
			__obf_state_208_5:
				if (left.weight.Equals(right.weight))
				{
					goto __obf_state_208_1;
				}
				goto IL_009f;
			__obf_state_208_2:
				if (left.blendMode == right.blendMode)
				{
					goto __obf_state_208_7;
				}
				goto IL_009f;
			__obf_state_208_7:
				if (left.applyFootIK == right.applyFootIK)
				{
					goto __obf_state_208_9;
				}
				goto IL_009f;
			__obf_state_208_8:
				{
					return (byte)(0) != 0;
				}
			IL_009f:
				goto __obf_state_208_8;


		}
	}
}
