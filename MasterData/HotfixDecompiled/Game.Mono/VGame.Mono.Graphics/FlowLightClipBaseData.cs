namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class FlowLightClipBaseData : MaterialClipBaseData
	{
		public MaterialVFXColorValue FlowLightColor = new MaterialVFXColorValue
		{
			ConstantValue = Color.white
		};

		public Texture2D FlowLightTex;

		public MaterialVFXVector4Value FlowLightTexScaleOffset = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXTexTransformValue FlowLightTransform;

		public UVChannel FlowLightTexUV;

		public EffectWrapMode FlowLightTexWrapMode = (EffectWrapMode)3;

		public FlowRGBChannel FlowLightRGBChannel;

		public EffectUVSampleMode FlowLightUvMode;

		public WorldAxis FlowLightTexWorld;

		public bool EnableFlowLightMask;

		public Texture2D FlowLightMask;

		public MaterialVFXVector4Value FlowLightMaskScaleOffset = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXTexTransformValue FlowLightMaskTransform;

		public UVChannel FlowLightMaskUV;

		public EffectWrapMode FlowLightMaskWrapMode = (EffectWrapMode)3;

		public RGBAChannel FlowLightMaskRGBChannel;

		public EffectUVSampleMode FlowLightMaskUvMode;

		public WorldAxis FlowLightMaskWorld;

		public MaterialVFXFloatValue FlowLightStrength = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		public MaterialVFXFloatValue FlowLightMixing = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		public MaterialVFXFloatValue MainColStrength = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		private bool IsWorldUvMode => FlowLightUvMode == (EffectUVSampleMode)(1);

		private bool IsFlowLightMaskWorldUvMode
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return FlowLightMaskUvMode == (EffectUVSampleMode)ExprUtility.Xor((-2097817526), (-2097817525));
					case 1:
						return (byte)(0) != 0;
					}
					num = (EnableFlowLightMask ? 2 : 1);
				}
			}
		}

		public override string DisplayName => "特效流光";

		private unsafe FlowLightEffectParams Sample(float normalizedTime)
		{
			return new FlowLightEffectParams
			{
				FlowLightColor = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightColor)))->Evaluate((normalizedTime)),
				FlowLightTex = FlowLightTex,
				FlowLightTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightTransform)))->Evaluate((normalizedTime)),
				FlowLightTexScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightTexScaleOffset)))->Evaluate((normalizedTime)),
				FlowLightTexUV = FlowLightTexUV,
				FlowLightTexWrapMode = FlowLightTexWrapMode,
				FlowLightRGBChannel = FlowLightRGBChannel,
				FlowLightUvMode = FlowLightUvMode,
				FlowLightTexWorld = FlowLightTexWorld,
				FlowLightStrength = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightStrength)))->Evaluate((normalizedTime)),
				FlowLightMixing = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightMixing)))->Evaluate((normalizedTime)),
				MainColStrength = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref MainColStrength)))->Evaluate((normalizedTime)),
				EnableFlowLightMask = EnableFlowLightMask,
				FlowLightMask = new FlowLightMaskParams
				{
					FlowLightMask = FlowLightMask,
					FlowLightMaskScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightMaskScaleOffset)))->Evaluate((normalizedTime)),
					FlowLightMaskTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightMaskTransform)))->Evaluate((normalizedTime)),
					FlowLightMaskUV = FlowLightMaskUV,
					FlowLightMaskWrapMode = FlowLightMaskWrapMode,
					FlowLightMaskRGBChannel = FlowLightMaskRGBChannel,
					FlowLightMaskUvMode = FlowLightMaskUvMode,
					FlowLightMaskWorld = FlowLightMaskWorld
				}
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			FlowLightEffectOverride flowLightEffectOverride = ((CharMaterialController)(controller)).AddFlowLightOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			flowLightEffectOverride.Parameters = ((FlowLightClipBaseData)(this)).Sample((normalizedTime));
			return flowLightEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 1;
			FlowLightEffectOverride flowLightEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					flowLightEffectOverride = group as FlowLightEffectOverride;
					if (flowLightEffectOverride != null)
					{
						break;
					}
					return;
				case 0:
					flowLightEffectOverride.Parameters = ((FlowLightClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 0;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseFlowLightEffect;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			controller.UseFlowLightEffect = enabled;
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.FlowLightOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.FlowLightOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalFlowLightParams((((FlowLightClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalFlowLightParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalFlowLightParams(((FlowLightEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new FlowLightClipBaseData
			{
				FlowLightColor = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightColor)))->Clone(),
				FlowLightTex = FlowLightTex,
				FlowLightTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightTransform)))->Clone(),
				FlowLightTexScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightTexScaleOffset)))->Clone(),
				FlowLightTexUV = FlowLightTexUV,
				FlowLightTexWrapMode = FlowLightTexWrapMode,
				FlowLightRGBChannel = FlowLightRGBChannel,
				FlowLightUvMode = FlowLightUvMode,
				FlowLightTexWorld = FlowLightTexWorld,
				FlowLightStrength = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightStrength)))->Clone(),
				FlowLightMixing = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightMixing)))->Clone(),
				MainColStrength = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref MainColStrength)))->Clone(),
				EnableFlowLightMask = EnableFlowLightMask,
				FlowLightMask = FlowLightMask,
				FlowLightMaskScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightMaskScaleOffset)))->Clone(),
				FlowLightMaskTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FlowLightMaskTransform)))->Clone(),
				FlowLightMaskUV = FlowLightMaskUV,
				FlowLightMaskWrapMode = FlowLightMaskWrapMode,
				FlowLightMaskRGBChannel = FlowLightMaskRGBChannel,
				FlowLightMaskUvMode = FlowLightMaskUvMode,
				FlowLightMaskWorld = FlowLightMaskWorld,
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
