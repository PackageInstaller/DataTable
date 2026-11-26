namespace Lens.Gameplay.Modules.BigWorld;

public interface IWorldDegradeItem
{
	string name { get; }

	Macro.EWorldDegradeSlot slot { get; }

	EWorldDegradeTiming timing { get; }

	bool isDegrading { get; }

	void EnterDegrade(int degradeParam);

	void ExitDegrade();
}
