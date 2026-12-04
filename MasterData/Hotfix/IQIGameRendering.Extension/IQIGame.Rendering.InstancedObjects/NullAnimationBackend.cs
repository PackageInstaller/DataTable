using System;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class NullAnimationBackend : IInstanceAnimationBackend, IDisposable
{
	public void SetAnimationState(InstanceHandle handle, in InstanceAnimationState state)
	{
	}

	public void Remove(InstanceHandle handle)
	{
	}

	public void Dispose()
	{
	}

	void IInstanceAnimationBackend.SetAnimationState(InstanceHandle handle, in InstanceAnimationState state)
	{
		SetAnimationState(handle, in state);
	}
}
