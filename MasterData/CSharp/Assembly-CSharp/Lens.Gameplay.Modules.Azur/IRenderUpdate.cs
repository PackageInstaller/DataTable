namespace Lens.Gameplay.Modules.Azur;

public interface IRenderUpdate
{
	void RenderUpdate(float deltaTime)
	{
		OnRenderUpdate(deltaTime);
	}

	void OnRenderUpdate(float deltaTime);
}
