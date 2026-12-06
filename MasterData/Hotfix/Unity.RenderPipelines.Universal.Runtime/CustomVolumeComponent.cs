using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public abstract class CustomVolumeComponent : VolumeComponent, IPostProcessComponent, IDisposable
{
	public BoolParameter isActive = new BoolParameter(value: false);

	public virtual int OrderInPass => 0;

	public abstract void Setup();

	public abstract bool Render(CommandBuffer cmd, ref RenderingData renderingData, RenderTargetIdentifier source, RenderTargetIdentifier destination);

	public abstract bool IsActive();

	public virtual bool IsTileCompatible()
	{
		return false;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual void Dispose(bool disposing)
	{
	}
}
