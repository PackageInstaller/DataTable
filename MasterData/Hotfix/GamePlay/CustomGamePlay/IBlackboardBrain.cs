using Entitas;

namespace CustomGamePlay;

public interface IBlackboardBrain<T, V> : IBrain, IResetable
{
	IBlackboardWrapper<T, V> BlackboardWrapper { get; }

	bool IsValid();
}
