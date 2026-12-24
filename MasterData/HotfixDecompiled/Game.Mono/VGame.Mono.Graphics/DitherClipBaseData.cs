namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class DitherClipBaseData : MaterialClipBaseData
	{
		public MaterialVFXVector4Value DitherScaleOffset = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXTexTransformValue DitherTransform;

		public MaterialVFXFloatValue DitherAlpha;

		public override string DisplayName => "Dither 溶解";

		private unsafe DitherEffectParams Sample(float normalizedTime)
		{
			return new DitherEffectParams
			{
				DitherScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DitherScaleOffset)))->Evaluate((normalizedTime)),
				DitherTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DitherTransform)))->Evaluate((normalizedTime)),
				DitherAlpha = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DitherAlpha)))->Evaluate((normalizedTime))
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			DitherEffectOverride ditherEffectOverride = ((CharMaterialController)(controller)).AddDitherOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			ditherEffectOverride.Parameters = ((DitherClipBaseData)(this)).Sample((normalizedTime));
			return ditherEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 1;
			DitherEffectOverride ditherEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					ditherEffectOverride = group as DitherEffectOverride;
					if (ditherEffectOverride != null)
					{
						break;
					}
					return;
				case 0:
					ditherEffectOverride.Parameters = ((DitherClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 0;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseDitherEffect;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			controller.UseDitherEffect = enabled;
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.DitherOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.DitherOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalDitherParams((((DitherClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalDitherParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalDitherParams(((DitherEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new DitherClipBaseData
			{
				DitherScaleOffset = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DitherScaleOffset)))->Clone(),
				DitherTransform = ((MaterialVFXTexTransformValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DitherTransform)))->Clone(),
				DitherAlpha = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DitherAlpha)))->Clone(),
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
