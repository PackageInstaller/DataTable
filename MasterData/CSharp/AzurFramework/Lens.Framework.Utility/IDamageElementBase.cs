namespace Lens.Framework.Utility;

public interface IDamageElementBase : IFormulaElement
{
	bool collisionIsValid { get; }

	int GetCollisionType { get; }

	bool useOneBreak { get; }

	int interruptionLevel { get; }

	IDamageElementParams config { get; }
}
