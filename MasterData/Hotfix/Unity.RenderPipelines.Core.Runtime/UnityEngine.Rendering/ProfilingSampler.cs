using System;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering;

public class ProfilingSampler
{
	internal CustomSampler sampler { get; private set; }

	internal CustomSampler inlineSampler { get; private set; }

	public string name { get; private set; }

	public bool enableRecording
	{
		set
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
	}

	public float gpuElapsedTime => 0f;

	public int gpuSampleCount
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public float cpuElapsedTime => 0f;

	public int cpuSampleCount
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public float inlineCpuElapsedTime => 0f;

	public int inlineCpuSampleCount
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static ProfilingSampler Get<TEnum>(TEnum marker) where TEnum : Enum
	{
		TProfilingSampler<TEnum>.samples.TryGetValue(marker, out var value);
		return value;
	}

	public ProfilingSampler(string name)
	{
		sampler = CustomSampler.Create("Dummy_" + name);
		inlineSampler = CustomSampler.Create("Inl_" + name);
		this.name = name;
	}

	internal bool IsValid()
	{
		if (sampler != null)
		{
			return inlineSampler != null;
		}
		return false;
	}

	private ProfilingSampler()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}
}
