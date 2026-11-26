using Lens.Framework;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillTargetRecord : IClass, ISkillTargetRecord
{
	public int hitEnemyTargetTotalCount;

	public int hitFriendTargetsTotalCount;

	public int currentFrameHitTargetCount;

	public uint objIndex { get; set; }

	public int version { get; set; }

	int ISkillTargetRecord.hitEnemyTargetTotalCount => hitEnemyTargetTotalCount;

	int ISkillTargetRecord.hitFriendTargetsTotalCount => hitFriendTargetsTotalCount;

	int ISkillTargetRecord.currentFrameHitTargetCount => currentFrameHitTargetCount;

	public void OnReset()
	{
		hitEnemyTargetTotalCount = 0;
		hitFriendTargetsTotalCount = 0;
		currentFrameHitTargetCount = 0;
	}
}
