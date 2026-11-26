namespace Lens.Gameplay.Modules.BigWorld;

public class HeroInheritElementArgs : BaseEventArgs
{
	public IElement element;

	public int DecreaseLayer;

	public override void OnReset()
	{
		element = null;
		DecreaseLayer = 0;
		base.OnReset();
	}
}
