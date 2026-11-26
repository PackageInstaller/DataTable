using Lens.Framework;

namespace Lens.Gameplay.Managers;

public interface ISetter : IClass
{
	bool hasValue { get; }

	bool isValid { get; }

	bool isTrigger { get; set; }

	int conflictCount { get; }

	void Invoke();

	bool CancelAll();
}
