namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class CustomMediaPackPlayAction : EntityAction
{
	public EntityHandle petEntity;

	public EMediaPackBattleEvent mediaPackEventType;

	public override void OnEnter()
	{
		base.OnEnter();
		MediaPackUtility.CustomMediaPackPlay(petEntity, mediaPackEventType);
	}

	public override bool IsFinished()
	{
		return true;
	}
}
