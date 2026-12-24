namespace YIUIFramework
{
	internal struct UIEffectMaterialKey : IEquatable<UIEffectMaterialKey>
	{
		internal float BlurDistance;

		internal Texture2D OverlayTexture;

		internal ColorModeEnum OverlayColorMode;

		internal float OverlaySpeed;

		internal bool EnableInnerBevel;

		internal Color HighlightColor;

		internal ColorModeEnum HighlightColorMode;

		internal Color ShadowColor;

		internal ColorModeEnum ShadowColorMode;

		internal Vector2 HighlightOffset;

		internal byte GrayScale;

		public bool Equals(UIEffectMaterialKey o)
		{
			if (WrappersManagerImpl.IsPatched(1212))
			{
				return WrappersManagerImpl.GetPatch(1212).__Gen_Wrap_271(ref this, o);
			}
			if (BlurDistance != o.BlurDistance)
			{
				return false;
			}
			if (OverlayTexture != o.OverlayTexture)
			{
				return false;
			}
			if (OverlayColorMode != o.OverlayColorMode)
			{
				return false;
			}
			if (OverlaySpeed != o.OverlaySpeed)
			{
				return false;
			}
			if (EnableInnerBevel != o.EnableInnerBevel)
			{
				return false;
			}
			if (HighlightColor != o.HighlightColor)
			{
				return false;
			}
			if (HighlightColorMode != o.HighlightColorMode)
			{
				return false;
			}
			if (ShadowColor != o.ShadowColor)
			{
				return false;
			}
			if (ShadowColorMode != o.ShadowColorMode)
			{
				return false;
			}
			if (HighlightOffset != o.HighlightOffset)
			{
				return false;
			}
			if (GrayScale != o.GrayScale)
			{
				return false;
			}
			return true;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(2659))
			{
				return WrappersManagerImpl.GetPatch(2659).__Gen_Wrap_535(ref this);
			}
			int num = BlurDistance.GetHashCode();
			if (OverlayTexture != null)
			{
				num = (397 * num) ^ OverlayTexture.GetHashCode();
			}
			num = (397 * num) ^ OverlayColorMode.GetHashCode();
			num = (397 * num) ^ OverlaySpeed.GetHashCode();
			num = (397 * num) ^ EnableInnerBevel.GetHashCode();
			num = (397 * num) ^ HighlightColor.GetHashCode();
			num = (397 * num) ^ HighlightColorMode.GetHashCode();
			num = (397 * num) ^ ShadowColor.GetHashCode();
			num = (397 * num) ^ ShadowColorMode.GetHashCode();
			num = (397 * num) ^ HighlightOffset.GetHashCode();
			return (397 * num) ^ GrayScale.GetHashCode();
		}

		internal Material CreateMaterial()
		{
			if (WrappersManagerImpl.IsPatched(2660))
			{
				return WrappersManagerImpl.GetPatch(2660).__Gen_Wrap_536(ref this);
			}
			if (BlurDistance == 0f && OverlayTexture == null && !EnableInnerBevel && GrayScale == 0)
			{
				return null;
			}
			Shader shader = YIUILoader.Instance.LoadAsset<Shader>("UI/UI-Effect.shader");
			if (shader == null)
			{
				UnityEngine.Debug.LogError("Can not found shader: 'YIUI/UIEffect'");
				return null;
			}
			Material material = new Material(shader);
			if (BlurDistance > 0f)
			{
				material.EnableKeyword("UIEFFECT_BLUR");
				material.SetFloat("_BlurDistance", BlurDistance);
			}
			if (OverlayTexture != null)
			{
				if (OverlaySpeed > 0f)
				{
					material.EnableKeyword("UIEFFECT_OVERLAY_ANIMATION");
					material.SetFloat("_OverlaySpeed", OverlaySpeed);
				}
				else
				{
					material.EnableKeyword("UIEFFECT_OVERLAY");
				}
				material.SetTexture("_OverlayTex", OverlayTexture);
				material.SetInt("_OverlayColorMode", (int)OverlayColorMode);
			}
			if (EnableInnerBevel)
			{
				material.EnableKeyword("UIEFFECT_INNER_BEVEL");
				material.SetColor("_HighlightColor", HighlightColor);
				material.SetInt("_HighlightColorMode", (int)HighlightColorMode);
				material.SetColor("_ShadowColor", ShadowColor);
				material.SetInt("_ShadowColorMode", (int)ShadowColorMode);
				material.SetVector("_HighlightOffset", HighlightOffset);
			}
			if (GrayScale > 0)
			{
				if (GrayScale == byte.MaxValue)
				{
					material.EnableKeyword("UIEFFECT_GRAYSCALE");
				}
				else
				{
					material.EnableKeyword("UIEFFECT_GRAYSCALE_LERP");
					material.SetFloat("_GrayLerp", 1f - (float)(int)GrayScale / 255f);
				}
			}
			return material;
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
