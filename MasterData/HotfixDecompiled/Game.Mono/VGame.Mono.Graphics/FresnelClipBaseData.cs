namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class FresnelClipBaseData : MaterialClipBaseData
	{
		public MaterialVFXColorValue FresnelColor = new MaterialVFXColorValue
		{
			ConstantValue = Color.white
		};

		public bool FresnelRim;

		public MaterialVFXFloatValue FresnelBlend = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		public MaterialVFXFloatValue FresnelScope = new MaterialVFXFloatValue
		{
			ConstantValue = 1671585825
		};

		public MaterialVFXFloatValue FresnelRimSoft;

		public MaterialVFXFloatValue FresnelReverse = new MaterialVFXFloatValue
		{
			ConstantValue = 755033775
		};

		public override string DisplayName => "菲涅尔";

		private unsafe FresnelEffectParams Sample(float normalizedTime)
		{
			return new FresnelEffectParams
			{
				FresnelColor = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelColor)))->Evaluate((normalizedTime)),
				FresnelRim = FresnelRim,
				FresnelBlend = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelBlend)))->Evaluate((normalizedTime)),
				FresnelScope = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelScope)))->Evaluate((normalizedTime)),
				FresnelRimSoft = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelRimSoft)))->Evaluate((normalizedTime)),
				FresnelReverse = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelReverse)))->Evaluate((normalizedTime))
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			FresnelEffectOverride fresnelEffectOverride = ((CharMaterialController)(controller)).AddFresnelOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			fresnelEffectOverride.Parameters = ((FresnelClipBaseData)(this)).Sample((normalizedTime));
			return fresnelEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 0;
			FresnelEffectOverride fresnelEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					fresnelEffectOverride = group as FresnelEffectOverride;
					if (fresnelEffectOverride != null)
					{
						break;
					}
					return;
				case 1:
					fresnelEffectOverride.Parameters = ((FresnelClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 1;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseFresnelEffect;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			controller.UseFresnelEffect = enabled;
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.FresnelOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.FresnelOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalFresnelParams((((FresnelClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalFresnelParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalFresnelParams(((FresnelEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new FresnelClipBaseData
			{
				FresnelColor = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelColor)))->Clone(),
				FresnelRim = FresnelRim,
				FresnelBlend = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelBlend)))->Clone(),
				FresnelScope = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelScope)))->Clone(),
				FresnelRimSoft = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelRimSoft)))->Clone(),
				FresnelReverse = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref FresnelReverse)))->Clone(),
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
