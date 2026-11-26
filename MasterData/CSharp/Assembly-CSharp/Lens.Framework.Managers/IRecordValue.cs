namespace Lens.Framework.Managers;

public interface IRecordValue
{
	float frameTime { get; }

	void Playback(InputManager inputManager);
}
