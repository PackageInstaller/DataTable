using Unity.Mathematics;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public interface IHUDVisibilityMixin : IHUDMixin, IHUDContainer
{
	float m_Visibility { get; set; }

	float EvaluateVisibility(float3 _cameraPosition);

	void OnVisibilityChanged(float _visibility)
	{
	}
}
