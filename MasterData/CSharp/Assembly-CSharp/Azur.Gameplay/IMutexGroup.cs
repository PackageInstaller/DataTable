namespace Azur.Gameplay;

public interface IMutexGroup
{
	string groupName { get; }

	AudioState currentState { get; }

	bool SetState(string stateName, object token);
}
