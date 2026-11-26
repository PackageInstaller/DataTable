namespace Azur.Gameplay.WorldPlayable;

public class PlayableObjectLogic : PlayableObjectBase
{
	protected override void OnSetIgnoreAoi()
	{
	}

	public override bool CheckScan()
	{
		return false;
	}
}
