using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace VirtualTexture;

public class UnifiedFormatEncoder : IDisposable
{
	private EncodeBasePass _pass;

	private RenderTexture[] _srcTextures;

	public RenderTexture EncoderBuffer { get; private set; }

	public RenderTargetIdentifier EncoderId { get; private set; }

	public RenderTexture[] EncoderBuffers { get; private set; }

	public int LayerCount { get; private set; }

	public int GroupCount { get; private set; }

	public void Init(ComputeShader shader, bool isMobile, GraphicsFormat[] compressFormats, RenderTexture[] srcTextures, int width, int height, bool enableOptimized = true)
	{
		if (compressFormats == null || compressFormats.Length == 0)
		{
			Debug.LogError("[UnifiedFormatEncoder] compressFormats is null or empty");
			return;
		}
		for (int i = 1; i < compressFormats.Length; i++)
		{
			if (compressFormats[i] != compressFormats[0])
			{
				Debug.LogError($"[UnifiedFormatEncoder] Layer {i} format {compressFormats[i]} != layer0 {compressFormats[0]}. 统一格式前提被破坏，退化为仅使用 formats[0]。");
				break;
			}
		}
		int blockSize = GetBlockSize(compressFormats[0]);
		GroupCount = width / blockSize;
		EncoderBuffer = new RenderTexture(GroupCount, GroupCount, 0)
		{
			graphicsFormat = GraphicsFormat.R32G32B32A32_UInt,
			enableRandomWrite = true,
			name = "UnifiedFormatEncoderBuffer"
		};
		EncoderBuffer.Create();
		EncoderId = new RenderTargetIdentifier(EncoderBuffer);
		EncoderBuffers = new RenderTexture[1] { EncoderBuffer };
		if (isMobile)
		{
			_pass = new ASTC_Encode(shader);
		}
		else
		{
			_pass = new BC_Encode(shader);
		}
		EncoderConfig config = new EncoderConfig(width, height, ConvertToTextureFormat(compressFormats[0]), GraphicsFormat.R8G8B8A8_UNorm, enableOptimized);
		_srcTextures = srcTextures;
		LayerCount = srcTextures?.Length ?? 0;
		Texture srcTexture = ((srcTextures != null && srcTextures.Length != 0) ? srcTextures[0] : null);
		_pass.Initialize(config, srcTexture, EncoderBuffer);
	}

	public void EncodeLayer(CommandBuffer cmd, int layer)
	{
		if (_pass == null || _srcTextures == null || layer < 0 || layer >= _srcTextures.Length)
		{
			Debug.LogError($"[UnifiedFormatEncoder] Invalid layer: {layer}");
			return;
		}
		_pass.UpdateSourceTexture(_srcTextures[layer]);
		_pass.Excute(cmd);
	}

	public void UpdateSourceTextures(RenderTexture[] srcTextures)
	{
		_srcTextures = srcTextures;
		LayerCount = srcTextures?.Length ?? 0;
	}

	public int GetGroupCount(int layer)
	{
		return GroupCount;
	}

	public void Dispose()
	{
		if (EncoderBuffer != null)
		{
			EncoderBuffer.Release();
			EncoderBuffer = null;
		}
		EncoderId = default;
		EncoderBuffers = null;
		_pass?.Dispose();
		_pass = null;
		_srcTextures = null;
		LayerCount = 0;
		GroupCount = 0;
	}

	private int GetBlockSize(GraphicsFormat format)
	{
		switch (format)
		{
		case GraphicsFormat.RGBA_ASTC4X4_SRGB:
		case GraphicsFormat.RGBA_ASTC4X4_UNorm:
			return 4;
		case GraphicsFormat.RGBA_ASTC6X6_SRGB:
		case GraphicsFormat.RGBA_ASTC6X6_UNorm:
			return 6;
		default:
			return 4;
		}
	}

	private TextureFormat ConvertToTextureFormat(GraphicsFormat format)
	{
		switch (format)
		{
		case GraphicsFormat.RGBA_BC7_SRGB:
		case GraphicsFormat.RGBA_BC7_UNorm:
			return TextureFormat.BC7;
		case GraphicsFormat.RGB_BC6H_UFloat:
		case GraphicsFormat.RGB_BC6H_SFloat:
			return TextureFormat.BC6H;
		case GraphicsFormat.R_BC4_UNorm:
		case GraphicsFormat.R_BC4_SNorm:
			return TextureFormat.BC4;
		case GraphicsFormat.RGBA_ASTC4X4_SRGB:
		case GraphicsFormat.RGBA_ASTC4X4_UNorm:
			return TextureFormat.ASTC_4x4;
		case GraphicsFormat.RGBA_ASTC6X6_SRGB:
		case GraphicsFormat.RGBA_ASTC6X6_UNorm:
			return TextureFormat.ASTC_6x6;
		default:
			return TextureFormat.BC7;
		}
	}
}
