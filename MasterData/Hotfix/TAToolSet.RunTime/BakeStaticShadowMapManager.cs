using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using com.csnap.framework.asset;

[ExecuteAlways]
public class BakeStaticShadowMapManager : MonoBehaviour
{
	public string shadwmapPath;

	private IUserAsset bakeStaticShadowMapAsset;

	private RenderTexture _staticShadowMap;

	private Material _depthWriteMaterial;

	private IEnumerator Start()
	{
		if (string.IsNullOrEmpty(shadwmapPath))
		{
			Debug.LogError("shadwmapPath is null or empty");
			yield break;
		}
		bakeStaticShadowMapAsset = AssetBundleManager.LoadAssetSync(shadwmapPath, typeof(BakeStaticShadowMap));
		if (bakeStaticShadowMapAsset == null)
		{
			Debug.LogError("can't load asset" + shadwmapPath);
			yield break;
		}
		BakeStaticShadowMap bakeStaticShadowMap = bakeStaticShadowMapAsset.GetAssetObject<BakeStaticShadowMap>();
		_staticShadowMap = null;
		_staticShadowMap = ShadowUtils.GetTemporaryShadowTexture(bakeStaticShadowMap.staticShadowMap.width, bakeStaticShadowMap.staticShadowMap.height, 16);
		_staticShadowMap.name = "_StaticShadowMap";
		if (null != bakeStaticShadowMap)
		{
			_depthWriteMaterial = new Material(Shader.Find("TAToolSet/DepthWriteFromTexture"));
			_depthWriteMaterial.SetTexture("_DepthTexture", bakeStaticShadowMap.staticShadowMap);
			Graphics.Blit(null, _staticShadowMap, _depthWriteMaterial);
			Shader.SetGlobalTexture("_StaticShadowMap", _staticShadowMap);
			Shader.SetGlobalMatrix("_StaticShadowVP", bakeStaticShadowMap.worldToLightVP);
			Shader.EnableKeyword("_USE_STATIC_SHADOWMAP");
		}
		yield return 0;
		if (bakeStaticShadowMapAsset == null)
		{
			yield break;
		}
		if (bakeStaticShadowMap != null)
		{
			_depthWriteMaterial.SetTexture("_DepthTexture", null);
			if (Application.isPlaying)
			{
				Object.Destroy(_depthWriteMaterial);
				Object.Destroy(bakeStaticShadowMap.staticShadowMap);
			}
			bakeStaticShadowMap.staticShadowMap = null;
		}
		bakeStaticShadowMapAsset.Release();
		bakeStaticShadowMapAsset = null;
	}

	private void OnDestroy()
	{
		if (bakeStaticShadowMapAsset != null)
		{
			bakeStaticShadowMapAsset.Release();
			bakeStaticShadowMapAsset = null;
		}
		RenderTexture.ReleaseTemporary(_staticShadowMap);
		_staticShadowMap = null;
		Shader.DisableKeyword("_USE_STATIC_SHADOWMAP");
	}
}
