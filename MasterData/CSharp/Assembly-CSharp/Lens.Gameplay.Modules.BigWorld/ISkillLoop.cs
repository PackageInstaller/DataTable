namespace Lens.Gameplay.Modules.BigWorld;

public interface ISkillLoop
{
	bool WaitToLoop { get; set; }

	int Goto();

	bool CanLoop();

	bool Break();
}
