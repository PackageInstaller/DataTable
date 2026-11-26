namespace Azur.Gameplay.Conponent;

public interface IAzurWorldComponent
{
	bool Init(IAzurWorldComponentData data);

	bool Operate(IAzurWorldComponentData data);

	void Update(float deltaTime);

	bool Dispose();
}
