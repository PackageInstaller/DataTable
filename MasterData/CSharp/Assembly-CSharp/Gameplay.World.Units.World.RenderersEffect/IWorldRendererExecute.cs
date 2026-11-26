namespace Gameplay.World.Units.World.RenderersEffect;

public interface IWorldRendererExecute
{
	bool Play(ExecuteData data);

	void Update(float deltaTime);

	bool Stop(bool isForce);

	EffectExecuteType GetExecuteType();
}
