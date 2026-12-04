using System;

namespace IQIGame.Rendering.InstancedObjects;

public interface IInstanceAnimationBackend : IDisposable
{
	void SetAnimationState(InstanceHandle handle, in InstanceAnimationState state);

	void Remove(InstanceHandle handle);
}
