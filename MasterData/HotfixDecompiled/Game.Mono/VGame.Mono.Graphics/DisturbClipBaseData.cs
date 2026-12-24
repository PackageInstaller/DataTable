namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class DisturbClipBaseData : MaterialClipBaseData
	{
		public MaterialVFXTextureValue DisturbNoiseTex;

		public MaterialVFXFloatValue DisturbInt;

		public MaterialVFXFloatValue DisturbSpeed = new MaterialVFXFloatValue
		{
			ConstantValue = 1671585825
		};

		public MaterialVFXColorValue DisturbColor1 = new MaterialVFXColorValue
		{
			ConstantValue = Color.white
		};

		public MaterialVFXColorValue DisturbColor2 = new MaterialVFXColorValue
		{
			ConstantValue = Color.white
		};

		public MaterialVFXVector4Value DisturbNoiseRScaleAndSpeed = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXVector4Value DisturbNoiseBScaleAndSpeed = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXVector4Value DisturbNoiseAScaleAndSpeed = new MaterialVFXVector4Value
		{
			ConstantValue = new Vector4(1908845755, 1908845755, 1913848805, 1913848805)
		};

		public MaterialVFXFloatValue DisturbNoiseIntensity;

		public override string DisplayName => "抖动";

		private unsafe DisturbEffectParams Sample(float normalizedTime)
		{
			return new DisturbEffectParams
			{
				DisturbNoiseTex = ((MaterialVFXTextureValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseTex)))->Evaluate((normalizedTime)),
				DisturbInt = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbInt)))->Evaluate((normalizedTime)),
				DisturbSpeed = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbSpeed)))->Evaluate((normalizedTime)),
				DisturbColor1 = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbColor1)))->Evaluate((normalizedTime)),
				DisturbColor2 = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbColor2)))->Evaluate((normalizedTime)),
				DisturbNoiseRScaleAndSpeed = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseRScaleAndSpeed)))->Evaluate((normalizedTime)),
				DisturbNoiseBScaleAndSpeed = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseBScaleAndSpeed)))->Evaluate((normalizedTime)),
				DisturbNoiseAScaleAndSpeed = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseAScaleAndSpeed)))->Evaluate((normalizedTime)),
				DisturbNoiseIntensity = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseIntensity)))->Evaluate((normalizedTime))
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			DisturbEffectOverride disturbEffectOverride = ((CharMaterialController)(controller)).AddDisturbOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			disturbEffectOverride.Parameters = ((DisturbClipBaseData)(this)).Sample((normalizedTime));
			return disturbEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 0;
			DisturbEffectOverride disturbEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					disturbEffectOverride = group as DisturbEffectOverride;
					if (disturbEffectOverride != null)
					{
						break;
					}
					return;
				case 1:
					disturbEffectOverride.Parameters = ((DisturbClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 1;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseDisturb;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			controller.UseDisturb = enabled;
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.DisturbOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.DisturbOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalDisturbParams((((DisturbClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalDisturbParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalDisturbParams(((DisturbEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new DisturbClipBaseData
			{
				DisturbNoiseTex = ((MaterialVFXTextureValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseTex)))->Clone(),
				DisturbInt = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbInt)))->Clone(),
				DisturbSpeed = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbSpeed)))->Clone(),
				DisturbColor1 = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbColor1)))->Clone(),
				DisturbColor2 = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbColor2)))->Clone(),
				DisturbNoiseRScaleAndSpeed = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseRScaleAndSpeed)))->Clone(),
				DisturbNoiseBScaleAndSpeed = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseBScaleAndSpeed)))->Clone(),
				DisturbNoiseAScaleAndSpeed = ((MaterialVFXVector4Value*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseAScaleAndSpeed)))->Clone(),
				DisturbNoiseIntensity = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref DisturbNoiseIntensity)))->Clone(),
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
