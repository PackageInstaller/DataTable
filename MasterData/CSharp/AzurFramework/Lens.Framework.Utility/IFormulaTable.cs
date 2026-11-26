namespace Lens.Framework.Utility;

public interface IFormulaTable
{
	int id { get; }

	IFormulaItem[] formula { get; }
}
