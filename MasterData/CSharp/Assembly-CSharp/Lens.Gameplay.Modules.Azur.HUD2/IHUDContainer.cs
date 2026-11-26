using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public interface IHUDContainer
{
	uint m_ContainerId { get; set; }

	HUDDispatchContext m_HUDContext { get; set; }

	Transform transform { get; }

	Transform GetBone(string _boneName);

	void OnHUDTick(float _deltaTime)
	{
	}
}
