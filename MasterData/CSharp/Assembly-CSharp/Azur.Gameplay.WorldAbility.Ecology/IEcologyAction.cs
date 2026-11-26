namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyAction
{
	bool Init();

	bool StartGroupAction(IEcologyData data);

	bool StopGroupAction(int ecologyId);

	bool Update(float deltaTime);

	bool Dispose();
}
