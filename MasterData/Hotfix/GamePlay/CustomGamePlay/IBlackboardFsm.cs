using Entitas;

namespace CustomGamePlay;

public interface IBlackboardFsm<T, V> : IBlackboardBrain<T, V>, IBrain, IResetable
{
}
