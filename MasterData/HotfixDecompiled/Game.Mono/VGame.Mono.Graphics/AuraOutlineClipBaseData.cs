namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class AuraOutlineClipBaseData : MaterialClipBaseData
	{
		public MaterialVFXColorValue AuraColor = new MaterialVFXColorValue
		{
			ConstantValue = new Color(1913848805, 1913848805, 1908845755, 1908845755)
		};

		public MaterialVFXFloatValue OutlineWidth = new MaterialVFXFloatValue
		{
			ConstantValue = 1913848805
		};

		public Texture2D MaskTex;

		public Vector2 MaskTiling = Vector2.one;

		public Vector2 MaskOffset = Vector2.zero;

		public Vector2 MaskFlowSpeed = Vector2.zero;

		public float MaskRotation;

		public UVChannel MaskUV;

		public EffectWrapMode MaskWrapMode = (EffectWrapMode)3;

		public RGBAChannel MaskRGBChannel;

		public EffectUVSampleMode MaskUvMode;

		public WorldAxis MaskWorld;

		public bool MaskInvert;

		public override string DisplayName => "Aura描边";

		private bool IsWorldUvMode => MaskUvMode == (EffectUVSampleMode)ExprUtility.Xor((-2097817526), (-2097817525));

		private unsafe AuraOutlineEffectParams Sample(float normalizedTime)
		{
			return new AuraOutlineEffectParams
			{
				AuraColor = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref AuraColor)))->Evaluate((normalizedTime)),
				OutlineWidth = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref OutlineWidth)))->Evaluate((normalizedTime)),
				MaskTex = MaskTex,
				MaskTiling = MaskTiling,
				MaskOffset = MaskOffset,
				MaskFlowSpeed = MaskFlowSpeed,
				MaskRotation = MaskRotation,
				MaskUV = MaskUV,
				MaskWrapMode = MaskWrapMode,
				MaskRGBChannel = MaskRGBChannel,
				MaskUvMode = MaskUvMode,
				MaskWorld = MaskWorld,
				MaskInvert = MaskInvert
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			AuraOutlineEffectOverride auraOutlineEffectOverride = ((CharMaterialController)(controller)).AddAuraOutlineOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
			auraOutlineEffectOverride.Parameters = ((AuraOutlineClipBaseData)(this)).Sample((normalizedTime));
			return auraOutlineEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 0;
			AuraOutlineEffectOverride auraOutlineEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					auraOutlineEffectOverride = group as AuraOutlineEffectOverride;
					if (auraOutlineEffectOverride != null)
					{
						break;
					}
					return;
				case 1:
					auraOutlineEffectOverride.Parameters = ((AuraOutlineClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 1;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Behaviour)(controller.charAuraOutlineController)).enabled;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((UnityEngine.Object)(controller.charAuraOutlineController) != (UnityEngine.Object)(null) ? 2 : 0);
			}
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Behaviour)(controller.charAuraOutlineController)).enabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				if ((UnityEngine.Object)(controller.charAuraOutlineController) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return controller.AuraOutlineOnlyUseAdvance;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
			controller.AuraOutlineOnlyUseAdvance = enabled;
		}

		public override void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
			((CharMaterialController)(controller)).ApplyGlobalAuraOutlineParams((((AuraOutlineClipBaseData)(this)).Sample((normalizedTime))));
		}

		public override object GetGlobal(CharMaterialController controller)
		{
			return ((CharMaterialController)(controller)).BuildGlobalAuraOutlineParams();
		}

		public override void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
			((CharMaterialController)(controller)).ApplyGlobalAuraOutlineParams(((AuraOutlineEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new AuraOutlineClipBaseData
			{
				AuraColor = ((MaterialVFXColorValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref AuraColor)))->Clone(),
				OutlineWidth = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref OutlineWidth)))->Clone(),
				MaskTex = MaskTex,
				MaskTiling = MaskTiling,
				MaskOffset = MaskOffset,
				MaskFlowSpeed = MaskFlowSpeed,
				MaskRotation = MaskRotation,
				MaskUV = MaskUV,
				MaskWrapMode = MaskWrapMode,
				MaskRGBChannel = MaskRGBChannel,
				MaskUvMode = MaskUvMode,
				MaskWorld = MaskWorld,
				MaskInvert = MaskInvert,
				OnlyUseAdvance = OnlyUseAdvance
			};
		}
	}
}
