namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class DynamicSmearClipBaseData : MaterialClipBaseData
	{
		public DynamicSmearProfile Profile;

		public DynamicSmearBinding Binding;

		public MaterialVFXFloatValue Intensity = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		public override string DisplayName => "速度线";

		public override bool UsesMaterialTypes => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public unsafe override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			return ((CharMaterialController)(controller)).AddDynamicSmearOverride((DynamicSmearProfile)(Profile), (DynamicSmearBinding)(Binding), (((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Intensity)))->Evaluate((normalizedTime))));
		}

		public unsafe override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 0;
			DynamicSmearEffectOverride dynamicSmearEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					dynamicSmearEffectOverride = group as DynamicSmearEffectOverride;
					if (dynamicSmearEffectOverride != null)
					{
						break;
					}
					return;
				case 1:
					dynamicSmearEffectOverride.Weight = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Intensity)))->Evaluate((normalizedTime));
					return;
				}
				num = 1;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseDynamicSmear;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			((CharMaterialController)(controller)).SetDynamicSmearEnabled(((enabled ? ((byte)1) : ((byte)0))) != 0);
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return (byte)(0) != 0;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new DynamicSmearClipBaseData
			{
				Profile = Profile,
				Binding = Binding,
				Intensity = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Intensity)))->Clone()
			};
		}
	}
}
