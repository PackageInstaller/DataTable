namespace Lens.Gameplay.Modules.BigWorld;

public class HeroSelChangeEventArgs : BaseEventArgs
{
	public ulong heroGuid;

	public bool showCurrentProperty;

	public override void OnReset()
	{
		heroGuid = 0uL;
		showCurrentProperty = false;
		base.OnReset();
	}
}
