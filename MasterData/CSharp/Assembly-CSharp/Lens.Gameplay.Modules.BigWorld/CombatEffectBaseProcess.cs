namespace Lens.Gameplay.Modules.BigWorld;

public abstract class CombatEffectBaseProcess
{
	public abstract void Initialize();

	public abstract void Start();

	public abstract void Update();

	public abstract void LateUpdate();

	public abstract void Clear();

	public abstract void Dispose();
}
