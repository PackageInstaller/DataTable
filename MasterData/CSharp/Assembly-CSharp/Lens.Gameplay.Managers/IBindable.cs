namespace Lens.Gameplay.Managers;

public interface IBindable<T>
{
	T target { get; }

	void BindTarget(T target);
}
