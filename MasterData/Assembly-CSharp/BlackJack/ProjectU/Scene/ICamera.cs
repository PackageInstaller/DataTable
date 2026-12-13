namespace BlackJack.ProjectU.Scene;

public interface ICamera
{
	void Tick(float _1);

	void Enable();

	void Disable();

	void Reset();
}
