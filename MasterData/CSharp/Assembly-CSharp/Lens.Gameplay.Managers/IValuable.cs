namespace Lens.Gameplay.Managers;

public interface IValuable<T>
{
	T defaultVal { get; }

	T value { get; }
}
