namespace IQIGame.Onigao.GamePlay;

public static class ShareLevelConst
{
	public const int CharacterRadius = 30;

	public const int CharacterHeight = 100;

	public const int AlertReduceDelta = 100;

	public const int AlertAddMinDelta = 30;

	public const int AlertAddMaxDelta = 200;

	public const int MinMonsterViewRange = 50;

	public static readonly EntityOccupationStatus[] ForbiddenMoveOcArr = new EntityOccupationStatus[4]
	{
		EntityOccupationStatus.CameraMotion,
		EntityOccupationStatus.Dialog,
		EntityOccupationStatus.Battle,
		EntityOccupationStatus.ItemSubmit
	};
}
