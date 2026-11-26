using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public interface IManualUpdateNativeFallbackDriver<in TOwner> where TOwner : Component
{
	void Bind(TOwner owner);
}
