namespace Lens.Gameplay.Managers;

public interface ILayerable<T>
{
	T layer { get; }

	ESetterStatus GetStatus(T layer);

	bool Cancel(T layer);
}
