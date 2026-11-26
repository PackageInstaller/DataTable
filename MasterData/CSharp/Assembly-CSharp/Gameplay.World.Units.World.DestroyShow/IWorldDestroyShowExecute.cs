namespace Gameplay.World.Units.World.DestroyShow;

public interface IWorldDestroyShowExecute
{
	void Play(ExecuteData data);

	void Update(float deltaTime);

	void Stop();
}
