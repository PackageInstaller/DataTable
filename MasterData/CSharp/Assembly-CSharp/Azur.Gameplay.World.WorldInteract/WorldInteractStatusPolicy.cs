namespace Azur.Gameplay.World.WorldInteract;

internal static class WorldInteractStatusPolicy
{
	private const int GrandTypeCount = 6;

	private const int AllGrandTypes = 63;

	private const int DefaultGrandType = 1;

	private const int AnimationGrandType = 2;

	private const int FeatureGrandType = 8;

	private const int PlayableGrandType = 16;

	private const int NonclickGrandType = 32;

	public static InteractCheckResult Check(PlayerInteractStatus status, InteractGrandType grandType)
	{
		if (grandType < InteractGrandType.Default || grandType >= (InteractGrandType)6)
		{
			return InteractCheckResult.Allowed;
		}
		if ((GetAllowedMask(status) & (1 << (int)grandType)) == 0)
		{
			return new InteractCheckResult(InteractBlockReason.PlayerStatus);
		}
		return InteractCheckResult.Allowed;
	}

	private static int GetAllowedMask(PlayerInteractStatus status)
	{
		switch (status)
		{
		case PlayerInteractStatus.None:
		case PlayerInteractStatus.Default:
		case PlayerInteractStatus.Sprint:
		case PlayerInteractStatus.MountSkill:
			return 63;
		case PlayerInteractStatus.AirMount:
		case PlayerInteractStatus.Mount:
			return 61;
		case PlayerInteractStatus.Swimming:
			return 57;
		case PlayerInteractStatus.Jumping:
		case PlayerInteractStatus.ObstacleCrossing:
			return 33;
		case PlayerInteractStatus.Collecting:
			return 0;
		case PlayerInteractStatus.Fishing:
		case PlayerInteractStatus.MountTransition:
		case PlayerInteractStatus.Skill:
			return 32;
		default:
			return 63;
		}
	}
}
