namespace Lens.Gameplay.Modules.BigWorld;

public class CSharpEntityCreateArgs : BaseEventArgs
{
	public EntityHandle summon;

	public override void OnReset()
	{
		summon = null;
		base.OnReset();
	}
}
