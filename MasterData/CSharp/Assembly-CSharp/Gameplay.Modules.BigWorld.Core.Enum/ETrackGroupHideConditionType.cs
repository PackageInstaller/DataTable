using UnityEngine;

namespace Gameplay.Modules.BigWorld.Core.Enum;

public enum ETrackGroupHideConditionType
{
	[InspectorName("在奇波对战中时")]
	InKiboBattle = 1,
	[InspectorName("作为坐骑技能释放时")]
	IsMountSkill
}
