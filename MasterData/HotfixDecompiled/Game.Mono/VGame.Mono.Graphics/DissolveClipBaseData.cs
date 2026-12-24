namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class DissolveClipBaseData : MaterialClipBaseData
	{
		public MaterialVFXTextureValue DissolveTex;

		public MaterialVFXVector4Value DissolveTexScaleOffset = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXTexTransformValue DissolveTexTransform;

		public UVChannel DissolveUV;

		public RGBAChannel DissolveTexRGBChannel;

		public EffectWrapMode DissolveTexWrapMode = (EffectWrapMode)3;

		public EffectUVSampleMode DissolveTexUvMode;

		public WorldAxis DissolveTexWorld;

		public bool EnableDissolveMask;

		public Texture2D DissolveMask;

		public MaterialVFXVector4Value DissolveMaskScaleOffset = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXTexTransformValue DissolveMaskTransform;

		public UVChannel DissolveMaskUV;

		public RGBAChannel DissolveMaskRGBChannel;

		public EffectWrapMode DissolveMaskWrapMode = (EffectWrapMode)3;

		public EffectUVSampleMode DissolveMaskUvMode;

		public WorldAxis DissolveMaskWorld;

		public MaterialVFXFloatValue DissolveMaskBlend;

		public MaterialVFXFloatValue DissolveValue;

		public bool EdgeOverrideBase;

		public MaterialVFXColorValue DissolveRangeCol = new MaterialVFXColorValue
		{
			ConstantValue = Color.white
		};

		public MaterialVFXFloatValue DissolveLightWidth;

		public MaterialVFXFloatValue EdgeHardEdge;

		private bool IsWorldUvMode => DissolveTexUvMode == (EffectUVSampleMode)(1);

		private bool IsDissolveMaskWorldUvMode
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return DissolveMaskUvMode == (EffectUVSampleMode)(1);
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!EnableDissolveMask) ? 0 : 1);
				}
			}
		}

		public override string DisplayName => "溶解";

		private unsafe DissolveEffectParams Sample(float normalizedTime)
		{
			return new DissolveEffectParams
			{
				DissolveTex = ((MaterialVFXTextureValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveTex)))->Evaluate((normalizedTime)),
				DissolveTexTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveTexTransform)))->Evaluate((normalizedTime)),
				DissolveTexScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveTexScaleOffset)))->Evaluate((normalizedTime)),
				DissolveUV = DissolveUV,
				DissolveTexWrapMode = DissolveTexWrapMode,
				DissolveTexRGBChannel = DissolveTexRGBChannel,
				DissolveTexUvMode = DissolveTexUvMode,
				DissolveTexWorld = DissolveTexWorld,
				DissolveValue = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveValue)))->Evaluate((normalizedTime)),
				EdgeOverrideBase = EdgeOverrideBase,
				DissolveRangeCol = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveRangeCol)))->Evaluate((normalizedTime)),
				DissolveLightWidth = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveLightWidth)))->Evaluate((normalizedTime)),
				EdgeHardEdge = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref EdgeHardEdge)))->Evaluate((normalizedTime)),
				EnableDissolveMask = EnableDissolveMask,
				DissolveMask = new DissolveMaskParams
				{
					DissolveMask = DissolveMask,
					DissolveMaskScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveMaskScaleOffset)))->Evaluate((normalizedTime)),
					DissolveMaskTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveMaskTransform)))->Evaluate((normalizedTime)),
					DissolveMaskUV = DissolveMaskUV,
					DissolveMaskRGBChannel = DissolveMaskRGBChannel,
					DissolveMaskWrapMode = DissolveMaskWrapMode,
					DissolveMaskUvMode = DissolveMaskUvMode,
					DissolveMaskWorld = DissolveMaskWorld,
					DissolveMaskBlend = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveMaskBlend)))->Evaluate((normalizedTime))
				}
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			DissolveEffectOverride dissolveEffectOverride = ((CharMaterialController)(controller)).AddDissolveOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			dissolveEffectOverride.Parameters = ((DissolveClipBaseData)(this)).Sample((normalizedTime));
			return dissolveEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 0;
			DissolveEffectOverride dissolveEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					dissolveEffectOverride = group as DissolveEffectOverride;
					if (dissolveEffectOverride != null)
					{
						break;
					}
					return;
				case 1:
					dissolveEffectOverride.Parameters = ((DissolveClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 1;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseDissolveEffect;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			controller.UseDissolveEffect = enabled;
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.DissolveOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.DissolveOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalDissolveParams((((DissolveClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalDissolveParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalDissolveParams(((DissolveEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new DissolveClipBaseData
			{
				DissolveTex = ((MaterialVFXTextureValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveTex)))->Clone(),
				DissolveTexTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveTexTransform)))->Clone(),
				DissolveTexScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveTexScaleOffset)))->Clone(),
				DissolveUV = DissolveUV,
				DissolveTexWrapMode = DissolveTexWrapMode,
				DissolveTexRGBChannel = DissolveTexRGBChannel,
				DissolveTexUvMode = DissolveTexUvMode,
				DissolveTexWorld = DissolveTexWorld,
				DissolveValue = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveValue)))->Clone(),
				EdgeOverrideBase = EdgeOverrideBase,
				DissolveRangeCol = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveRangeCol)))->Clone(),
				DissolveLightWidth = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveLightWidth)))->Clone(),
				EdgeHardEdge = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref EdgeHardEdge)))->Clone(),
				EnableDissolveMask = EnableDissolveMask,
				DissolveMask = DissolveMask,
				DissolveMaskScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveMaskScaleOffset)))->Clone(),
				DissolveMaskTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveMaskTransform)))->Clone(),
				DissolveMaskUV = DissolveMaskUV,
				DissolveMaskRGBChannel = DissolveMaskRGBChannel,
				DissolveMaskWrapMode = DissolveMaskWrapMode,
				DissolveMaskUvMode = DissolveMaskUvMode,
				DissolveMaskWorld = DissolveMaskWorld,
				DissolveMaskBlend = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DissolveMaskBlend)))->Clone(),
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
