using Entitas;

namespace CSnap.Client;

public interface IUTCAMonoOperatorBase : IResetable
{
	void Init();

	void Dispose();
}
