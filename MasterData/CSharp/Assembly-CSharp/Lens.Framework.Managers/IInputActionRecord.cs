namespace Lens.Framework.Managers;

public interface IInputActionRecord
{
	string actionName { get; }

	int legacyKeyType { get; }

	void MigrateActionName(string actionName);

	bool Validate();
}
