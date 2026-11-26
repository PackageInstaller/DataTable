namespace Lens.Framework.Utility;

public interface IFormulaItem
{
	int targetType { get; }

	int elementType { get; }

	int typeInt { get; }

	int customInt { get; }

	float customMyFloat { get; }

	float prefix { get; }

	bool isFilter { get; }
}
