using Entitas;

namespace CustomGamePlay;

public interface IBehaviorTree<T, V> : IBlackboardBrain<T, V>, IBrain, IResetable
{
}
