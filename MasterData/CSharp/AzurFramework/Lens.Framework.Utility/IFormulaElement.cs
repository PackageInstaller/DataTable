using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface IFormulaElement
{
	bool free { get; }

	int elementId { get; }

	int numberLayers { get; }

	ulong uniqueId { get; }

	List<int> tags { get; }

	bool snapshot { get; }

	ulong snapshotKey { get; }

	bool isFromStackElement { get; }

	List<int> functionParams { get; }

	int skillId { get; }

	int GetAttackerEntityID();

	int GetExecutorEntityID();

	int GetSourceEntityID();

	int GetSourcePlayerEntityID();

	int FunctionParams(int index);
}
