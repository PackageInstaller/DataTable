using Entitas;

namespace CSnap.Client;

public interface IUTCAMonoOperator<T> : IUTCAMonoOperatorBase, IResetable
{
	void OperateMono(T param);
}
