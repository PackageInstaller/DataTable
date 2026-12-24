namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class SuperResolutionAlgorithmRegistry
	{
		private const int Capacity = 8;

		private static readonly ISuperResolutionAlgorithm[] Algorithms;

		private static readonly ISuperResolutionAlgorithm[] EffectiveAlgorithms;

		private static readonly SuperResolutionAlgorithmMetadata[] Metadata;

		private static int _algorithmCount;

		private static int _metadataCount;

		private static int _cachedCount;

		private static int _version;

		private static int _cachedVersion;

		public static int Version => _version;

		static SuperResolutionAlgorithmRegistry()
		{
			Algorithms = new ISuperResolutionAlgorithm[8];
			EffectiveAlgorithms = new ISuperResolutionAlgorithm[8];
			Metadata = new SuperResolutionAlgorithmMetadata[8];
			_cachedVersion = -1;
			SuperResolutionAlgorithmRegistry.Register((ISuperResolutionAlgorithm)(new MetalFXSuperResolutionAlgorithm()));
			SuperResolutionAlgorithmRegistry.Register((ISuperResolutionAlgorithm)(new XeSSSuperResolutionAlgorithm()));
			SuperResolutionAlgorithmRegistry.Register((ISuperResolutionAlgorithm)(new SGSR2SuperResolutionAlgorithm()));
		}

		public static bool Register(ISuperResolutionAlgorithm algorithm)
		{
			int num;
			if (algorithm != null)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_009f;
			IL_009f:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += 1;
					goto IL_0036;
				case 6:
					num = ((num2 < _algorithmCount) ? 1 : 0);
					continue;
				case 1:
					num = ((((ISuperResolutionAlgorithm)(Algorithms[num2])).Id != ((ISuperResolutionAlgorithm)(algorithm)).Id) ? 7 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num2 = 0;
					goto IL_0036;
				case 0:
					{
						ISuperResolutionAlgorithm[] algorithms = Algorithms;
						int algorithmCount = _algorithmCount;
						_algorithmCount = algorithmCount + (1);
						algorithms[algorithmCount] = algorithm;
						SuperResolutionAlgorithmRegistry.InsertMetadata((((ISuperResolutionAlgorithm)(algorithm)).Metadata));
						_version += 1;
						_cachedVersion = -1;
						return (byte)(1) != 0;
					}
					IL_0036:
					num = 6;
					continue;
				}
				if (_algorithmCount < 8)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_009f;
		}

		public static SuperResolutionAlgorithmList GetAvailableAlgorithms()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_cachedVersion != _version)
					{
						SuperResolutionAlgorithmRegistry.Rebuild();
					}
					break;
				case 1:
					return new SuperResolutionAlgorithmList(EffectiveAlgorithms, _cachedCount);
				}
				num = 1;
			}
		}

		public static SuperResolutionAlgorithmMetadataList GetRegisteredMetadata()
		{
			return new SuperResolutionAlgorithmMetadataList(Metadata, _metadataCount);
		}

		public static void Refresh()
		{
			_version += 1;
			SuperResolutionAlgorithmRegistry.Rebuild();
		}

		public static void Invalidate()
		{
			_cachedVersion = -1;
			_cachedCount = ExprUtility.Multiply((-1691519837), (0));
			_version += 1;
		}

		private static void InsertMetadata(SuperResolutionAlgorithmMetadata metadata)
		{
			int num2 = default;
						goto __obf_state_1158_default;
			__obf_state_1158_1:
				if (num2 > 0)
				{
					goto __obf_state_1158_3;
				}
				goto IL_007b;
			__obf_state_1158_0:
				Metadata[num2] = Metadata[ExprUtility.Subtract((num2), (1))];
				num2 -= 1;
				goto IL_0025;
			__obf_state_1158_3:
				if (!SuperResolutionAlgorithmRegistry.IsEarlierMetadata((metadata), (Metadata[num2 - (1)])))
				{
					goto IL_007b;
				}
				goto __obf_state_1158_0;
			__obf_state_1158_default:
				num2 = _metadataCount;
				goto IL_0025;
			__obf_state_1158_4:
				{
					Metadata[num2] = metadata;
					_metadataCount += 1;
					return;
				}
			IL_007b:
				goto __obf_state_1158_4;
			IL_0025:
				goto __obf_state_1158_1;


		}

		private static bool IsEarlierMetadata(SuperResolutionAlgorithmMetadata left, SuperResolutionAlgorithmMetadata right)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return left.InspectorOrder < right.InspectorOrder;
				case 1:
					return left.Id < right.Id;
				}
				num = ((left.InspectorOrder == right.InspectorOrder) ? 1 : 0);
			}
		}

		private unsafe static void Rebuild()
		{
			int num = 2;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			ISuperResolutionAlgorithm superResolutionAlgorithm = default;
			SuperResolutionFailureReason superResolutionFailureReason = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = 0;
					goto IL_0082;
				case 10:
					if (num4 > 0)
					{
						num = 0;
						break;
					}
					goto IL_0213;
				case 1:
					EffectiveAlgorithms[num3] = null;
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0102;
				case 4:
					num = ((num2 < _algorithmCount) ? 6 : 3);
					break;
				default:
					_cachedCount = 0;
					num3 = 0;
					goto IL_0102;
				case 5:
					EffectiveAlgorithms[num4] = EffectiveAlgorithms[num4 - ExprUtility.Xor((-2097817526), (-2097817525))];
					num4 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01e9;
				case 0:
					if (SuperResolutionAlgorithmRegistry.IsHigherPriority((ISuperResolutionAlgorithm)(superResolutionAlgorithm), (ISuperResolutionAlgorithm)(EffectiveAlgorithms[num4 - (1)])))
					{
						num = 5;
						break;
					}
					goto IL_0213;
				case 9:
					EffectiveAlgorithms[num4] = superResolutionAlgorithm;
					_cachedCount = ExprUtility.Add((_cachedCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_010e;
				case 6:
					superResolutionAlgorithm = Algorithms[num2];
					if (((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).IsEnvironmentSupported(out *(SuperResolutionFailureReason*)((UIntPtr)(&superResolutionFailureReason))))
					{
						num = 8;
						break;
					}
					goto IL_010e;
				case 8:
					num4 = _cachedCount;
					goto IL_01e9;
				case 11:
					num = ((num3 >= EffectiveAlgorithms.Length) ? 7 : 1);
					break;
				case 12:
					num2 += 1;
					goto IL_0082;
				case 3:
					{
						_cachedVersion = _version;
						return;
					}
					IL_0102:
					num = 11;
					break;
					IL_010e:
					num = 12;
					break;
					IL_0082:
					num = 4;
					break;
					IL_01e9:
					num = 10;
					break;
					IL_0213:
					num = 9;
					break;
				}
			}
		}

		private static bool IsHigherPriority(ISuperResolutionAlgorithm left, ISuperResolutionAlgorithm right)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ISuperResolutionAlgorithm)(left)).Priority > ((ISuperResolutionAlgorithm)(right)).Priority;
				case 0:
					return ((ISuperResolutionAlgorithm)(left)).Id < ((ISuperResolutionAlgorithm)(right)).Id;
				}
				num = ((((ISuperResolutionAlgorithm)(left)).Priority != ((ISuperResolutionAlgorithm)(right)).Priority) ? 2 : 0);
			}
		}
	}
}
