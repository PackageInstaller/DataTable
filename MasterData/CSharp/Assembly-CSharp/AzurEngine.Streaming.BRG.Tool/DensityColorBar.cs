using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace AzurEngine.Streaming.BRG.Tool;

[ExecuteAlways]
public class DensityColorBar : MonoBehaviour
{
	private Texture2D _gradientTex;

	private Material _mat;

	private float _densityScale = 10f;

	private const float _minValue = 4f;

	private const float _maxValue = 10f;

	private GUIStyle _labelStyle;

	public void Init(GbufferChannel channel)
	{
		switch (channel)
		{
		case GbufferChannel.VertexDensityGS:
		{
			AssetHandle assetHandle2 = AzurAssets.LoadAssetSync<Texture2D>("Program/TA/GBufferDebug/Textures/UV/LevelRef.tga");
			if (assetHandle2.Status == EOperationStatus.Succeed)
			{
				_gradientTex = assetHandle2.GetAssetObject<Texture2D>();
			}
			AssetHandle assetHandle3 = AzurAssets.LoadAssetSync<Material>("Program/TA/GBufferDebug/Materials/Hidden_Lens Render Pipeline_Utils_VertexDensity-Opaque.mat");
			if (assetHandle3.Status == EOperationStatus.Succeed)
			{
				_mat = assetHandle3.GetAssetObject<Material>();
			}
			break;
		}
		case GbufferChannel.MipMapCheck:
		{
			AssetHandle assetHandle4 = AzurAssets.LoadAssetSync<Texture2D>("Program/TA/GBufferDebug/Textures/UV/mipLevelRef.tga");
			if (assetHandle4.Status == EOperationStatus.Succeed)
			{
				_gradientTex = assetHandle4.GetAssetObject<Texture2D>();
			}
			_mat = null;
			break;
		}
		case GbufferChannel.TexelDensity:
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetSync<Texture2D>("Program/TA/GBufferDebug/Textures/UV/LevelRef.tga");
			if (assetHandle.Status == EOperationStatus.Succeed)
			{
				_gradientTex = assetHandle.GetAssetObject<Texture2D>();
			}
			_mat = null;
			break;
		}
		default:
			_gradientTex = null;
			_mat = null;
			break;
		}
	}

	private void OnGUI()
	{
		if (_gradientTex != null)
		{
			float x = (float)Screen.width / 2f - (float)_gradientTex.width / 2f;
			float y = Screen.height - _gradientTex.height;
			GUI.DrawTexture(new Rect(x, y, _gradientTex.width, _gradientTex.height), _gradientTex);
		}
	}
}
