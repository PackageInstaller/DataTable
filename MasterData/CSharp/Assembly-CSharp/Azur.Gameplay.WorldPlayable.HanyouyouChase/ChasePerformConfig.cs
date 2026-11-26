using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

[Serializable]
public class ChasePerformConfig
{
	public bool pauseJudgeDuringPerform;

	public float resumeGraceTime;

	public EChasePerformType performType;

	[ShowIf("performType", 1, false)]
	public long onLookTimelineId;
}
