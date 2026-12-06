using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[Obsolete("旧的TAA已弃用，改用TemporalAntiAliasing")]
[VolumeComponentMenu("Post-processing/TAA")]
public sealed class TAA : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Number of Frames to Blend via Re-Projection")]
	[Range(3f, 16f)]
	public ClampedIntParameter temporalStability = new ClampedIntParameter(2, 1, 16);

	[Tooltip("Anti-Aliasing Response and Strength for HDR Pixels")]
	public ClampedFloatParameter hdrResponse = new ClampedFloatParameter(4f, 0.001f, 8f);

	[Tooltip("Amount of AA Blur in Geometric edges")]
	public ClampedFloatParameter edgeResponse = new ClampedFloatParameter(0.1f, 0f, 2f);

	[Tooltip("Amount of Automatic Sharpness added based on relative velocities")]
	public ClampedFloatParameter adaptiveSharpness = new ClampedFloatParameter(1.5f, 0f, 3f);

	[Tooltip("Amount sub-pixel Camera Jitter")]
	public ClampedFloatParameter temporalJitterScale = new ClampedFloatParameter(0f, 0f, 0.5f);

	[Tooltip("Eliminates Micro Shimmer - (No Dynamic Objects) Suitable for Architectural Visualisation, CAD, Engineering or non-moving objects. Camera can be moved.")]
	public BoolParameter antiShimmerMode = new BoolParameter(value: false);

	[HideInInspector]
	public float AdaptiveResolve = 3000f;

	private RenderTexture[] historyBuffer;

	public bool IsActive()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ != checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool IsRequireDepth()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public bool IsTileCompatible()
	{
		return false;
	}

	private void ClearRT(ref RenderTexture rt)
	{
		if (rt != null)
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
	}

	public void Clear()
	{
		if (historyBuffer != null)
		{
			for (int i = 0; i < historyBuffer.Length; i++)
			{
				ClearRT(ref historyBuffer[i]);
			}
			historyBuffer = null;
		}
	}

	private void EnsureArray<T>(ref T[] array, int size, T initialValue = default(T))
	{
		if (array == null || array.Length != size)
		{
			array = new T[size];
			for (int i = 0; i != size; i++)
			{
				array[i] = initialValue;
			}
		}
	}

	private bool EnsureRenderTarget(ref RenderTexture rt, int width, int height, RenderTextureFormat format, FilterMode filterMode, string name, int depthBits = 0, int antiAliasing = 1)
	{
		if (rt != null && (rt.width != width || rt.height != height || rt.format != format || rt.filterMode != filterMode || rt.antiAliasing != antiAliasing))
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
		if (rt == null)
		{
			rt = RenderTexture.GetTemporary(width, height, depthBits, format, RenderTextureReadWrite.Default, antiAliasing);
			rt.name = name;
			rt.filterMode = filterMode;
			rt.wrapMode = TextureWrapMode.Clamp;
			return true;
		}
		return false;
	}

	public RenderTexture GetRT(RenderTextureDescriptor descriptor)
	{
		EnsureArray(ref historyBuffer, 1);
		EnsureRenderTarget(ref historyBuffer[0], descriptor.width, descriptor.height, descriptor.colorFormat, FilterMode.Bilinear, "TAA_Accum");
		return historyBuffer[0];
	}

	public RenderTexture GetRT()
	{
		return historyBuffer[0];
	}

	public void EnsureRT(RenderTextureDescriptor descriptor)
	{
		EnsureArray(ref historyBuffer, 1);
		EnsureRenderTarget(ref historyBuffer[0], descriptor.width, descriptor.height, descriptor.colorFormat, FilterMode.Bilinear, "TAATemp1");
	}
}
