using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Azur;

namespace VirtualTexture;

[Serializable]
public class VTConfigs
{
	[HideInInspector]
	public uint VTIndex = uint.MaxValue;

	[Header("VT 基础配置")]
	[Tooltip("最大 Mip 级别")]
	public int MaxMip;

	[Tooltip("Tile 有效像素大小（不含 Boarder）")]
	public int TileSize;

	[Tooltip("边缘外扩像素数")]
	public int BoarderSize;

	[Tooltip("物理纹理大小")]
	public int PhysicalSize;

	[Tooltip("纹理格式数组（根据 UseCompress 和 IsMobile 自动选择）")]
	public bool UseCompress;

	public bool IsMobile;

	public GraphicsFormat[] UncompressFormats;

	public GraphicsFormat[] PCFormats;

	public GraphicsFormat[] MobileFormats;

	[NonSerialized]
	private GraphicsFormat[] _runtimeFormats;

	[NonSerialized]
	private bool _useMobileFormats;

	public bool ITUseAllocator = true;

	public int IndirectionSize;

	public int PhysicalDepth;

	public int PhysicalReuseLatencyFrame = 25;

	[Tooltip("Mip缩放因子，>1.0加速衰减（使用更低精度mip），<1.0减缓衰减，默认1.0保持原有行为")]
	[Range(1f, 3000f)]
	public float MipScale = 1f;

	public Shader RenderPageShader;

	[Header("ComputeShader 优化")]
	[Tooltip("ComputeShader 用于 GPU 端更新 Indirection Texture，消除 DrawCall")]
	public ComputeShader IndirectionUpdateShader;

	[Tooltip("是否启用 ComputeShader 优化。启用后将使用 GPU 直接写入 Indirection Texture")]
	public bool UseComputeShader = true;

	public bool UseMobileFormats => _useMobileFormats;

	public GraphicsFormat[] Formats
	{
		get
		{
			if (!UseCompress)
			{
				return UncompressFormats;
			}
			if (_runtimeFormats != null)
			{
				return _runtimeFormats;
			}
			if (!IsMobile)
			{
				return PCFormats;
			}
			return MobileFormats;
		}
	}

	public int MipNum => MaxMip + 1;

	public int TileSizeWithBoarder => TileSize + BoarderSize * 2;

	public int ITTileNum => IndirectionSize;

	public int PTTileNum => PhysicalSize / TileSizeWithBoarder;

	public Vector4 BoarderPrm
	{
		get
		{
			float num = (float)TileSize / (float)TileSizeWithBoarder;
			float num2 = (float)BoarderSize / (float)PhysicalSize;
			return new Vector4(num, num, num2, num2);
		}
	}

	public VTData Data { get; set; }

	public void Init()
	{
		AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
		if (currentRendererData != null)
		{
			IsMobile = currentRendererData.ismobilepipeline;
		}
		else
		{
			IsMobile = false;
		}
		_useMobileFormats = true;
		if (IsMobile && UseCompress && MobileFormats != null && MobileFormats.Length != 0)
		{
			_runtimeFormats = new GraphicsFormat[MobileFormats.Length];
			for (int i = 0; i < MobileFormats.Length; i++)
			{
				if (SystemInfo.IsFormatSupported(MobileFormats[i], FormatUsage.Sample))
				{
					_runtimeFormats[i] = MobileFormats[i];
					continue;
				}
				_runtimeFormats[i] = PCFormats[i];
				_useMobileFormats = false;
			}
		}
		else
		{
			_runtimeFormats = null;
			_useMobileFormats = IsMobile;
		}
	}
}
