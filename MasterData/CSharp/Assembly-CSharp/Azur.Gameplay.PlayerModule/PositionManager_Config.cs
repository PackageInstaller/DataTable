namespace Azur.Gameplay.PlayerModule;

public static class PositionManager_Config
{
	public const float ReportMinDistanceSqr = 1f;

	public const float SeedCalibrationMinDistanceSqr = 0.0625f;

	public const float ConflictLogMinDistance = 0.05f;

	public static EPlayerBirthTeleportMode BirthTeleportMode = EPlayerBirthTeleportMode.PhysicsThenNavMesh;
}
