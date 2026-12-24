namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class SilhouetteClipBaseData : MaterialClipBaseData
	{
		public Material Material;

		[Tooltip("X/Y 为屏幕宽高比例，X 向右、Y 向上；Z 为观察空间偏移，正值靠近相机。")]
		public Vector3 Offset;

		[Tooltip("围绕角色节点的屏幕缩放，1 为原尺寸，0 不绘制。")]
		public MaterialVFXFloatValue Scale = new MaterialVFXFloatValue
		{
			ConstantValue = 1908845755
		};

		public bool WriteCharacterMask;

		public override string DisplayName => "剪影";

		public override bool UsesMaterialTypes => (byte)(1) != 0;

		private unsafe SilhouetteEffectParams Sample(float normalizedTime)
		{
			return new SilhouetteEffectParams
			{
				Material = Material,
				Offset = Offset,
				Scale = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Scale)))->Evaluate((normalizedTime)),
				WriteCharacterMask = WriteCharacterMask
			};
		}

		public override EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime)
		{
			int num = 0;
			SilhouetteEffectOverride silhouetteEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					silhouetteEffectOverride.Parameters = ((SilhouetteClipBaseData)(this)).Sample((normalizedTime));
					break;
				default:
					silhouetteEffectOverride = ((CharMaterialController)(controller)).AddSilhouetteOverride((HashSet<CharMaterialController.MaterialType>)(materialTypes));
					if (silhouetteEffectOverride != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return silhouetteEffectOverride;
		}

		public override void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime)
		{
			int num = 1;
			SilhouetteEffectOverride silhouetteEffectOverride = default;
			while (true)
			{
				switch (num)
				{
				default:
					silhouetteEffectOverride = group as SilhouetteEffectOverride;
					if (silhouetteEffectOverride != null)
					{
						break;
					}
					return;
				case 0:
					silhouetteEffectOverride.Parameters = ((SilhouetteClipBaseData)(this)).Sample((normalizedTime));
					return;
				}
				num = 0;
			}
		}

		public override bool GetEffectEnabled(CharMaterialController controller)
		{
			return controller.UseSilhouette;
		}

		public override void SetEffectEnabled(CharMaterialController controller, bool enabled)
		{
			((CharMaterialController)(controller)).SetSilhouetteEnabled(((enabled ? ((byte)1) : ((byte)0))) != 0);
		}

		public override bool GetOnlyUseAdvance(CharMaterialController controller)
		{
			return (byte)(0) != 0;
		}

		public override void SetOnlyUseAdvance(CharMaterialController controller, bool enabled)
		{
		}

		public override void SetGlobal(CharMaterialController c, float t)
		{
			((CharMaterialController)(c)).ApplyGlobalSilhouetteParams((((SilhouetteClipBaseData)(this)).Sample((t))));
		}

		public override object GetGlobal(CharMaterialController c)
		{
			return ((CharMaterialController)(c)).BuildGlobalSilhouetteParams();
		}

		public override void RestoreGlobal(CharMaterialController c, object snapshot)
		{
			((CharMaterialController)(c)).ApplyGlobalSilhouetteParams(((SilhouetteEffectParams)snapshot));
		}

		public unsafe override MaterialClipBaseData Clone()
		{
			return new SilhouetteClipBaseData
			{
				Material = Material,
				Offset = Offset,
				Scale = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Scale)))->Clone(),
				WriteCharacterMask = WriteCharacterMask
			};
		}
	}
}
