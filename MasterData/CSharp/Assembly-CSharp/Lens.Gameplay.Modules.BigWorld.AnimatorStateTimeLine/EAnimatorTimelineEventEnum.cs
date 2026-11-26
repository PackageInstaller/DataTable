using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public enum EAnimatorTimelineEventEnum
{
	None,
	CutStone,
	[Description("喂食&蹭痒")]
	FeedNTickle,
	GrounderIK
}
