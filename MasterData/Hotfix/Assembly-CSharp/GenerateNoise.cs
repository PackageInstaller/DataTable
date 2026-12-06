using System;
using UnityEngine;
using UnityEngine.Device;

public class GenerateNoise
{
	private static ComputeShader _noiseCompute;

	private static Texture2D _baseNoiseTexturePrecomputed;

	private static RenderTexture _baseNoiseTexture;

	private static Texture3D _detailNoiseTexture;

	private static Texture2D _curlNoiseTexture;

	public static ComputeShader noiseCompute
	{
		get
		{
			if (_noiseCompute == null)
			{
				_noiseCompute = Resources.Load<ComputeShader>("Weather/Clouds/noiseGeneration");
			}
			return _noiseCompute;
		}
	}

	public static Texture baseNoiseTexture
	{
		get
		{
			if (UnityEngine.Device.SystemInfo.supportsComputeShaders)
			{
				if (_baseNoiseTexture == null)
				{
					GenerateBaseCloudNoise();
				}
				return _baseNoiseTexture;
			}
			if (_baseNoiseTexturePrecomputed == null)
			{
				GenerateBaseCloudNoise();
			}
			return _baseNoiseTexturePrecomputed;
		}
	}

	public static Texture3D detailNoiseTexture
	{
		get
		{
			if (_detailNoiseTexture == null)
			{
				GenerateCloudDetailNoise();
			}
			return _detailNoiseTexture;
		}
	}

	public static Texture2D curlNoiseTexture
	{
		get
		{
			if (_curlNoiseTexture == null)
			{
				GenerateCloudCurlNoise();
			}
			return _curlNoiseTexture;
		}
	}

	public static void GenerateBaseCloudNoise()
	{
		if (UnityEngine.Device.SystemInfo.supportsComputeShaders)
		{
			Texture2D texture2D = Resources.Load<Texture2D>("Weather/Clouds/baseNoise");
			int width = texture2D.width;
			_baseNoiseTexture = new RenderTexture(width, width, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
			_baseNoiseTexture.name = "baseNoise";
			_baseNoiseTexture.enableRandomWrite = true;
			_baseNoiseTexture.wrapMode = TextureWrapMode.Repeat;
			_baseNoiseTexture.filterMode = FilterMode.Trilinear;
			_baseNoiseTexture.Create();
			int kernelIndex = noiseCompute.FindKernel("CSBaseNoiseMain");
			noiseCompute.SetFloat("_TextureDim", width);
			noiseCompute.SetInt("_Seed", DateTime.Now.Millisecond);
			noiseCompute.SetTexture(kernelIndex, "_CPUBase", texture2D);
			noiseCompute.SetTexture(kernelIndex, "_Base", _baseNoiseTexture);
			noiseCompute.Dispatch(kernelIndex, width / 8, width / 8, 1);
		}
		else
		{
			_baseNoiseTexturePrecomputed = Resources.Load<Texture2D>("Weather/Clouds/baseNoisePrecomputed");
		}
	}

	public static void GenerateCloudDetailNoise()
	{
		_detailNoiseTexture = Resources.Load<Texture3D>("Weather/Clouds/detailNoise");
	}

	public static void GenerateCloudCurlNoise()
	{
		_curlNoiseTexture = Resources.Load<Texture2D>("Weather/Clouds/curlNoise");
	}
}
