namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterChangeSceneStateTransmitArgs : BaseTransmitArgs
{
	public EEntityScene from;

	public EEntityScene to;

	public override void OnReset()
	{
		from = EEntityScene.None;
		to = EEntityScene.None;
		base.OnReset();
	}
}
