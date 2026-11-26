namespace Lens.Gameplay.Managers.CostumeChangeManager;

public interface IAvatarActivable
{
	bool isEnable { get; set; }

	void OnEnable();

	void OnDisable();
}
