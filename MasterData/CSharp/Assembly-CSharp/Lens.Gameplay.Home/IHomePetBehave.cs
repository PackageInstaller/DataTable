namespace Lens.Gameplay.Home;

public interface IHomePetBehave
{
	HomePetBehavePriority Priority { get; }

	HomePetBehaveMutexType MutexType { get; }

	bool Pause { get; set; }

	bool Stoped { get; }

	void Start();

	void Stop();

	void Update();
}
