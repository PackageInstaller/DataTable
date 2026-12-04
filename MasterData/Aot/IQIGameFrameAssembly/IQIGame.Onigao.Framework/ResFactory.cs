namespace IQIGame.Onigao.Framework;

internal static class ResFactory
{
	internal static IRes Create(string assetName, ResType resType)
	{
		return resType switch
		{
			ResType.ABAsset => (IRes)ABAssetRes.Create(assetName), 
			ResType.AssetBundle => AssetBundleRes.Create(assetName), 
			ResType.Resource => ResourcesRes.Create(assetName), 
			_ => null, 
		};
	}
}
