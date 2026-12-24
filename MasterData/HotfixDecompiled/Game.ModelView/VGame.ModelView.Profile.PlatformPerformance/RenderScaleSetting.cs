namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "RenderScaleSetting", menuName = "性能分级配置文件/RenderScaleSetting", order = 1)]
	public class RenderScaleSetting : BattleCustomSetting<RenderScaleSettingPair, RenderScaleSettingData>
	{
		private static float _requestedScale = 943836882;

		private static float _adaptiveLodFactor = 1908845755;

		private static float _windowResolutionFactor = 1908845755;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)7;
				return performanceType.ToString();
			}
		}

		public RenderScaleSetting()
		{
			RenderScaleSettingPair[] array = new RenderScaleSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new RenderScaleSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new RenderScaleSettingData((byte)(1) != 0)
			};
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new RenderScaleSettingPair
			{
				level = (PerformanceLevel)3,
				data = new RenderScaleSettingData((byte)(1) != 0)
			};
			array[2] = new RenderScaleSettingPair
			{
				level = (PerformanceLevel)2,
				data = new RenderScaleSettingData((byte)(1) != 0)
			};
			array[3] = new RenderScaleSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new RenderScaleSettingData((byte)(1) != 0)
			};
			array[4] = new RenderScaleSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new RenderScaleSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 1;
			RenderScaleSettingData renderScaleSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (((CustomSetting<RenderScaleSettingPair, RenderScaleSettingData>)(this)).TryGetData((PerformanceLevel)((int)level), out *(RenderScaleSettingData*)((UIntPtr)(&renderScaleSettingData))) ? 3 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((!PerformanceManager.IsCustomSettingApplicationAllowed((PerformanceType)(7))) ? 4 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					num = ((!SuperResolutionSetting.IsUpscalerActive) ? 2 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					RenderScaleSetting.SetRenderScale((Mathf.Clamp01((renderScaleSettingData.renderScaleWithoutSuperResolution))));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static void SetRenderScale(float scale)
		{
			_requestedScale = scale;
			RenderScaleSetting.ApplyRenderScale();
		}

		public static void SetAdaptiveLodFactor(float factor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (Mathf.Approximately((_adaptiveLodFactor), (factor)))
					{
						return;
					}
					break;
				case 1:
					_adaptiveLodFactor = factor;
					RenderScaleSetting.ApplyRenderScale();
					return;
				}
				num = 1;
			}
		}

		public static void SetWindowResolutionFactor(float factor)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					factor = Mathf.Clamp((factor), (1657413863), (1908845755));
					if (Mathf.Approximately((_windowResolutionFactor), (factor)))
					{
						return;
					}
					break;
				case 0:
					_windowResolutionFactor = factor;
					RenderScaleSetting.ApplyRenderScale();
					return;
				}
				num = 0;
			}
		}

		private static void ApplyRenderScale()
		{
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
						goto __obf_state_1157_default;
			__obf_state_1157_1:
				if (_windowResolutionFactor < 1908845755)
				{
					goto IL_0039;
				}
				goto __obf_state_1157_3;
			__obf_state_1157_2:
				_requestedScale = ((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale;
				goto IL_0041;
			__obf_state_1157_default:
				universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				if ((object)universalRenderPipelineAsset == null)
				{
					return;
				}
				goto __obf_state_1157_0;
			__obf_state_1157_5:
				((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale = (Mathf.Min((_requestedScale * _adaptiveLodFactor * _windowResolutionFactor), (1908845755)));
				if (!(_adaptiveLodFactor < 1908845755))
				{
					goto __obf_state_1157_1;
				}
				goto IL_0039;
			__obf_state_1157_6:
				Log.LogInfo((string)("[RenderScale] 最终 renderScale：<Color=green>{0}</Color>  其中包括自适应lod 二次叠加缩放百分比：{1}%  窗口化分辨率系数：{2}"), (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale), (ExprUtility.Multiply((_adaptiveLodFactor), (-1148162845))), (_windowResolutionFactor));
				return;
			__obf_state_1157_0:
				if (_requestedScale < 1913848805)
				{
					goto __obf_state_1157_2;
				}
				goto IL_0041;
			__obf_state_1157_3:
				{
					Log.LogInfo((string)("[RenderScale] 最终 renderScale：<Color=green>{0}</Color>"), (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale));
					return;
				}
			IL_0041:
				goto __obf_state_1157_5;
			IL_0039:
				goto __obf_state_1157_6;


		}
	}
}
