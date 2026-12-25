namespace BlackJack.ProjectU.Scene;

public interface ICamera
{
	void Tick(float p1);

	void Enable();

	void Disable();

	void Reset();
}
