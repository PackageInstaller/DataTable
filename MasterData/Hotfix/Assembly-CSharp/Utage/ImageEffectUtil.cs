using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public static class ImageEffectUtil
{
	private class ImageEffectPattern
	{
		public string type;

		public Type componentType;

		public Shader[] shaders;

		internal ImageEffectPattern(string type, Type componentType, Shader[] shaders)
		{
			this.type = type;
			this.componentType = componentType;
			this.shaders = shaders;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public string type;

		public _003C_003Ec__DisplayClass2_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CTryParse_003Eb__0(ImageEffectPattern x)
		{
			return x.type == type;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public Type ComponentType;

		public _003C_003Ec__DisplayClass3_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CToImageEffectType_003Eb__0(ImageEffectPattern x)
		{
			return x.componentType == ComponentType;
		}
	}

	private static List<ImageEffectPattern> patterns = new List<ImageEffectPattern>
	{
		new ImageEffectPattern(ImageEffectType.ColorFade.ToString(), typeof(ColorFade), new Shader[1] { Shader.Find(ShaderManager.ColorFade) }),
		new ImageEffectPattern(ImageEffectType.Bloom.ToString(), typeof(Bloom), new Shader[1] { Shader.Find(ShaderManager.BloomName) }),
		new ImageEffectPattern(ImageEffectType.Blur.ToString(), typeof(Blur), new Shader[1] { Shader.Find(ShaderManager.BlurName) }),
		new ImageEffectPattern(ImageEffectType.Mosaic.ToString(), typeof(Mosaic), new Shader[1] { Shader.Find(ShaderManager.MosaicName) }),
		new ImageEffectPattern(ImageEffectType.GrayScale.ToString(), typeof(Grayscale), new Shader[1] { Shader.Find(ShaderManager.GrayScaleName) }),
		new ImageEffectPattern(ImageEffectType.MotionBlur.ToString(), typeof(MotionBlur), new Shader[1] { Shader.Find(ShaderManager.MotionBlurName) }),
		new ImageEffectPattern(ImageEffectType.ScreenOverlay.ToString(), typeof(ScreenOverlay), new Shader[1] { Shader.Find(ShaderManager.BlendModesOverlayName) }),
		new ImageEffectPattern(ImageEffectType.Sepia.ToString(), typeof(SepiaTone), new Shader[1] { Shader.Find(ShaderManager.SepiatoneName) }),
		new ImageEffectPattern(ImageEffectType.NegaPosi.ToString(), typeof(NegaPosi), new Shader[1] { Shader.Find(ShaderManager.NegaPosiName) }),
		new ImageEffectPattern(ImageEffectType.FishEye.ToString(), typeof(FishEye), new Shader[1] { Shader.Find(ShaderManager.FisheyeName) }),
		new ImageEffectPattern(ImageEffectType.Twirl.ToString(), typeof(Twirl), new Shader[1] { Shader.Find(ShaderManager.TwirlName) }),
		new ImageEffectPattern(ImageEffectType.Vortex.ToString(), typeof(Vortex), new Shader[1] { Shader.Find(ShaderManager.VortexName) }),
		new ImageEffectPattern(ImageEffectType.RuleFade.ToString(), typeof(RuleFade), new Shader[1] { Shader.Find(ShaderManager.RuleFadeName) })
	};

	public static bool SupportsImageEffects => true;

	public static bool SupportsRenderTextures => true;

	public static bool SupportsDepth => SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth);

	public static bool SupportsHDRTextures => SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf);

	public static bool SupportDX11
	{
		get
		{
			if (SystemInfo.graphicsShaderLevel >= 50)
			{
				return SystemInfo.supportsComputeShaders;
			}
			return false;
		}
	}

	internal static bool TryParse(string type, out Type ComponentType, out Shader[] Shaders)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals2.type = type;
		ImageEffectPattern imageEffectPattern = patterns.Find((ImageEffectPattern x) => x.type == CS_0024_003C_003E8__locals2.type);
		if (imageEffectPattern == null)
		{
			ComponentType = null;
			Shaders = null;
			return false;
		}
		ComponentType = imageEffectPattern.componentType;
		Shaders = imageEffectPattern.shaders;
		return true;
	}

	internal static string ToImageEffectType(Type ComponentType)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals2.ComponentType = ComponentType;
		ImageEffectPattern imageEffectPattern = patterns.Find((ImageEffectPattern x) => x.componentType == CS_0024_003C_003E8__locals2.ComponentType);
		if (imageEffectPattern == null)
		{
			return "";
		}
		return imageEffectPattern.type;
	}

	internal static bool TryGetComonentCreateIfMissing(string type, out ImageEffectBase component, out bool alreadyEnabled, GameObject target)
	{
		alreadyEnabled = false;
		if (!TryParse(type, out var ComponentType, out var Shaders))
		{
			Debug.LogError(type + " is not find in Image effect patterns");
			component = null;
			return false;
		}
		component = target.GetComponent(ComponentType) as ImageEffectBase;
		if (component == null)
		{
			component = target.gameObject.AddComponent(ComponentType) as ImageEffectBase;
			component.SetShaders(Shaders);
		}
		else
		{
			alreadyEnabled = component.enabled;
		}
		return true;
	}

	public static void RenderDistortion(Material material, RenderTexture source, RenderTexture destination, float angle, Vector2 center, Vector2 radius)
	{
		if (source.texelSize.y < 0f)
		{
			center.y = 1f - center.y;
			angle = 0f - angle;
		}
		Matrix4x4 value = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 0f, angle), Vector3.one);
		material.SetMatrix("_RotationMatrix", value);
		material.SetVector("_CenterRadius", new Vector4(center.x, center.y, radius.x, radius.y));
		material.SetFloat("_Angle", angle * ((float)Math.PI / 180f));
		Graphics.Blit(source, destination, material);
	}
}
