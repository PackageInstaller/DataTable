namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class SuperResolutionResolver
	{
		public delegate bool ApplyPrimitiveDelegate(SuperResolutionType type, Camera cam, UniversalAdditionalCameraData camData);

		internal const SuperResolutionType AaFallbackType = SuperResolutionType.SMAA_TAA;

		public static SuperResolutionAlgorithmList GetAvailableAlgorithms()
		{
			return SuperResolutionAlgorithmRegistry.GetAvailableAlgorithms();
		}

		public unsafe static SuperResolutionType ApplyWithFallback(SuperResolutionType requested, Camera cam, UniversalAdditionalCameraData camData, ApplyPrimitiveDelegate applyPrimitive, in SuperResolutionDetailData detail, out string appliedUpscaler)
		{
			int num = 3;
			SuperResolutionAlgorithmList superResolutionAlgorithmList = default;
			int num2 = default;
			ISuperResolutionAlgorithm superResolutionAlgorithm = default;
			SuperResolutionFailureReason superResolutionFailureReason = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogWarning((string)("[SuperResolutionResolver] {0} unsupported; fallback directly to SMAA_TAA"), (SuperResolutionType)((int)requested));
					return SuperResolutionResolver.ApplyAaFallback((Camera)(cam), (UniversalAdditionalCameraData)(camData), (SuperResolutionResolver.ApplyPrimitiveDelegate)(applyPrimitive), (SuperResolutionType)(ExprUtility.Xor((-2097817526), (-2097817525))));
				case 0:
					if (!applyPrimitive(requested, cam, camData))
					{
						num = 2;
						break;
					}
					return requested;
				default:
					appliedUpscaler = string.Empty;
					if ((UnityEngine.Object)(cam) == (UnityEngine.Object)(null) || applyPrimitive == null)
					{
						return (SuperResolutionType)6;
					}
					num = ((requested == SuperResolutionType.SuperResolution) ? 4 : 0);
					break;
				case 4:
					superResolutionAlgorithmList = SuperResolutionResolver.GetAvailableAlgorithms();
					num2 = 0;
					goto IL_0258;
				case 1:
					{
						superResolutionAlgorithm = (*(SuperResolutionAlgorithmList*)((nint)(&superResolutionAlgorithmList)))[(num2)];
						SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
						bool flag;
						try
						{
							flag = 0 switch
							{
								_ => ((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).TryActivate((Camera)(cam), (UniversalAdditionalCameraData)(camData), in *(SuperResolutionDetailData*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref detail)), out *(SuperResolutionFailureReason*)((UIntPtr)(&superResolutionFailureReason))), 
							};
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								flag = (byte)(0) != 0;
								superResolutionFailureReason = (SuperResolutionFailureReason)5;
								Log.LogWarning((string)("[SuperResolutionResolver] algorithm={0} threw during activation: {1}"), (string)(((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).Name), (string)(ex2.Message));
								break;
							}
							}
						}
						num = ((!flag) ? 6 : 1);
						goto IL_019b;
					}
					IL_0258:
					num = 0;
					goto IL_019b;
					IL_019b:
					while (true)
					{
						int num4;
						switch (num)
						{
						default:
							((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).Deactivate((UniversalAdditionalCameraData)(camData));
							Log.LogWarning((string)("[SuperResolutionResolver] algorithm={0} failed reason={1}"), (string)(((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).Name), (SuperResolutionFailureReason)((int)superResolutionFailureReason));
							num = 5;
							continue;
						case 4:
							if (!BattleProfileUtil.UseBattleData)
							{
								goto IL_01ff;
							}
							num4 = 2;
							goto IL_02da;
						case 5:
							break;
						case 3:
							if (PlatformKindUtil.Current == (PlatformKind)2)
							{
								num = 4;
								continue;
							}
							goto IL_01ff;
						case 1:
							appliedUpscaler = ((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).Name;
							Log.LogInfo((string)("[SuperResolutionResolver] active algorithm={0} priority={1}"), (string)(((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).Name), (((ISuperResolutionAlgorithm)(superResolutionAlgorithm)).Priority));
							return (SuperResolutionType)(0);
						case 0:
							goto IL_02aa;
						case 2:
							num4 = 1;
							goto IL_02da;
						case 7:
							{
								SuperResolutionType superResolutionType = (SuperResolutionType)num3;
								Log.LogWarning((string)("[SuperResolutionResolver] no upscaler adapted; fallback to {0}"), (SuperResolutionType)((int)superResolutionType));
								return SuperResolutionResolver.ApplyAaFallback((Camera)(cam), (UniversalAdditionalCameraData)(camData), (SuperResolutionResolver.ApplyPrimitiveDelegate)(applyPrimitive), (SuperResolutionType)((int)superResolutionType));
							}
							IL_02da:
							num3 = num4;
							num = 7;
							continue;
							IL_01ff:
							num = 2;
							continue;
						}
						break;
						IL_02aa:
						if (num2 >= superResolutionAlgorithmList.Count)
						{
							num = 3;
							continue;
						}
						goto IL_00d6;
					}
					num2 += 1;
					goto IL_0258;
					IL_00d6:
					num = 1;
					break;
				}
			}
		}

		private static SuperResolutionType ApplyAaFallback(Camera cam, UniversalAdditionalCameraData camData, ApplyPrimitiveDelegate applyPrimitive, SuperResolutionType fallbackType = SuperResolutionType.SMAA_TAA)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
					if (applyPrimitive(fallbackType, cam, camData))
					{
						return fallbackType;
					}
					break;
				case 0:
					Log.LogError((string)("[SuperResolutionResolver] {0} fallback failed"), (SuperResolutionType)((int)fallbackType));
					return (SuperResolutionType)6;
				}
				num = 0;
			}
		}
	}
}
