namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class RampColorClipBaseData : MaterialClipBaseData
	{
		public Texture2D RampColorTex;

		public MaterialVFXVector4Value RampColorTilingOffset = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXTexTransformValue RampColorTransform;

		public UVChannel RampColorUV;

		public EffectWrapMode RampColorWrapMode = (EffectWrapMode)3;

		public FlowRGBChannel RampColorRGBChannel;

		public EffectUVSampleMode RampColorUvMode;

		public WorldAxis RampColorWorld;

		public RampIsFor RampIsFor;

		public MaterialVFXFloatValue RampColorStrength = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		public MaterialVFXColorValue RampCol = new MaterialVFXColorValue
		{
			ConstantValue = Color.white
		};

		public MaterialVFXFloatValue RampColorBlend = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		private bool IsWorldUvMode => RampColorUvMode == (EffectUVSampleMode)ExprUtility.Xor((-2097817526), (-2097817525));

		public override string DisplayName => "Ramp颜色";

		private unsafe RampColorEffectParams Sample(float normalizedTime)
		{
			return new RampColorEffectParams
			{
				RampColorTex = RampColorTex,
				RampColorTilingOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorTilingOffset)))->Evaluate((normalizedTime)),
				RampColorTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorTransform)))->Evaluate((normalizedTime)),
				RampColorUV = RampColorUV,
				RampColorWrapMode = RampColorWrapMode,
				RampColorRGBChannel = RampColorRGBChannel,
				RampColorUvMode = RampColorUvMode,
				RampColorWorld = RampColorWorld,
				RampIsFor = RampIsFor,
				RampColorStrength = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorStrength)))->Evaluate((normalizedTime)),
				RampCol = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampCol)))->Evaluate((normalizedTime)),
				RampColorBlend = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorBlend)))->Evaluate((normalizedTime))
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			RampColorEffectOverride rampColorEffectOverride = ((CharMaterialController)(controller)).AddRampColorOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			rampColorEffectOverride.Parameters = ((RampColorClipBaseData)(this)).Sample((normalizedTime));
			return rampColorEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 0;
			RampColorEffectOverride rampColorEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					rampColorEffectOverride = group as RampColorEffectOverride;
					if (rampColorEffectOverride != null)
					{
						break;
					}
					return;
				case 1:
					rampColorEffectOverride.Parameters = ((RampColorClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 1;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseRampColorEffect;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			controller.UseRampColorEffect = enabled;
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.RampOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.RampOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalRampColorParams((((RampColorClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalRampColorParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalRampColorParams(((RampColorEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new RampColorClipBaseData
			{
				RampColorTex = RampColorTex,
				RampColorTilingOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorTilingOffset)))->Clone(),
				RampColorTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorTransform)))->Clone(),
				RampColorUV = RampColorUV,
				RampColorWrapMode = RampColorWrapMode,
				RampColorRGBChannel = RampColorRGBChannel,
				RampColorUvMode = RampColorUvMode,
				RampColorWorld = RampColorWorld,
				RampIsFor = RampIsFor,
				RampColorStrength = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorStrength)))->Clone(),
				RampCol = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampCol)))->Clone(),
				RampColorBlend = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref RampColorBlend)))->Clone(),
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
