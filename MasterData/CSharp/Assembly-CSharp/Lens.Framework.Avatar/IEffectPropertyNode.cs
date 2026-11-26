namespace Lens.Framework.Avatar;

public interface IEffectPropertyNode<TKey, TSign, TPriority, TTarget>
{
	TKey propertyKey { get; }

	T GetFinal<T>();

	T Get<T>(TSign sign, TPriority priority);

	void Set<T>(T val, TSign sign, TPriority priority);

	void Reset(TSign sign, TPriority priority);

	void ResetAll();

	void ApplyTo(TTarget target);

	void UndoTo(TTarget target);
}
