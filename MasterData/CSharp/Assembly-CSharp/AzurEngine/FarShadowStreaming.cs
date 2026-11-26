using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;

namespace AzurEngine;

public class FarShadowStreaming
{
	private AssetOperation operation;

	private string _platformName;

	public void Initialize(string sceneName, string platformName)
	{
		if (operation.IsValid)
		{
			operation.Dispose();
		}
		operation = default;
		MainLightShadowResolver.AddFarShadowData(null);
		ShadowResolveMobileSubPass.AddFarShadowData(null);
		_platformName = platformName;
		if (_platformName == "Mobile")
		{
			return;
		}
		string text = string.Concat("Scene/" + platformName + "/StreamingScene/" + sceneName + "/FarShadow", "/farShadowData.asset");
		if (AzurAssets.CheckLocationValid(text))
		{
			operation = AssetManager.Instance.LoadAssetSync<FarShadowData>(text, EAssetOperationModule.Unit);
			if (operation.Success)
			{
				MainLightShadowResolver.AddFarShadowData(operation.GetAsset<FarShadowData>());
			}
			else
			{
				MainLightShadowResolver.AddFarShadowData(null);
			}
		}
		else
		{
			MainLightShadowResolver.AddFarShadowData(null);
		}
	}

	public void Clear()
	{
		if (operation.IsValid)
		{
			operation.Dispose();
		}
		operation = default;
		MainLightShadowResolver.AddFarShadowData(null);
		ShadowResolveMobileSubPass.AddFarShadowData(null);
	}
}
