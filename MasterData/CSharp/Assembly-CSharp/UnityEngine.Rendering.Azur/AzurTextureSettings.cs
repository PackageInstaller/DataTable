using AzurEngine.Streaming.Utils;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurTextureSettings : AzurQualityBase
{
	public enum GlobalMipmapLimit
	{
		Full,
		Half,
		Quarter,
		Eighth
	}

	public const string AvatarClothMipmapLimitGroup = "AvatarCloth";

	public QualityItemEnum<GlobalMipmapLimit> GlobalMipmapLimitLevel = new QualityItemEnum<GlobalMipmapLimit>();

	public QualityItemEnum<GlobalMipmapLimit> AvatarClothTextureQualityLevel = new QualityItemEnum<GlobalMipmapLimit>();

	public QualityItemBool StreamingMipmapsActive = new QualityItemBool();

	public QualityItemFloat TextureStreamingMemoryBudget = new QualityItemFloat(1024f);

	public QualityItemBool StreamingTextureDiscardUnusedMips = new QualityItemBool();

	public QualityItemInt MaxLevelReduction = new QualityItemInt(3);

	public QualityItemBool AddAllCameras = new QualityItemBool(defaultValue: true);

	public QualityItemInt RenderersPerFrame = new QualityItemInt(100);

	public QualityItemInt MaxIORequests = new QualityItemInt(600);

	public QualityItemBool AnisotropicFilteringEnable = new QualityItemBool(defaultValue: true);

	public QualityItemInt AnisotropicForceMin = new QualityItemInt(4);

	public QualityItemInt AnisotropicGlobalMax = new QualityItemInt(8);

	public QualityItemFloat StreamingMipmapBias = new QualityItemFloat();

	public static GlobalMipmapLimit GetAvatarClothMipmapLimit()
	{
		return (GlobalMipmapLimit)QualitySettings.GetTextureMipmapLimitSettings("AvatarCloth").limitBias;
	}

	public static void SetAvatarClothMipmapLimit(GlobalMipmapLimit limit)
	{
		QualitySettings.SetTextureMipmapLimitSettings("AvatarCloth", new TextureMipmapLimitSettings
		{
			limitBias = (int)limit,
			limitBiasMode = TextureMipmapLimitBiasMode.OverrideGlobalLimit
		});
	}

	public override void ConfigureDefaults(QualityAgent agent)
	{
		GlobalMipmapLimitLevel.Value = (GlobalMipmapLimit)QualitySettings.globalTextureMipmapLimit;
		AvatarClothTextureQualityLevel.Value = GetAvatarClothMipmapLimit();
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterEnum(GlobalMipmapLimitLevel, "GlobalMipmapLimit", (QualityItemEnum<GlobalMipmapLimit> x) =>
		{
			QualitySettings.globalTextureMipmapLimit = (int)x.Value;
		}, () => (GlobalMipmapLimit)QualitySettings.globalTextureMipmapLimit);
		agent.RegisterEnum(AvatarClothTextureQualityLevel, "AvatarClothTextureQuality", (QualityItemEnum<GlobalMipmapLimit> x) =>
		{
			SetAvatarClothMipmapLimit(x.Value);
		}, GetAvatarClothMipmapLimit);
		agent.RegisterToggle(StreamingMipmapsActive, "TextureStreaming/Enable", (QualityItemBool x) =>
		{
			QualitySettings.streamingMipmapsActive = StreamingMipmapsActive;
		}, () => QualitySettings.streamingMipmapsActive);
		agent.RegisterFloat(TextureStreamingMemoryBudget, 0f, 20000f, "TextureStreaming/MemoryBudget", (QualityItemFloat x) =>
		{
			QualitySettings.streamingMipmapsMemoryBudget = x;
		}, () => QualitySettings.streamingMipmapsMemoryBudget);
		agent.RegisterInt(MaxLevelReduction, 1, 7, "TextureStreaming/MaxLevelReduction", (QualityItemInt x) =>
		{
			QualitySettings.streamingMipmapsMaxLevelReduction = x;
		}, () => QualitySettings.streamingMipmapsMaxLevelReduction);
		agent.RegisterToggle(AddAllCameras, "TextureStreaming/AddAllCameras", (QualityItemBool x) =>
		{
			QualitySettings.streamingMipmapsAddAllCameras = x;
		}, () => QualitySettings.streamingMipmapsAddAllCameras);
		agent.RegisterInt(RenderersPerFrame, 0, 10000, "TextureStreaming/RenderersPerFrame", (QualityItemInt x) =>
		{
			QualitySettings.streamingMipmapsRenderersPerFrame = x;
		}, () => QualitySettings.streamingMipmapsRenderersPerFrame);
		agent.RegisterInt(MaxIORequests, 0, 10000, "TextureStreaming/MaxIORequests", (QualityItemInt x) =>
		{
			QualitySettings.streamingMipmapsMaxFileIORequests = x;
		}, () => QualitySettings.streamingMipmapsMaxFileIORequests);
		agent.RegisterToggle(StreamingTextureDiscardUnusedMips, "TextureStreaming/StreamingTextureDiscardUnusedMips", (QualityItemBool x) =>
		{
			Texture.streamingTextureDiscardUnusedMips = x;
		}, () => Texture.streamingTextureDiscardUnusedMips);
		agent.RegisterFloat(StreamingMipmapBias, -3f, 3f, "TextureStreaming/StreamingMipmapBias", (QualityItemFloat x) =>
		{
			BRGTSConfigHelper.MainCameraLODBias = x;
		}, () => BRGTSConfigHelper.MainCameraLODBias);
		agent.RegisterToggle(AnisotropicFilteringEnable, "Anisotropic/Enable", (QualityItemBool x) =>
		{
			QualitySettings.anisotropicFiltering = (x ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable);
		}, () => QualitySettings.anisotropicFiltering != AnisotropicFiltering.Disable);
		agent.RegisterInt(AnisotropicForceMin, 0, 16, "Anisotropic/ForceMin", (QualityItemInt x) =>
		{
			Texture.SetGlobalAnisotropicFilteringLimits(x, AnisotropicGlobalMax);
		});
		agent.RegisterInt(AnisotropicGlobalMax, 0, 16, "Anisotropic/GlobalMax", (QualityItemInt x) =>
		{
			Texture.SetGlobalAnisotropicFilteringLimits(AnisotropicForceMin, x);
		});
	}
}
