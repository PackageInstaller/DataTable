using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class PackTexture : IDisposable
{
	private ComputeShader shader;

	private Color defaultColor;

	private bool linear;

	public RenderTexture RenderTexture { get; private set; }

	public PackTexture(int size, RenderTextureFormat format, ComputeShader shader, Color defaultColor, bool linear = false)
	{
		this.shader = shader;
		this.defaultColor = defaultColor;
		this.linear = linear;
		RenderTexture = AssetManager.Instance.NewRenderTexture("PackTexture", size, size, 0, format);
		RenderTexture.enableRandomWrite = true;
		RenderTexture.Create();
		Clear();
	}

	public void Dispose()
	{
		if ((bool)RenderTexture)
		{
			RenderTexture.Release();
			AssetManager.Instance.DestroyNewAsset(RenderTexture);
			RenderTexture = null;
		}
	}

	public void Clear()
	{
		int kernelIndex = shader.FindKernel("Fill");
		shader.SetVector("_Color", defaultColor);
		shader.SetTexture(kernelIndex, "_Result", RenderTexture);
		shader.Dispatch(kernelIndex, RenderTexture.width / 32, RenderTexture.height / 32, 1);
	}

	public void Pack(int size, Vector2 begin, Texture texture)
	{
		if ((bool)RenderTexture)
		{
			int kernelIndex = shader.FindKernel("Pack");
			shader.SetVector("_Begin", begin);
			shader.SetVector("_Size", new Vector2(size, size));
			shader.SetBool("_Linear", linear);
			shader.SetTexture(kernelIndex, "_Target", texture);
			shader.SetTexture(kernelIndex, "_Result", RenderTexture);
			shader.Dispatch(kernelIndex, size, size, 1);
		}
	}
}
