using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public class PostProcessData : ScriptableObject
{
	[Serializable]
	[ReloadGroup]
	public sealed class ShaderResources
	{
		[Reload("Shaders/PostProcessing/StopNaN.shader", ReloadAttribute.Package.Root)]
		public Shader stopNanPS;

		[Reload("Shaders/PostProcessing/EdgeDetect.shader", ReloadAttribute.Package.Root)]
		public Shader edgeDetectPS;

		public Shader opaquePS;

		[Reload("Shaders/PostProcessing/Crack.shadergraph", ReloadAttribute.Package.Root)]
		public Shader crackPS;

		[Reload("Shaders/PostProcessing/SubpixelMorphologicalAntialiasing.shader", ReloadAttribute.Package.Root)]
		public Shader subpixelMorphologicalAntialiasingPS;

		[Reload("Shaders/PostProcessing/GaussianDepthOfField.shader", ReloadAttribute.Package.Root)]
		public Shader gaussianDepthOfFieldPS;

		[Reload("Shaders/PostProcessing/BokehDepthOfField.shader", ReloadAttribute.Package.Root)]
		public Shader bokehDepthOfFieldPS;

		[Reload("Shaders/PostProcessing/CameraMotionBlur.shader", ReloadAttribute.Package.Root)]
		public Shader cameraMotionBlurPS;

		[Reload("Shaders/PostProcessing/CameraGFMotionBlur.shader", ReloadAttribute.Package.Root)]
		public Shader cameraGFMotionBlurPS;

		[Reload("Shaders/PostProcessing/CameraRadialBlur.shader", ReloadAttribute.Package.Root)]
		public Shader cameraRadialBlurPS;

		[Reload("Shaders/PostProcessing/PaniniProjection.shader", ReloadAttribute.Package.Root)]
		public Shader paniniProjectionPS;

		[Reload("Shaders/PostProcessing/LutBuilderLdr.shader", ReloadAttribute.Package.Root)]
		public Shader lutBuilderLdrPS;

		[Reload("Shaders/PostProcessing/LutBuilderHdr.shader", ReloadAttribute.Package.Root)]
		public Shader lutBuilderHdrPS;

		[Reload("Shaders/PostProcessing/Bloom.shader", ReloadAttribute.Package.Root)]
		public Shader bloomPS;

		public Shader lightShaftPS;

		public Shader screenSpaceAmbientOcclusionPS;

		public ComputeShader groundTruthAmbientOcclusionCS;

		[Reload("Shaders/PostProcessing/EyeAdaptation.shader", ReloadAttribute.Package.Root)]
		public Shader eyeAdaptationPS;

		[Reload("Shaders/PostProcessing/AnamorphicFlares.shader", ReloadAttribute.Package.Root)]
		public Shader anamorphicFlaresPS;

		[Reload("Shaders/PostProcessing/CameraMotionVectorsShader.shader", ReloadAttribute.Package.Root)]
		public Shader cameraMotionVectorsShader;

		[Reload("Shaders/PostProcessing/TemporalAntiAliasing.shader", ReloadAttribute.Package.Root)]
		public Shader temporalAntiAliasingPS;

		[Reload("Shaders/PostProcessing/ScanLineEx.shader", ReloadAttribute.Package.Root)]
		public Shader scanLineExPS;

		[Reload("Shaders/PostProcessing/FogOfWar.shader", ReloadAttribute.Package.Root)]
		public Shader fogOfWar;

		[Reload("Shaders/PostProcessing/SceneGaussianBlur.shader", ReloadAttribute.Package.Root)]
		public Shader sceneGaussianBlur;

		[Reload("Shaders/PostProcessing/UberPost.shader", ReloadAttribute.Package.Root)]
		public Shader uberPostPS;

		[Reload("Shaders/PostProcessing/FinalPost.shader", ReloadAttribute.Package.Root)]
		public Shader finalPostPassPS;

		[Reload("Shaders/PostProcessing/EASU.shader", ReloadAttribute.Package.Root)]
		public Shader easuPS;

		[Reload("Shaders/PostProcessing/DarKovFOWMask.shader", ReloadAttribute.Package.Root)]
		public Shader darKovFogOfWar;

		public ShaderResources()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	[ReloadGroup]
	public sealed class TextureResources
	{
		[Reload("Textures/BlueNoise16/L/LDR_LLL1_{0}.png", 0, 32, ReloadAttribute.Package.Root)]
		public Texture2D[] blueNoise16LTex;

		[Reload(new string[] { "Textures/FilmGrain/Thin01.png", "Textures/FilmGrain/Thin02.png", "Textures/FilmGrain/Medium01.png", "Textures/FilmGrain/Medium02.png", "Textures/FilmGrain/Medium03.png", "Textures/FilmGrain/Medium04.png", "Textures/FilmGrain/Medium05.png", "Textures/FilmGrain/Medium06.png", "Textures/FilmGrain/Large01.png", "Textures/FilmGrain/Large02.png" }, ReloadAttribute.Package.Root)]
		public Texture2D[] filmGrainTex;

		[Reload("Textures/SMAA/AreaTex.tga", ReloadAttribute.Package.Root)]
		public Texture2D smaaAreaTex;

		[Reload("Textures/SMAA/SearchTex.tga", ReloadAttribute.Package.Root)]
		public Texture2D smaaSearchTex;

		[Reload("Textures/flareNoise.png", ReloadAttribute.Package.Root)]
		public Texture2D flareTex;

		public TextureResources()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public ShaderResources shaders;

	public TextureResources textures;
}
