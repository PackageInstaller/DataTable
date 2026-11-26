namespace Lens.Framework.Utility;

public interface ISkillTargetRecord
{
	int hitEnemyTargetTotalCount { get; }

	int hitFriendTargetsTotalCount { get; }

	int currentFrameHitTargetCount { get; }
}
