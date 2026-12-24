namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class AdaptiveLodDefine
	{
		private static readonly PerformanceType[] DeprecatedReflectionTargets;

		public static ConditionLogicBase GetConditionLogic(TriggerData data)
		{
			int num = 4;
			TriggerConditionType conditionType = default;
			ConditionLogicBase result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((conditionType == (TriggerConditionType)8) ? 6 : 3);
					continue;
				case 6:
					result = new ConditionLogicPower(data);
					break;
				case 5:
					result = new ConditionLogicThermalHeadroom(data);
					break;
				default:
					result = null;
					conditionType = data.conditionType;
					num = ((conditionType != (TriggerConditionType)5) ? 1 : 0);
					continue;
				case 0:
					result = new ConditionLogicFPSAvg(data);
					break;
				case 3:
					num = ((conditionType == (TriggerConditionType)(12)) ? 5 : 2);
					continue;
				case 2:
				{
					object[] array = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[ExprUtility.Multiply((-1691519837), (0))] = data.conditionType;
					UnityEngine.Debug.LogErrorFormat((string)("未定义的条件类型逻辑： {0}"), (array));
					break;
				}
				}
				break;
			}
			return result;
		}

		public static LodFeatureBase GetLodFeature(AdaptiveLodType type)
		{
			int num = 6;
			LodFeatureBase result = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = null;
					switch (type)
					{
					case AdaptiveLodType.TargetFPS:
						num = 0;
						break;
					case AdaptiveLodType.SettingStepDown:
						num = 5;
						break;
					case AdaptiveLodType.Reflection:
						num = 2;
						break;
					default:
						num = 1;
						break;
					case AdaptiveLodType.RenderScale:
						num = 7;
						break;
					case AdaptiveLodType.UpscalerScale:
						num = 4;
						break;
					case AdaptiveLodType.PerObjectShadow:
						num = 3;
						break;
					case AdaptiveLodType.EffectOffScreen:
						return new LodFeatureEffectOffscreenLevel();
					}
					continue;
				case 0:
					result = new LodFeatureTargetFPS();
					break;
				case 4:
					result = new LodFeatureUpscalerScale();
					break;
				case 3:
					result = new LodFeaturePerObjectShadow();
					break;
				case 1:
				{
					object[] array = new object[1];
					array[0] = type;
					UnityEngine.Debug.LogErrorFormat((string)("未定义的LOD类型： {0}"), (array));
					break;
				}
				case 2:
					result = AdaptiveLodDefine.CreateSettingStepDown((DeprecatedReflectionTargets));
					break;
				case 7:
					result = new LodFeatureRenderScale();
					break;
				case 5:
					result = new LodFeatureSettingStepDown();
					break;
				}
				break;
			}
			return result;
		}

		private static LodFeatureSettingStepDown CreateSettingStepDown(PerformanceType[] targets)
		{
			LodFeatureSettingStepDown lodFeatureSettingStepDown = new LodFeatureSettingStepDown();
			((LodFeatureSettingStepDown)(lodFeatureSettingStepDown)).Setup((targets), (ExprUtility.Xor((-2097817526), (-2097817525))));
			return lodFeatureSettingStepDown;
		}

		public static bool IsLodTypeDeprecated(AdaptiveLodType type)
		{
			return type == (AdaptiveLodType)5;
		}

		public static bool IsSettingStepDownSupported(PerformanceType type)
		{
			return ((type == (PerformanceType)6) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsLodTypeImplemented(AdaptiveLodType type)
		{
						goto __obf_state_1191_default;
			__obf_state_1191_0:
				return (byte)(1) != 0;
			__obf_state_1191_default:
				if ((uint)type > (uint)(1))
				{
					goto __obf_state_1191_2;
				}
				goto IL_003a;
			__obf_state_1191_2:
				if ((uint)ExprUtility.Subtract(((int)type), (3)) > (uint)3)
				{
					goto __obf_state_1191_3;
				}
				goto IL_003a;
			__obf_state_1191_3:
				{
					return (byte)(0) != 0;
				}
			IL_003a:
				goto __obf_state_1191_0;


		}

		public static bool AllowMultipleEntries(AdaptiveLodType type)
		{
			return type == (AdaptiveLodType)6;
		}

		public static bool IsConditionImplemented(TriggerConditionType type)
		{
						goto __obf_state_1192_default;
			__obf_state_1192_1:
				return type == (TriggerConditionType)ExprUtility.Xor((-2121671537), (-2121671549));
			__obf_state_1192_0:
				if (type != (TriggerConditionType)5)
				{
					goto __obf_state_1192_1;
				}
				goto IL_0048;
			__obf_state_1192_default:
				if (type != (TriggerConditionType)8)
				{
					goto __obf_state_1192_0;
				}
				goto IL_0048;
			__obf_state_1192_3:
				{
					return (byte)(1) != 0;
				}
			IL_0048:
				goto __obf_state_1192_3;


		}

		static AdaptiveLodDefine()
		{
			PerformanceType[] array = new PerformanceType[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = (PerformanceType)13;
			array[1] = (PerformanceType)ExprUtility.Add((1343776737), (-1343776723));
			DeprecatedReflectionTargets = array;
		}
	}
}
