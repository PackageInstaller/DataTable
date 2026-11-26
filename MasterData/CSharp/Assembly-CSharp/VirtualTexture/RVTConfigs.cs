using System;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

[Serializable]
public class RVTConfigs
{
	[HideInInspector]
	public bool IsMobile;

	public ComputeShader PCCompressShader;

	public ComputeShader MobileCompressShader;

	[HideInInspector]
	public int2 TexSize;

	[HideInInspector]
	public int2 RTSize;

	[HideInInspector]
	public int2 TileNum;

	[HideInInspector]
	public int MaxMip;

	[Tooltip("是否启用编码器优化模式（BC格式专用，对应 _OPTIMIZED 关键字）")]
	public bool EnableEncoderOptimized = true;

	public bool UseAtlas = true;

	[Header("Finalizer 资源释放策略")]
	[Tooltip("Finalizer RT/Encoder 空闲释放阈值。-1=常驻不释放(默认), 0=用完即释放, >0=连续N帧未使用则释放")]
	public int FinalizerIdleThreshold = -1;

	public ComputeShader CompressShader
	{
		get
		{
			if (!IsMobile)
			{
				return PCCompressShader;
			}
			return MobileCompressShader;
		}
	}
}
