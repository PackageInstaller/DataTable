namespace Azur.Gameplay.World.Service.Map;

public interface ICommonStateBinder
{
	int StateStep { get; }

	bool StateComplete { get; }

	void SetStep(int step);

	void SetStateComplete(bool complete);
}
