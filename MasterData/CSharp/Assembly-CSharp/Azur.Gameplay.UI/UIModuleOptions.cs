namespace Azur.Gameplay.UI;

public abstract class UIModuleOptions : UIOptions
{
	internal bool takenByModule;

	public override void OnReset()
	{
		base.OnReset();
		takenByModule = false;
	}
}
