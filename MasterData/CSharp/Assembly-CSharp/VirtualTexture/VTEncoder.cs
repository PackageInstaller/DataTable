using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace VirtualTexture;

public class VTEncoder : IDisposable
{
	public RenderTexture[] EncoderBuffers;

	public RenderTargetIdentifier[] EncoderIds;

	private EncodeBasePass[] _encodePasses;

	private int _textureWidth;

	private int _textureHeight;

	private bool _isMobile;

	private int[] _groupCounts;

	public void Init(ComputeShader shader, bool isMobile, GraphicsFormat[] compressFormats, RenderTexture[] srcTextures, int width, int height, bool enableOptimized = true)
	{
		_textureWidth = width;
		_textureHeight = height;
		_isMobile = isMobile;
		int num = compressFormats.Length;
		EncoderBuffers = new RenderTexture[num];
		EncoderIds = new RenderTargetIdentifier[num];
		_encodePasses = new EncodeBasePass[num];
		_groupCounts = new int[num];
		for (int i = 0; i < num; i++)
		{
			int blockSize = GetBlockSize(compressFormats[i]);
			_groupCounts[i] = width / blockSize;
			EncoderBuffers[i] = new RenderTexture(_groupCounts[i], _groupCounts[i], 0)
			{
				graphicsFormat = GraphicsFormat.R32G32B32A32_UInt,
				enableRandomWrite = true,
				name = "VTEncoderBuffer " + i
			};
			EncoderBuffers[i].Create();
			EncoderIds[i] = new RenderTargetIdentifier(EncoderBuffers[i]);
			EncoderConfig config = new EncoderConfig(width, height, ConvertToTextureFormat(compressFormats[i]), GraphicsFormat.R8G8B8A8_UNorm, enableOptimized);
			if (isMobile)
			{
				_encodePasses[i] = new ASTC_Encode(shader);
			}
			else
			{
				_encodePasses[i] = new BC_Encode(shader);
			}
			_encodePasses[i].Initialize(config, srcTextures[i], EncoderBuffers[i]);
		}
	}

	public int GetGroupCount(int layer)
	{
		if (_groupCounts == null || layer < 0 || layer >= _groupCounts.Length)
		{
			return 0;
		}
		return _groupCounts[layer];
	}

	public void Dispatch(CommandBuffer cmd, int layer)
	{
		if (_encodePasses == null || layer < 0 || layer >= _encodePasses.Length)
		{
			Debug.LogError($"[VTEncoder] Invalid layer: {layer}");
		}
		else
		{
			_encodePasses[layer].Excute(cmd);
		}
	}

	public void UpdateSourceTextures(RenderTexture[] srcTextures)
	{
		if (_encodePasses != null && srcTextures != null)
		{
			int num = Mathf.Min(_encodePasses.Length, srcTextures.Length);
			for (int i = 0; i < num; i++)
			{
				_encodePasses[i].UpdateSourceTexture(srcTextures[i]);
			}
		}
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

	public void Dispose()
	{
		if (EncoderBuffers != null)
		{
			for (int i = 0; i < EncoderBuffers.Length; i++)
			{
				if (EncoderBuffers[i] != null)
				{
					EncoderBuffers[i].Release();
					EncoderBuffers[i] = null;
				}
			}
			EncoderBuffers = null;
			EncoderIds = null;
		}
		if (_encodePasses != null)
		{
			for (int j = 0; j < _encodePasses.Length; j++)
			{
				_encodePasses[j]?.Dispose();
			}
			_encodePasses = null;
		}
		_groupCounts = null;
	}
}
