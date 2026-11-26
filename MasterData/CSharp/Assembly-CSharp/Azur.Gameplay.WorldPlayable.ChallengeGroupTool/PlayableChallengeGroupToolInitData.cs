using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.ChallengeGroupTool;

public class PlayableChallengeGroupToolInitData
{
	public PlayableUnit playableUnit;

	public EEntityHideSource hideReason = EEntityHideSource.BluePrintCommon;

	public EChallengeTargetUIMode uiMode;

	public string targetTitleKey;

	public bool isDungeonPlayable;

	public List<TargetData> targets = new List<TargetData>();
}
