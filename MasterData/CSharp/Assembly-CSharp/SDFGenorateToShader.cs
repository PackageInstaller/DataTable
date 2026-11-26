using Azur.Gameplay.Core.Asset;
using UnityEngine;

public class SDFGenorateToShader : MonoBehaviour
{
	public Texture2D inputTexture;

	public ComputeShader computeShader;

	public Material targetMaterial;

	private RenderTexture sdfTexture;

	private void OnEnable()
	{
	}

	public RenderTexture GenerateSDFWithJFA()
	{
		int width = inputTexture.width;
		int height = inputTexture.height;
		RenderTexture renderTexture = AssetManager.Instance.NewRenderTexture("SDFGenorateToShader temp", width, height, 32, RenderTextureFormat.RFloat);
		renderTexture.enableRandomWrite = true;
		renderTexture.Create();
		if (sdfTexture != null)
		{
			sdfTexture.Release();
			AssetManager.Instance.DestroyNewAsset(sdfTexture);
			sdfTexture = null;
		}
		sdfTexture = AssetManager.Instance.NewRenderTexture("SDFGenorateToShader sdf", width, height, 32, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
		sdfTexture.enableRandomWrite = true;
		sdfTexture.Create();
		RenderTexture renderTexture2 = AssetManager.Instance.NewRenderTexture("SDFGenorateToShader nearestSeed", width, height, 32, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		renderTexture2.enableRandomWrite = true;
		renderTexture2.Create();
		int kernelIndex = computeShader.FindKernel("CopyAlphaToRed");
		int kernelIndex2 = computeShader.FindKernel("Initialize");
		int kernelIndex3 = computeShader.FindKernel("JumpFlooding");
		int kernelIndex4 = computeShader.FindKernel("Finalize");
		computeShader.SetInt("TextureWidth", width);
		computeShader.SetInt("TextureHeight", height);
		computeShader.SetTexture(kernelIndex, "InputTexture", inputTexture);
		computeShader.SetTexture(kernelIndex, "TempTexture", renderTexture);
		computeShader.SetTexture(kernelIndex2, "InputTexture", renderTexture);
		computeShader.SetTexture(kernelIndex3, "InputTexture", renderTexture);
		computeShader.SetTexture(kernelIndex4, "InputTexture", renderTexture);
		computeShader.SetTexture(kernelIndex2, "NearestSeedTexture", renderTexture2);
		computeShader.SetTexture(kernelIndex3, "NearestSeedTexture", renderTexture2);
		computeShader.SetTexture(kernelIndex4, "NearestSeedTexture", renderTexture2);
		computeShader.SetTexture(kernelIndex4, "SDFTexture", sdfTexture);
		computeShader.Dispatch(kernelIndex, width / 8 + 1, height / 8 + 1, 1);
		computeShader.Dispatch(kernelIndex2, width / 8 + 1, height / 8 + 1, 1);
		for (int num = Mathf.NextPowerOfTwo(Mathf.Max(width, height)) / 2; num >= 1; num /= 2)
		{
			computeShader.SetInt("JumpSize", num);
			computeShader.Dispatch(kernelIndex3, width / 8 + 1, height / 8 + 1, 1);
		}
		computeShader.Dispatch(kernelIndex4, width / 8 + 1, height / 8 + 1, 1);
		renderTexture.Release();
		AssetManager.Instance.DestroyNewAsset(renderTexture);
		renderTexture2.Release();
		AssetManager.Instance.DestroyNewAsset(renderTexture2);
		return sdfTexture;
	}

	[ContextMenu("Destory")]
	public void DestoryAssets()
	{
		if (sdfTexture != null)
		{
			sdfTexture.Release();
			AssetManager.Instance.DestroyNewAsset(sdfTexture);
			sdfTexture = null;
		}
	}

	private void OnDestroy()
	{
		DestoryAssets();
	}
}
